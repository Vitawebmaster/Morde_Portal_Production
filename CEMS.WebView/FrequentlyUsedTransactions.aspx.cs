using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.BusinessComponentUtility;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class FrequentlyUsedTransactions : System.Web.UI.Page
    {
        FrequentlyUsedTransactionsDataAccess FTDS = new FrequentlyUsedTransactionsDataAccess();
        FrequentlyUsedTransactionsDTO FTDTO = new FrequentlyUsedTransactionsDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered1;
            if (!IsPostBack)
            {
                SetData();
            }
        }

        private void SetData()
        {
            BindUserData();
            GetFav();
        }

        public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("FrequentlyUsedTransactions.aspx");
            }

        }

        private void BindUserData()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
            FTDTO.Userid = UID;
            try
            {
                DataSet ds = FTDS.getUserData(FTDTO);
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    lblEmployeeId.Text = ds.Tables[0].Rows[0]["EmployeeID"].ToString();
                    lblname.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                    lblemail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                    hfPassword.Value = ds.Tables[0].Rows[0]["Password"].ToString();
                    lblpassword.Text = CEMS.Utility.BusinessComponentUtility.Crypts.Decrypt(hfPassword.Value);

                    lblPhoneNumber.Text= ds.Tables[0].Rows[0]["PhoneNo"].ToString();
                }

            }
            catch
            {
                throw;
            }

        }

        private void GetFav()
        {
            string RID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["RoleId"];

            FTDTO.Roleid = RID;

            DataSet ds = FTDS.FillFavGrid(FTDTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvFav.DataSource = ds;
                    gvFav.DataBind();
                    gvFav.UseAccessibleHeader = true;
                    gvFav.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvFav.DataSource = null;
                    gvFav.DataBind();
                }
            }
            catch
            {
            }
        }
        private void Insert()
        {
            DataSet ds = new DataSet();
            int counter = 0;
            CheckBox chkbox = new CheckBox();
            int Rows = gvFav.Rows.Count;
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvFav.Rows[i].FindControl("ckbox");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    counter++;
                }
            }
            if (counter == 0)
            {
                uscMsgBox1.AddMessage("Please Select the Checkbox", uscMsgBox.enmMessageType.Attention);
            }
            else
            {
                foreach (GridViewRow gv in gvFav.Rows)
                {
                    CheckBox ck = (CheckBox)gv.FindControl("ckbox");
                    if (ck.Checked == true)
                    {
                        Label RoleAccessRelationid = (Label)gv.FindControl("lblid");
                        Label lblAccessModuleID = (Label)gv.FindControl("lblAccessModuleID");
                        DropDownList ddlColorcode = (DropDownList)gv.FindControl("ddlColorcode");
                        FTDTO.Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
                        FTDTO.Roleid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["RoleId"];
                        FTDTO.AccessModuleID = lblAccessModuleID.Text;
                        FTDTO.RoleAccessRelationid = RoleAccessRelationid.Text;
                        FTDTO.colorcode = ddlColorcode.SelectedValue.ToString();
                        ds = FTDS.InsertfrequentlyUsedTransaction(FTDTO);
                    }                   
                }
                if (ds.Tables[0].Rows.Count > 0)
                {
                    uscMsgBox1.AddMessage1("Added to your favorite's list", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {
                    uscMsgBox1.AddMessage("Some error occured", uscMsgBox.enmMessageType.Success);
                }
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Delete();
            Insert();
        }

        private void Delete()
        {
            FTDTO.Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
            DataSet ds = FTDS.DeleteFav(FTDTO);
        }
        protected void gvFav_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var rolemoduleid = "0";
                Label lblid = (Label)e.Row.FindControl("lblid");
                DropDownList ddlColorcode = (DropDownList)e.Row.FindControl("ddlColorcode");
                FTDTO.RoleAccessRelationid = lblid.Text;
                FTDTO.Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
                DataSet ds = FTDS.GetFav(FTDTO);
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    rolemoduleid = ds.Tables[0].Rows[0]["RoleAccessRelationid"].ToString();
                    ddlColorcode.SelectedValue= ds.Tables[0].Rows[0]["ColorCode"].ToString();
                }
                else
                {
                    rolemoduleid = "0";
                    ddlColorcode.SelectedValue = "0";
                }
                CheckBox ckbox = (CheckBox)e.Row.FindControl("ckbox");
                if (rolemoduleid == lblid.Text)
                {
                    ckbox.Checked = true;
                }
            }
        }
        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (txtpassword.Text=="")
            {
                uscMsgBox1.AddMessage("New Password Cannot be blank", uscMsgBox.enmMessageType.Attention);
            }
            else
            {
                FTDTO.Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
                FTDTO.password = Crypts.Encrypt(txtpassword.Text);
                int ds1 = FTDS.UpdatePassword(FTDTO);
                if (ds1 > 0)
                {
                    uscMsgBox1.AddMessage1("Password Changed", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {
                    uscMsgBox1.AddMessage("Some error occured", uscMsgBox.enmMessageType.Success);
                }
            }           
        }
    }
}
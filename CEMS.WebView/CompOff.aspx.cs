using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using CEMS.DTO;
using System.Configuration;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class CompOff : System.Web.UI.Page
    {
        ICompOffPresenter compOffPresenter = (new Resolver()).ResolverCompOffPresenter();

        CompOffDTO compOffDTO = new CompOffDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!Page.IsPostBack == true)
            {
                SetData();
                FillDropDown();
                string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                //txtAppliedDate.Text = Convert.ToString(System.DateTime.Now.ToShortDateString());
                string Date = System.DateTime.Now.ToString();
                DateTime Dt = DateTime.Parse(Date);
                string ProperDate = Dt.ToString("dd/MM/yyyy");
                txtAppliedDate.Text = ProperDate.ToString();
                txtName.Text = UName.ToString();
                txtUID.Text = UID.ToString();
                ddlLeaveTypes.SelectedValue = "0";
            }
        }

        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Compensatory Leave";
        }

        private void FillDropDown()
        {
            DataSet ds = compOffPresenter.FillDD();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlStatus.DataSource = ds.Tables[0];
                ddlStatus.DataTextField = "Leave_Status";
                ddlStatus.DataValueField = "Leave_Status_Id";
                ddlStatus.DataBind();
            }
        }

        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("LeaveManagement.aspx");
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            DateTime CurrentDate = Convert.ToDateTime(System.DateTime.Now.ToString());
            DateTime CompOffLeaveFrom = DateTime.Parse(txtWorkFrom.Text);
            string ProperCompOffLeaveFrom = CompOffLeaveFrom.ToString("dd-MM-yyyy 23:59:59.999");

            DateTime CompOffLeaveTo = DateTime.Parse(txtWorkTo.Text);
            string ProperCompOffLeaveTo = CompOffLeaveTo.ToString("dd-MM-yyyy 23:59:59.999");

            if (Convert.ToDateTime(CurrentDate) <= Convert.ToDateTime(ProperCompOffLeaveFrom) || Convert.ToDateTime(CurrentDate) <= Convert.ToDateTime(ProperCompOffLeaveTo))
            {
                uscMsgBox1.AddMessage("Invalid Date for Comp Off, Please select previous date!!!", uscMsgBox.enmMessageType.Attention);
                ClearFields();
                return;
            }

            else
            {
                if (Convert.ToInt32(Session["TotalCompOffDays"]) > 0)
                {
                    compOffDTO.Name = txtName.Text;
                    compOffDTO.UserId = txtUID.Text;
                    compOffDTO.AppliedDate = txtAppliedDate.Text;
                    compOffDTO.Status = ddlStatus.Text;
                    compOffDTO.WorkedFrom = txtWorkFrom.Text;
                    compOffDTO.WorkedTo = txtWorkTo.Text;
                    compOffDTO.NoOfDays = txtNoOfDays.Text;
                    compOffDTO.LeaveType = ddlLeaveTypes.Text;
                    compOffDTO.Comment = txtComment.Text;
                    bool result = compOffPresenter.InsertCompOff(compOffDTO);
                    if (result == true)
                    {
                        ClearFields();
                        uscMsgBox1.AddMessage("Comp Off request has been submitted successfully.", uscMsgBox.enmMessageType.Success);
                    }
                    else
                    {
                        uscMsgBox1.AddMessage("Ooops Some issue occured.", uscMsgBox.enmMessageType.Error);
                    }
                }
                else
                {
                    uscMsgBox1.AddMessage("Unabled to submit Comp Off.", uscMsgBox.enmMessageType.Info);
                    txtNoOfDays.Text = Session["TotalCompOffDays"].ToString();
                    upNOD.Update();
                    return;
                }
            }
        }

        protected void txtWorkTo_TextChanged(object sender, EventArgs e)
        {
            if (txtWorkFrom.Text == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select date Work From!!!')", true);
                txtWorkFrom.Text = "";
                txtWorkTo.Text = "";
                txtNoOfDays.Text = "";
                ddlLeaveTypes.SelectedIndex = -1;
            }
            else
            {
                CountNoOfDays();
            }
        }

        private void CountNoOfDays()
        {
            if (txtWorkFrom.Text == txtWorkTo.Text)
            {
                txtNoOfDays.Text = "1";
            }
            else
            {
                DateTime LF = DateTime.Parse(txtWorkFrom.Text);
                DateTime LT = DateTime.Parse(txtWorkTo.Text);
                System.TimeSpan diffResult = LT.Subtract(LF);
                double TotDays = diffResult.TotalDays;
                Session["TotalCompOffDays"] = TotDays.ToString();
                if (TotDays > 0)
                {
                    int Count = 0;
                    Count++;
                    TotDays = TotDays + Count;
                    txtNoOfDays.Text = TotDays.ToString();
                    upNOD.Update();
                }
                else
                {
                    uscMsgBox1.AddMessage("Please select proper date range.", uscMsgBox.enmMessageType.Info);
                    upNOD.Update();
                    return;
                }
            }
        }

        protected void txtWorkFrom_TextChanged(object sender, EventArgs e)
        {
            if (txtWorkTo.Text != "" && txtWorkFrom.Text != "")
            {
                if (txtWorkTo.Text == txtWorkFrom.Text)
                {
                    txtNoOfDays.Text = "1";
                    upNOD.Update();
                }
            }
        }

        private void ClearFields()
        {
            txtWorkFrom.Text = "";
            txtWorkTo.Text = "";
            txtWorkTo.Enabled = true;
            txtNoOfDays.Text = "";
            ddlLeaveTypes.SelectedIndex = -1;
            txtComment.Text = "";
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("LeaveManagement.aspx");
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "LeaveManagementHelp.aspx"));
        }
    }
}
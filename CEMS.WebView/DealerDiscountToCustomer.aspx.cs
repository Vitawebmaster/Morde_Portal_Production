using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class DealerDiscountToCustomer : System.Web.UI.Page
    {
        DealerDiscountMatrixDTO dealerDiscountMatrixDTO = new DealerDiscountMatrixDTO();
        DealerDiscountMatrixDataAccess dealerDiscountMatrixDataAccess = new DealerDiscountMatrixDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered1;
            if (!IsPostBack)
            {
                setdata();
                var DiscountID = Convert.ToInt32(Request.QueryString["id"]);

                Session["DiscountID"] = DiscountID;

                if (DiscountID > 0)
                {
                    SetData_Edit(DiscountID);
                    txtCustName.Enabled = false;
                    txtDiscountName.Enabled = false;
                    ddlDiscountType.Enabled = false;
                    txtDiscountValue.Enabled = false;
                    txtStartdate.Enabled = false;
                    btnSubmit.Text = "Update";

                }
            }
        }

        private void setdata()
        {
            FillDropDown();
            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
        }

        private void SetData_Edit(int DiscountID)
        {
            DataSet ds = new DataSet();
            dealerDiscountMatrixDTO.dealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            dealerDiscountMatrixDTO.DiscountID = DiscountID.ToString();
            ds = dealerDiscountMatrixDataAccess.GetData_EditDiscount(dealerDiscountMatrixDTO);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                txtCustName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
                hfCustomerId.Value = ds.Tables[0].Rows[0]["cusid"].ToString();
                Session["hfCustomerId"] = hfCustomerId.Value;
                txtDiscountName.Text = ds.Tables[0].Rows[0]["DiscountName"].ToString();
                ddlDiscountType.SelectedValue = ds.Tables[0].Rows[0]["DiscountType1"].ToString();
                txtDiscountValue.Text = ds.Tables[0].Rows[0]["DiscountValue"].ToString();
                txtStartdate.Text = ds.Tables[0].Rows[0]["Startdate"].ToString();
                txtEndDate.Text = ds.Tables[0].Rows[0]["EndDate"].ToString();
                Session["EndDate"] = txtEndDate.Text;
            }
        }
        private void FillDropDown()
        {
            DataSet ds1 = new DataSet();
            ds1 = dealerDiscountMatrixDataAccess.FillDropdown();

            if (ds1.Tables[2].Rows.Count > 0)
            {
                ddlDiscountType.DataSource = ds1.Tables[2];
                ddlDiscountType.DataTextField = "DiscountType";
                ddlDiscountType.DataValueField = "DiscountTypeID";
                ddlDiscountType.DataBind();
            }

        }

        public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("DealerDiscountMatrix.aspx");
            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            if (btnSubmit.Text == "Update")
            {
                Update();
            }
            else
            {
                Save();
            }
        }

        private void Update()
        {

            if (Convert.ToDateTime(txtEndDate.Text) < Convert.ToDateTime(Session["EndDate"]))
            {
                uscMsgBox1.AddMessage("Please select proper DATE!!!", uscMsgBox.enmMessageType.Attention);
                txtEndDate.Text = "";
            }
            else if (Convert.ToDateTime(txtStartdate.Text) > Convert.ToDateTime(txtEndDate.Text))
            {
                uscMsgBox1.AddMessage("Please select proper DATE!!!", uscMsgBox.enmMessageType.Attention);
                txtEndDate.Text = "";
            }
            else if (Convert.ToDateTime(txtEndDate.Text) < DateTime.Now)
            {
                uscMsgBox1.AddMessage("Please select proper DATE!!!", uscMsgBox.enmMessageType.Attention);
                txtEndDate.Text = "";
            }

            else if (Convert.ToDateTime(txtStartdate.Text) < DateTime.Now)
            {
                uscMsgBox1.AddMessage("Please select proper DATE!!!", uscMsgBox.enmMessageType.Attention);
                txtStartdate.Text = "";
            }

            else
            {
                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                dealerDiscountMatrixDTO.EndDate = txtEndDate.Text;
                dealerDiscountMatrixDTO.Startdate = txtStartdate.Text;
                dealerDiscountMatrixDTO.DiscountID = Session["DiscountID"].ToString();
                dealerDiscountMatrixDTO.CustomerName = Session["hfCustomerId"].ToString();

                DataSet ds1 = dealerDiscountMatrixDataAccess.CheckData1(dealerDiscountMatrixDTO);
                if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
                {
                    uscMsgBox1.AddMessage("Record already exist", uscMsgBox.enmMessageType.Attention);
                }
                else
                {
                    int ds2 = dealerDiscountMatrixDataAccess.updateDiscount_customer(dealerDiscountMatrixDTO);
                    if(ds2 > 0)
                    {
                        uscMsgBox1.AddMessage1("Updated successfully", uscMsgBox.enmMessageType.Attention,true,"");
                    }
                    else
                    {
                        uscMsgBox1.AddMessage("Some Error Occoured", uscMsgBox.enmMessageType.Attention);
                    }
                }
            }


        }



        private void Save()
        {
            if (Convert.ToDateTime(txtEndDate.Text) < Convert.ToDateTime(Session["EndDate"]))
            {
                uscMsgBox1.AddMessage("Please select proper DATE", uscMsgBox.enmMessageType.Attention);
                txtEndDate.Text = "";
            }
            else if (Convert.ToDateTime(txtStartdate.Text) > Convert.ToDateTime(txtEndDate.Text))
            {
                uscMsgBox1.AddMessage("Please select proper DATE", uscMsgBox.enmMessageType.Attention);
                txtEndDate.Text = "";
            }

            else if (Convert.ToDateTime(txtEndDate.Text) < DateTime.Now)
            {
                uscMsgBox1.AddMessage("Please select proper DATE", uscMsgBox.enmMessageType.Attention);
                txtEndDate.Text = "";
            }

            else if (Convert.ToDateTime(txtStartdate.Text) < DateTime.Now)
            {
                uscMsgBox1.AddMessage("Please select proper DATE", uscMsgBox.enmMessageType.Attention);
                txtStartdate.Text = "";
            }

            else
            {
                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

                DataSet ds = new DataSet();
                dealerDiscountMatrixDTO.DiscountBy = "2";// means dealer
                dealerDiscountMatrixDTO.DiscountCategory = "2";// means secondary
                dealerDiscountMatrixDTO.DiscountName = txtDiscountName.Text;
                dealerDiscountMatrixDTO.DiscountType = ddlDiscountType.SelectedValue.ToString();
                dealerDiscountMatrixDTO.DiscountValue = txtDiscountValue.Text;
                dealerDiscountMatrixDTO.AssignTo = "1";
                dealerDiscountMatrixDTO.CustomerName = Session["CustomerID"].ToString();
                dealerDiscountMatrixDTO.ClaimGeneration = "No";
                dealerDiscountMatrixDTO.dealerID = DealerID;
                dealerDiscountMatrixDTO.CalculateDiscountFrom = "CUSTOMER";
                dealerDiscountMatrixDTO.Startdate = txtStartdate.Text;
                dealerDiscountMatrixDTO.EndDate = txtEndDate.Text;
                try
                {
                    DataSet ds1 = dealerDiscountMatrixDataAccess.CheckData1(dealerDiscountMatrixDTO);
                    if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
                    {
                        uscMsgBox1.AddMessage("Discount Already exist between this date range", uscMsgBox.enmMessageType.Attention);
                    }
                    else
                    {
                        ds = dealerDiscountMatrixDataAccess.InsertDiscountToCustomersOnly(dealerDiscountMatrixDTO);
                        if (ds.Tables[0].Rows.Count > 0 && ds.Tables[0] != null)
                        {
                            uscMsgBox1.AddMessage1("Inserted successfully", uscMsgBox.enmMessageType.Attention, true, "");
                        }
                        else
                        {
                            uscMsgBox1.AddMessage("Some Error Occoured", uscMsgBox.enmMessageType.Attention);
                        }
                    }

                }
                catch
                {
                    throw;
                }

            }


        }


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);
            List<string> customers = new List<string>();
            string CName;
            String Cid;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                CName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();
                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                customers.Add(item);
            }
            return customers;
        }


        protected void txtCustName_TextChanged(object sender, EventArgs e)
        {
            resetCustomerDetails();
            DataSet dsDetails = new DataSet();
            string CustId = hfCustomerId.Value;
            string contextKey = Session["DealerID"].ToString();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@selectDetails", CustId);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);

            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                txtCustName.Text = dt.Rows[0]["CustomerName"].ToString();
                Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();
            }

            else
            {
                Session.Remove("CustomerID");
            }
        }
        private void resetCustomerDetails()
        {
            Session.Remove("CustomerID");
        }
    }
}

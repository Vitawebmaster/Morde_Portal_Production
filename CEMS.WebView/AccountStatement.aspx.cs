using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using DataAccess;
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
    public partial class AccountStatement : System.Web.UI.Page
    {
        AccountStatementBillDTO accountstatementBillDTO = new AccountStatementBillDTO();
        AccountStatemenetBillDataAccess accountStatemenetBillDataAccess = new AccountStatemenetBillDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetData();
            }
        }

        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Account Statement";
        }

        private void FillAccountStatementGrid(string CustomerName, string FromDate, string ToDate, string DealerID)
        {
            accountstatementBillDTO.CustomerName = CustomerName;
            accountstatementBillDTO.FromDate = FromDate;
            accountstatementBillDTO.Todate = ToDate;
            accountstatementBillDTO.DealerID = DealerID;
            DataSet ds = accountStatemenetBillDataAccess.FillAccountStatement(accountstatementBillDTO);
            if (ds != null)
            {
                gvAccountStatement.DataSource = ds;
                gvAccountStatement.DataBind();
            }
        }

        private void FillAccountStatementDetails(string CustomerName, string FromDate, string ToDate, string DealerID)
        {
            accountstatementBillDTO.CustomerName = CustomerName;
            accountstatementBillDTO.FromDate = FromDate;
            accountstatementBillDTO.Todate = ToDate;
            accountstatementBillDTO.DealerID = DealerID;
            DataSet ds = accountStatemenetBillDataAccess.FillAccountStatementDetails(accountstatementBillDTO);
            if (ds != null)
            {
                gvAccountStatementDetail.DataSource = ds;
                gvAccountStatementDetail.DataBind();
            }
        }

        protected void btnSummary_Click(object sender, EventArgs e)
        {
            string CustomerName = txtCustomerName.Text;
            string FromDate = txtFromDate.Text;
            string ToDate = txtToDate.Text;
            string DealerID;
            DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            if (CustomerName != "")
            {
                accountstatementBillDTO.CustomerName = CustomerName;
                //FillAccountStatementGrid(CustomerName, FromDate, ToDate, DealerID);
            }
            else
            {
                accountstatementBillDTO.CustomerName = "";
            }
            if (FromDate != "")
            {
                accountstatementBillDTO.FromDate = FromDate;
                // FillAccountStatementGrid(CustomerName, FromDate, ToDate, DealerID);
            }
            else
            {
                accountstatementBillDTO.FromDate = "";
            }
            if (ToDate != "")
            {
                accountstatementBillDTO.Todate = ToDate;
                //FillAccountStatementGrid(CustomerName, FromDate, ToDate, DealerID);
            }
            else
            {
                accountstatementBillDTO.Todate = "";
            }
            if (DealerID != "")
            {
                accountstatementBillDTO.DealerID = DealerID;

            }
            else
            {
                accountstatementBillDTO.DealerID = "";
            }
            FillAccountStatementGrid(CustomerName, FromDate, ToDate, DealerID);
            //else
            //{
            //    FillAccountStatementGrid(CustomerName, FromDate, ToDate, DealerID);
            //}

            txtCustomerName.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomerName(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomerName", parameter);
            List<string> customername = new List<string>();
            string cName;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {

                cName = row["CustomerName"].ToString();
                customername.Add(cName);
            }

            return customername;
        }

        protected void btnDetails_Click(object sender, EventArgs e)
        {
            string CustomerName = txtCustomerName.Text;
            string FromDate = txtFromDate.Text;
            string ToDate = txtToDate.Text;
            string DealerID;
            DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            if (CustomerName != "")
            {
                accountstatementBillDTO.CustomerName = CustomerName;
            }
            else
            {
                accountstatementBillDTO.CustomerName = "";
            }
            if (FromDate != "")
            {
                accountstatementBillDTO.FromDate = FromDate;

            }
            else
            {
                accountstatementBillDTO.FromDate = "";
            }
            if (ToDate != "")
            {
                accountstatementBillDTO.Todate = ToDate;

            }
            else
            {
                accountstatementBillDTO.Todate = "";
            }
            if (DealerID != "")
            {
                accountstatementBillDTO.DealerID = DealerID;

            }
            else
            {
                accountstatementBillDTO.DealerID = "";
            }
            FillAccountStatementDetails(CustomerName, FromDate, ToDate, DealerID);

            txtCustomerName.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";
        }

    }
}
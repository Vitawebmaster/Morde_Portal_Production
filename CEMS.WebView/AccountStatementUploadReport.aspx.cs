using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using CEMS.DTO;
using System.Data;
using System.Data.SqlClient;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;

namespace CEMS.WebView
{
    public partial class AccountStatementUploadReport : System.Web.UI.Page
    {
        AccountStatementUploadReportDataAccess accountStatementUploadReportDataAccess = new AccountStatementUploadReportDataAccess();
        AccountStatementUploadReportDTO accountStatementUploadReportDTO = new AccountStatementUploadReportDTO();
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        private string FilterUserName;
        private string FilterPONumber;
        private string FilterFromDate;
        private string FilterToDate;
        //public static int Uid;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                SetData();
            }
        }
        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Account Statement Upload Report";
        }
        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetUserName(string prefixText, int count)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Operation", "GetUserName");
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_GetUserNameForAccountStatementUploadReport_Web", parameter);
            List<string> Vendor = new List<string>();
            string Name;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                Name = row["Name"].ToString();
                Vendor.Add(Name);
            }

            return Vendor;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //FillDataInGrid();
            //ClearData();

            if (txtUserName.Text != "")
            {
                FilterUserName = " and AccountStatementForOpenItem.UserID='" + Session["UserID"].ToString() + "'";
            }
            else
            {
                FilterUserName = "";
            }

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                FilterFromDate = " and convert (varchar,AccountStatementForOpenItem.WhenEntered,111) between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
            }
            else
            {
                FilterFromDate = "";
            }

            string AllFilters = "" + FilterUserName + " " + FilterFromDate + "";

            string str = "select UserMaster.Name,AccountStatementForOpenItem.UserID, AccountStatementForOpenItem.WhenEntered  as [UploadDate]" +
            " from AccountStatementForOpenItem,UserMaster " +
            "where UserMaster.UserID=AccountStatementForOpenItem.UserID " + AllFilters + " ";
            //string str = "select InvoiceHDR.InvoiceID,InvoiceHDR.InvoiceNo,InvoiceHDR.WhenEntered  as[InvoiceCreationDate],InvoiceHDR.UserID,InvoiceHDR.WhenEntered as[DownloadDate],UserMaster.Name" +
            //" from InvoiceHDR,UserMaster  where UserMaster.UserID=InvoiceHDR.UserID " + AllFilters + " ";


            SqlDataAdapter da = new SqlDataAdapter(str, Con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
            {
                gvAccountStatementUpload.DataSource = ds;
                gvAccountStatementUpload.DataBind();
                gvAccountStatementUpload.UseAccessibleHeader = true;
                gvAccountStatementUpload.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
            }
        }

        private void ClearData()
        {
            txtUserName.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";
            Session.Remove("UserID");
            //Uid = 0;
            gvAccountStatementUpload.DataSource = null;
            gvAccountStatementUpload.DataBind();
        }

        private void FillDataInGrid()
        {
             string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            accountStatementUploadReportDTO.DealerID = Convert.ToInt32(DealerId);

            if (txtUserName.Text != "")
            {
                accountStatementUploadReportDTO.UserName = txtUserName.Text;
            }
            else
            {
                accountStatementUploadReportDTO.UserName = "";
            }

            if (txtFromDate.Text != "")
            {
                accountStatementUploadReportDTO.FromDate = txtFromDate.Text;

            }
            else
            {
                accountStatementUploadReportDTO.FromDate = "";
            }
            if (txtToDate.Text != "")
            {

                accountStatementUploadReportDTO.ToDate = txtToDate.Text;
            }
            else
            {
                accountStatementUploadReportDTO.ToDate = "";
            }

            DataSet ds = accountStatementUploadReportDataAccess.AccountStatementUploadReport(accountStatementUploadReportDTO);
            if (Common.IsValidDataSet(ds))
            {
                gvAccountStatementUpload.DataSource = ds;
                gvAccountStatementUpload.DataBind();
                gvAccountStatementUpload.UseAccessibleHeader = true;
                gvAccountStatementUpload.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvAccountStatementUpload.DataSource = null;
                gvAccountStatementUpload.DataBind();
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        protected void txtUserName_TextChanged(object sender, EventArgs e)
        {
            accountStatementUploadReportDTO.UserName = txtUserName.Text;
            DataSet ds = accountStatementUploadReportDataAccess.GetUserID(accountStatementUploadReportDTO);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                int UserId = Convert.ToInt32(ds.Tables[0].Rows[0]["UserID"].ToString());
                Session["UserID"] = UserId;
                //Uid = UserId;
            }
        }
    }
}
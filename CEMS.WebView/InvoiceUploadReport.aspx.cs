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
    public partial class InvoiceUploadReport : System.Web.UI.Page
    {
        InvoiceUploadReportDataAccess invoiceUploadReportDataAccess = new InvoiceUploadReportDataAccess();
        InvoiceUploadReportDTO invoiceUploadReportDTO = new InvoiceUploadReportDTO();
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        private string FilterUserName;
        private string FilterPONumber;
        private string FilterFromDate;
        private string FilterToDate;
        public static int Uid;
        protected void Page_Load(object sender, EventArgs e)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Invoice Upload Report";

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetUserName(string prefixText)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Operation", "GetUserName");
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_GetUserNameForInvoiceUploadReport_Web", parameter);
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
            if (txtUserName.Text != "")
            {
                FilterUserName = " and InvoiceHDR.UserID='" + Uid + "'";
            }
            else
            {
                FilterUserName = "";
            }
            if (txtInvoiceNumber.Text != "")
            {
                FilterPONumber = " and InvoiceHDR.InvoiceNo='" + txtInvoiceNumber.Text + "'";
            }
            else
            {
                FilterPONumber = "";
            }
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                FilterFromDate = " and convert (varchar,InvoiceHDR.WhenEntered,111) between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
            }
            else
            {
                FilterFromDate = "";
            }

            string AllFilters = "" + FilterUserName + " " + FilterPONumber + " " + FilterFromDate + "";

            string str = "select InvoiceHDR.InvoiceID,InvoiceHDR.InvoiceNo,InvoiceHDR.WhenEntered  as[InvoiceCreationDate],InvoiceHDR.UserID,InvoiceHDR.WhenEntered as[DownloadDate],UserMaster.Name" +
            " from InvoiceHDR,UserMaster  where UserMaster.UserID=InvoiceHDR.UserID " + AllFilters + " ";
            //string str = "select po.POID, po.PONumber,po.WhenEntered as [POCreationDate],po.WhenModified as[POChangeDate],poi.UserID,poi.DownloadDate " +
            //             " from PurchaseOrderItem poi, PurchaseOrder po where po.POID=poi.POID " + AllFilters + " ";

            SqlDataAdapter da = new SqlDataAdapter(str, Con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
            {
                gvInvoiceUploadReport.DataSource = ds;
                gvInvoiceUploadReport.DataBind();
                gvInvoiceUploadReport.UseAccessibleHeader = true;
                gvInvoiceUploadReport.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
            }
            ////if (txtUserName.Text != "" && txtInvoiceNumber.Text != "" && txtFromDate.Text != "" && txtToDate.Text != "")
            ////{
            ////    FillDataInGrid();
            ////}
            ////else
            ////{

            ////    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please enter any Input')", true);
            ////}

            //FilterData();
            ////FillDataInGrid();
            //ClearData();
        }

        private void FilterData()
        {
            invoiceUploadReportDTO.UserID = Convert.ToInt32(Session["UserID"]);
            invoiceUploadReportDTO.InvoiceNumber = txtInvoiceNumber.Text;
            //pODownloadReportDTO.FromDate = txtFromDate.Text;
            //pODownloadReportDTO.ToDate = txtToDate.Text;
            //DateFormat(txtFromDate.Text, txtToDate.Text);
            if (txtFromDate.Text == "" && txtToDate.Text == "")
            {
                invoiceUploadReportDTO.FromDate = txtFromDate.Text;
                invoiceUploadReportDTO.ToDate = txtToDate.Text;

                DataSet ds = invoiceUploadReportDataAccess.InvoiceUploadReportDetails(invoiceUploadReportDTO);
                if (Common.IsValidDataSet(ds))
                {
                    gvInvoiceUploadReport.DataSource = ds;
                    gvInvoiceUploadReport.DataBind();
                    gvInvoiceUploadReport.UseAccessibleHeader = true;
                    gvInvoiceUploadReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvInvoiceUploadReport.DataSource = null;
                    gvInvoiceUploadReport.DataBind();
                }
            }
            else
            {
                DateTime FDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FDate.ToString("yyyyMMdd");
                //string FromDate = "'"+ ProperFromDate + "'";
                string FromDate = ProperFromDate;

                DateTime TDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = TDate.ToString("yyyyMMdd");
                //string ToDate = "'"+ ProperToDate + "'";
                string ToDate = ProperToDate;

                invoiceUploadReportDTO.FromDate = FromDate;
                invoiceUploadReportDTO.ToDate = ToDate;
                DataSet ds1 = invoiceUploadReportDataAccess.InvoiceUploadReportDateFilter(invoiceUploadReportDTO);
                if (Common.IsValidDataSet(ds1))
                {
                    gvInvoiceUploadReport.DataSource = ds1;
                    gvInvoiceUploadReport.DataBind();
                    gvInvoiceUploadReport.UseAccessibleHeader = true;
                    gvInvoiceUploadReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvInvoiceUploadReport.DataSource = null;
                    gvInvoiceUploadReport.DataBind();
                }
            }
        }

        private void ClearData()
        {
            txtUserName.Text = "";
            txtInvoiceNumber.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";
            Session["UserID"] = null;
            Uid = 0;
        }

        private void FillDataInGrid()
        {
            //string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            //invoiceUploadReportDTO.DealerID = Convert.ToInt32(DealerId);
            if (txtUserName.Text != "")
            {
                //invoiceUploadReportDTO.UserName = txtUserName.Text;
                invoiceUploadReportDTO.UserID = Convert.ToInt32(Session["UserID"]);
            }
            else
            {
                invoiceUploadReportDTO.UserName = "";
            }
            if (txtInvoiceNumber.Text != "")
            {
                invoiceUploadReportDTO.InvoiceNumber = txtInvoiceNumber.Text;

            }
            else
            {
                invoiceUploadReportDTO.InvoiceNumber = "";
            }
            if (txtFromDate.Text != "")
            {
                invoiceUploadReportDTO.FromDate = txtFromDate.Text;

            }
            else
            {
                invoiceUploadReportDTO.FromDate = "";
            }
            if (txtToDate.Text != "")
            {

                invoiceUploadReportDTO.ToDate = txtToDate.Text;
            }
            else
            {
                invoiceUploadReportDTO.ToDate = "";
            }

            DataSet ds = invoiceUploadReportDataAccess.InvoiceUploadReportDetails(invoiceUploadReportDTO);
            if (Common.IsValidDataSet(ds))
            {
                gvInvoiceUploadReport.DataSource = ds;
                gvInvoiceUploadReport.DataBind();
                gvInvoiceUploadReport.UseAccessibleHeader = true;
                gvInvoiceUploadReport.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvInvoiceUploadReport.DataSource = null;
                gvInvoiceUploadReport.DataBind();
            }
        }

        protected void txtUserName_TextChanged(object sender, EventArgs e)
        {
            invoiceUploadReportDTO.UserName = txtUserName.Text;
            DataSet ds = invoiceUploadReportDataAccess.GetUserID(invoiceUploadReportDTO);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                int UserId = Convert.ToInt32(ds.Tables[0].Rows[0]["UserID"].ToString());
                Session["UserID"] = UserId;
                Uid = UserId;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            gvInvoiceUploadReport.DataSource = null;
            gvInvoiceUploadReport.DataBind();
            ClearData();
        }
    }
}
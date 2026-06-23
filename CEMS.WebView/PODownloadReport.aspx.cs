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
    public partial class PODownloadReport : System.Web.UI.Page
    {
        PODownloadDataAccess pODownloadDataAccess = new PODownloadDataAccess();
        PODownloadReportDTO pODownloadReportDTO = new PODownloadReportDTO();
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        private string FilterUserName;
        private string FilterPONumber;
        private string FilterFromDate;
        private string FilterToDate;
        public static int Uid;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "PO Download Report";
            }
        }


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetUserName(string prefixText)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Operation", "GetUserName");
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_PODownloadGetUserName_Web", parameter);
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
            ////FillData();
            ////FilterData();
            //ClearData();
            if (txtUserName.Text != "")
            {
                FilterUserName = "and poi.UserID='" + Uid + "'";
            }
            else
            {
                FilterUserName = "";
            }
            if (txtPONumber.Text != "")
            {
                FilterPONumber = "and po.PONumber='" + txtPONumber.Text + "'";
            }
            else
            {
                FilterPONumber = "";
            }
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                FilterFromDate = "and convert (varchar,poi.DownloadDate,111) between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
            }
            else
            {
                FilterFromDate = "";
            }

            string AllFilters = "" + FilterUserName + " " + FilterPONumber + " " + FilterFromDate + "";

            string str = "select po.POID, po.PONumber,po.WhenEntered as [POCreationDate],po.WhenModified as[POChangeDate],poi.UserID,poi.DownloadDate " +
                         " from PurchaseOrderItem poi, PurchaseOrder po where po.POID=poi.POID " + AllFilters + " ";

            SqlDataAdapter da = new SqlDataAdapter(str, Con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
            {
                gvPODownload.DataSource = ds;
                gvPODownload.DataBind();
                gvPODownload.UseAccessibleHeader = true;
                gvPODownload.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
            }
        }

        private void FilterData()
        {
            pODownloadReportDTO.UserID = Convert.ToInt32(Session["UserID"]);
            pODownloadReportDTO.PONumber = txtPONumber.Text;
            //pODownloadReportDTO.FromDate = txtFromDate.Text;
            //pODownloadReportDTO.ToDate = txtToDate.Text;
            //DateFormat(txtFromDate.Text, txtToDate.Text);
            if (txtFromDate.Text == "" && txtToDate.Text == "")
            {
                pODownloadReportDTO.FromDate = txtFromDate.Text;
                pODownloadReportDTO.ToDate = txtToDate.Text;

                DataSet ds = pODownloadDataAccess.PODownloadDetails(pODownloadReportDTO);
                if (Common.IsValidDataSet(ds))
                {
                    gvPODownload.DataSource = ds;
                    gvPODownload.DataBind();
                    gvPODownload.UseAccessibleHeader = true;
                    gvPODownload.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvPODownload.DataSource = null;
                    gvPODownload.DataBind();
                }
            }
            else
            {
                DateTime FDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FDate.ToString("yyyyMMdd");
                //string FromDate = "'"+ ProperFromDate + "'";
                string FromDate =  ProperFromDate;

                DateTime TDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = TDate.ToString("yyyyMMdd");
                //string ToDate = "'"+ ProperToDate + "'";
                string ToDate = ProperToDate;

                pODownloadReportDTO.FromDate = FromDate;
                pODownloadReportDTO.ToDate = ToDate;
                DataSet ds1 = pODownloadDataAccess.PODownloadDetailsDateFilter(pODownloadReportDTO);
                if (Common.IsValidDataSet(ds1))
                {
                    gvPODownload.DataSource = ds1;
                    gvPODownload.DataBind();
                    gvPODownload.UseAccessibleHeader = true;
                    gvPODownload.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvPODownload.DataSource = null;
                    gvPODownload.DataBind();
                }
            }

            
        }

        private void DateFormat(string FromDate, string ToDate)
        {

        }

        private void ClearData()
        {
            txtUserName.Text = "";
            txtPONumber.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";
            Session["UserID"] = null;
            Uid = 0;
            gvPODownload.DataSource = null;
            gvPODownload.DataBind();
        }

        private void FillData()
        {
            string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            pODownloadReportDTO.DealerID = Convert.ToInt32(DealerId);
            if (txtUserName.Text != "")
            {
                pODownloadReportDTO.UserName = txtUserName.Text;
            }
            else
            {
                pODownloadReportDTO.UserName = "";
            }
            if (txtPONumber.Text != "")
            {
                pODownloadReportDTO.PONumber = txtPONumber.Text;

            }
            else
            {
                pODownloadReportDTO.PONumber = "";
            }
            if (txtFromDate.Text != "")
            {
                pODownloadReportDTO.FromDate = txtFromDate.Text;

            }
            else
            {
                pODownloadReportDTO.FromDate = "";
            }
            if (txtToDate.Text != "")
            {

                pODownloadReportDTO.ToDate = txtToDate.Text;
            }
            else
            {
                pODownloadReportDTO.ToDate = "";
            }

            DataSet ds = pODownloadDataAccess.PODownloadDetails(pODownloadReportDTO);
            if (Common.IsValidDataSet(ds))
            {
                gvPODownload.DataSource = ds;
                gvPODownload.DataBind();
                gvPODownload.UseAccessibleHeader = true;
                gvPODownload.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvPODownload.DataSource = null;
                gvPODownload.DataBind();
            }
        }

        protected void txtUserName_TextChanged(object sender, EventArgs e)
        {
            pODownloadReportDTO.UserName = txtUserName.Text;
            DataSet ds = pODownloadDataAccess.GetUserID(pODownloadReportDTO);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                int UserId = Convert.ToInt32(ds.Tables[0].Rows[0]["UserID"].ToString());
                Session["UserID"] = UserId;
                Uid = UserId;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }
    }
}
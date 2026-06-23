using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using CEMS.Utility.DataAccessUtility;
using System.Linq;
using System.Web;


namespace CEMS.WebView
{
    public partial class CustomerReturnReport : System.Web.UI.Page
    {
        public string str;
        private string FilterBillNo;
        private string FilterCustomerName;
        private string FilterDate;
        private String FilterDealerId;
        private string FilterProductionDescription;
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        DataSet ds = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Customer Return Report";
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            FilterValues();
        }
        private void FilterValues()
        {
            int DealerId =Convert.ToInt32( Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString());

            FilterDealerId = "Where crh.DealerID ="+DealerId;

            if (txtBillNo.Text != "")
            {
                FilterBillNo = "and crh.BillID='" + txtBillNo.Text + "'";
            }
            else
            {
                FilterBillNo = "";
            }
            if (txtCustomerName.Text != "")
            {
                FilterCustomerName = "and cm.CustomerName='" + txtCustomerName.Text + "'";
            }
            else
            {
                FilterCustomerName = "";
            }

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString("yyyyMMdd");

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString("yyyyMMdd");

                FilterDate = "and convert(varchar,crh.CustReturnDate,112) between '" + ProperFromDate + "'  and '" + ProperToDate + "'";
            }
            else
            {
                FilterDate = "";
            }
           
            string AllFilters =""+ FilterDealerId+" " + FilterBillNo + " " + FilterCustomerName + " "  + FilterDate + " ";
            // str = " select crh.CustomerReturnID,crh.BillID,Convert (varchar, crh.CustReturnDate,106) as [CustReturnDate] ,cm.CustomerName,crd.ReturnQty,im.Description from CutomerReturnHDR crh inner join CustomerMaster cm on crh.CustomerID = cm.CustomerID inner join CustomerReturnDTL crd on crh.CustomerReturnID = crd.CustomerReturnID left join ItemMaster im on im.ItemID =crd.itemId " + AllFilters + " order by crh.CustReturnDate ";

            string str = " select crh.CustomerReturnID,crh.BillID,Convert (varchar, crh.CustReturnDate,106) as [CustReturnDate] ," +
            " cm.CustomerName,crd.ReturnQty,im.Description,rm.ReasonName from CutomerReturnHDR crh " +
            " inner join CustomerMaster cm on crh.CustomerID = cm.CustomerID " +
            " inner join CustomerReturnDTL crd on crh.CustomerReturnID = crd.CustomerReturnID " +
            " left join ItemMaster im on im.ItemID =crd.itemId " +
            " left join ReasonMaster rm on rm.ReasonID=crd.ReasonID " +  AllFilters + 
            " order by crh.CustReturnDate";



            SqlCommand cmd = new SqlCommand(str, Con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
            {
                gvCustomerReturnList.DataSource = ds;
                gvCustomerReturnList.DataBind();
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
            }
            
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetDetails(string prefixText)
        {
            DataSet dsDetails = new DataSet();

            dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchCustomer_Web");
            List<string> parts = new List<string>();
            string cName;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {

                cName = row["CustomerName"].ToString();

                parts.Add(cName);

            }

            return parts;
        }

        protected void gvCustomerReturnList_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            if (e.CommandName == "cmdView")
            {

                int RowIndex = Convert.ToInt32(e.CommandArgument);


                Label lblReturnID = (Label)gvCustomerReturnList.Rows[RowIndex].FindControl("lblReturnID");
                try
                {
                    Response.Redirect("CustomerReturnMaster.aspx?ReturnID=" + lblReturnID.Text + "&CommandType=View");
                }

                catch
                {
                    throw;
                }

            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class PurchaseReturnList : System.Web.UI.Page
    {
        public string str;
        private string FillterPONO;
        private string FillterInvoiceNo;
        private string FillterDate;
        private string FillterProductionDescription;
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        DataSet ds = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Purchase Return List";
                ClearFields();
            }
        }
        private void ClearFields()
        {

            txtPONo.Text = "";
            txtInvoiceNo.Text = "";
            txtProductionDescription.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";
            gvpurchaseReceipt.DataSource = null;
            gvpurchaseReceipt.DataBind();
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> SearchStudent(string prefixText, int count, string contextKey)
        {

            DataSet dsDetails = new DataSet();


            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@description", prefixText);

            //parameter[1] = new SqlParameter("@selectDetails", null);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_goodreceiptItem123", parameter);
            List<string> ItemCodes = new List<string>();
            string items;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                items = row["Description"].ToString();

                ItemCodes.Add(items);
            }

            return ItemCodes;
        }

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            FillterValues();
        }

        private void FillterValues()
        {
            if(txtPONo.Text != "")
            {
                FillterPONO = "and gr.POID='" + txtPONo.Text + "'";
            }
            else
            {
                FillterPONO = "";
            }
            if (txtInvoiceNo.Text !="")
            {
                FillterInvoiceNo = "and gr.InvoiceNo='" + txtInvoiceNo.Text + "'";
            }
            else
            {
                FillterInvoiceNo = "";
            }

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString("yyyyMMdd");

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString("yyyyMMdd");
                FillterDate = "and convert(varchar,gr.WhenEntered,112) between '" + ProperFromDate + "'  and '" + ProperToDate + "'";
            }
            else
            {
                FillterDate = "";
            }
            if (txtProductionDescription.Text !="")

            {
                FillterProductionDescription += "and gri.Description='" + txtProductionDescription.Text + "'";
            }
            else 
            {
                FillterProductionDescription = "";
            }
            string AllFilters = "" + FillterPONO + " " + FillterInvoiceNo + " " + FillterProductionDescription + " " + FillterDate + " " ;
            str = " select gr.InvoiceNo,gr.POID ,CONVERT(varchar,gr.WhenEntered,103) as[Created Date],gri.Description,gri.ReceiptQty,grr.ReversalQty from GoodReceipt gr,GoodsReceiptItem gri,GoodsReceiptReversal grr where gr.POReceiptID=gri.POReceiptID and grr.POID=gri.PortalPOID " + AllFilters + " order by gr.WhenEntered ";

           

            SqlCommand cmd = new SqlCommand(str, Con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
            {
                gvpurchaseReceipt.DataSource = ds;
                gvpurchaseReceipt.DataBind();
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvpurchaseReceipt.DataSource = null;
                gvpurchaseReceipt.DataBind();
            }
            UpdatePanel2.Update();
        }
    }
    
}
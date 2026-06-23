using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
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
    public partial class ARPaymentReport : System.Web.UI.Page
    {
        ArPaymentReportDataAccess arpDataAccess = new ArPaymentReportDataAccess();
        ARPaymentReportDTO arrDTO = new ARPaymentReportDTO();
       // static public string cName, Cid;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                SetData();
                if (gvARReport.Rows.Count > 0)
                {
                    lbl_RecievedAmount.Text = "";
                    lbl_TotalInvoiceAmount.Text = "";
                    decimal sum = 0;
                    decimal sum1 = 0;
                    int count = 0;
                    foreach (GridViewRow row in gvARReport.Rows)
                    {
                        count++;
                        Label lblTotalInvoiceAmtount = (Label)row.FindControl("lblTotalInvoiceAmtount");
                        Label lblRecievedAmount = (Label)row.FindControl("lblRecievedAmount");


                        if (lblRecievedAmount.Text == "")
                        {
                            lblRecievedAmount.Text = "0";


                        }

                        sum1 = Convert.ToDecimal(lbl_RecievedAmount.Text) + sum1;
                        lbl_RecievedAmount.Text = Convert.ToString(sum1);

                        if (lbl_TotalInvoiceAmount.Text == "")
                        {
                            lbl_TotalInvoiceAmount.Text = "0";


                        }
                        sum = Convert.ToDecimal(lblTotalInvoiceAmtount.Text) + sum;
                        lblTotalInvoiceAmtount.Text = Convert.ToString(String.Format("{0:#,###}", sum));

                        // String.Format("{0:#,###}", incsf);




                    }

                }
            }
        }

        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "AR Payment Report";

            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();

        }

        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetDetails(string prefixText)
        //{
        //    DataSet dsDetails = new DataSet();

        //    dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchCustomer_Web");
        //    List<string> parts = new List<string>();
        //    string cName;

        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {

        //        cName = row["CustomerName"].ToString();

        //        parts.Add(cName);

        //    }

        //    return parts;
        //}

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_SearchCustomerForDealer_Web", parameter);
            //DataSet dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchCustomerForDealer_Web");
            List<string> parts = new List<string>();
            string cName, Cid;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                //CName = row["CustomerName"].ToString();
                parts.Add(item);
            }
            return parts;
        }

        protected void txtSearchTerm_TextChanged(object sender, EventArgs e)
        {

            string Cid = hfcustomerID.Value;
            //DataSet dsDetails = new DataSet();

            //dsDetails = AutoComplete.FetchAutoComplete(null, txtCustomerName.Text.Replace("'", "''"), "proc_CEMSRevamp_SearchCustomer_Web");
            //if (dsDetails.Tables[0].Rows.Count > 0)
            {
                Session["CustomerID"] = Cid;
            }


        }

        //private void FillAccountStatementGrid1()
        //{
        //    string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
        //    arrDTO.DealerID = DealerID;
        //    DataSet ds = arpDataAccess.FillAccountStatement1(arrDTO);
        //    if (ds != null)
        //    {
        //        gvARReport.DataSource = ds;
        //        gvARReport.DataBind();

        //    }

        //}

        protected void btnSaerch_Click(object sender, EventArgs e)
        {
            FilterValues();

            if (gvARReport.Rows.Count > 0)
            {
                lbl_RecievedAmount.Text = "";
                lbl_TotalInvoiceAmount.Text = "";
                decimal sum = 0;
                decimal sum1 = 0;
                int count = 0;
                decimal a;
                decimal b;
                foreach (GridViewRow row in gvARReport.Rows)
                {
                    count++;
                    Label lblTotalInvoiceAmtount = (Label)row.FindControl("lblTotalInvoiceAmtount");
                    Label lblRecievedAmount = (Label)row.FindControl("lblRecievedAmount");


                    if (lblRecievedAmount.Text == "")
                    {
                        lblRecievedAmount.Text = "0";


                    }

                    sum1 = Convert.ToDecimal(lblRecievedAmount.Text) + sum1;
                    lbl_RecievedAmount.Text = Convert.ToString(sum1);

                    if (lbl_TotalInvoiceAmount.Text == "")
                    {
                        lbl_TotalInvoiceAmount.Text = "0";


                    }
                    sum = Convert.ToDecimal(lblTotalInvoiceAmtount.Text) + sum;
                    lbl_TotalInvoiceAmount.Text = Convert.ToString(sum);


               

                    a = Convert.ToDecimal(sum1);

                    lbl_RecievedAmount.Text = a.ToString("#,##0.##");

                    b = Convert.ToDecimal(sum);

                    lbl_TotalInvoiceAmount.Text = b.ToString("#,##0.##");

                }
            }
        }

        private void FilterValues()
        {
            string WhereText = "";
            DataSet dsDetails = new DataSet();
            if (txtCustomerName.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and CustomerMaster.CustomerName='" + txtCustomerName.Text + "'";

                }
                else
                {
                    WhereText = "where CustomerMaster.CustomerName='" + txtCustomerName.Text + "'";
                }
            }

            if (WhereText != "")
            {
                WhereText += "and SOPaymentMaster.DealerID=" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];

            }
            else
            {
                WhereText = "where SOPaymentMaster.DealerID=" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            }



            string str = " select SalesOrderBills.CustomerId,PaymentMode_ARPayment.PaymentMode ,SOPaymentMaster.DealerID,InstrumentNo,CustomerMaster.CustomerName,SalesOrder.SalesOrderNo, " +
" SalesOrderBills.SONumber,BillNumber,TotalInvoiceAmount,BillDate, " +
" Format(isnull(SOPaymentMaster.ReceiveAmount,0),'##,##0.##') as RecievedAmount , " +
" Format(isnull(SOPaymentMaster.BalanceAmount,0),'##,##0.##') as BalanceAmount , " +
" convert(varchar,SOPaymentMaster.WhenEntered,106) as [Payment Date] " +
" from SalesOrderBills " +
" left join CustomerMaster on CustomerMaster.CustomerID=SalesOrderBills.CustomerId " +
" left join SalesOrder on SalesOrder.SalesOrderID=SalesOrderBills.SONumber " +
" left join SOPaymentMaster on SalesOrderBills.BillId=SOPaymentMaster.BillId " +
" left join PaymentMode_ARPayment  on SOPaymentMaster.PaymentModeID=PaymentMode_ARPayment.PaymentModeID " + WhereText;


            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);

            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvARReport.DataSource = dsDetails;
                gvARReport.DataBind();
            }
            else
            {
                gvARReport.DataSource = null;
                gvARReport.DataBind();


            }
          
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtCustomerName.Text = "";
            gvARReport.DataSource = null;
            gvARReport.DataBind();

            lbl_RecievedAmount.Text = "";
            lbl_TotalInvoiceAmount.Text = "";

        }
    }
}
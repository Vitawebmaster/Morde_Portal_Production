using CEMS.DataAccess;
using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;
namespace CEMS.WebView
{
    public partial class PaymentNotificationReport : System.Web.UI.Page
    {
        PaymentNotificationReportDataAccess pnDataAccess = new PaymentNotificationReportDataAccess();
        PaymentNotificationReportDTO PNDTO = new PaymentNotificationReportDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                SetData();
                if (gvPNReport.Rows.Count > 0)
                {

                    lbl_RecievedAmount.Text = "";
                    lbl_TotalInvoiceAmount.Text = "";
                    decimal sum = 0;
                    decimal sum1 = 0;
                    int count = 0;
                    foreach (GridViewRow row in gvPNReport.Rows)
                    {
                        count++;
                    
                        Label lblPaidAmt = (Label)row.FindControl("lblPaidAmt");
                        Label lblInvoiceAmount = (Label)row.FindControl("lblInvoiceAmount");
                        Label lblBalanceAmt = (Label)row.FindControl("lblBalanceAmt");
                        if (lblPaidAmt.Text == "")
                        {
                            lblPaidAmt.Text = "0";
                            lblBalanceAmt.Text = lblInvoiceAmount.Text;
                        }


                        if (lblPaidAmt.Text == "")
                        {
                            lblPaidAmt.Text = "0";


                        }

                        sum1 = Convert.ToDecimal(lblBalanceAmt.Text) + sum1;
                        lbl_RecievedAmount.Text = Convert.ToString(sum1);

                        if (lbl_TotalInvoiceAmount.Text == "")
                        {
                            lbl_TotalInvoiceAmount.Text = "0";


                        }
                        sum = Convert.ToDecimal(lblInvoiceAmount.Text) + sum;
                        lbl_TotalInvoiceAmount.Text = Convert.ToString(sum);



                    }

                }

                if (gvF2.Rows.Count > 0)
                {

                   
                    lbl_TotalInvoiceAmount.Text = "";
                    decimal sum = 0;
                    decimal sum1 = 0;
                    int count = 0;
                    foreach (GridViewRow row in gvF2.Rows)
                    {
                        count++;

                      
                        Label lblInvoiceAmount = (Label)row.FindControl("InvoiceAmount");
                       
                      

                        if (lbl_TotalInvoiceAmount.Text == "")
                        {
                            lbl_TotalInvoiceAmount.Text = "0";


                        }
                        sum = Convert.ToDecimal(lblInvoiceAmount.Text) + sum;
                        lbl_TotalInvoiceAmount.Text = Convert.ToString(sum);



                    }

                }


            }
        }

        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Payment Notification Report";

        }
        private void FillAccountStatementGrid1()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            PNDTO.DealerID = DealerID;
            DataSet ds = pnDataAccess.FillAccountStatement1(PNDTO);
            if (ds != null)
            {
                gvF2.DataSource = ds;
                gvF2.DataBind();

            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
            }

        }


        private void FillAccountStatementGrid()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            PNDTO.DealerID = DealerID;
            DataSet ds = pnDataAccess.FillAccountStatement(PNDTO);
            if (ds != null)
            {
                gvPNReport.DataSource = ds;
                gvPNReport.DataBind();

            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
            }
            foreach (GridViewRow row in gvPNReport.Rows)
            {
                Label lblPaidAmt = (Label)row.FindControl("lblPaidAmt");
                Label lblInvoiceAmount = (Label)row.FindControl("lblInvoiceAmount");
                Label lblBalanceAmt = (Label)row.FindControl("lblBalanceAmt");
                if (lblPaidAmt.Text == "")
                {
                    lblPaidAmt.Text = "0";
                    lblBalanceAmt.Text = lblInvoiceAmount.Text;
                }
            }
        }

        protected void btnSaerch_Click(object sender, EventArgs e)
        {

            lbl_RecievedAmount.Text = "";
            lbl_TotalInvoiceAmount.Text = "";
            gvPNReport.DataSource = null;
            gvPNReport.DataBind();
            gvF2.DataSource = null;
            gvF2.DataBind();
            if (ddlInvoiceType.SelectedItem.Text == "F2 - Final Invoice")
            {
                FillAccountStatementGrid1();
                
            }
            else if (ddlInvoiceType.SelectedItem.Text == "F6 - Proforma Invoice")
            {

                FillAccountStatementGrid();
            }

            if (gvPNReport.Rows.Count > 0)
            {

                lbl_RecievedAmount.Text = "";
                lbl_TotalInvoiceAmount.Text = "";
                decimal sum = 0;
                decimal sum1 = 0;
                int count = 0;
                decimal a;
                decimal b;
                foreach (GridViewRow row in gvPNReport.Rows)
                {
                    count++;

                    Label lblPaidAmt = (Label)row.FindControl("lblPaidAmt");
                    Label lblInvoiceAmount = (Label)row.FindControl("lblInvoiceAmount");
                    Label lblBalanceAmt = (Label)row.FindControl("lblBalanceAmt");

                    if (lblPaidAmt.Text == "")
                    {
                        lblPaidAmt.Text = "0";
                        lblBalanceAmt.Text = lblInvoiceAmount.Text;
                    }


                    //if (lblPaidAmt.Text == "")
                    //{
                    //    lblPaidAmt.Text = "0";
                    //}

                    sum1 = Convert.ToDecimal(lblBalanceAmt.Text) + sum1;
                    lbl_RecievedAmount.Text = Convert.ToString(sum1);

                    if (lbl_TotalInvoiceAmount.Text == "")
                    {
                        lbl_TotalInvoiceAmount.Text = "0";


                    }
                    sum = Convert.ToDecimal(lblInvoiceAmount.Text) + sum;
                    lbl_TotalInvoiceAmount.Text = Convert.ToString(sum);

                    a = Convert.ToDecimal(sum1);

                    lbl_RecievedAmount.Text = a.ToString("#,##0.##");

                    b = Convert.ToDecimal(sum);

                    lbl_TotalInvoiceAmount.Text = b.ToString("#,##0.##");


                }

            }
            if (gvF2.Rows.Count > 0)
            {


                lbl_TotalInvoiceAmount.Text = "";
                decimal sum = 0;
                decimal sum1 = 0;
                decimal a;
                int count = 0;
                foreach (GridViewRow row in gvF2.Rows)
                {
                    count++;


                    Label lblInvoiceAmount = (Label)row.FindControl("lblInvoiceAmount");



                    if (lbl_TotalInvoiceAmount.Text == "")
                    {
                        lbl_TotalInvoiceAmount.Text = "0";


                    }
                    sum = Convert.ToDecimal(lblInvoiceAmount.Text) + sum;
                    lbl_TotalInvoiceAmount.Text = Convert.ToString(sum);
                    a = Convert.ToDecimal(sum);

                    lbl_TotalInvoiceAmount.Text = a.ToString("#,##0.##");





                }

            }

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            lbl_TotalInvoiceAmount.Text = "";
            lbl_RecievedAmount.Text = "";
            ddlInvoiceType.SelectedIndex = 0;

            gvPNReport.DataSource = null;
            gvPNReport.DataBind();
            gvF2.DataSource = null;
            gvF2.DataBind();
        }
    }
}
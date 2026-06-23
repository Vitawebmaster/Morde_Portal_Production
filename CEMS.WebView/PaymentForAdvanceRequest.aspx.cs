using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class PaymentForAdvanceRequest : System.Web.UI.Page
    {
        PaymentForAdvanceRequestDataAccess PARDS = new PaymentForAdvanceRequestDataAccess();
        PaymentForAdvanceRequestDTO PARDTO = new PaymentForAdvanceRequestDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered1;
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Advance Payment";
                FillMyAdvanceGrid();
            }
        }
        public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("PaymentForAdvanceRequest.aspx");
            }

        }
        private void FillMyAdvanceGrid()
        {
            DataSet ds = new DataSet();

            ds = PARDS.GetMyAdvance();
            try
            {
                if (ds != null)
                {
                    gvPaymentForAdvanceRequest.DataSource = ds.Tables[0];
                    gvPaymentForAdvanceRequest.DataBind();
                }
                else
                {
                    gvPaymentForAdvanceRequest.DataSource = null;
                    gvPaymentForAdvanceRequest.DataBind();
                }
            }
            catch
            {
                throw;
            }

        }

        protected void gvPaymentForAdvanceRequest_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "pay":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Control ctrl = e.CommandSource as Control;
                    if (ctrl != null)
                    {
                        GridViewRow gvRow = ctrl.Parent.NamingContainer as GridViewRow;
                        Label lblAdvAmmountRequest = (Label)gvRow.FindControl("lblAdvAmmountRequest");
                        Label lblAdv_Req_Id = (Label)gvRow.FindControl("lblAdv_Req_Id");

                        Session["lblAdv_Req_Id"] = commandArgs1;
                        lblReportId.Text = commandArgs1;
                       
                        lblReportAmount.Text = lblAdvAmmountRequest.Text;

                        lbl1.Visible = true;
                        lbl2.Visible = true;
                        lbl3.Visible = true;
                        lblReportId.Visible = true;
                        lblReportAmount.Visible = true;
                        txtAmountPaid.Visible = true;
                        btnMakePayment.Visible = true;

                    }
                    break;

            }
        }

        protected void btnMakePayment_Click(object sender, EventArgs e)
        {
            PARDTO.UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
            PARDTO.RptID = lblReportId.Text;
            PARDTO.paidstatus = "1";
            PARDTO.ammountpaid = txtAmountPaid.Text;
            int ds = PARDS.AdvancePayment(PARDTO);
            if (ds > 0)
            {
                uscMsgBox1.AddMessage1("Payment Done", uscMsgBox.enmMessageType.Success,true,"");
                

            }
        }

        protected void gvPaymentForAdvanceRequest_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                LinkButton lnkpay = (LinkButton)e.Row.FindControl("lnkpay");
                Label lblPaidStatus = (Label)e.Row.FindControl("lblPaidStatus");

                if (lblPaidStatus.Text == "Paid")
                {
                    lnkpay.Visible = false;
                }



            }
        }
    }
}
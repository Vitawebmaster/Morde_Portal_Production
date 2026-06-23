using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.ViewModel;
using CEMS.WebView.ExtensionMethod;
using CEMS.WebView.UserControls;


namespace CEMS.WebView
{
    public partial class PaymentNotifications : System.Web.UI.Page
    {
        public int InvoiceNo;

        ManagePayment paymentmodel = new ManagePayment();
        DealerPOPaymentDTO dealerpopaymentDTO = new DealerPOPaymentDTO();
        PaymentNotificationsDataAccess paymentNotificationsDataAccess = new PaymentNotificationsDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Payment Notifications";
                FillGrid();
                FillPaymentModeDropDown();

            }
        }

        private void SetSelectedInvoices()
        {

            ManagePayment obj = (ManagePayment)Session["ManageInvoiceSettlement"];
            obj.Selectedinvoices = null;

            int count = 0;
            foreach (GridViewRow row in gvDealerPoPayment.Rows)
            {

                Label lblInvoiceNo = (Label)row.FindControl("lblInvoiceNo");
                CheckBox chkbox = (CheckBox)row.FindControl("chboxGrid");

                if (chkbox.Checked)
                {
                    count++;

                    if (obj.Selectedinvoices == null)
                    {
                        obj.Selectedinvoices = new List<int>();
                    }
                    obj.Selectedinvoices.Add(Convert.ToInt32(lblInvoiceNo.Text));
                }






            }
            if (count == 0)
            {
                uscMsgBox1.AddMessage("Please Select the Checkbox!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select the Checkbox')", true);
                MulitView1.ActiveViewIndex = 0;
            }
        }

        private void FillGrid()
        {
            DataSet ds = new DataSet();

            dealerpopaymentDTO.dealerID = CookieInformationExtesionMethod.GetCookieInfo().DealerId.ToString();
            ManagePayment viewModel = new ManagePayment();
            ds = paymentNotificationsDataAccess.GetPOPaymentDetails(dealerpopaymentDTO);

            //add ds into session

            var obj = new ManagePayment();
            obj.OpenInvoiceList = ds;
            Session["ManageInvoiceSettlement"] = obj;
            gvDealerPoPayment.DataSource = obj.OpenInvoiceList;
            gvDealerPoPayment.DataBind();


        }

        private void FillPaymentModeDropDown()
        {

            DataSet ds1 = new DataSet();
            ds1 = paymentNotificationsDataAccess.GetPaymentMode();


            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlPaymentMode.DataSource = ds1.Tables[0];
                ddlPaymentMode.DataTextField = "PaymentMode";
                ddlPaymentMode.DataValueField = "PaymentModeID";
                ddlPaymentMode.DataBind();
            }

        }
        protected void btnBackStep2_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 0;
        }

        protected void btnBackStep3_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 1;

        }


        protected void btnNextStep1_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 1;
            SetSelectedInvoices();
        }

        protected void btnNextStep2_Click(object sender, EventArgs e)
        {
            if (ddlPaymentMode.SelectedItem.Text == "Select")
            {
                uscMsgBox1.AddMessage("Please select the Paymentmode!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select the Paymentmode')", true);
                MulitView1.ActiveViewIndex = 1;
            }
            else if (ddlPaymentMode.SelectedItem.Text == "Cash")
            {
                MulitView1.ActiveViewIndex = 2;
                BindSelectedInvoices();
            }

            else
            {

                MulitView1.ActiveViewIndex = 2;

                dealerpopaymentDTO.BankName = txtBankName.Text;
                dealerpopaymentDTO.BranchName = txtBranchName.Text;
                dealerpopaymentDTO.InstrumentAmount = txtInstrumentAmount.Text;
                dealerpopaymentDTO.InstrumentBalanceAmount = lblInstrumentBalanceAmount.Text;
                dealerpopaymentDTO.PaymentMode = ddlPaymentMode.SelectedValue.ToString();
                dealerpopaymentDTO.InstrumentNo = txtInstrumentNo.Text;
                DataSet ds = paymentNotificationsDataAccess.CheckData(dealerpopaymentDTO);
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    uscMsgBox1.AddMessage("You Have Balance Remaining in this Instrument!!!", uscMsgBox.enmMessageType.Info);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You Have Balance Remaining in this Instrument')", true);
                    txtBankName.Text = ds.Tables[0].Rows[0]["BankName"].ToString();
                    txtBranchName.Text = ds.Tables[0].Rows[0]["BranchName"].ToString();
                    txtInstrumentAmount.Text = ds.Tables[0].Rows[0]["InstrumentAmount"].ToString();
                    lblInstrumentBalanceAmount.Text = ds.Tables[0].Rows[0]["InstrumentBalance"].ToString();

                }
                else
                {
                    uscMsgBox1.AddMessage("New Instrument", uscMsgBox.enmMessageType.Info);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('New Instrument')", true);
                }
                BindSelectedInvoices();
            }


        }

        private void BindInstrumentDetails()
        {

        }
        private void BindSelectedInvoices()
        {
            ManagePayment obj = (ManagePayment)Session["ManageInvoiceSettlement"];
            DataView view = new DataView(obj.OpenInvoiceList.Tables[0]);
            var sb = new System.Text.StringBuilder();
            var i = 1;
            foreach (var item in obj.Selectedinvoices)
            {
                if (i < obj.Selectedinvoices.Count)
                {
                    sb.Append("'" + item + "'");
                    sb.Append(",");
                }
                else
                {
                    sb.Append("'" + item + "'");
                }
                i++;
            }

            view.RowFilter = "InvoiceNo IN (" + sb.ToString().Trim() + ")";
            gvSelectedInvoices.DataSource = view.ToTable();
            gvSelectedInvoices.DataBind();
        }

        protected void lnkSettle_Click(object sender, EventArgs e)
        {


            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            var invoiceId = gvSelectedInvoices.DataKeys[grdvw.RowIndex].Value.ToString();
           
            TextBox txtSettlementAmount = (TextBox)grdvw.FindControl("txtSettlementAmount");
            LinkButton lnkCancel = (LinkButton)grdvw.FindControl("lnkCancel");
            if (txtSettlementAmount.Text == "")
            {
                uscMsgBox1.AddMessage("First Enter the Amount you want to settle", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('First Enter the Amount you want to settle')", true);
            }
            else if (txtInstrumentAmount.Text=="")
            {
                uscMsgBox1.AddMessage("Enter the instrument Amount", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Enter the instrument Amount')", true);
            }

            //else if (Convert.ToInt64(txtSettlementAmount.Text) > Convert.ToInt64(lblInstrumentBalanceAmount.Text))
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Settlement Amount Is Greater than the instrument Balance amount')", true);
            //}
            else {
                Decimal Total1 = (Convert.ToDecimal(lblInstrumentBalanceAmount.Text)) - (Convert.ToDecimal(txtSettlementAmount.Text));
                lblInstrumentBalanceAmount.Text = Total1.ToString();
                btnSubmit.Visible = true;

                ctrl.Visible = false;
                lnkCancel.Visible = true;
            }
          //  update1.Update();
          //  UpdatePanel2.Update();
        }



        protected void lnkCancel_Click(object sender, EventArgs e)
        {
            LinkButton ctrl1 = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl1.Parent.Parent;
            var invoiceId = gvSelectedInvoices.DataKeys[grdvw.RowIndex].Value.ToString();
          

            TextBox txtSettlementAmount = (TextBox)grdvw.FindControl("txtSettlementAmount");
            LinkButton lnkSettle = (LinkButton)grdvw.FindControl("lnkSettle");
            Decimal Total1 = (Convert.ToDecimal(lblInstrumentBalanceAmount.Text)) + (Convert.ToDecimal(txtSettlementAmount.Text));
            lblInstrumentBalanceAmount.Text = Total1.ToString();


            txtSettlementAmount.Text = "0";
            btnSubmit.Visible = true;
            ctrl1.Visible = false;
            lnkSettle.Visible = true;



        }



        protected void ddlPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPaymentMode.SelectedItem.Text == "Cash")
            {

                txtInstrumentNo.Enabled = false;
                txtBankName.Enabled = false;
                txtBranchName.Enabled = false;
            }
            else
            {
                txtInstrumentNo.Enabled = true;
                txtBankName.Enabled = true;
                txtBranchName.Enabled = true;
            }
        }



        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

            DataSet ds1 = new DataSet();
            int ds2 = 0;
            foreach (GridViewRow row in gvSelectedInvoices.Rows)
            {

                Label lblInvoiceNo = (Label)row.FindControl("lblInvoiceNo");
                Label lblBalanceAmount = (Label)row.FindControl("lblBalanceAmount");


                TextBox txtSettlementAmount = (TextBox)row.FindControl("txtSettlementAmount");


                if (txtSettlementAmount.Text != "")
                {

                    dealerpopaymentDTO.BankName = txtBankName.Text;
                    dealerpopaymentDTO.BranchName = txtBranchName.Text;
                    dealerpopaymentDTO.InstrumentAmount = txtInstrumentAmount.Text;
                    dealerpopaymentDTO.InstrumentBalanceAmount = lblInstrumentBalanceAmount.Text;
                    dealerpopaymentDTO.PaymentMode = ddlPaymentMode.SelectedValue.ToString();
                    dealerpopaymentDTO.SettlementAmount = txtSettlementAmount.Text;
                    dealerpopaymentDTO.InstrumentNo = txtInstrumentNo.Text;
                    dealerpopaymentDTO.InvoiceNo = lblInvoiceNo.Text;
                    dealerpopaymentDTO.BalanceAmount = lblBalanceAmount.Text;
                    dealerpopaymentDTO.dealerID = DealerID;

                    ds2 = paymentNotificationsDataAccess.InsertPOPayment(dealerpopaymentDTO);
                   // if (ddlPaymentMode.SelectedItem.Text != "Cash")
                    {
                        ds1 = paymentNotificationsDataAccess.GetInstrumentBalance(dealerpopaymentDTO);
                    }
                     

                }
                else
                {
                    uscMsgBox1.AddMessage("First Enter the Amount you want to settle", uscMsgBox.enmMessageType.Attention);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('First Enter the Amount you want to settle')", true);

                }


            }

            if (ds2 > 0)
            {
                uscMsgBox1.AddMessage("Done", uscMsgBox.enmMessageType.Success);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Done')", true);

                Session.Remove("ManageInvoiceSettlement");
                Response.Redirect("~/PaymentNotifications.aspx");
            }

        }

        protected void txtInstrument_Amount_TextChanged(object sender, EventArgs e)
        {
            lblInstrumentBalanceAmount.Text = txtInstrumentAmount.Text;
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "PaymentNotificationsHelp.aspx"));
        }
    }
}

using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.ExtensionMethod;
using CEMS.WebView.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;
using System.Data.SqlClient;
using System.Globalization;

namespace CEMS.WebView
{
    public partial class ARPayments : System.Web.UI.Page
    {
        public int InvoiceNo;
    
        ManageARPayment paymentmodel = new ManageARPayment();
        ARPaymentDTO arpaymentDTO = new ARPaymentDTO();
        ARPaymentDataAccess arpaymentDataAccess = new ARPaymentDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                FillPaymentModeDropDown();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "AR Payment";

                if (gvSOPayment.Rows.Count > 0)
                {

                    lblBalanceAmt1.Text = "";
                    decimal sum = 0;

                    int count = 0;
                    foreach (GridViewRow row in gvSOPayment.Rows)
                    {
                        count++;
                        Label lblBalanceAmt = (Label)row.FindControl("lblBalanceAmt");
                        
                        if (lblBalanceAmt.Text == "")
                        {
                            lblBalanceAmt.Text = "0";
                        }
                        
                        sum = Convert.ToDecimal(lblBalanceAmt.Text) + sum;
                       lblBalanceAmt1.Text = Convert.ToString(String.Format("{0:#,###}", sum));

                        // lblBalanceAmt1.Text = sum.ToString("#,##0.##");

                    }
                    
                }
            }
        }
        private void SetSelectedSO()
        {
            ManageARPayment obj = (ManageARPayment)Session["ManageSOSettlement"];
            obj.SelectedSO = null;
            int count = 0;

            foreach (GridViewRow row in gvSOPayment.Rows)
            {
                Label lblBillId = (Label)row.FindControl("lblBillId");
                CheckBox chkbox = (CheckBox)row.FindControl("chboxGrid");

                if (chkbox.Checked)
                {
                    count++;
                    
                    if (obj.SelectedSO == null)
                    {
                        obj.SelectedSO = new List<int>();
                    }
                    obj.SelectedSO.Add(Convert.ToInt32(lblBillId.Text));
                }
            }
            if (count == 0)
            {
                uscMsgBox1.AddMessage("Please Select the Checkbox", uscMsgBox.enmMessageType.Attention);

                //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select the Checkbox')", true);

                MulitView1.ActiveViewIndex = 0;
            }            
        }

        private void FillGrid()
        {
            //DataSet ds = new DataSet();

            //arpaymentDTO.dealerID = CookieInformationExtesionMethod.GetCookieInfo().DealerId.ToString();
            //if (Session["CustomerID"] != null)
            //{
            //    arpaymentDTO.cutomerid = Session["CustomerID"].ToString();
            //}
            //else
            //{
            //    arpaymentDTO.cutomerid = "";
            //}
            //ManageARPayment viewModel = new ManageARPayment();
            //ds = arpaymentDataAccess.GetPOPaymentDetails(arpaymentDTO);

            ////add ds into session

            //var obj = new ManageARPayment();
            //obj.OpenSOList = ds;
            //Session["ManageSOSettlement"] = obj;
            //gvSOPayment.DataSource = obj.OpenSOList;
            //gvSOPayment.DataBind();

        }

        private void FillPaymentModeDropDown()
        {

            DataSet ds1 = new DataSet();
            ds1 = arpaymentDataAccess.GetPaymentMode();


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
            SetSelectedSO();
        }

        protected void btnNextStep2_Click(object sender, EventArgs e)
        {
            if (ddlPaymentMode.SelectedItem.Text == "Select")
            {
                uscMsgBox1.AddMessage("Please select the Paymentmode", uscMsgBox.enmMessageType.Attention);
                // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select the Paymentmode')", true);
                MulitView1.ActiveViewIndex = 1;
            }
            else if (ddlPaymentMode.SelectedValue == "5")
            {
                MulitView1.ActiveViewIndex = 2;
                BindSelectedInvoices();
            }       
            else
            {

                MulitView1.ActiveViewIndex = 2;

                arpaymentDTO.BankName = txtBankName.Text;
                arpaymentDTO.BranchName = txtBranchName.Text;
                arpaymentDTO.InstrumentAmount = txtInstrumentAmount.Text;
                arpaymentDTO.InstrumentBalanceAmount = lblInstrumentBalanceAmount.Text;
                arpaymentDTO.PaymentMode = ddlPaymentMode.SelectedValue.ToString();
                arpaymentDTO.InstrumentNo = txtInstrumentNo.Text;
                DataSet ds = arpaymentDataAccess.CheckData(arpaymentDTO);
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    uscMsgBox1.AddMessage("You Have Balance Remaining in this Instrument", uscMsgBox.enmMessageType.Info);

                    //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You Have Balance Remaining in this Instrument')", true);
                    txtBankName.Text = ds.Tables[0].Rows[0]["BankName"].ToString();
                    txtBranchName.Text = ds.Tables[0].Rows[0]["BranchName"].ToString();
                    txtInstrumentAmount.Text = ds.Tables[0].Rows[0]["InstrumentAmount"].ToString();
                    lblInstrumentBalanceAmount.Text = ds.Tables[0].Rows[0]["InstrumentBalance"].ToString();

                }
                else
                {
                    uscMsgBox1.AddMessage("New Instrument", uscMsgBox.enmMessageType.Info);

                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('New Instrument')", true);
                }

                BindSelectedInvoices();
            }
        }

        private void BindInstrumentDetails()
        {

        }
        private void BindSelectedInvoices()
        {
            ManageARPayment obj = (ManageARPayment)Session["ManageSOSettlement"];
            DataView view = new DataView(obj.OpenSOList.Tables[0]);
            var sb = new System.Text.StringBuilder();
            var i = 1;
            foreach (var item in obj.SelectedSO)
            {
                if (i < obj.SelectedSO.Count)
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

            view.RowFilter = "BillId IN (" + sb.ToString().Trim() + ")";
            gvSelectedSO.DataSource = view.ToTable();
            gvSelectedSO.DataBind();
        }





        protected void ddlPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPaymentMode.SelectedValue == "5")
            {
                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                arpaymentDTO.dealerID = DealerID;
                DataSet ds = arpaymentDataAccess.GetDealerId(arpaymentDTO);

                txtInstrumentNo.Text = "C" + ds.Tables[0].Rows[0]["Dealer_SAP_ID"].ToString() + ds.Tables[1].Rows[0]["Index"].ToString();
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

            foreach (GridViewRow row in gvSelectedSO.Rows)
            {

                Label lblBillId = (Label)row.FindControl("lblBillId");
                Label lblBalanceAmount = (Label)row.FindControl("lblBalanceAmt");


                TextBox txtSettlementAmount = (TextBox)row.FindControl("txtSettlementAmount");

                if (txtSettlementAmount.Text != "")
                {


                    arpaymentDTO.BankName = txtBankName.Text;
                    arpaymentDTO.BranchName = txtBranchName.Text;
                    arpaymentDTO.InstrumentAmount = txtInstrumentAmount.Text;
                    arpaymentDTO.InstrumentBalanceAmount = lblInstrumentBalanceAmount.Text;
                    arpaymentDTO.PaymentMode = ddlPaymentMode.SelectedValue.ToString();
                    arpaymentDTO.SettlementAmount = txtSettlementAmount.Text;
                    arpaymentDTO.InstrumentNo = txtInstrumentNo.Text;
                    arpaymentDTO.BillNO = lblBillId.Text;
                    arpaymentDTO.BalanceAmount = lblBalanceAmount.Text;
                    arpaymentDTO.dealerID = DealerID;
                    arpaymentDTO.cutomerid= Session["CustomerID"].ToString();
                    ds2 = arpaymentDataAccess.InsertPOPayment(arpaymentDTO);

                    ds1 = arpaymentDataAccess.GetInstrumentBalance(arpaymentDTO);


                }


            }
            if (ds2 > 0)
            {
                uscMsgBox1.AddMessage("Done", uscMsgBox.enmMessageType.Success);
                //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Done')", true);

                Session.Remove("ManageInvoiceSettlement");
                Response.Redirect("~/ARPayments.aspx");



            }

        }
        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetDetails(string prefixText, String count)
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

            //dsDetails = AutoComplete.FetchAutoComplete(null, txtSearchTerm.Text.Replace("'", "''"), "proc_CEMSRevamp_SearchCustomer_Web");
            // if (dsDetails.Tables[0].Rows.Count > 0)
            {
                Session["CustomerID"] = Cid;
            }


        }

        protected void btnCreateLead_Click(object sender, EventArgs e)
        {
            btnNextStep1.Visible = true;

            DataSet dsBasQty = new DataSet();
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            arpaymentDTO.dealerID = DealerID;
            if (Session["CustomerID"] != null && txtSearchTerm.Text != "")
            {
                arpaymentDTO.cutomerid = Session["CustomerID"].ToString();
            }
            else
            {
                arpaymentDTO.cutomerid = "";

            }
            dsBasQty = arpaymentDataAccess.GetCustomerPaymentHistory(arpaymentDTO);

            if (Common.IsValidDataSet(dsBasQty))
            {
                var obj = new ManageARPayment();
                obj.OpenSOList = dsBasQty;
                Session["ManageSOSettlement"] = obj;
                gvSOPayment.DataSource = obj.OpenSOList;
                gvSOPayment.DataBind();
                gvSOPayment.UseAccessibleHeader = true;
                gvSOPayment.HeaderRow.TableSection = TableRowSection.TableHeader;
                //  Session.Remove("CustomerID");
            }
            else
            {
                gvSOPayment.DataSource = null;
                gvSOPayment.DataBind();
            }
            if (gvSOPayment.Rows.Count > 0)
            {

                lblBalanceAmt1.Text = "";
                decimal sum = 0;

                int count = 0;
                foreach (GridViewRow row in gvSOPayment.Rows)
                {
                    count++;
                    Label lblBalanceAmt = (Label)row.FindControl("lblBalanceAmt");
                    Label lblTotalAmt = (Label)row.FindControl("lblTotalAmt");
                    Label lblReceiveAmount = (Label)row.FindControl("lblReceiveAmount");







                    if (lblBalanceAmt.Text == "")
                    {
                        lblBalanceAmt.Text = lblTotalAmt.Text;


                    }
                    if (lblReceiveAmount.Text == "")
                    {
                        lblReceiveAmount.Text = "0";
                    }


                    sum = Convert.ToDecimal(lblBalanceAmt.Text) + sum;
                    lblBalanceAmt1.Text = Convert.ToString(String.Format("{0:#,###}", sum));






                }



            }
            // FillGrid();
        }

        

        protected void txtInstrument_Amount_TextChanged(object sender, EventArgs e)
        {
            lblInstrumentBalanceAmount.Text = txtInstrumentAmount.Text;
        }

        protected void lnkCancel_Click(object sender, EventArgs e)
        {
            LinkButton ctrl1 = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl1.Parent.Parent;
            var invoiceId = gvSelectedSO.DataKeys[grdvw.RowIndex].Value.ToString();
            //    Response.Write(invoiceId);


            TextBox txtSettlementAmount = (TextBox)grdvw.FindControl("txtSettlementAmount");
            LinkButton lnkSettle = (LinkButton)grdvw.FindControl("lnkSettle");
            Decimal Total1 = (Convert.ToDecimal(lblInstrumentBalanceAmount.Text)) + (Convert.ToDecimal(txtSettlementAmount.Text));
            lblInstrumentBalanceAmount.Text = Total1.ToString();

            txtSettlementAmount.Text = "0";
            btnSubmit.Visible = true;
            ctrl1.Visible = false;
            lnkSettle.Visible = true;

        }

        protected void lnkSettle_Click(object sender, EventArgs e)
        {
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            var BillId = gvSelectedSO.DataKeys[grdvw.RowIndex].Value.ToString();
            //    Response.Write(BillId);



            TextBox txtSettlementAmount = (TextBox)grdvw.FindControl("txtSettlementAmount");
            LinkButton lnkCancel = (LinkButton)grdvw.FindControl("lnkCancel");
            if (txtSettlementAmount.Text == "")
            {
                uscMsgBox1.AddMessage("First Enter the Amount you want to settle", uscMsgBox.enmMessageType.Attention);

                //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('First Enter the Amount you want to settle')", true);
            }
            else if (txtInstrumentAmount.Text == "")
            {
                uscMsgBox1.AddMessage("Enter the instrument Amount", uscMsgBox.enmMessageType.Attention);

                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Enter the instrument Amount')", true);
            }

            //else if (Convert.ToInt64(txtSettlementAmount.Text) > Convert.ToInt64(lblInstrumentBalanceAmount.Text))
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Settlement Amount Is Greater than the instrument Balance amount')", true);
            //}
            else {
                Decimal Total1 = (Convert.ToDecimal(lblInstrumentBalanceAmount.Text)) - (Convert.ToDecimal(txtSettlementAmount.Text));
                lblInstrumentBalanceAmount.Text = Total1.ToString();


                ctrl.Visible = false;
                lnkCancel.Visible = true;
                btnSubmit.Visible = true;
            }
        }
    }
}

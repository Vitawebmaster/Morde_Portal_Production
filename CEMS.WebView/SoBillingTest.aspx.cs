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
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class SoBillingTest : System.Web.UI.Page
    {
        SalesOrderDTO siDTO = new SalesOrderDTO();

        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        ISalesOrderCreationPresenter salesOrderCreationPresenter = (new Resolver()).ResolveSalesOrderPresenter();
        ISalesOrderBillingPresenter SalesOrderBillingPresenter = (new Resolver()).ResolveSalesOrderBillingPresenter();
        SalesOrderBillingDataAccess SOBillingDataAccess = new SalesOrderBillingDataAccess();
        PurchaseOrderDataAccess PODA = new PurchaseOrderDataAccess();
        //static string SOBilling = "";
        //  static string CustId = "";


        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            uscMsgBox2.MsgBoxAnswered += MessageAnswered2;

            if (!IsPostBack)
            {
                string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                DataSet ds = PODA.CheckOldPriceActivated(DealerId);
                if (Common.IsValidDataSet(ds))
                {
                    if (ds.Tables[0].Rows[0]["IsPOatOldPrice"].ToString() == "True")
                    {
                        divPriceType.Visible = true;
                    }
                    else
                    {
                        divPriceType.Visible = false;
                    }
                }
                else
                {
                    divPriceType.Visible = false;
                }

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Sales Order Billing";
                FillDropDown();
                txtBillDate.Text = DateTime.Now.ToString("dd MMM yyyy");

                if (Request.QueryString["SalesOrderNumber"] != null)
                {
                    int SalesOrderNo = Convert.ToInt32(Request.QueryString["SalesOrderNumber"].ToString());
                    txtSearchSalesOrderNo.Text = Convert.ToInt32(SalesOrderNo).ToString();
                    txtSearchSalesOrderNo.Enabled = false;
                    btnBack.Visible = true;
                }
                txtRoundOff.Text = "0";
            }
        }

        private void FillDropDown()
        {
            DataSet ds1 = new DataSet();
            DataSet ds2 = new DataSet();
            ds1 = salesOrderCreationPresenter.FillDropdown();

            String DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

            if (ds1.Tables[1].Rows.Count > 0)
            {
                //ddlPaymentTerms.DataSource = ds1.Tables[1];
                //ddlPaymentTerms.DataTextField = "PaymentTerm";
                //ddlPaymentTerms.DataValueField = "PTID";
                //ddlPaymentTerms.DataBind();
            }

            ds2 = SOBillingDataAccess.GetWareHouseForBilling(DealerId);

            if (ds2.Tables[0].Rows.Count > 0)
            {
                ddlWarehouse.DataSource = ds2.Tables[0];
                ddlWarehouse.DataTextField = "WHName";
                ddlWarehouse.DataValueField = "WHID";
                ddlWarehouse.DataBind();
                if (ds2.Tables[0].Rows.Count == 1)
                {
                    ddlWarehouse.SelectedIndex = 1;
                }
            }
        }


        protected void btnCreateLead_Click(object sender, EventArgs e)
        {
            String DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            Session["SOBilling"] = txtSearchSalesOrderNo.Text;
            getSOBillingDetails(Session["SOBilling"].ToString(), DealerId);



            lblCustName.Visible = true;
            lblCustAddress1.Visible = true;
            lblCustAddress2.Visible = true;
            lblCustAddress3.Visible = true;



        }

        private void getSOBillingDetails(string sOBilling, String DealerId)
        {
            try
            {
                DataSet ds = new DataSet();

                siDTO.SOBilling = sOBilling;
                siDTO.DealerID = Convert.ToInt32(DealerId);
                ds = SalesOrderBillingPresenter.getSOBillingDetails(siDTO);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvSOItemsGrid.DataSource = ds.Tables[0];
                    gvSOItemsGrid.DataBind();
                }
                else
                {
                    gvSOItemsGrid.DataSource = null;
                    gvSOItemsGrid.DataBind();
                }


                if (ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
                {
                    lblCustName.Text = ds.Tables[1].Rows[0]["CustomerName"].ToString();
                    lblCustAddress1.Text = ds.Tables[1].Rows[0]["Address1"].ToString();
                    lblCustAddress2.Text = ds.Tables[1].Rows[0]["Address2"].ToString();
                    lblCustAddress3.Text = ds.Tables[1].Rows[0]["Address3"].ToString();
                    txtSONo.Text = ds.Tables[1].Rows[0]["SalesOrderNo"].ToString();
                    if (ds.Tables[1].Rows[0]["DueDate"].ToString() != "")
                    {
                        txtDueDate.Text = Convert.ToDateTime(ds.Tables[1].Rows[0]["DueDate"]).ToString("dd MMM yyyy");
                    }
                    else
                    {
                        txtDueDate.Text = "";
                    }
                    Session["SalesOrderID"] = ds.Tables[1].Rows[0]["SalesOrderID"].ToString();
                    Session["CustId"] = ds.Tables[1].Rows[0]["CustomerId"].ToString();
                    txtTaxValue.Text = ds.Tables[1].Rows[0]["TaxValue"].ToString();

                    try
                    {
                        //ddlPaymentTerms.SelectedValue = ds.Tables[1].Rows[0]["PaymentTermID"].ToString();-------Commented by Paresh
                        txtPaymentTerm.Text = ds.Tables[1].Rows[0]["PaymentTermID"].ToString();
                        ddlSOType.SelectedValue = ds.Tables[1].Rows[0]["salestypeId"].ToString();
                        ddltaxType.SelectedValue = ds.Tables[1].Rows[0]["TaxType"].ToString();
                    }
                    catch
                    {

                    }
                    if (ddlSOType.SelectedValue == "1")
                    {
                        chkCashSale.Visible = true;
                    }
                    else
                    {
                        chkCashSale.Visible = false;
                    }
                    if (ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
                    {
                        lblDealerName.Text = ds.Tables[2].Rows[0]["ShipToName"].ToString();
                        lblDealerAddress.Text = ds.Tables[2].Rows[0]["Address1"].ToString();
                        lblDealerCity.Text = ds.Tables[2].Rows[0]["Address2"].ToString();
                        //lblDealerPin.Text = ds.Tables[2].Rows[0]["PostalCode"].ToString();
                        //lblDealerState.Text = ds.Tables[2].Rows[0]["State"].ToString();
                        //lblDealerCounty.Text = ds.Tables[2].Rows[0]["Country"].ToString();
                        lblbill.Visible = true;
                        lblShipTo.Visible = true;
                    }
                }


                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert(' Sales Order Not Found')", true);
                    uscMsgBox1.AddMessage("Sales Order Not Found!!!", uscMsgBox.enmMessageType.Info);
                    txtCustName.Text = "";
                    txtSONo.Text = "";
                    Session.Remove("CustId");
                    txtTaxValue.Text = "";
                    //ddlPaymentTerms.SelectedIndex = -1;---Commneted by Paresh
                    txtPaymentTerm.Text = "";
                    ddlSOType.SelectedIndex = -1;
                    ddltaxType.SelectedIndex = -1;
                    gvSOItemsGrid.DataSource = null;
                    gvSOItemsGrid.DataBind();

                }
                if (txtPaymentTerm.Text != "")
                {
                    //DateTime DueDate = DateTime.Now.AddDays(Convert.ToInt32(txtPaymentTerm.Text));
                    //txtDueDate.Text = DueDate.ToString("dd MMM yyyy");
                    //DateTime DueDate = Convert.ToDateTime(txtDueDate.Text);

                    DateTime DueDate = Convert.ToDateTime(txtBillDate.Text);
                    Int64 AddDay = Convert.ToInt64(txtPaymentTerm.Text);
                    DueDate.AddDays(AddDay);
                    DateTime end = DueDate;
                    DateTime Finaldate = end.AddDays(Convert.ToInt32(txtPaymentTerm.Text));
                    txtDueDate.Text = Finaldate.ToString("dd MMM yyyy");
                }


            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                Con.Close();
            }

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            decimal totAmt = 0;

            txtTotNetAmt.Text = totAmt.ToString("#,##0.##");

            if (txtTaxValue.Text != "")
            {
                txtTaxAmt.Text = (Convert.ToDecimal(txtTotNetAmt.Text.Replace(",", "")) * (Convert.ToDecimal(txtTaxValue.Text.Replace(",", "")) / 100)).ToString("#,##0.##");
                //txtTotalPrice.Text =
            }

            if (txtTaxAmt.Text != "")
            {
                txtTotalPrice.Text = (Convert.ToDecimal(txtTaxAmt.Text.Replace(",", "")) + (Convert.ToDecimal(txtTotNetAmt.Text.Replace(",", "")))).ToString("#,##0.##");
            }

            foreach (GridViewRow row in gvSOItemsGrid.Rows)
            {
                CheckBox cbo = (CheckBox)row.FindControl("chboxGrid");
                TextBox txtQty = (TextBox)row.FindControl("txtbillQty");

                Label lblitemid = (Label)row.FindControl("lblItemId");//row.Cells[0].FindControl("ItemId").ToString();
                Label lblSOItemId = (Label)row.FindControl("lblSOItemId");
                Label lblUOMId = (Label)row.FindControl("lblUOMId");

                Label lblNetAmount = (Label)row.FindControl("lblNetAmount");
                Label lblMFPLDiscAmt = (Label)row.FindControl("lblMFPLDiscAmt");
                Label lblDealersDiscAmt = (Label)row.FindControl("lblDealersDiscAmt");
                Label lblMFPLDiscId = (Label)row.FindControl("lblMFPLDiscId");

                if ((txtQty.Text != "" || txtQty.Text != "0"))
                {
                    if (lblNetAmount.Text != "")
                    {
                        totAmt = totAmt + Convert.ToDecimal(lblNetAmount.Text.Replace(",", ""));
                    }
                }
            }


            txtTotNetAmt.Text = totAmt.ToString("#,##0.##");
            if (txtTaxValue.Text != "")
            {
                txtTaxAmt.Text = decimal.Round((Convert.ToDecimal(totAmt) * (Convert.ToDecimal(txtTaxValue.Text.Replace(",", "")) / 100)), 0).ToString("#,##0.##");
                //txtTotalPrice.Text =
            }
            else
            {
                txtTaxAmt.Text = "0";
            }

            if (txtTaxAmt.Text != "")
            {
                txtTotalPrice.Text = Convert.ToString(decimal.Round((Convert.ToDecimal(txtTaxAmt.Text.Replace(",", "")) + (Convert.ToDecimal(totAmt))), 0));
            }
        }




        protected void gvBillDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            DataRowView drv = (DataRowView)e.Row.DataItem;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {


                Label lblSOQty = (Label)e.Row.FindControl("lblSOQty");
                Label lblBilledQty = (Label)e.Row.FindControl("lblBilledQty");
                TextBox txtbillQty = (TextBox)e.Row.FindControl("txtbillQty");
                if (lblSOQty.Text == lblBilledQty.Text)
                {
                    txtbillQty.Enabled = false;

                }

                else
                {
                    txtbillQty.Enabled = true;

                }




            }
        }

        private void getTaxDetails(string sOBilling, string itemId)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            int result = 0, cashlimitCouter = 0;
            decimal StockQty = 0, BillingLimit = 0;
            int counter = 0, StockCounter = 0, RowCounter = 0;
            DataSet dsBillNumbers = new DataSet();
            String DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            int billNo = 0, BillNumber = 0;

            BillingLimit = SOBillingDataAccess.GetBillingLimt(DealerId);
            foreach (GridViewRow row in gvSOItemsGrid.Rows)

            {
                CheckBox cbo = (CheckBox)row.FindControl("chboxGrid");
                TextBox txtQty = (TextBox)row.FindControl("txtbillQty");
                Label lblNetAmount = (Label)row.FindControl("lblNetAmount");//lblNetAmount
                Label lblitemid = (Label)row.FindControl("lblItemId");//row.Cells[0].FindControl("ItemId").ToString();
                Label lblSOItemId = (Label)row.FindControl("lblSOItemId");
                Label lblUOMId = (Label)row.FindControl("lblUOMId");
                Label lblNetPrice = (Label)row.FindControl("lblNetPrice");
                Label lblSOQty = (Label)row.FindControl("lblSOQty");
                Label lblMFPLDiscAmt = (Label)row.FindControl("lblMFPLDiscAmt");
                Label lblDealersDiscAmt = (Label)row.FindControl("lblDealersDiscAmt");
                Label lblMFPLDiscId = (Label)row.FindControl("lblMFPLDiscId");
                Label lblbilledQty = (Label)row.FindControl("lblBilledQty");

                if (txtQty.Text != "" && Convert.ToDecimal(txtQty.Text) > 0)
                {
                    StockQty = SOBillingDataAccess.GetItemStockForWareHouse(lblitemid.Text, ddlWarehouse.SelectedValue.ToString(), DealerId);
                }
                else
                {
                    StockQty = 0;

                }

                //Label lblNetAmt = (Label)row.FindControl("lblNetAmount");
                if (lblbilledQty.Text == "")
                {
                    lblbilledQty.Text = "0";

                }

                if (txtQty.Text == "")
                {
                    txtQty.Text = "0";
                }
                if ((lblNetAmount.Text != "" || lblNetAmount.Text != "0") && (txtQty.Text != "" || txtQty.Text != "0") && Convert.ToDecimal(txtQty.Text) > 0 && (Convert.ToDecimal(lblbilledQty.Text) + Convert.ToDecimal(txtQty.Text)) <= Convert.ToDecimal(lblSOQty.Text))
                {

                    counter++;

                }
                if (StockQty >= Convert.ToDecimal(txtQty.Text) && txtQty.Text != "0")
                {

                    StockCounter++;

                }

            }

            if (chkCashSale.Checked == true && (BillingLimit == 0 || Convert.ToDecimal(txtTotalPrice.Text) <= BillingLimit))
            {
                cashlimitCouter = 0;
            }
            else if (chkCashSale.Checked == false)
            {
                cashlimitCouter = 0;
            }
            else
            {
                cashlimitCouter++;
            }
            try
            {
                if (StockCounter == counter && StockCounter > 0 && counter > 0 && cashlimitCouter == 0)//(chkCashSale.Checked==true && BillingLimit!=0 && Convert.ToDecimal(txtTotalPrice.Text)<=BillingLimit)
                {

                    if (counter > 0 && txtTaxAmt.Text != "" && txtTotNetAmt.Text != "" && txtTotalPrice.Text != "")//&& counter==gvSOItemsGrid.Rows.Count
                    {
                        siDTO.soNo = Session["SalesOrderID"].ToString();
                        siDTO.SalesType = Convert.ToInt32(ddlSOType.SelectedValue.ToString());
                        siDTO.taxtpye = Convert.ToInt32(ddltaxType.SelectedValue.ToString());
                        if (txtBillDate.Text != "")
                        {
                            siDTO.BillingDate = Convert.ToDateTime(txtBillDate.Text);
                        }
                        else
                        {
                            siDTO.BillingDate = null;
                        }
                        if (txtTaxValue.Text != "")
                        {
                            siDTO.TaxPercent = txtTaxValue.Text;
                        }
                        else
                        {
                            siDTO.TaxPercent = "0";
                        }
                        if (txtTaxAmt.Text != "")
                        {
                            siDTO.Taxamt = txtTaxAmt.Text.Replace(",", "");
                        }
                        else
                        {
                            siDTO.Taxamt = "0";
                        }
                        if (txtTotNetAmt.Text != "")
                        {
                            siDTO.NetPrice = txtTotNetAmt.Text.Replace(",", "");
                        }
                        else
                        {
                            siDTO.NetPrice = "0";

                        }
                        if (txtTotalPrice.Text != "")
                        {
                            siDTO.TotalAmt = (txtTotalPrice.Text).Replace(",", "");
                        }
                        else
                        {
                            siDTO.TotalAmt = "0";
                        }
                        if (txtDueDate.Text != "")
                        {
                            siDTO.DueDate = DateTime.Parse(txtDueDate.Text);
                        }
                        else
                        {
                            siDTO.DueDate = null;
                        }
                        siDTO.CustomerId = Session["CustId"].ToString();

                        siDTO.DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
                        if (chkCashSale.Checked == true)
                        {
                            siDTO.CashSale = true;
                        }
                        else
                        {
                            siDTO.CashSale = false;
                        }

                        siDTO.uID = UID;
                        siDTO.RoundoffDiscount = Convert.ToDecimal(txtRoundOff.Text);

                        dsBillNumbers = SalesOrderBillingPresenter.InsertSOBiilingData(siDTO);

                        if (Common.IsValidDataSet(dsBillNumbers))
                        {
                            billNo = Convert.ToInt32(dsBillNumbers.Tables[0].Rows[0]["BillNo"].ToString());
                            BillNumber = Convert.ToInt32(dsBillNumbers.Tables[0].Rows[0]["BillNumber"].ToString());




                            foreach (GridViewRow row in gvSOItemsGrid.Rows)
                            {

                                CheckBox cbo = (CheckBox)row.FindControl("chboxGrid");
                                TextBox txtQty = (TextBox)row.FindControl("txtbillQty");
                                Label lblNetAmount = (Label)row.FindControl("lblNetAmount");//lblNetAmount
                                Label lblitemid = (Label)row.FindControl("lblItemId");//row.Cells[0].FindControl("ItemId").ToString();
                                Label lblSOItemId = (Label)row.FindControl("lblSOItemId");
                                Label lblUOMId = (Label)row.FindControl("lblUOMId");
                                Label lblNetPrice = (Label)row.FindControl("lblNetPrice");
                                Label lblSOQty = (Label)row.FindControl("lblSOQty");
                                Label lblMFPLDiscAmt = (Label)row.FindControl("lblMFPLDiscAmt");
                                Label lblDealersDiscAmt = (Label)row.FindControl("lblDealersDiscAmt");
                                Label lblMFPLDiscId = (Label)row.FindControl("lblMFPLDiscId");
                                Label lblbilledQty = (Label)row.FindControl("lblBilledQty");
                                Label lblNetAmountPerUnit = (Label)row.FindControl("lblNetAmountPerUnit");
                                if (lblbilledQty.Text == "")
                                {
                                    lblbilledQty.Text = "0";

                                }

                                if (txtQty.Text == "")
                                {
                                    txtQty.Text = "0";
                                }
                                if ((lblNetAmount.Text != "" || lblNetAmount.Text != "0") && (txtQty.Text != "" || txtQty.Text != "0") && Convert.ToDecimal(txtQty.Text) > 0 && (Convert.ToDecimal(lblbilledQty.Text) + Convert.ToDecimal(txtQty.Text)) <= Convert.ToDecimal(lblSOQty.Text))
                                {
                                    RowCounter++;
                                    //row.Cells[0].FindControl("ItemPrice").ToString();
                                    siDTO.Index = RowCounter;
                                    siDTO.itemid = lblitemid.Text;
                                    siDTO.delQty = txtQty.Text;
                                    siDTO.SOItemID = Convert.ToInt32(lblSOItemId.Text);
                                    siDTO.UOMID = lblUOMId.Text;
                                    siDTO.ItemNetPrice = Convert.ToDecimal(lblNetAmountPerUnit.Text);
                                    siDTO.ItemNetAmount = Convert.ToDecimal(lblNetAmount.Text);
                                    siDTO.WHID = ddlWarehouse.SelectedValue.ToString();
                                    siDTO.ManufacturersTotalDiscount = Convert.ToDecimal(txtQty.Text) * Convert.ToDecimal(lblMFPLDiscAmt.Text);
                                    siDTO.DealerDiscountAmount = Convert.ToDecimal(lblDealersDiscAmt.Text);
                                    siDTO.TotalDiscount = siDTO.ManufacturersTotalDiscount + siDTO.DealerDiscountAmount;
                                    siDTO.MFPLDiscId = Convert.ToInt32(lblMFPLDiscId.Text);
                                    siDTO.billNo = billNo;
                                    siDTO.BillNumber = BillNumber;
                                    siDTO.SalesOrdrNo = txtSONo.Text;

                                    result = SalesOrderBillingPresenter.insertBillingItems(siDTO);

                                    if (Convert.ToDecimal(lblMFPLDiscAmt.Text) > 0)
                                    {
                                        bool chkClaimEligibility = SOBillingDataAccess.GetClaimEligibility(siDTO);
                                        if (chkClaimEligibility == true)
                                        {
                                            int result1 = SOBillingDataAccess.InsertClaimsData(siDTO);//siDTO.soNo,siDTO.TotalAmt, siDTO.CustomerId,siDTO.billNo,siDTO.itemid,siDTO.SOItemID, siDTO.ManufacturersTotalDiscount,siDTO.MFPLDiscId
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
                else
                {
                    if ((chkCashSale.Checked == true && BillingLimit != 0 && Convert.ToDecimal(txtTotalPrice.Text) > BillingLimit))
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You have crossed your cash limit!!!')", true);
                        uscMsgBox1.AddMessage("You have crossed your cash limit!!!", uscMsgBox.enmMessageType.Info);
                    }
                    if (StockCounter <= counter)
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Enough Stock Available!!!')", true);
                        uscMsgBox1.AddMessage("No Enough Stock Available!!!", uscMsgBox.enmMessageType.Info);
                    }
                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert(' Please Check The Data You have Entered!!!')", true);
                        uscMsgBox1.AddMessage("Please Check The Data You have Entered!!!", uscMsgBox.enmMessageType.Info);
                    }
                }
            }
            catch
            {
                throw;
            }

            if (result > 0)
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert(' Bill No. " + BillNumber + " Successfully Generated for Sales Order Number" + txtSONo.Text + "')", true);
                uscMsgBox1.AddMessage1("Bill No. " + BillNumber + " Successfully Generated for Sales Order Number" + txtSONo.Text + "", uscMsgBox.enmMessageType.Success, true, "");
                ResetData();
                lblbill.Visible = false;
                lblCustName.Visible = false;
                lblCustAddress1.Visible = false;
                lblCustAddress2.Visible = false;
                lblCustAddress3.Visible = false;
                chkCashSale.Checked = false;
                lblDealerAddress.Text = "";
                lblDealerCity.Text = "";
                lblDealerPin.Text = "";
                lblDealerState.Text = "";
                lblDealerCounty.Text = "";
                lblCustName.Text = "";
                lblCustAddress1.Text = "";
                lblCustAddress2.Text = "";
                lblCustAddress3.Text = "";
                txtDueDate.Text = "";
                lblShipTo.Visible = false;
                lblDealerName.Text = "";
                Session.Remove("SOBilling");

            }



        }
        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                // Response.Redirect("SalesOrderBilling.aspx");
                // Response.Redirect("BillingList.aspx");
                uscMsgBox2.AddMessage("Want to go to Invoice list to print Invoice", uscMsgBox.enmMessageType.Success, true, true, "");


            }
            else
            {
                Response.Redirect("SalesOrderBilling.aspx");
            }
        }


        public void MessageAnswered2(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {


                Response.Redirect("BillingList.aspx");
            }
            else
            {
                Response.Redirect("SalesOrderBilling.aspx");
            }
        }

        private void ResetData()
        {
            gvSOItemsGrid.DataSource = null;
            gvSOItemsGrid.DataBind();
            ddlSOType.SelectedIndex = -1;
            ddltaxType.SelectedIndex = -1;
            ddlWarehouse.SelectedIndex = -1;
            //ddlPaymentTerms.SelectedIndex = -1;--------------- Commented by Paresh
            txtPaymentTerm.Text = "";
            txtTaxValue.Text = "";
            txtTaxAmt.Text = "";
            txtTotalPrice.Text = "";
            txtTotNetAmt.Text = "";
            txtCustName.Text = "";
            txtSONo.Text = "";
            txtSearchSalesOrderNo.Text = "";
            txtRoundOff.Text = "0";
            Session.Remove("CustId");
            Session.Remove("SalesOrderID");
        }

        protected void txtbillQty_TextChanged(object sender, EventArgs e)
        {

            decimal totAmt = 0;
            txtTotNetAmt.Text = "0";
            txtTaxAmt.Text = "0";
            txtTotNetAmt.Text = "0";
            TextBox ctrl = (TextBox)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            //GridViewRow currentRow = (GridViewRow)((TextBox)sender).Parent.Parent.Parent.Parent
            //CheckBox chkbox = (CheckBox)grdvw.FindControl("chboxGrid");
            Label lblItemId = (Label)grdvw.FindControl("lblItemId");
            Label lblSOQty = (Label)grdvw.FindControl("lblSOQty");
            Label lblbilledQty = (Label)grdvw.FindControl("lblBilledQty");//txtbillQty
            TextBox txtbillQty = (TextBox)grdvw.FindControl("txtbillQty");
            Label lblNetPrice = (Label)grdvw.FindControl("lblNetPrice");

            Label lblNetAmountPerUnit = (Label)grdvw.FindControl("lblNetAmountPerUnit");
            Label lblNetAmount = (Label)grdvw.FindControl("lblNetAmount");
            if (lblbilledQty.Text == "")
            {
                lblbilledQty.Text = "0";

            }

            if (txtbillQty.Text == "")
            {
                txtbillQty.Text = "0";
            }

            if ((Convert.ToDecimal(lblbilledQty.Text) + Convert.ToDecimal(txtbillQty.Text)) <= Convert.ToDecimal(lblSOQty.Text))
            {
                lblNetAmount.Text = (Decimal.Round(Convert.ToDecimal(txtbillQty.Text) * Convert.ToDecimal(lblNetAmountPerUnit.Text), 0)).ToString("#,##0.##");



                if (txtTaxValue.Text != "")
                {
                    txtTaxAmt.Text = decimal.Round(Convert.ToDecimal(txtTotNetAmt.Text) * (Convert.ToDecimal(txtTaxValue.Text) / 100), 0).ToString("#,##0.##");
                    //txtTotalPrice.Text =
                }

                if (txtTaxAmt.Text != "")
                {
                    txtTotalPrice.Text = decimal.Round(Convert.ToDecimal(txtTaxAmt.Text) + (Convert.ToDecimal(txtTotNetAmt.Text)), 0).ToString("#,##0.##");
                }

                foreach (GridViewRow row in gvSOItemsGrid.Rows)
                {
                    CheckBox cbo = (CheckBox)row.FindControl("chboxGrid");
                    TextBox txtQty = (TextBox)row.FindControl("txtbillQty");

                    Label lblitemid = (Label)row.FindControl("lblItemId");//row.Cells[0].FindControl("ItemId").ToString();
                    Label lblSOItemId = (Label)row.FindControl("lblSOItemId");
                    Label lblUOMId = (Label)row.FindControl("lblUOMId");

                    Label lblNetAmount1 = (Label)row.FindControl("lblNetAmount");
                    Label lblMFPLDiscAmt = (Label)row.FindControl("lblMFPLDiscAmt");
                    Label lblDealersDiscAmt = (Label)row.FindControl("lblDealersDiscAmt");
                    Label lblMFPLDiscId = (Label)row.FindControl("lblMFPLDiscId");

                    if ((txtQty.Text != "" || txtQty.Text != "0"))
                    {
                        if (lblNetAmount1.Text != "")
                        {
                            totAmt = totAmt + Convert.ToDecimal(lblNetAmount1.Text);
                        }
                    }
                }


                txtTotNetAmt.Text = decimal.Round(totAmt, 0).ToString("#,##0.##");
                if (txtTaxValue.Text != "")
                {
                    txtTaxAmt.Text = decimal.Round(Convert.ToDecimal(totAmt) * (Convert.ToDecimal(txtTaxValue.Text) / 100), 0).ToString("#,##0.##");
                    //txtTotalPrice.Text =
                }
                else
                {
                    txtTaxAmt.Text = "0";
                }

                if (txtTaxAmt.Text != "")
                {
                    txtTotalPrice.Text = decimal.Round(Convert.ToDecimal(txtTaxAmt.Text) + (Convert.ToDecimal(totAmt)), 0).ToString("#,##0.##");
                }

            }


            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Billed Quantity Could Not Be greater Than SO Qty')", true);
                uscMsgBox1.AddMessage("Billed Quantity Could Not Be greater Than SO Qty", uscMsgBox.enmMessageType.Attention);
            }
        }

        protected void txtTotNetAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtTaxValue.Text != "")
            {
                txtTaxAmt.Text = decimal.Round(Convert.ToDecimal(txtTotNetAmt.Text) * (Convert.ToDecimal(txtTaxValue) / 100), 0).ToString("#,##0.##"); ;
                //txtTotalPrice.Text =
            }

        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("SalesOrderList.aspx?");
        }

        //protected void ddlPaymentTerms_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DateTime dtDueDate;
        //    if (ddlPaymentTerms.SelectedIndex > 0)
        //    {
        //        txtDueDate.Text = Convert.ToString(DateTime.Now.AddDays(Convert.ToInt32(ddlPaymentTerms.SelectedItem.Text)).ToString("dd MMM yyyy"));
        //        // DateTime.Now.ToString("dd MMM yyyy");
        //    }
        //    //UpdatePanel1.Update();

        //}

        protected void txtRoundOff_TextChanged(object sender, EventArgs e)
        {
            decimal totAmt = 0;
            if (txtRoundOff.Text != "" && Convert.ToDecimal(txtRoundOff.Text) > 0)
            {
                if (txtTotalPrice.Text != "")
                {

                    foreach (GridViewRow row in gvSOItemsGrid.Rows)
                    {
                        CheckBox cbo = (CheckBox)row.FindControl("chboxGrid");
                        TextBox txtQty = (TextBox)row.FindControl("txtbillQty");

                        Label lblitemid = (Label)row.FindControl("lblItemId");//row.Cells[0].FindControl("ItemId").ToString();
                        Label lblSOItemId = (Label)row.FindControl("lblSOItemId");
                        Label lblUOMId = (Label)row.FindControl("lblUOMId");

                        Label lblNetAmount1 = (Label)row.FindControl("lblNetAmount");
                        Label lblMFPLDiscAmt = (Label)row.FindControl("lblMFPLDiscAmt");
                        Label lblDealersDiscAmt = (Label)row.FindControl("lblDealersDiscAmt");
                        Label lblMFPLDiscId = (Label)row.FindControl("lblMFPLDiscId");

                        if ((txtQty.Text != "" || txtQty.Text != "0"))
                        {
                            if (lblNetAmount1.Text != "")
                            {
                                totAmt = totAmt + Convert.ToDecimal(lblNetAmount1.Text);
                            }
                        }
                    }


                    txtTotNetAmt.Text = decimal.Round(totAmt, 0).ToString("#,##0.##");
                    if (txtTaxValue.Text != "")
                    {
                        txtTaxAmt.Text = decimal.Round(Convert.ToDecimal(totAmt) * (Convert.ToDecimal(txtTaxValue.Text) / 100), 0).ToString("#,##0.##");
                        //txtTotalPrice.Text =
                    }
                    else
                    {
                        txtTaxAmt.Text = "0";
                    }

                    if (txtTaxAmt.Text != "")
                    {
                        txtTotalPrice.Text = decimal.Round(Convert.ToDecimal(txtTaxAmt.Text) + (Convert.ToDecimal(totAmt)), 0).ToString("#,##0.##");
                    }
                    txtTotalPrice.Text = (Decimal.Round(Convert.ToDecimal(txtTotalPrice.Text) - Convert.ToDecimal(txtRoundOff.Text), 0)).ToString("#,##0.##");
                }
            }
        }

        protected void txtPaymentTerm_TextChanged(object sender, EventArgs e)
        {
            //DateTime dtDueDate;
            if (txtPaymentTerm.Text != "")
            {
                //DateTime DueDate = DateTime.Now.AddDays(Convert.ToInt32(txtPaymentTerm.Text));
                //txtDueDate.Text = DueDate.ToString("dd MMM yyyy");
                //DateTime DueDate = Convert.ToDateTime(txtDueDate.Text);

                DateTime DueDate = Convert.ToDateTime(txtBillDate.Text);
                Int64 AddDay = Convert.ToInt64(txtPaymentTerm.Text);
                DueDate.AddDays(AddDay);
                DateTime end = DueDate;
                DateTime Finaldate = end.AddDays(Convert.ToInt32(txtPaymentTerm.Text));
                txtDueDate.Text = Finaldate.ToString("dd MMM yyyy");
            }
            //UpdatePanel1.Update();
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "SalesOrderBillingHelp.aspx"));
        }

        //protected void txtBillDate_TextChanged(object sender, EventArgs e)
        //{
        //    DateTime BillDate = DateTime.Parse(txtBillDate.Text);//(Convert.ToInt32(txtPaymentTerm.Text));
        //    DateTime Dt = BillDate.AddDays(Convert.ToInt32(txtPaymentTerm.Text));
        //    txtDueDate.Text = Dt.ToString("dd-mm-yyyy");
        //    UpdatePanel1.Update();
        //}
    }
}
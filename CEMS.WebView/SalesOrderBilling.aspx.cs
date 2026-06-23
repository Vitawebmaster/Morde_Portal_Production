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
using System.Net.Mail;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Net;

public partial class SalesOrderBilling : System.Web.UI.Page
{
    SalesOrderDTO siDTO = new SalesOrderDTO();
    string newPathForFile = "";
    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
    ISalesOrderCreationPresenter salesOrderCreationPresenter = (new Resolver()).ResolveSalesOrderPresenter();
    ISalesOrderBillingPresenter SalesOrderBillingPresenter = (new Resolver()).ResolveSalesOrderBillingPresenter();
    SalesOrderBillingDataAccess SOBillingDataAccess = new SalesOrderBillingDataAccess();
    //static string SOBilling = "";
    //  static string CustId = "";
    string FN;

    protected void Page_Load(object sender, EventArgs e)
    {
        //uscMsgBox1.MsgBoxAnswered += MessageAnswered;
        uscMsgBox2.MsgBoxAnswered += MessageAnswered2;

        if (!IsPostBack)
        {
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

            if (Request.QueryString["BillId"] != null && Request.QueryString["CommandType"] == "View")
            {
                if (Convert.ToInt32(Request.QueryString["BillId"].ToString()) > 0)
                {
                    int BillId = Convert.ToInt32(Request.QueryString["BillId"].ToString());
                    ViewSalesOrderBilling(BillId);

                }
            }
            txtRoundOff.Text = "0";
        }
    }

    private void ViewSalesOrderBilling(int billId)
    {
        SqlParameter[] parameter = new SqlParameter[1];
        parameter[0] = new SqlParameter("@BillId", billId);
        DataSet ds = DBConnection.ExecuteDataSetSPDB("CEMS_FillPDFDetails", parameter);
        decimal sumqty = 0;
        decimal caltotalamount = 0;

        DataTable dt = ds.Tables[1];
        decimal TTaxAmount = 0, TSGSTQtyVal = 0, TCGSTQtyVal = 0, TIGSTQtyVal = 0;
        foreach (DataRow dr in dt.Rows)
        {
            if (sumqty != 0)
            {
                sumqty = sumqty + Convert.ToDecimal(dr["Qty(kg)"]);
            }
            else
            {
                sumqty = Convert.ToDecimal(dr["Qty(kg)"]);
            }
            if (caltotalamount != 0)
            {
                caltotalamount = caltotalamount + Convert.ToDecimal(dr["NetAmount"]);
            }
            else
            {
                caltotalamount = Convert.ToDecimal(dr["NetAmount"]);
            }
            TTaxAmount = TTaxAmount != 0 ? TTaxAmount + Convert.ToDecimal(dr["TaxAmount"]) : Convert.ToDecimal(dr["TaxAmount"]);
            TSGSTQtyVal = TSGSTQtyVal != 0 ? TSGSTQtyVal + Convert.ToDecimal(dr["SGSTQtyValue"]) : Convert.ToDecimal(dr["SGSTQtyValue"]);
            TCGSTQtyVal = TCGSTQtyVal != 0 ? TCGSTQtyVal + Convert.ToDecimal(dr["CGSTQtyValue"]) : Convert.ToDecimal(dr["CGSTQtyValue"]);
            TIGSTQtyVal = TIGSTQtyVal != 0 ? TIGSTQtyVal + Convert.ToDecimal(dr["IGSTQtyValue"]) : Convert.ToDecimal(dr["IGSTQtyValue"]);
        }

        string ta = decimal.Round(Convert.ToDecimal(caltotalamount.ToString()), 0).ToString("#,##0.##");
        Decimal tia = caltotalamount + Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalTax"]);
        string tia1 = decimal.Round(Convert.ToDecimal(tia.ToString()), 0).ToString("#,##0.##");        

        if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
        {
            lblCustName.Text = "<u>"+ds.Tables[0].Rows[0]["CustomerName"].ToString()+"</u>";
            lblCustAddress1.Text = ds.Tables[0].Rows[0]["Address1"].ToString() + "<br/>State: " + ds.Tables[0].Rows[0]["cmState"].ToString() + ".";
            //State Code:"+ ds.Tables[0].Rows[0]["cmStateCode"].ToString();
            txtRoundOff.Text = ds.Tables[1].Rows[0]["Discount"].ToString();
            txtTotalPrice.Text = tia1;
            txtTotNetAmt.Text = caltotalamount.ToString();
            txtTaxAmt.Text = TTaxAmount.ToString();
            if (ds.Tables[0].Rows[0]["BillDate"].ToString() != "")
            {
                txtDueDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["BillDate"]).ToString("dd MMM yyyy");/////
            }
            else
            {
                txtDueDate.Text = "";
            }

            try
            {
                txtPaymentTerm.Text = ds.Tables[0].Rows[0]["PaymentTerm"].ToString();
                ddlSOType.SelectedValue = ds.Tables[0].Rows[0]["SalesTypeId"].ToString();
            }
            catch
            {
            }
            if (ddlSOType.SelectedValue == "1")
            {
                chkCashSale.Visible = true;
                chkCashSale.Enabled = false;
            }
            else
            {
                chkCashSale.Visible = false;
            }
            ddlWarehouse.SelectedItem.Text = ds.Tables[0].Rows[0]["WarehouseId"].ToString();
            FillGridSalesBillingView(billId);
            btnsearch.Visible = false;
            txtSearchSalesOrderNo.Text = ds.Tables[0].Rows[0]["SalesOrderNo"].ToString();
            txtBillDate.Enabled = false;
            txtRoundOff.Enabled = false;
            ddlWarehouse.Enabled = false;
            txtPaymentTerm.Enabled = false;
            txtSearchSalesOrderNo.Enabled = false;
            btnSubmit.Visible = false;
            lblTotalCGST.Text = TCGSTQtyVal.ToString();
            lblTotalSGST.Text = TSGSTQtyVal.ToString();
            lblTotalIGST.Text= TIGSTQtyVal.ToString();
        }
    }

    private void FillGridSalesBillingView(int billId)
    {

        SqlParameter[] parameter = new SqlParameter[1];
        parameter[0] = new SqlParameter("@BillId", billId);
        DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_ViewSalesOrderBill", parameter);
        if (ds.Tables[0].Rows.Count > 0)
        {
            gvSobillingView.DataSource = ds.Tables[0];
            gvSobillingView.DataBind();
        }
        else
        {
            gvSobillingView.DataSource = null;
            gvSobillingView.DataBind();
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
                // txtTaxValue.Text = ds.Tables[1].Rows[0]["TaxValue"].ToString();

                try
                {
                    //ddlPaymentTerms.SelectedValue = ds.Tables[1].Rows[0]["PaymentTermID"].ToString();-------Commented by Paresh
                    txtPaymentTerm.Text = ds.Tables[1].Rows[0]["PaymentTermID"].ToString();
                    ddlSOType.SelectedValue = ds.Tables[1].Rows[0]["salestypeId"].ToString();
                    //ddltaxType.SelectedValue = ds.Tables[1].Rows[0]["TaxType"].ToString();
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
                // txtTaxValue.Text = "";
                //ddlPaymentTerms.SelectedIndex = -1;---Commneted by Paresh
                txtPaymentTerm.Text = "";
                ddlSOType.SelectedIndex = -1;
                //ddltaxType.SelectedIndex = -1;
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
        //decimal totAmt = 0;

        //txtTotNetAmt.Text = totAmt.ToString("#,##0.##");

        //if (txtTaxValue.Text != "")
        //{
        //    txtTaxAmt.Text = (Convert.ToDecimal(txtTotNetAmt.Text.Replace(",", "")) * (Convert.ToDecimal(txtTaxValue.Text.Replace(",", "")) / 100)).ToString("#,##0.##");
        //    //txtTotalPrice.Text =
        //}

        //if (txtTaxAmt.Text != "")
        //{
        //    txtTotalPrice.Text = (Convert.ToDecimal(txtTaxAmt.Text.Replace(",", "")) + (Convert.ToDecimal(txtTotNetAmt.Text.Replace(",", "")))).ToString("#,##0.##");
        //}

        //foreach (GridViewRow row in gvSOItemsGrid.Rows)
        //{
        //    CheckBox cbo = (CheckBox)row.FindControl("chboxGrid");
        //    TextBox txtQty = (TextBox)row.FindControl("txtbillQty");

        //    Label lblitemid = (Label)row.FindControl("lblItemId");//row.Cells[0].FindControl("ItemId").ToString();
        //    Label lblSOItemId = (Label)row.FindControl("lblSOItemId");
        //    Label lblUOMId = (Label)row.FindControl("lblUOMId");

        //    Label lblNetAmount = (Label)row.FindControl("lblNetAmount");
        //    Label lblMFPLDiscAmt = (Label)row.FindControl("lblMFPLDiscAmt");
        //    Label lblDealersDiscAmt = (Label)row.FindControl("lblDealersDiscAmt");
        //    Label lblMFPLDiscId = (Label)row.FindControl("lblMFPLDiscId");

        //    if ((txtQty.Text != "" || txtQty.Text != "0"))
        //    {
        //        if (lblNetAmount.Text != "")
        //        {
        //            totAmt = totAmt + Convert.ToDecimal(lblNetAmount.Text.Replace(",", ""));
        //        }
        //    }
        //}


        //txtTotNetAmt.Text = totAmt.ToString("#,##0.##");
        //if (txtTaxValue.Text != "")
        //{
        //    txtTaxAmt.Text = decimal.Round((Convert.ToDecimal(totAmt) * (Convert.ToDecimal(txtTaxValue.Text.Replace(",", "")) / 100)), 0).ToString("#,##0.##");
        //    //txtTotalPrice.Text =
        //}
        //else
        //{
        //    txtTaxAmt.Text = "0";
        //}

        //if (txtTaxAmt.Text != "")
        //{
        //    txtTotalPrice.Text = Convert.ToString(decimal.Round((Convert.ToDecimal(txtTaxAmt.Text.Replace(",", "")) + (Convert.ToDecimal(totAmt))), 0));
        //}
    }




    protected void gvBillDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataRowView drv = (DataRowView)e.Row.DataItem;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {


            Label lblSOQty = (Label)e.Row.FindControl("lblSOQty");
            Label lblBilledQty = (Label)e.Row.FindControl("lblBilledQty");
            TextBox txtbillQty = (TextBox)e.Row.FindControl("txtbillQty");
            Label lblSalesOrderItemStatus = (Label)e.Row.FindControl("lblSalesOrderItemStatus");
            if (lblSOQty.Text == lblBilledQty.Text)
            {
                txtbillQty.Enabled = false;

            }

            else
            {
                txtbillQty.Enabled = true;

            }
            if (lblSalesOrderItemStatus.Text == "4")
            {
                txtbillQty.Enabled = false;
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

        if (DealerId != "")
        {
            DataSet dsDN = SOBillingDataAccess.GetDealerName(UID);
            if (dsDN.Tables[0].Rows.Count > 0 && dsDN.Tables[0] != null)
            {
                Session["DN"] = dsDN.Tables[0].Rows[0]["DealerName"].ToString();
            }
            else
            {
                Session["DN"] = null;
            }
        }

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
                    // siDTO.taxtpye = Convert.ToInt32(ddltaxType.SelectedValue.ToString());
                    if (txtBillDate.Text != "")
                    {
                        siDTO.BillingDate = Convert.ToDateTime(txtBillDate.Text);
                    }
                    else
                    {
                        siDTO.BillingDate = null;
                    }
                    //if (txtTaxValue.Text != "")
                    //{
                    //    siDTO.TaxPercent = txtTaxValue.Text;
                    //}
                    //else
                    //{
                    siDTO.TaxPercent = "0";
                    // }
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
                    siDTO.TotalCGSTValue = Convert.ToDecimal(lblTotalCGST.Text);
                    siDTO.TotalSGSTValue = Convert.ToDecimal(lblTotalSGST.Text);
                    siDTO.TotalIGSTValue = Convert.ToDecimal(lblTotalIGST.Text);
                    //siDTO.TotalUGSTValue = Convert.ToDecimal(lblTotalUGST.Text);
                    dsBillNumbers = SalesOrderBillingPresenter.InsertSOBiilingData(siDTO);

                    if (Common.IsValidDataSet(dsBillNumbers))
                    {
                        billNo = Convert.ToInt32(dsBillNumbers.Tables[0].Rows[0]["BillNo"].ToString()); // headerid
                        Session["BN"] = billNo.ToString();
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

                            Label lblCGSTValue = (Label)row.FindControl("lblCGSTValue");
                            Label lblSGSTValue = (Label)row.FindControl("lblSGSTValue");
                            Label lblIGSTValue = (Label)row.FindControl("lblIGSTValue");

                            Label lblCGST = (Label)row.FindControl("lblCGST");
                            Label lblSGST = (Label)row.FindControl("lblSGST");
                            Label lblIGST = (Label)row.FindControl("lblIGST");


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

                                siDTO.CGST = Convert.ToDecimal(lblCGST.Text);
                                siDTO.SGST = Convert.ToDecimal(lblSGST.Text);
                                siDTO.IGST = Convert.ToDecimal(lblIGST.Text);
                                //siDTO.UGST = Convert.ToDecimal(lblUGST.Text);

                                siDTO.CGSTValueQty = Convert.ToDecimal(lblCGSTValue.Text);
                                siDTO.SGSTValueQty = Convert.ToDecimal(lblSGSTValue.Text);
                                siDTO.IGSTValueQty = Convert.ToDecimal(lblIGSTValue.Text);
                                //siDTO.CGSTValueQty = Convert.ToDecimal(lblCGSTValue.Text);
                                result = SalesOrderBillingPresenter.insertBillingItems(siDTO);


                                if (Convert.ToDecimal(lblMFPLDiscAmt.Text) > 0)
                                {
                                    bool chkClaimEligibility = SOBillingDataAccess.GetClaimEligibility(siDTO);
                                    if (chkClaimEligibility == true)
                                    {
                                        int result1 = SOBillingDataAccess.InsertClaimsData(siDTO);//siDTO.soNo,siDTO.TotalAmt, siDTO.CustomerId,siDTO.billNo,siDTO.itemid,siDTO.SOItemID, siDTO.ManufacturersTotalDiscount,siDTO.MFPLDiscId

                                    }
                                }
                                //var SoNumber = txtSearchSalesOrderNo.Text;
                                //DownLoadPDF(billNo.ToString());
                                //SendMail(Session["BN"].ToString());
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

        //var id = gvBillingList.DataKeys[grdvw.RowIndex].Value.ToString();

        if (result > 0)
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert(' Bill No. " + BillNumber + " Successfully Generated for Sales Order Number" + txtSONo.Text + "')", true);
            uscMsgBox1.AddMessage1("Bill No. " + BillNumber + " Successfully Generated for Sales Order Number" + txtSONo.Text + "", uscMsgBox.enmMessageType.Success, true, "");
            var SoNumber = txtSearchSalesOrderNo.Text;
            //DownLoadPDF(SoNumber);
            DownLoadPDF(billNo.ToString());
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

    //private void SendMail(string BillNo, string FileName)
    //{
    //    SmtpClient smtp = new SmtpClient();
    //    Response.ContentType = "application/pdf";
    //    MailMessage message = new MailMessage();
    //    MemoryStream memoryStream = new MemoryStream();
    //    //message.Attachments.Add(new Attachment(memoryStream, FileName));
    //    //message.Attachments.Add(new Attachment(@"C:\Users\abc\Downloads\Invoice 24 Aug 2016.pdf"));

    //    string fileNamePath = @"C:\Users\abc\Downloads\" + FileName + "";
    //    //string path = @"C:\mydir\";
    //    string result;

    //    result = Path.GetFileName(fileNamePath);
    //    if (result != "")
    //    {
    //        message.Attachments.Add(new Attachment(@"C:\Users\abc\Downloads\" + FileName + ""));
    //    }
    //    smtp.Credentials = new NetworkCredential("cds@morde.in", "Mfpl@1234");
    //    smtp.Port = 25;
    //    smtp.Host = "smtpauth.morde.in";
    //    smtp.EnableSsl = false;
    //    message.IsBodyHtml = true;
    //    message.From = new MailAddress("cds@morde.in");
    //    //message.To.Add("archanavaidya27@gmail.com");
    //    message.To.Add("pareshpanchal412@gmail.com");
    //    message.To.Add("atul.p@copiacs.com");
    //    message.Subject = "Customer Credential";
    //    message.Body = "Hii";
    //    smtp.Send(message);
    //}

    private void DownLoadPDF(string SoNumber)
    {
        try
        {
            DateTime PDFGenerateDate = DateTime.Now;
            DateTime Dt = DateTime.Parse(PDFGenerateDate.ToString());
            string PDFGeneratedDate = Dt.ToString("dd MMM yyyy hh-mm-ss tt");
            FN = "Invoice " + PDFGeneratedDate + ".pdf";
            string urlPath = Common.GetBaseURL() + "/SecondaryInvoiceDoc.aspx?SoNumber=" + SoNumber;
            Document itextDoc = new Document(PageSize.A4, 60, 20, 20, 60);
            PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, new FileStream(Server.MapPath("PDF\\Sales Order Billing") + "\\" + FN, FileMode.Create));
            //PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, Response.OutputStream);
            pdfDoc.PageEvent = new PDFFooter();
            System.Net.WebClient webClient = new System.Net.WebClient();
            Stream responseData = webClient.OpenRead(urlPath);
            StreamReader inputstream = new StreamReader(responseData);
            StringWriter sw = new StringWriter();
            HtmlTextWriter writer = new HtmlTextWriter(sw);
            writer.Write(inputstream.ReadToEnd());
            StringReader sr = new StringReader(sw.ToString());
            List<IElement> elements = HTMLWorker.ParseToList(sr, null);
            itextDoc.Open();
            foreach (IElement el in elements)
            {
                itextDoc.Add(el);
            }
            itextDoc.Close();
            responseData.Close();

            SmtpClient smtp = new SmtpClient();
            MailMessage message = new MailMessage();
            //if (FN != "")
            //{
            //    //message.Attachments.Add(new Attachment(@"C:\Users\abc\Downloads\Invoice 24 Aug 2016 06-13-26 PM.pdf"));
            //    message.Attachments.Add(new Attachment(Server.MapPath("PDF\\Sales Order Billing") + "\\" + FN));
            //    smtp.Credentials = new NetworkCredential("cds@morde.in", "Mfpl@1234");
            //    smtp.Port = 25;
            //    smtp.Host = "smtpauth.morde.in";
            //    smtp.EnableSsl = false;
            //    message.IsBodyHtml = true;
            //    message.From = new MailAddress("cds@morde.in");
            //    //message.To.Add("archanavaidya27@gmail.com");
            //    message.To.Add("pareshpanchal412@gmail.com,atul.p@copiacs.com,mangesh@copiacs.com");
            //    //message.To.Add("pareshpanchal412@gmail.com");
            //    message.Subject = "Your Document No # " + SoNumber + " from Morde Foods Pvt. Ltd.";
            //    //message.Body = "<div style=\"font: 15px Calibri, arial;\">";
            //    message.Body = "<table width=100%>";
            //    message.Body += "<tr><td><p>Dear Customer,</p></td></tr>";
            //    message.Body += "<tr><td>Thank you for your business with us.</td></tr>";
            //    message.Body += "<tr><td>Please find attached document for your business with " + Session["DN"].ToString() + ".</td></tr>";
            //    message.Body += "<tr><td><p></p></td></tr>";
            //    message.Body += "<tr><td>Document Name: Secondary Invoice.</td></tr>";
            //    message.Body += "<tr><td><p>Document Number: <b>" + Session["BN"].ToString() + "</b>.<p/></td></tr>";
            //    message.Body += "<tr><td><b>Note: </b> This is electronically generated email and is not monitored. Please do not reply to this email.</td></tr>";
            //    message.Body += "<tr><td>For any further business or enquiries about the transaction, please contact your dealer.</td></tr>";
            //    message.Body += "</table></div>";
            //    smtp.Send(message);
            //}
        }
        catch (Exception ex)
        {
            //throw (ex);            
        }
    }

    public class PDFFooter : PdfPageEventHelper
    {

        // This is the contentbyte object of the writer
        PdfContentByte cb;

        // we will put the final number of pages in a template
        PdfTemplate headerTemplate, footerTemplate;

        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;

        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;


        #region Fields
        private string _header;
        #endregion

        #region Properties
        public string Header
        {
            get { return _header; }
            set { _header = value; }
        }
        #endregion


        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                headerTemplate = cb.CreateTemplate(50, 50);
                footerTemplate = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {

            }
            catch (System.IO.IOException ioe)
            {

            }
        }

        public override void OnEndPage(iTextSharp.text.pdf.PdfWriter writer, iTextSharp.text.Document document)
        {
            base.OnEndPage(writer, document);

            iTextSharp.text.Font baseFontNormal = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

            iTextSharp.text.Font baseFontBig = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);

            //  Phrase p1Header = new Phrase("Sample Header Here", baseFontNormal);

            //Create PdfTable object
            PdfPTable pdfTab = new PdfPTable(3);

            //We will have to create separate cells to include image logo and 2 separate strings
            //Row 1
            //PdfPCell pdfCell1 = new PdfPCell();
            //  PdfPCell pdfCell2 = new PdfPCell(p1Header);
            //PdfPCell pdfCell3 = new PdfPCell();
            String text = "Page " + writer.PageNumber + " of " + writer.PageNumber;



            //Add paging to footer
            {
                cb.BeginText();
                cb.SetFontAndSize(bf, 12);
                cb.SetTextMatrix(document.PageSize.GetRight(180), document.PageSize.GetBottom(30));
                cb.ShowText(text);
                cb.EndText();
                float len = bf.GetWidthPoint(text, 12);
                cb.AddTemplate(footerTemplate, document.PageSize.GetRight(180) + len, document.PageSize.GetBottom(30));
            }
            //Row 2
            //  PdfPCell pdfCell4 = new PdfPCell(new Phrase("Sub Header Description", baseFontNormal));
            //Row 3


            //   PdfPCell pdfCell5 = new PdfPCell(new Phrase("Date:" + PrintTime.ToShortDateString(), baseFontBig));
            PdfPCell pdfCell6 = new PdfPCell();
            PdfPCell pdfCell7 = new PdfPCell(new Phrase("TIME:" + string.Format("{0:t}", DateTime.Now), baseFontBig));


            //set the alignment of all three cells and set border to 0
            //pdfCell1.HorizontalAlignment = Element.ALIGN_CENTER;
            //    pdfCell2.HorizontalAlignment = Element.ALIGN_CENTER;
            //pdfCell3.HorizontalAlignment = Element.ALIGN_CENTER;
            //       pdfCell4.HorizontalAlignment = Element.ALIGN_CENTER;
            //      pdfCell5.HorizontalAlignment = Element.ALIGN_CENTER;
            pdfCell6.HorizontalAlignment = Element.ALIGN_CENTER;
            pdfCell7.HorizontalAlignment = Element.ALIGN_CENTER;


            //    pdfCell2.VerticalAlignment = Element.ALIGN_BOTTOM;
            //pdfCell3.VerticalAlignment = Element.ALIGN_MIDDLE;
            //    pdfCell4.VerticalAlignment = Element.ALIGN_TOP;
            //    pdfCell5.VerticalAlignment = Element.ALIGN_MIDDLE;
            pdfCell6.VerticalAlignment = Element.ALIGN_MIDDLE;
            pdfCell7.VerticalAlignment = Element.ALIGN_MIDDLE;


            //     pdfCell4.Colspan = 3;



            //pdfCell1.Border = 0;
            //       pdfCell2.Border = 0;
            //pdfCell3.Border = 0;
            //      pdfCell4.Border = 0;
            //     pdfCell5.Border = 0;
            pdfCell6.Border = 0;
            pdfCell7.Border = 0;


            //add all three cells into PdfTable
            //pdfTab.AddCell(pdfCell1);
            //    pdfTab.AddCell(pdfCell2);
            //pdfTab.AddCell(pdfCell3);
            //    pdfTab.AddCell(pdfCell4);
            //   pdfTab.AddCell(pdfCell5);
            pdfTab.AddCell(pdfCell6);
            pdfTab.AddCell(pdfCell7);

            pdfTab.TotalWidth = document.PageSize.Width - 80f;
            pdfTab.WidthPercentage = 70;
            //pdfTab.HorizontalAlignment = Element.ALIGN_CENTER;


            //call WriteSelectedRows of PdfTable. This writes rows from PdfWriter in PdfTable
            //first param is start row. -1 indicates there is no end row and all the rows to be included to write
            //Third and fourth param is x and y position to start writing
            pdfTab.WriteSelectedRows(0, -1, 40, document.PageSize.Height - 30, writer.DirectContent);
            //set pdfContent value

            //Move the pointer and draw line to separate header section from rest of page
            //cb.MoveTo(40, document.PageSize.Height - 100);
            //cb.LineTo(document.PageSize.Width - 40, document.PageSize.Height - 100);
            //cb.Stroke();


            //Move the pointer and draw line to separate footer section from rest of page
            cb.MoveTo(40, document.PageSize.GetBottom(50));
            cb.LineTo(document.PageSize.Width - 40, document.PageSize.GetBottom(50));
            cb.Stroke();
        }

        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            base.OnCloseDocument(writer, document);

            headerTemplate.BeginText();
            headerTemplate.SetFontAndSize(bf, 12);
            headerTemplate.SetTextMatrix(0, 0);
            // headerTemplate.ShowText((writer.PageNumber - 1).ToString());
            headerTemplate.EndText();

            footerTemplate.BeginText();
            footerTemplate.SetFontAndSize(bf, 12);
            footerTemplate.SetTextMatrix(0, 0);
            //  footerTemplate.ShowText((writer.PageNumber - 1).ToString());
            footerTemplate.EndText();


        }
    }

    //public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
    //{
    //    if (e.Answer == uscMsgBox.enmAnswer.OK)
    //    {
    //       // Response.Redirect("SalesOrderBilling.aspx");
    //        // Response.Redirect("BillingList.aspx");
    //         uscMsgBox2.AddMessage("Want to go to Invoice list to print Invoice", uscMsgBox.enmMessageType.Success, true,true, "");


    //    }
    //    else
    //    {
    //        Response.Redirect("SalesOrderBilling.aspx");
    //    }
    //}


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
        // ddltaxType.SelectedIndex = -1;
        ddlWarehouse.SelectedIndex = -1;
        //ddlPaymentTerms.SelectedIndex = -1;--------------- Commented by Paresh
        txtPaymentTerm.Text = "";
        // txtTaxValue.Text = "";
        txtTaxAmt.Text = "";
        txtTotalPrice.Text = "";
        txtTotNetAmt.Text = "";
        txtCustName.Text = "";
        txtSONo.Text = "";
        lblTotalCGST.Text = "";
        lblTotalSGST.Text = "";
        lblTotalIGST.Text = "";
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
        lblTotalCGST.Text = "0";
        lblTotalSGST.Text = "0";
        lblTotalIGST.Text = "0";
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
        Label lblCGSTValue = (Label)grdvw.FindControl("lblCGSTValue");
        Label lblSGSTValue = (Label)grdvw.FindControl("lblSGSTValue");
        Label lblIGSTValue = (Label)grdvw.FindControl("lblIGSTValue");

        Label lblCGST = (Label)grdvw.FindControl("lblCGST");
        Label lblSGST = (Label)grdvw.FindControl("lblSGST");
        Label lblIGST = (Label)grdvw.FindControl("lblIGST");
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

            lblCGSTValue.Text = decimal.Round(Convert.ToDecimal(lblNetAmount.Text) * (Convert.ToDecimal(lblCGST.Text) / 100), 2).ToString("#,##0.##");
            lblSGSTValue.Text = decimal.Round(Convert.ToDecimal(lblNetAmount.Text) * (Convert.ToDecimal(lblSGST.Text) / 100), 2).ToString("#,##0.##");
            lblIGSTValue.Text = decimal.Round(Convert.ToDecimal(lblNetAmount.Text) * (Convert.ToDecimal(lblIGST.Text) / 100), 2).ToString("#,##0.##");

            //if (txtTaxValue.Text != "")
            //{
            txtTaxAmt.Text = (Convert.ToDecimal(lblCGSTValue.Text) + Convert.ToDecimal(lblSGSTValue.Text) + Convert.ToDecimal(lblIGSTValue.Text)).ToString("#,##0.##");
            //txtTotalPrice.Text =
            // }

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
                Label lblCGSTValue1 = (Label)row.FindControl("lblCGSTValue");
                Label lblSGSTValue1 = (Label)row.FindControl("lblSGSTValue");
                Label lblIGSTValue1 = (Label)row.FindControl("lblIGSTValue");


                if ((txtQty.Text != "" && txtQty.Text != "0"))
                {
                    if (lblNetAmount1.Text != "")
                    {
                        totAmt = totAmt + Convert.ToDecimal(lblNetAmount1.Text);
                    }

                    lblTotalCGST.Text = Convert.ToString(Convert.ToDecimal(lblTotalCGST.Text) + Convert.ToDecimal(lblCGSTValue1.Text));
                    lblTotalSGST.Text = Convert.ToString(Convert.ToDecimal(lblTotalSGST.Text) + Convert.ToDecimal(lblSGSTValue1.Text));
                    lblTotalIGST.Text = Convert.ToString(Convert.ToDecimal(lblTotalIGST.Text) + Convert.ToDecimal(lblIGSTValue1.Text));
                }

            }


            txtTotNetAmt.Text = decimal.Round(totAmt, 0).ToString("#,##0.##");



            if (decimal.Round(Convert.ToDecimal(lblTotalCGST.Text) + Convert.ToDecimal(lblTotalSGST.Text) + Convert.ToDecimal(lblTotalIGST.Text), 2) != 0)
            {
                txtTaxAmt.Text = decimal.Round(Convert.ToDecimal(lblTotalCGST.Text) + Convert.ToDecimal(lblTotalSGST.Text) + Convert.ToDecimal(lblTotalIGST.Text), 2).ToString("#,##0.##");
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
        //if (txtTaxValue.Text != "")
        //{
        //    txtTaxAmt.Text = decimal.Round(Convert.ToDecimal(txtTotNetAmt.Text) * (Convert.ToDecimal(txtTaxValue) / 100), 0).ToString("#,##0.##"); ;
        //    //txtTotalPrice.Text =
        //}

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
        if (txtRoundOff.Text != "")
        {
            if (txtTotalPrice.Text != "")
            {

                txtTotNetAmt.Text = "0";
                txtTaxAmt.Text = "0";
                txtTotNetAmt.Text = "0";
                lblTotalCGST.Text = "0";
                lblTotalSGST.Text = "0";
                lblTotalIGST.Text = "0";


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
                    Label lblCGSTValue1 = (Label)row.FindControl("lblCGSTValue");
                    Label lblSGSTValue1 = (Label)row.FindControl("lblSGSTValue");
                    Label lblIGSTValue1 = (Label)row.FindControl("lblIGSTValue");

                    Label lblItemId = (Label)row.FindControl("lblItemId");
                    Label lblSOQty = (Label)row.FindControl("lblSOQty");
                    Label lblbilledQty = (Label)row.FindControl("lblBilledQty");//txtbillQty
                    TextBox txtbillQty = (TextBox)row.FindControl("txtbillQty");
                    Label lblNetPrice = (Label)row.FindControl("lblNetPrice");

                    Label lblNetAmountPerUnit = (Label)row.FindControl("lblNetAmountPerUnit");
                    Label lblNetAmount = (Label)row.FindControl("lblNetAmount");
                    Label lblCGSTValue = (Label)row.FindControl("lblCGSTValue");
                    Label lblSGSTValue = (Label)row.FindControl("lblSGSTValue");
                    Label lblIGSTValue = (Label)row.FindControl("lblIGSTValue");

                    Label lblCGST = (Label)row.FindControl("lblCGST");
                    Label lblSGST = (Label)row.FindControl("lblSGST");
                    Label lblIGST = (Label)row.FindControl("lblIGST");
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

                        lblCGSTValue.Text = decimal.Round(Convert.ToDecimal(lblNetAmount.Text) * (Convert.ToDecimal(lblCGST.Text) / 100), 2).ToString("#,##0.##");
                        lblSGSTValue.Text = decimal.Round(Convert.ToDecimal(lblNetAmount.Text) * (Convert.ToDecimal(lblSGST.Text) / 100), 2).ToString("#,##0.##");
                        lblIGSTValue.Text = decimal.Round(Convert.ToDecimal(lblNetAmount.Text) * (Convert.ToDecimal(lblIGST.Text) / 100), 2).ToString("#,##0.##");

                        //if (decimal.Round(Convert.ToDecimal(lblTotalCGST.Text) + Convert.ToDecimal(lblTotalSGST.Text) + Convert.ToDecimal(lblTotalIGST.Text), 2) == 0)
                        //{
                        //    txtTaxAmt.Text = decimal.Round(Convert.ToDecimal(lblTotalCGST.Text) + Convert.ToDecimal(lblTotalSGST.Text) + Convert.ToDecimal(lblTotalIGST.Text), 2).ToString("#,##0.##");
                        //    //txtTotalPrice.Text =
                        //}
                        //else
                        //{
                        //    txtTaxAmt.Text = "0";
                        //}


                        //if (txtTaxAmt.Text != "")
                        //{
                        //    txtTotalPrice.Text = decimal.Round(Convert.ToDecimal(txtTaxAmt.Text) + (Convert.ToDecimal(txtTotNetAmt.Text)), 0).ToString("#,##0.##");
                        //}





                        if ((txtQty.Text != "" && txtQty.Text != "0"))
                        {
                            if (lblNetAmount1.Text != "")
                            {
                                totAmt = totAmt + Convert.ToDecimal(lblNetAmount1.Text);
                            }

                            lblTotalCGST.Text = Convert.ToString(Convert.ToDecimal(lblTotalCGST.Text) + Convert.ToDecimal(lblCGSTValue1.Text));
                            lblTotalSGST.Text = Convert.ToString(Convert.ToDecimal(lblTotalSGST.Text) + Convert.ToDecimal(lblSGSTValue1.Text));
                            lblTotalIGST.Text = Convert.ToString(Convert.ToDecimal(lblTotalIGST.Text) + Convert.ToDecimal(lblIGSTValue1.Text));
                        }

                    }


                    txtTotNetAmt.Text = decimal.Round(totAmt, 0).ToString("#,##0.##");



                    if (decimal.Round(Convert.ToDecimal(lblTotalCGST.Text) + Convert.ToDecimal(lblTotalSGST.Text) + Convert.ToDecimal(lblTotalIGST.Text), 2) != 0)
                    {
                        txtTaxAmt.Text = decimal.Round(Convert.ToDecimal(lblTotalCGST.Text) + Convert.ToDecimal(lblTotalSGST.Text) + Convert.ToDecimal(lblTotalIGST.Text), 2).ToString("#,##0.##");
                        //txtTotalPrice.Text =
                    }
                    else
                    {
                        txtTaxAmt.Text = "0";
                    }

                    txtTotalPrice.Text = decimal.Round(Convert.ToDecimal(txtTaxAmt.Text) + (Convert.ToDecimal(totAmt)), 0).ToString("#,##0.##");

                }
                txtTotalPrice.Text = (Decimal.Round(Convert.ToDecimal(txtTotalPrice.Text) - Convert.ToDecimal(txtRoundOff.Text), 0)).ToString("#,##0.##");

            }
            //txtTotalPrice.Text = (Decimal.Round(Convert.ToDecimal(txtTotalPrice.Text) - Convert.ToDecimal(txtRoundOff.Text), 0)).ToString("#,##0.##");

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
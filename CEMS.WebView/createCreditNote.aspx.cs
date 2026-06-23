using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using System.Data.SqlClient;
using CEMS.WebView.ExtensionMethod;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using CEMS.WebView.UserControls;
using System.Net.Mail;
using System.Net;
using CEMS.DataAccess;
namespace CEMS.WebView
{

    public partial class createCreditNote : System.Web.UI.Page
    {
        int Customerid;
        CreditNoteDTO creditnotedto = new CreditNoteDTO();
        ICreditNotePresenter creditnotePresenter = (new Resolver()).ResolverCreditNotePresenter();
        QuickSaleDataAcess QSDataAccess = new QuickSaleDataAcess();
        SalesOrderDTO siDTO = new SalesOrderDTO();
        CreditNoteDataAccess cnda = new CreditNoteDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {

                hfUserID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                txtUser.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];

                SetData();
                FillGrid();
            }
        }

        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Credit Memo";
            //(this.Master as CEMS_Revamp).SetPageName("Credit Note");
            FillCrDrSearch("");
            FillddlTransationType();
            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
        }


        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetCustname(string prefixText)
        //{
        //    //DataSet dsDetails = new DataSet();
        //    //SqlParameter[] parameter = new SqlParameter[2];

        //    //parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    //parameter[1] = new SqlParameter("@CompanyName", null);

        //    //dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_SearchCustomer_Web", parameter);
        //    DataSet dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchCustomer_Web");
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

        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetSoNo(string prefixText)
        //{
        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[2];

        //    parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    parameter[1] = new SqlParameter("@SoNo", null);

        //    dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_SearchSoNo_Web", parameter);
        //    List<string> sono = new List<string>();
        //    string cName;

        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {

        //        cName = row["SalesOrderID"].ToString();

        //        sono.Add(cName);

        //    }

        //    return sono;
        //}
        protected void btnMakeCredit_Click(object sender, EventArgs e)
        {

            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            if (UID != "")
            {
                DataSet dsDN = QSDataAccess.GetDealerName(UID);
                if (dsDN.Tables[0].Rows.Count > 0 && dsDN.Tables[0] != null)
                {
                    Session["DN"] = dsDN.Tables[0].Rows[0]["DealerName"].ToString();
                }
                else
                {
                    Session["DN"] = null;
                }
            }
            //if (btnMakeCredit.Text == "GO")
            //{
            //    //CreditNoteManager obj = new CreditNoteManager();
            //    creditnotedto.CustomerName = txtCustomerName.Text;
            //    creditnotedto.hfUserID = hfUserID.Value;
            //    creditnotedto.Date = txtDate.Text;
            //    creditnotedto.Reference = ddlReference.SelectedValue.ToString();
            //    creditnotedto.Number = txtNo.Text;
            //    creditnotedto.CreditAmt = txtCreditAmt.Text;
            //    bool result = creditnotePresenter.InsertCreditNote(creditnotedto);//txtCustomerName.Text, hfUserID.Value, txtDate.Text, ddlReference.SelectedValue.ToString(), txtNo.Text, txtCreditAmt.Text
            //    if (result == true)
            //    {
            //        //ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Record Inserted Successfully');", true);
            //        //DBConnection.Show("Credit Note Inserted Successfully");
            //        ShowSuccessToast("Credit Note Inserted Successfully");
            //        txtCustomerName.Text = "";
            //        txtDate.Text = "";
            //        ddlReference.SelectedIndex = 0;
            //        txtNo.Text = "";
            //        txtCreditAmt.Text = "";
            //        upRM.Update();
            //    }

            //    else
            //    {
            //        ShowUnSuccessTost("Oops some error occured");
            //        upRM.Update();
            //    }
            //}

            Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            creditnotedto.CreditDate = txtPOCreation.Text;


            if (ddlTransactionType.SelectedValue == "1")
            {
                creditnotedto.CustomerID = "1";
            }
            else
            {
                creditnotedto.CustomerID = Session["customerID"].ToString();
            }

            creditnotedto.CustomerName = txtCustomerName.Text;
            creditnotedto.billno = txtBillNo.Text;
            //creditnotedto.TransactionType = ddlTransactionType.SelectedValue.ToString();
            creditnotedto.TransactionType = ddlTransactionType.SelectedValue;
            // creditnotedto.Id = Session["Id"].ToString();
            // creditnotedto.SoNo = txtSoNo.Text;
            creditnotedto.CreditAmount = txtTotalPrice.Text.Replace(",", "");
            creditnotedto.DealerID = Session["DealerID"].ToString();
            creditnotedto.Comments = txtComments.Text;
            creditnotedto.CGSTValueQty = lblTotalCGST.Text;
            creditnotedto.SGSTValueQty = lblTotalSGST.Text;
            creditnotedto.IGSTValueQty = lblTotalIGST.Text;

            DataSet ds = creditnotePresenter.InsertCreditNote(creditnotedto);//txtCustomerName.Text, hfUserID.Value, txtDate.Text, ddlReference.SelectedValue.ToString(), txtNo.Text, txtCreditAmt.Text
            if (ds != null)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataSet result = new DataSet();
                    string CreditNoteNo = ds.Tables[0].Rows[0]["CreditNoteNo"].ToString();
                    Session["CreditNoteNo"] = CreditNoteNo.ToString();
                    string CreditNoteID = ds.Tables[0].Rows[0]["CreditNoteID"].ToString();
                    //skfjhskfhkf
                    creditnotedto.CreditNoteID = CreditNoteID;
                    foreach (GridViewRow row in gvSOItemsGrid.Rows)
                    {
                        TextBox txtQty = (TextBox)row.FindControl("txtbillQty");
                        Label lblNetAmount = (Label)row.FindControl("lblNetAmount");//lblNetAmount
                        Label lblitemid = (Label)row.FindControl("lblItemId");//row.Cells[0].FindControl("ItemId").ToString();
                        Label lblNetPrice = (Label)row.FindControl("lblNetPrice");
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

                        creditnotedto.BilledQty = lblbilledQty.Text;
                        creditnotedto.itemid = lblitemid.Text;
                        creditnotedto.CreditNoteQty = txtQty.Text;

                        creditnotedto.UOMID = "1";
                        creditnotedto.ItemNetPrice = lblNetAmountPerUnit.Text;
                        creditnotedto.ItemNetAmount = lblNetAmount.Text;

                        creditnotedto.ManufacturersTotalDiscount = Convert.ToString(Convert.ToDecimal(txtQty.Text) * Convert.ToDecimal(lblMFPLDiscAmt.Text));
                        creditnotedto.DealerDiscountAmount = lblDealersDiscAmt.Text;
                        creditnotedto.TotalDiscount = Convert.ToString(Convert.ToDecimal(creditnotedto.ManufacturersTotalDiscount) + Convert.ToDecimal(creditnotedto.DealerDiscountAmount));

                        creditnotedto.CGST = lblCGST.Text;
                        creditnotedto.SGST = lblSGST.Text;
                        creditnotedto.IGST = lblIGST.Text;
                        //siDTO.UGST = Convert.ToDecimal(lblUGST.Text);

                        creditnotedto.CGSTValueQty = lblCGSTValue.Text;
                        creditnotedto.SGSTValueQty = lblSGSTValue.Text;
                        creditnotedto.IGSTValueQty = lblIGSTValue.Text;
                        //siDTO.CGSTValueQty = Convert.ToDecimal(lblCGSTValue.Text);

                        result = cnda.CrediteNoteItems(creditnotedto);

                    }


                    ////////////////////////fbsfguasfguiwegfuiewgui
                    txtCustomerName.Text = "";
                    txtDate.Text = "";

                    txtSoNo.Text = "";
                    //txtCreditAmt.Text = "";
                    txtBillNo.Text = "";
                    txtSoNo.Text = "";
                    ddlTransactionType.SelectedIndex = 0;
                    //txtComments.Text = "";
                    FillGrid();
                    DownLoadPDF(CreditNoteID);

                    uscMsgBox1.AddMessage("Transaction Created Successfully and your Credit Note No is: " + CreditNoteNo + "!!!", uscMsgBox.enmMessageType.Success);
                }
            }
            else
            {
                uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            String DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            Session["SOBilling"] = txtBillNo.Text;
            FillGridSalesBillingView(Convert.ToInt32(txtBillNo.Text), DealerId);

        }

        private void FillGridSalesBillingView(int billId, string DealerID)
        {

            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@BillId", "");
            parameter[1] = new SqlParameter("@DealerID", DealerID);
            parameter[2] = new SqlParameter("@InvoiceNo", billId);
            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "Proc_ViewSalesOrderBill", parameter);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvSOItemsGrid.DataSource = ds.Tables[0];
                gvSOItemsGrid.DataBind();
                txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
                Session["customerID"] = ds.Tables[0].Rows[0]["CustomerId"].ToString();
            }
            else
            {
                gvSOItemsGrid.DataSource = null;
                gvSOItemsGrid.DataBind();
                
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
                Label lblSalesOrderItemStatus = (Label)e.Row.FindControl("lblSalesOrderItemStatus");
                //if (lblSOQty.Text == lblBilledQty.Text)
                //{
                //    txtbillQty.Enabled = false;

                //}

                //else
                //{
                //    txtbillQty.Enabled = true;

                //}
                //if (lblSalesOrderItemStatus.Text == "4")
                //{
                //    txtbillQty.Enabled = false;
                //}



            }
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

            if ((Convert.ToDecimal(lblbilledQty.Text) >= Convert.ToDecimal(txtbillQty.Text)))
            {
                lblNetAmount.Text = (Decimal.Round(Convert.ToDecimal(txtbillQty.Text) * Convert.ToDecimal(lblNetAmountPerUnit.Text), 0)).ToString("#,##0.##");



                //if (txtTaxValue.Text != "")
                //{
                //   txtTaxAmt.Text = decimal.Round(Convert.ToDecimal(txtTotNetAmt.Text) * (Convert.ToDecimal(txtTaxValue.Text) / 100), 0).ToString("#,##0.##");
                //    //txtTotalPrice.Text =
                //}

                //if (txtTaxAmt.Text != "")
                //{
                //    txtTotalPrice.Text = decimal.Round(Convert.ToDecimal(txtTaxAmt.Text) + (Convert.ToDecimal(txtTotNetAmt.Text)), 0).ToString("#,##0.##");
                //}


                lblCGSTValue.Text = decimal.Round(Convert.ToDecimal(lblNetAmount.Text) * (Convert.ToDecimal(lblCGST.Text) / 100), 2).ToString("#,##0.##");
                lblSGSTValue.Text = decimal.Round(Convert.ToDecimal(lblNetAmount.Text) * (Convert.ToDecimal(lblSGST.Text) / 100), 2).ToString("#,##0.##");
                lblIGSTValue.Text = decimal.Round(Convert.ToDecimal(lblNetAmount.Text) * (Convert.ToDecimal(lblIGST.Text) / 100), 2).ToString("#,##0.##");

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




                txtTaxAmt.Text = decimal.Round(Convert.ToDecimal(lblTotalCGST.Text) + Convert.ToDecimal(lblTotalSGST.Text) + Convert.ToDecimal(lblTotalIGST.Text), 0).ToString("#,##0.##");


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

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            //string sp_name = "Proc_CEMSRevamp_GetDeliveryNo";
            //SqlParameter[] param = new SqlParameter[1];
            //param[0] = new SqlParameter("@CustomerName", txtCustomerName.Text);
            try
            {
                string CustId = hfcustomerID.Value;
                ds = new DataSet();
                creditnotedto.CustomerName = txtCustomerName.Text;
                creditnotedto.CustomerID = CustId;
                creditnotedto.DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                ds = creditnotePresenter.GetCustomerID(creditnotedto);
                Session["customerID"] = ds.Tables[0].Rows[0]["CustomerId"].ToString();
            }
            catch (Exception ex)
            {
                uscMsgBox1.AddMessage("This is not a valid customer!!!", uscMsgBox.enmMessageType.Attention);
                txtCustomerName.Text = "";
            }
        }

        //protected void ddlBillNo_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DataSet ds = new DataSet();
        //    //creditnotedto.CustomerName = ddlCust_VenName.SelectedItem.Text;
        //    creditnotedto.billno = ddlBillNo.SelectedItem.Text;
        //    //ds = creditnotePresenter.GetDeliveryNo(creditnotedto);
        //    ds = creditnotePresenter.Getsalesorderno(creditnotedto);
        //    try
        //    {
        //        //  ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);
        //        if (ds.Tables[0].Rows.Count > 0)
        //        {

        //            txtSoNo.Text = ds.Tables[0].Rows[0]["SONumber"].ToString();
        //           
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}

        protected void ddlDeliNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            //string sp_name = "Proc_CEMSRevamp_GetSoNo";
            //SqlParameter[] param = new SqlParameter[1];
            //param[0] = new SqlParameter("@DeliveryNo", ddlDeliNo.SelectedValue);
            //creditnotedto.deliveryno = ddlDeliNo.SelectedValue;

        }
        protected void txtPOCreation_Load(object sender, EventArgs e)
        {
            //txtPOCreation.Text = System.DateTime.Now.ToString();
            txtPOCreation.Text = DateTime.Now.ToString("dd MMM yyyy");
        }

        private void FillddlTransationType()
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = creditnotePresenter.GetTranstionType(creditnotedto);
                ddlTransactionType.DataSource = ds1;
                ddlTransactionType.DataValueField = "Id";
                ddlTransactionType.DataTextField = "TransactionType";
                ddlTransactionType.DataBind();
                ddlTransactionType.Items.Insert(0, "Select");

            }
            catch
            {
                ddlTransactionType.DataSource = null;
                ddlTransactionType.DataBind();
            }
        }
        private void FillGrid()
        {
            var DealerID = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
            creditnotedto.DealerID = DealerID.ToString();
            //string ProdNo = txtSearchProd.Text;
            DataSet ds1 = new DataSet();

            if (ds1 != null)
            {
                ds1 = creditnotePresenter.GetCreditGrid(creditnotedto);
                gvCreaditNote.DataSource = ds1;
                gvCreaditNote.DataBind();
                gvCreaditNote.UseAccessibleHeader = true;
                //gvCreaditNote.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvCreaditNote.DataSource = null;
                gvCreaditNote.DataBind();
            }
        }

        private void FillCrDrSearch(string SearchType)
        {

            //DataSet ds = creditnotePresenter.GetSearchCrDr(creditnotedto);
            //if (Common.IsValidDataSet(ds))
            //{
            //    ddlCust_VenName.DataSource = ds;
            //    ddlCust_VenName.DataTextField = "CustomerName";
            //    ddlCust_VenName.DataValueField = "CustomerId";
            //    ddlCust_VenName.DataBind();
            //}

            ////else if (Common.IsValidDataSet(ds))
            ////{
            ////    ddlCust_VenName.DataSource = ds;
            ////    ddlCust_VenName.DataTextField = "VendorName";
            ////    ddlCust_VenName.DataValueField = "VendorID";
            ////    ddlCust_VenName.DataBind();
            ////}
            //else
            //{
            //    ddlCust_VenName.DataSource = null;
            //    ddlCust_VenName.DataBind();
            //}
            //ddlCust_VenName.Items.Insert(0,"Select");
        }

        protected void ddlTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (ddlTransactionType.SelectedValue == "1")
            {
                txtCustomerName.Text = "MFPL";
                txtCustomerName.Enabled = false;
            }
            else
            {
                txtCustomerName.Text = "";
                txtCustomerName.Enabled = true;
            }
        }

        private void DownLoadPDF(string id)
        {
            DateTime PDFGenerateDate = DateTime.Now;
            DateTime Dt = DateTime.Parse(PDFGenerateDate.ToString());
            string PDFGeneratedDate = Dt.ToString("dd MMM yyyy hh-mm-ss tt");
            Document itextDoc = new Document(PageSize.A4, 60, 20, 20, 60);
            string FileName = "Credit Memo  " + Session["CreditNoteNo"].ToString() + " " + PDFGeneratedDate + ".pdf";
            //PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, Response.OutputStream);
            string urlPath = Common.GetBaseURL() + "/CreditNoteViewPdf.aspx?id=" + id;
            PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, new FileStream(Server.MapPath("PDF\\Credit Memo") + "\\" + FileName, FileMode.Create));
            pdfDoc.PageEvent = new PDFFooter();
            System.Net.WebClient webClient = new System.Net.WebClient();
            //passing url of local web page to read its html content
            //Stream responseData = webClient.OpenRead("http://dev4.copia21.com/CreditNoteViewPdf.aspx?id=" + id);
            Stream responseData = webClient.OpenRead(urlPath);
            // Stream responseData = webClient.OpenRead("http://localhost:2525/CreditNoteViewPdf.aspx?id=" + id);
            //converting stream into stream reader object
            StreamReader inputstream = new StreamReader(responseData);
            //If you want to read text from other source like plain text file or user input, ignore all above lines
            StringWriter sw = new StringWriter();
            HtmlTextWriter writer = new HtmlTextWriter(sw);
            writer.Write(inputstream.ReadToEnd());
            StringReader sr = new StringReader(sw.ToString());


            //Parse into IElement

            List<IElement> elements = HTMLWorker.ParseToList(sr, null);
            //Open the Document
            itextDoc.Open();
            //loop through all elements
            foreach (IElement el in elements)
            {
                //add individual element to Document
                itextDoc.Add(el);
            }
            //Close the document
            itextDoc.Close();
            //set the Response object
            //Response.ContentType = "application/pdf";
            //Response.AddHeader("content-disposition", "attachment;filename=AccountNote.pdf");
            //Response.End();        
            responseData.Close();

            SmtpClient smtp = new SmtpClient();
            MailMessage message = new MailMessage();
            //if (id != "")
            //{
            //    //message.Attachments.Add(new Attachment(@"C:\Users\abc\Downloads\Invoice 24 Aug 2016 06-13-26 PM.pdf"));
            //    message.Attachments.Add(new Attachment(Server.MapPath("PDF\\Credit Memo") + "\\" + FileName));
            //    smtp.Credentials = new NetworkCredential("cds@morde.in", "Mfpl@1234");
            //    smtp.Port = 25;
            //    smtp.Host = "smtpauth.morde.in";
            //    smtp.EnableSsl = false;
            //    message.IsBodyHtml = true;
            //    message.From = new MailAddress("cds@morde.in");
            //    //message.To.Add("pareshpanchal412@gmail.com,atul.p@copiacs.com,mangesh@copia,mangesh@copiacs.com");
            //    message.To.Add("pareshpanchal412@gmail.com");
            //    message.Subject = "Your Document No #  " + Session["CreditNoteNo"].ToString() + " from Morde Foods Pvt. Ltd.";
            //    //message.Body = "<div style=\"font: 15px Calibri, arial;\">";
            //    message.Body = "<table width=100%>";
            //    message.Body += "<tr><td><p>Dear Customer,</p></td></tr>";
            //    message.Body += "<tr><td>Thank you for your business with us.</td></tr>";
            //    message.Body += "<tr><td>Please find attached document for your business with " + Session["DN"].ToString() + ".</td></tr>";
            //    message.Body += "<tr><td><p></p></td></tr>";
            //    message.Body += "<tr><td>Document Name: Credit Memo.</td></tr>";
            //    message.Body += "<tr><td>Document Number: <b>" + Session["CreditNoteNo"].ToString() + "</b>.</td></tr>";
            //    message.Body += "<tr><td><p><p/></td></tr>";
            //    message.Body += "<tr><td><b>Note: </b> This is electronically generated email and is not monitored. Please do not reply to this email.</td></tr>";
            //    message.Body += "<tr><td>For any further business or enquiries about the transaction, please contact your dealer.</td></tr>";
            //    message.Body += "</table></div>";
            //    smtp.Send(message);
            //}
        }
        protected void lnkGenenratePDF_Click(object sender, EventArgs e)
        {
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            var id = gvCreaditNote.DataKeys[grdvw.RowIndex].Value.ToString();
            DownLoadPDF(id);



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

        protected void gvCreaditNote_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            CreditNoteDataAccess CreditDataAccess = new CreditNoteDataAccess();
            if (e.CommandName == "cmdView")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                Label lblCreditNoteID = (Label)gvCreaditNote.Rows[RowIndex].FindControl("lblCreditNoteID");
                try
                {
                    DataSet ds = CreditDataAccess.GetCreditViewTransaction(Convert.ToInt32(lblCreditNoteID.Text));
                    //txtComments.Text = ds.Tables[0].Rows[0]["Comments"].ToString();
                    txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
                    //txtCreditAmt.Text = ds.Tables[0].Rows[0]["Amount"].ToString();
                    txtBillNo.Text = ds.Tables[0].Rows[0]["BillNo"].ToString();
                    ddlTransactionType.SelectedItem.Text = ds.Tables[0].Rows[0]["TransactionType"].ToString();

                    //txtComments.Enabled = false;
                    txtCustomerName.Enabled = false;
                    //txtCreditAmt.Enabled = false;
                    txtDate.Enabled = false;
                    ddlTransactionType.Enabled = false;
                    txtBillNo.Enabled = false;
                    btnSubmit.Visible = false;
                }

                catch
                {
                    throw;
                }
            }
        }
    }
}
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
using CEMS.WebView.Model;
using CEMS.WebView.ExtensionMethod;
using System.Web.Services;
using CEMS.DataAccess;
using System.Data.SqlClient;
using DataAccess;
using CEMS.WebView.UserControls;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Net.Mail;
using System.Net;

namespace CEMS.WebView
{
    public partial class QuickSale : System.Web.UI.Page
    {
        QuickSaleDataAcess QSDataAccess = new QuickSaleDataAcess();
        SalesOrderViewModel sessionModel = new SalesOrderViewModel();
        SalesOrderBillingDataAccess SOBillingDataAccess = new SalesOrderBillingDataAccess();
        ISalesOrderBillingPresenter SalesOrderBillingPresenter = (new Resolver()).ResolveSalesOrderBillingPresenter();
        SalesOrderCreationDataAccess SODA = new SalesOrderCreationDataAccess();
        SalesOrderDTO SODTO = new SalesOrderDTO();
        PurchaseOrderDataAccess PODA = new PurchaseOrderDataAccess();

        decimal cst, gst, salestax, vat;
        decimal discAmt;
        // static public string ItemId;
        DataTable dtPart = new DataTable();
        DataTable dtTaxDetails = new DataTable();
        DataTable dtTax = new DataTable();

        public string DStateID;
        protected void Page_Load(object sender, EventArgs e)
        {


            if (!IsPostBack)
            {
                string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                DataSet ds1 = PODA.CheckOldPriceActivated(DealerId);
                if (Common.IsValidDataSet(ds1))
                {
                    if (ds1.Tables[0].Rows[0]["IsPOatOldPrice"].ToString() == "True")
                    {
                        DivPriceType.Visible = true;
                    }
                    else
                    {
                        DivPriceType.Visible = false;
                    }
                }
                else
                {
                    DivPriceType.Visible = false;
                }
                Session.Remove("SalesOrder");
                Session["DealerStateId"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                SetData();
                if (Request.QueryString["SOnumber"] != null)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bill No. " + Request.QueryString["SOnumber"].ToString() + "Created Successfully')", true);
                    uscMsgBox1.AddMessage("Bill No. " + Request.QueryString["SOnumber"].ToString() + "Created Successfully", uscMsgBox.enmMessageType.Success);
                }

                GetObjectTypeId("QuickSale.aspx");
                btnSubmit.Visible = false;
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Quick Sale";
                txtRoundOff.Text = "0";
                //txtPaymentTermsDays.Attributes.Add("OnChange", "javascript:return DoPostBack()");
                if (txtPaymentTermsDays.Text != "")
                {
                    DateTime DueDate = Convert.ToDateTime(txtDeliveryDate.Text);
                    Int64 AddDay = Convert.ToInt64(txtPaymentTermsDays.Text);
                    DueDate.AddDays(AddDay);
                    DateTime end = DueDate;
                    DateTime Finaldate = end.AddDays(Convert.ToInt32(txtPaymentTermsDays.Text));
                    txtDueDate.Text = Finaldate.ToString("dd MMM yyyy");
                }
                txtDealersDiscount.Enabled = false;


                if (Request.QueryString["SOID"] != null && Request.QueryString["CommandType"] == "View")
                {

                    ViewQuickSales(Convert.ToInt32(Request.QueryString["SOID"]));
                    btnSubmit.Visible = false;
                }
            }
        }
        private void BindItemGrid(SalesOrderViewModel model)
        {
            rptMyCart.DataSource = model.SalesOrderNew;
            rptMyCart.DataBind();
        }
        private void fillShiptoDetails()
        {
            DataSet dsDetails = new DataSet();
            String CommandString = "proc_MFPL_GetShipToDetails";
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@ShipToId", ddlShipTo.SelectedValue.ToString());
            try
            {
                dsDetails = DBConnection.ExecuteDataSetSPDB(CommandString, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                txtShipAddress.Text = dt.Rows[0]["Address1"].ToString();

                Session["ShipTOID"] = dt.Rows[0]["shiptoid"].ToString();

            }

        }

        private void ViewQuickSales(int sOID)
        {
            divHide.Visible = false;
            txtCustName.Enabled = false;
            txtShipToCustomer.Enabled = false;
            txtAddress.Enabled = false;
            txtShipAddress.Enabled = false;
           //Commented FOR GST
            // ddlTaxType.Enabled = false;
            txtDeliveryDate.Enabled = false;
            txtBillNo.Enabled = false;
            txtBillDate.Enabled = false;
            txtDueDate.Enabled = false;
            //Commented FOR GST
            //ddlTaxType.Enabled = false;
            //txtTaxValue.Enabled = false;
            txtPaymentTermsDays.Enabled = false;
            ddlWarehouse.Enabled = false;
            txtSODate.Enabled = false;
            ddlSOType.Enabled = false;

            QuickSaleDataAcess QuickSalesdataaccess = new QuickSaleDataAcess();
            DataSet ds2 = new DataSet();
            Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            int SONumber = sOID;
            SalesOrderViewModel viewModel = new SalesOrderViewModel();
            viewModel.SalesOrderNew = QuickSalesdataaccess.ViewQuickSales(SONumber);
            Session["SalesOrder"] = viewModel;
            BindItemGrid(viewModel);
            SetData();
            var result = viewModel.SalesOrderNew.Where(model => model.SalesOrdrNo == sOID.ToString()).FirstOrDefault();
            txtCustName.Text = result.CustomerName;
            Session["CustomerID"] = result.CustomerId;
            ddlSOType.SelectedValue = Convert.ToString(result.SalesType);
            txtPaymentTermsDays.Text = result.paymenttermid;
            //Commented FOR GST
            // ddlTaxType.SelectedValue = result.TaxType;
            txtShipToCustomer.Text = result.ShipToCustomer;
            txtShipAddress.Text = result.ShipToaddress;
            lblBalance.Text = result.ARBalance.ToString("#,##0.##");
            txtDeliveryDate.Text = Convert.ToDateTime(result.DeliveryDate).ToString("dd MMM yyyy");


            if (result.CashSale == true)
            {
                chkCashSale.Checked = true;
            }
            else
            {
                chkCashSale.Checked = false;
            }
            DataSet ds = SODA.GetShipToData(Session["CustomerID"].ToString());

            if (ds.Tables[0].Rows.Count > 0)
            {
                try
                {
                    ddlShipTo.DataSource = ds.Tables[0];
                    ddlShipTo.DataTextField = "ShipToName";
                    ddlShipTo.DataValueField = "ShipTOID";
                    ddlShipTo.DataBind();
                    if (Session["ShipTOID"] != null)
                    {
                        ddlShipTo.SelectedValue = result.ShipToID.ToString();
                    }
                    fillShiptoDetails();
                }
                catch
                {

                }
            }

            ds2 = SOBillingDataAccess.GetWareHouseForBilling(Session["DealerID"].ToString());

            if (ds2.Tables[0].Rows.Count > 0)
            {
                ddlWarehouse.DataSource = ds2.Tables[0];
                ddlWarehouse.DataTextField = "WHName";
                ddlWarehouse.DataValueField = "WHID";
                ddlWarehouse.DataBind();
                if (ds2.Tables[0].Rows.Count == 2)
                {
                    ddlWarehouse.SelectedIndex = 1;
                }
            }
            ddlWarehouse.SelectedValue = result.WHID;
            //Commented FOR GST
            //txtTaxValue.Text = Convert.ToString(result.taxvalue);
            txtTaxAmt.Text = result.Taxamt;
            txtSODate.Text = Convert.ToDateTime(result.CreationDate).ToString("dd MMM yyyy");
            ManageCartTotal(viewModel, "ADD");
            btnSubmit.Visible = true;

        }

        private void GetObjectTypeId(string ObjectType)
        {
            int ObjectTypeId = QSDataAccess.GetObjectType(ObjectType);
            Session["ObjectTtype"] = ObjectTypeId;
        }



        private void SetData()
        {

            AutoCompleteExtenderDescription.ContextKey = Session["DealerID"].ToString();
            autoCustomerName.ContextKey = Session["DealerID"].ToString();
            autoCompleteShipToCust.ContextKey = Session["DealerID"].ToString();

            FillDropDown();
            fillUOM();

            ddlSOType.SelectedValue = "0";
            txtSODate.Text = DateTime.Now.ToString("dd MMM yyyy");
            txtDeliveryDate.Text = DateTime.Now.ToString("dd MMM yyyy");
            txtDeliveryDate.Enabled = false;

        }

        private void ManageSession(SalesOrderDTO salesorderDTO)
        {

            List<SalesOrderDTO> list = new List<SalesOrderDTO>();
            List<SalesOrderDTONew> listNew = new List<SalesOrderDTONew>();
            SalesOrderDTO poDto = new SalesOrderDTO();
            int ItemNo = 0;

            if (Session["ItemNo"] != null)
            {
                ItemNo = Convert.ToInt32(Session["ItemNo"].ToString());
            }
            var itemId = Convert.ToInt32(hdnItemId.Value);
            var itemCode = txtSearchProd.Text.ToUpper().Trim();
            try
            {

                if (Session["SalesOrder"] == null)
                {
                    sessionModel.SalesOrder = new List<SalesOrderDTO>();

                    //value set
                    sessionModel.SalesOrderNew = new List<SalesOrderDTONew>();
                    SalesOrderDTONew obj = new SalesOrderDTONew();

                    obj.Description = txtDiscription.Text;
                    obj.ItemCode = txtSearchProd.Text;
                    obj.MRPVAlue = salesorderDTO.MRPVAlue;
                    obj.UOM = ddlUOM.SelectedItem.Text;
                    obj.UOMID = ddlUOM.SelectedValue;
                    obj.ItemPrice = salesorderDTO.MRPVAlue;
                    obj.itemprice = salesorderDTO.itemprice;
                    obj.DealerSellingPrice = salesorderDTO.DealerSellingPrice;
                    
                    obj.Quantity = txtQty.Text;
                    obj.ModelID = Session["ItemId"].ToString();
                    obj.index = 1;
                    obj.ItemNo = 1 * 10;
                    Session["ItemNo"] = obj.ItemNo;


                    //popup item price
                    obj.SalesOrdrNo = "0";
                    obj.SOItemID = 0;
                    obj.MRP = salesorderDTO.MRP;
                    obj.DealersLandedPrice = Convert.ToString(salesorderDTO.DLP);
                    obj.Basicprice = salesorderDTO.Basicprice;
                    obj.AddedFromUI = true;
                    obj.IsActive = true;
                    obj.DiscountValuePercent = salesorderDTO.DiscountValuePercent;

                    obj.DiscountvalueINR = salesorderDTO.DiscountvalueINR;

                    obj.LocalVat = salesorderDTO.LocalVat;

                    obj.E1Commission = salesorderDTO.E1Commission;
                    obj.E1CommissionPer = salesorderDTO.E1CommissionPer;
                    obj.E1CommissionPerQty = salesorderDTO.E1CommissionPerQty;

                    obj.BPAD = Convert.ToDecimal(txtDSalesPrice.Text);
                    obj.CSTPerc = salesorderDTO.CSTPerc;
                    obj.CST = salesorderDTO.CST;
                    obj.CSTPercQty = salesorderDTO.CSTPercQty;

                    obj.DealerID = salesorderDTO.DealerID;
                    obj.DiscountType = salesorderDTO.DiscountType;
                    obj.DiscountValue = salesorderDTO.DiscountValue;
                    obj.Dealerdisctype = salesorderDTO.Dealerdisctype;
                    obj.DealerDiscValue = salesorderDTO.DealerDiscValue;
                    obj.TotalDiscount = salesorderDTO.TotalDiscount;
                    obj.DealerDiscountAmount = salesorderDTO.DealerDiscountAmount;
                    obj.DiscountAmount = salesorderDTO.DiscountAmount;
                    obj.MFPLDiscId = salesorderDTO.MFPLDiscId;
                    //////////Excise Duty////////////////

                    obj.Abatement = salesorderDTO.Abatement;
                    obj.AbatementMRP = salesorderDTO.AbatementMRP;
                    obj.AbatementPercent = salesorderDTO.AbatementPercent;
                    obj.Freight = salesorderDTO.Freight;
                    obj.ExciseDuty = salesorderDTO.ExciseDuty;
                    ////////////////Excise Duty Ends///////////////
                    obj.CGST = salesorderDTO.CGST;
                    obj.SGST = salesorderDTO.SGST;
                    obj.IGST = salesorderDTO.IGST;
                    obj.UGST = salesorderDTO.UGST;

                    obj.CGSTQty = salesorderDTO.CGSTQty;
                    obj.SGSTQty = salesorderDTO.SGSTQty;
                    obj.IGSTQty = salesorderDTO.IGSTQty;
                    obj.UGSTQty = salesorderDTO.UGSTQty;

                    obj.CGSTValue = salesorderDTO.CGSTValue;
                    obj.SGSTValue = salesorderDTO.SGSTValue;
                    obj.IGSTValue = salesorderDTO.IGSTValue;
                    obj.UGSTValue = salesorderDTO.UGSTValue;

                    obj.CGSTValueQty = salesorderDTO.CGSTValueQty;
                    obj.SGSTValueQty = salesorderDTO.SGSTValueQty;
                    obj.IGSTValueQty = salesorderDTO.IGSTValueQty;

                    //insert into session
                    listNew.Add(obj);
                    sessionModel.SalesOrder = list;
                    sessionModel.SalesOrderNew = listNew;
                    Session["SalesOrder"] = sessionModel;

                }
                else
                {
                    //cast
                    sessionModel = (SalesOrderViewModel)Session["SalesOrder"];
                    //value set    

                    if (IsItemExistInSession(sessionModel, itemId, ItemNo))
                    {

                       
                        var obj = sessionModel.SalesOrderNew.SingleOrDefault(model => model.ItemNo == ItemNo);
                        obj.Description = txtDiscription.Text;
                        obj.ItemCode = txtSearchProd.Text;
                        obj.UOM = ddlUOM.SelectedItem.Text;
                        obj.UOMID = ddlUOM.SelectedValue;
                        obj.Description = txtDiscription.Text;
                        obj.ItemCode = txtSearchProd.Text;
                        obj.DealerSellingPrice = salesorderDTO.DealerSellingPrice;
                      

                        obj.itemprice = salesorderDTO.itemprice;
                        obj.ItemPrice = salesorderDTO.MRPVAlue;

                        obj.Quantity = txtQty.Text;
                        obj.ModelID = Session["ItemId"].ToString();
                        obj.Basicprice = salesorderDTO.Basicprice;
                        txtSalesPrice.Text = obj.Basicprice.ToString("#,##0.##");

                        //item price 
                        obj.DealersLandedPrice = Convert.ToString(salesorderDTO.DLP);
                        obj.E1Commission = salesorderDTO.E1Commission;
                        obj.E1CommissionPer = salesorderDTO.E1CommissionPer;
                        obj.E1CommissionPerQty = salesorderDTO.E1CommissionPerQty;

                        obj.SalesOrdrNo = "0";
                        obj.SOItemID = 0;
                        obj.MRP = obj.MRP;

                        obj.Basicprice = obj.Basicprice;
                        if (obj.AddedFromUI == true)
                        {
                            obj.SalesOrdrNo = "0";
                            obj.SOItemID = 0;
                            obj.IsActive = true;
                        }
                        obj.LocalVat = salesorderDTO.LocalVat;

                        //obj.BPAD = salesorderDTO.BPAD;
                        obj.BPAD = Convert.ToDecimal(txtDSalesPrice.Text);
                        obj.CSTPerc = salesorderDTO.CSTPerc;
                        obj.CST = salesorderDTO.CST;
                        obj.CSTPercQty = salesorderDTO.CSTPercQty;

                        obj.DealerID = salesorderDTO.DealerID;

                        obj.DiscountType = salesorderDTO.DiscountType;
                        obj.DiscountValue = salesorderDTO.DiscountValue;
                        obj.Dealerdisctype = salesorderDTO.Dealerdisctype;
                        obj.DealerDiscValue = salesorderDTO.DealerDiscValue;
                        obj.TotalDiscount = salesorderDTO.TotalDiscount;
                        obj.DealerDiscountAmount = salesorderDTO.DealerDiscountAmount;
                        obj.DiscountAmount = salesorderDTO.DiscountAmount;
                        obj.MFPLDiscId = salesorderDTO.MFPLDiscId;
                        //////////Excise Duty////////////////

                        obj.Abatement = salesorderDTO.Abatement;
                        obj.AbatementMRP = salesorderDTO.AbatementMRP;
                        obj.AbatementPercent = salesorderDTO.AbatementPercent;
                        obj.Freight = salesorderDTO.Freight;
                        obj.ExciseDuty = salesorderDTO.ExciseDuty;
                        ////////////////Excise Duty Ends///////////////
                        obj.CGST = salesorderDTO.CGST;
                        obj.SGST = salesorderDTO.SGST;
                        obj.IGST = salesorderDTO.IGST;
                        obj.UGST = salesorderDTO.UGST;

                        obj.CGSTQty = salesorderDTO.CGSTQty;
                        obj.SGSTQty = salesorderDTO.SGSTQty;
                        obj.IGSTQty = salesorderDTO.IGSTQty;
                        obj.UGSTQty = salesorderDTO.UGSTQty;

                        obj.CGSTValue = salesorderDTO.CGSTValue;
                        obj.SGSTValue = salesorderDTO.SGSTValue;
                        obj.IGSTValue = salesorderDTO.IGSTValue;
                        obj.UGSTValue = salesorderDTO.UGSTValue;

                        obj.CGSTValueQty = salesorderDTO.CGSTValueQty;
                        obj.SGSTValueQty = salesorderDTO.SGSTValueQty;
                        obj.IGSTValueQty = salesorderDTO.IGSTValueQty;
                    }
                    else
                    {
                        //add new object into session
                        SalesOrderDTONew obj = new SalesOrderDTONew();
                        obj.Description = txtDiscription.Text;
                        obj.ItemCode = txtSearchProd.Text;
                        obj.UOM = ddlUOM.SelectedItem.Text;
                        obj.UOMID = ddlUOM.SelectedValue;
                        
                        obj.ItemCode = txtSearchProd.Text;
                        obj.DealersLandedPrice = Convert.ToString(salesorderDTO.DLP);
                        obj.DealerSellingPrice = salesorderDTO.DealerSellingPrice;

                        obj.Quantity = txtQty.Text;
                        obj.ModelID = Session["ItemId"].ToString();
                        txtQty.Text = obj.Quantity;
                       
                        obj.ItemPrice = txtItemPrice.Text;
                        obj.itemprice = salesorderDTO.itemprice;
                        obj.ItemPrice = salesorderDTO.MRPVAlue;

                        //item price 

                        obj.SalesOrdrNo = "0";
                        obj.SOItemID = 0;
                        obj.MRP = salesorderDTO.MRP;

                        obj.Basicprice = salesorderDTO.Basicprice;
                        obj.AddedFromUI = true;
                        obj.IsActive = true;
                  

                        obj.LocalVat = salesorderDTO.LocalVat;

                        obj.E1Commission = salesorderDTO.E1Commission;
                        obj.E1CommissionPer = salesorderDTO.E1CommissionPer;
                        obj.E1CommissionPerQty = salesorderDTO.E1CommissionPerQty;

                        obj.CSTPerc = salesorderDTO.CSTPerc;
                        obj.CST = salesorderDTO.CST;
                        obj.CSTPercQty = salesorderDTO.CSTPercQty;

                        obj.DealerID = salesorderDTO.DealerID;
                        // obj.BPAD = salesorderDTO.BPAD;
                        obj.BPAD = Convert.ToDecimal(txtDSalesPrice.Text);
                        obj.DiscountType = salesorderDTO.DiscountType;
                        obj.DiscountValue = salesorderDTO.DiscountValue;
                        obj.Dealerdisctype = salesorderDTO.Dealerdisctype;
                        obj.DealerDiscValue = salesorderDTO.DealerDiscValue;
                        obj.TotalDiscount = salesorderDTO.TotalDiscount;
                        obj.DealerDiscountAmount = salesorderDTO.DealerDiscountAmount;
                        obj.DiscountAmount = salesorderDTO.DiscountAmount;
                        obj.MFPLDiscId = salesorderDTO.MFPLDiscId;
                        //////////Excise Duty////////////////

                        obj.Abatement = salesorderDTO.Abatement;
                        obj.AbatementMRP = salesorderDTO.AbatementMRP;
                        obj.AbatementPercent = salesorderDTO.AbatementPercent;
                        obj.Freight = salesorderDTO.Freight;
                        obj.ExciseDuty = salesorderDTO.ExciseDuty;
                        ////////////////Excise Duty Ends///////////////
                        var cnt = sessionModel.SalesOrderNew.Count;
                        if (sessionModel.SalesOrderNew.Any(model => model.index == cnt))
                        {
                            obj.index = (sessionModel.SalesOrderNew.Count + 1);
                        }
                        else
                        {
                            obj.index = cnt;
                        }

                        obj.ItemNo = obj.index * 10;
                        obj.CGST = salesorderDTO.CGST;
                        obj.SGST = salesorderDTO.SGST;
                        obj.IGST = salesorderDTO.IGST;
                        obj.UGST = salesorderDTO.UGST;

                        obj.CGSTQty = salesorderDTO.CGSTQty;
                        obj.SGSTQty = salesorderDTO.SGSTQty;
                        obj.IGSTQty = salesorderDTO.IGSTQty;
                        obj.UGSTQty = salesorderDTO.UGSTQty;

                        obj.CGSTValue = salesorderDTO.CGSTValue;
                        obj.SGSTValue = salesorderDTO.SGSTValue;
                        obj.IGSTValue = salesorderDTO.IGSTValue;
                        obj.UGSTValue = salesorderDTO.UGSTValue;

                        obj.CGSTValueQty = salesorderDTO.CGSTValueQty;
                        obj.SGSTValueQty = salesorderDTO.SGSTValueQty;
                        obj.IGSTValueQty = salesorderDTO.IGSTValueQty;

                        Session["ItemNo"] = obj.ItemNo;
                        sessionModel.SalesOrderNew.Add(obj);

                        Session["SalesOrder"] = sessionModel;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private bool IsItemExistInSession(SalesOrderViewModel model, int id, int ItemNo)
        {
            return model.SalesOrderNew.Any(m => m.ItemNo == ItemNo);
        }

        private void FillDropDown()
        {
            DataSet ds1 = new DataSet();
            ds1 = QSDataAccess.FillDropdown();


            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlIncoterms.DataSource = ds1.Tables[0];
                ddlIncoterms.DataTextField = "Incoterm";
                ddlIncoterms.DataValueField = "IncoId";
                ddlIncoterms.DataBind();
            }
            if (ds1.Tables[1].Rows.Count > 0)
            {
                //ddlPaymentTerms.DataSource = ds1.Tables[1];
                //ddlPaymentTerms.DataTextField = "PaymentTerm";
                //ddlPaymentTerms.DataValueField = "PTID";
                //ddlPaymentTerms.DataBind();
            }

            if (ds1.Tables[2].Rows.Count > 0)
            {
                ddlMFPLDiscType.DataSource = ds1.Tables[2];
                ddlMFPLDiscType.DataTextField = "DiscType";
                ddlMFPLDiscType.DataValueField = "ID";
                ddlMFPLDiscType.DataBind();
            }

            if (ds1.Tables[2].Rows.Count > 0)
            {
                ddlDealerDiscType.DataSource = ds1.Tables[2];
                ddlDealerDiscType.DataTextField = "DiscType";
                ddlDealerDiscType.DataValueField = "ID";
                ddlDealerDiscType.DataBind();
            }
            if (ds1.Tables[3].Rows.Count > 0)
            {
                ddlSOType.DataSource = ds1.Tables[3];
                ddlSOType.DataTextField = "SOType";
                ddlSOType.DataValueField = "Id";
                ddlSOType.DataBind();
            }
            //Commented FOR GST
            //if (ds1.Tables[4].Rows.Count > 0)
            //{
            //    ddlTaxType.DataSource = ds1.Tables[4];
            //    ddlTaxType.DataTextField = "TaxType";
            //    ddlTaxType.DataValueField = "TaxTypeID";
            //    ddlTaxType.DataBind();
            //}

            if (ds1.Tables[5].Rows.Count > 0)
            {
                ddlRegion.DataSource = ds1.Tables[5];
                ddlRegion.DataValueField = "StateID";
                ddlRegion.DataTextField = "State";
                ddlRegion.DataBind();
            }
            if (ds1.Tables[6].Rows.Count > 0)
            {
                ddlPriceGroup.DataSource = ds1.Tables[6];
                ddlPriceGroup.DataValueField = "PriceGroup";
                ddlPriceGroup.DataTextField = "Description";
                ddlPriceGroup.DataBind();
            }

            DataSet ds2 = new DataSet();

            String DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];


            ds2 = SOBillingDataAccess.GetWareHouseForBilling(DealerId);

            if (ds2.Tables[0].Rows.Count > 0)
            {
                ddlWarehouse.DataSource = ds2.Tables[0];
                ddlWarehouse.DataTextField = "WHName";
                ddlWarehouse.DataValueField = "WHID";
                ddlWarehouse.DataBind();
                if (ds2.Tables[0].Rows.Count == 2)
                {
                    ddlWarehouse.SelectedIndex = 1;
                }
            }
        }

        private int GetSONumber()
        {
            int So;
            DataSet ds = QSDataAccess.GetSalesOrderNumber();

            if (ds.Tables[0].Rows.Count > 0)
            {
                //txtPurchaseOrderNo.Text = Convert.ToString(Convert.ToInt32(txtPurchaseOrderNo.Text) + 1);
                So = Convert.ToInt32(ds.Tables[0].Rows[0]["SalesOrderID"].ToString());
            }
            else
            {
                So = 0;
            }

            return So;
        }


        private void fillUOM()
        {
            DataSet ds1 = new DataSet();
            ds1 = QSDataAccess.GetUnitOfMeasure();
            ddlUOM.DataSource = ds1.Tables[0];
            ddlUOM.DataTextField = "UOMName";
            ddlUOM.DataValueField = "UOMID";
            ddlUOM.DataBind();

            ddlSUOM.DataSource = ds1.Tables[0];
            ddlSUOM.DataTextField = "UOMName";
            ddlSUOM.DataValueField = "UOMID";
            ddlSUOM.DataBind();
            ddlSUOM.SelectedValue = "1";
            //throw new NotImplementedException();
        }


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);

            List<string> customers = new List<string>();

            //   string CName;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                //CName = row["CustomerName"].ToString();
                customers.Add(item);
            }

            return customers;
        }




        protected void ddlSOType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //getTaxType();
        }
        protected void txtCustName_TextChanged(object sender, EventArgs e)
        {
            resetCustomerDetails();
            DataSet dsDetails = new DataSet();
            string CustId = hfCustomerId.Value;
            string contextKey = Session["DealerID"].ToString();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@selectDetails", CustId);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);


            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                txtMobileNo.Text = dt.Rows[0]["PhoneNo"].ToString();
                txtAddress.Text = dt.Rows[0]["Address"].ToString();
                txtCustName.Text = dt.Rows[0]["CustomerName"].ToString();
                txtCustEmailID.Text = dt.Rows[0]["Email"].ToString();

                Session["CustomerState"] = dt.Rows[0]["Region"].ToString();
                Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();
                txtPaymentTermsDays.Text = dt.Rows[0]["PaymentTermID"].ToString();
                Session["SEZCustomer"] = dt.Rows[0]["SEZCustomer"].ToString();
                CalculateDueDate();
                hfChkCollaps.Value = "0";
                if (Session["CustomerID"] != null)
                {
                    FillShipToData(Session["CustomerID"].ToString());
                }
                //COmmented For GST
                //if (Session["CustomerState"].ToString() == Session["DealerStateId"].ToString())
                //{
                //    try
                //    {
                //        ddlSOType.SelectedValue = "1";

                //    }
                //    catch
                //    {
                //    }
                //}

                //else
                //{
                //    try
                //    {
                //        ddlSOType.SelectedValue = "2";
                //    }
                //    catch
                //    {
                //    }
                //}


                if (Session["SEZCustomer"].ToString() != "1")
                {
                    try
                    {
                        ddlSOType.SelectedValue = "5";

                    }
                    catch
                    {
                    }
                }

                //  getTaxType();
                if (dsDetails.Tables[1].Rows.Count > 0)
                {
                    lblBalance.Text = dsDetails.Tables[1].Rows[0]["Balance"].ToString();
                }

            }

            else
            {
                Session.Remove("CustomerState");
                Session.Remove("CustomerID");
                ddlSOType.SelectedIndex = -1;
                //Commented FOR GST
                //ddlTaxType.SelectedIndex = -1;
                //txtTaxValue.Text = "";
            }
            UpdatePanel2.Update();
            UpdatePanel3.Update();
        }

        protected void txtShipToCustomer_TextChanged(object sender, EventArgs e)
        {

            DataSet dsDetails = new DataSet();
            string CustId = hdnShipToCust.Value;
            string contextKey = Session["DealerID"].ToString();


            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@selectDetails", CustId);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);

            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {

                txtShipToCustomer.Text = dt.Rows[0]["CustomerName"].ToString();
                txtShipAddress.Text = dt.Rows[0]["Address"].ToString();
                Session["ShipToCustomerID"] = dt.Rows[0]["CustomerID"].ToString();
                //Commented For GST (In GST Tax will be calculated on Bill To Customer)
                //Session["CustomerState"] = dt.Rows[0]["Region"].ToString();

                hfChkCollaps.Value = "0";
                if (Session["ShipToCustomerID"] != null)
                {
                    FillShipToData(Session["ShipToCustomerID"].ToString());
                }
                //Commented For GST (In GST Tax will be calculated on Bill To Customer)
                //if (Session["CustomerState"].ToString() == Session["DealerStateId"].ToString())
                //{
                //    try
                //    {
                //        ddlSOType.SelectedValue = "1";

                //    }
                //    catch
                //    {
                //    }
                //}

                //else
                //{
                //    try
                //    {
                //        ddlSOType.SelectedValue = "2";
                //    }
                //    catch
                //    {
                //    }
                //}


                //  getTaxType();
                //GST Comment Ends

            }

            UpdatePanel2.Update();
        }

        private void resetCustomerDetails()
        {
            txtMobileNo.Text = "";
            txtAddress.Text = "";
            txtCustEmailID.Text = "";
            Session.Remove("CustomerState");
            Session.Remove("CustomerID");
            Session.Remove("ShipTOID");
            txtPaymentTermsDays.Text = "";
            ddlShipTo.DataSource = null;
            ddlShipTo.DataBind();
            txtShipAddress.Text = "";
            txtShiptoEmailId.Text = "";

        }

        private void FillShipToData(string CustomerId)
        {
            DataSet ds = new DataSet();
            ds = QSDataAccess.GetShipToData(CustomerId);
            if (Common.IsValidDataSet(ds))
            {
                ddlShipTo.DataSource = ds.Tables[0];
                ddlShipTo.DataTextField = "ShipToName";
                ddlShipTo.DataValueField = "ShipTOID";
                ddlShipTo.DataBind();
            }
           
        }

        protected void txtDealersDiscount_TextChanged(object sender, EventArgs e)
        {
            CalculateDealerDiscount();
        }

        public void CalculateDealerDiscount()
        {
            if (ddlDealerDiscType.SelectedIndex > 0)
            {

                var itemCode = txtSearchProd.Text.ToUpper().Trim();
                int ItemNo = Convert.ToInt32(Session["ItemNo"].ToString());
                sessionModel = (SalesOrderViewModel)Session["SalesOrder"];
                var obj = sessionModel.SalesOrderNew.SingleOrDefault(salesorder => salesorder.ItemNo == ItemNo);
                obj.Dealerdisctype = Convert.ToDecimal(ddlDealerDiscType.SelectedValue.ToString());
                if (txtDealersDiscount.Text == "" || txtDealersDiscount.Text == "0")
                {
                    obj.DealerDiscValue = 0;
                }
                else
                {
                    obj.DealerDiscValue = Convert.ToDecimal(txtDealersDiscount.Text);
                }
                if (ddlDealerDiscType.SelectedValue == "1")
                {
                    obj.DealerDiscountAmount = obj.DealerDiscValue;
                }
                else
                {
                    obj.DealerDiscountAmount = Convert.ToDecimal(obj.DealersLandedPrice) * (obj.DealerDiscValue / 100);
                }
                obj.TotalDiscount = Convert.ToDecimal(obj.DealerDiscountAmount) + Convert.ToDecimal(obj.DiscountAmount);

                txtDiscount.Text = obj.TotalDiscount.ToString("#,##0.##");

                if (obj.TotalDiscount > 0)
                {
                    obj.BPAD = Convert.ToDecimal(obj.Basicprice) - obj.TotalDiscount ;
                }
                else
                {
                    obj.BPAD = Convert.ToDecimal(SODTO.Basicprice);
                }
                // SODTO.BPAD = Convert.ToDecimal(txtDSalesPrice.Text);
                obj.BPADE1C = obj.BPAD * obj.E1Commission;

                //Commented For GST
                //if (ddlSOType.SelectedItem.Text == "E1 Sale")

                //{
                //    txtDSalesPrice.Text = (obj.BPAD + obj.BPADE1C).ToString("#,##0.##");
                //}

                //else
                //{
                //    txtDSalesPrice.Text = obj.BPAD.ToString("#,##0.##");
                //}

                //obj.MRPVAlue = Convert.ToString(Convert.ToDecimal(txtDSalesPrice.Text) * Convert.ToDecimal(txtQty.Text));
                //txtItemPrice.Text = obj.MRPVAlue;
                //txtSPWV.Text = (Convert.ToDecimal(obj.MRPVAlue)).ToString("#,##0.##");
                //obj.ItemPrice = obj.MRPVAlue;
                //obj.TotalDiscount = Convert.ToDecimal(txtDiscount.Text);

                obj.MFPLDiscId = obj.MFPLDiscId;
                if (ddlSOType.SelectedItem.Text == "3rd Party Supply")
                {
                    obj.Basicprice = (obj.BPAD + obj.BPADE1C);
                    txtDSalesPrice.Text = (obj.BPAD + obj.BPADE1C).ToString("#,##0.##");
                }
                else
                {
                    obj.Basicprice = obj.Basicprice;
                    txtDSalesPrice.Text = obj.BPAD.ToString("#,##0.##");
                }
                /////////////

                if (Session["CustomerState"].ToString() == Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString())
                {
                    obj.SGSTValue = (Convert.ToDecimal((obj.BPAD) * (obj.SGST / 100)));
                    obj.CGSTValue = (Convert.ToDecimal((obj.BPAD) * (obj.CGST / 100)));
                    obj.IGST = 0;
                    obj.IGSTValue = 0;
                }
                else
                {
                    obj.SGSTValue = 0;
                    obj.CGSTValue = 0;
                    obj.IGSTValue = (Decimal.Round(Convert.ToDecimal((obj.BPAD) * (obj.IGST / 100)), 2));
                }

                txtSPWV.Text = Convert.ToString(Decimal.Round(Convert.ToDecimal(txtDSalesPrice.Text) * Convert.ToDecimal(txtQty.Text), 2));
                obj.itemprice = txtSPWV.Text;
                obj.TotalDiscount = Convert.ToDecimal((txtDiscount.Text).Replace(",", ""));

                obj.CGSTValueQty = (obj.CGSTValue) * Convert.ToDecimal(txtQty.Text);
                obj.SGSTValueQty = (obj.SGSTValue) * Convert.ToDecimal(txtQty.Text);
                obj.IGSTValueQty = (obj.IGSTValue) * Convert.ToDecimal(txtQty.Text);
                obj.UGSTValueQty = (obj.UGSTValue) * Convert.ToDecimal(txtQty.Text);

                lblItemCGST.Text = Convert.ToString(Decimal.Round(obj.CGSTValueQty, 2));
                lblItemSGST.Text = Convert.ToString(Decimal.Round(obj.SGSTValueQty, 2));
                lblItemIGST.Text = Convert.ToString(Decimal.Round(obj.IGSTValueQty, 2));
                lblItemTax.Text = Convert.ToString(Decimal.Round(((obj.CGSTValueQty) + (obj.SGSTValueQty) + (obj.IGSTValue)), 2));

                lblItemTotal.Text = Convert.ToString(Convert.ToDecimal(lblItemTax.Text) + Convert.ToDecimal(txtSPWV.Text));
                obj.MRPVAlue = lblItemTotal.Text;
                obj.ItemPrice = obj.MRPVAlue;
            }

            else
            {
                CalculateItemPrice();

            }
        }

        //Commented FOR GST
        //protected void ddlTaxType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        // GetTaxValue();
        //}
        //Commented FOR GST
        //public void getTaxType()
        //{
        //    DataSet ds1 = SODA.GetTaxType(ddlSOType.SelectedItem.Text);
        //    if (ds1.Tables[0].Rows.Count > 0)
        //    {
        //        ddlTaxType.DataSource = ds1.Tables[0];
        //        ddlTaxType.DataTextField = "TaxType";
        //        ddlTaxType.DataValueField = "TaxTypeID";
        //        ddlTaxType.DataBind();
        //        ddlTaxType.SelectedIndex = 1;
        //        GetTaxValue();
        //    }
        //    if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"] == "30" && ddlTaxType.SelectedValue == "1")
        //    {
        //        txtTaxValue.Enabled = true;
        //    }
        //    else
        //    {
        //        txtTaxValue.Enabled = false;
        //    }
        //}
        //Commented FOR GST
        //public void GetTaxValue()
        //{
        //    DataSet ds = new DataSet();
        //    if (Session["CustomerID"] != null && Session["CustomerState"] != null)
        //    {
        //        ds = SODA.GetTaxValue(ddlTaxType.SelectedItem.Text, Session["CustomerState"].ToString());
        //        if (Common.IsValidDataSet(ds))
        //        {
        //            txtTaxValue.Text = ds.Tables[0].Rows[0]["TaxValue"].ToString();
        //        }

        //        else
        //        {
        //            txtTaxValue.Text = "0";
        //        }
        //    }
        //    else
        //    {
        //        uscMsgBox1.AddMessage("Please Select Valid Customer Or Add Customer To Master", uscMsgBox.enmMessageType.Attention);

        //        // DisplayMeassges("Please Select Valid Customer Or Add Customer To Master", "");
        //        // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Valid Customer Or Add Customer To Master')", true);
        //    }
        //}

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetShipTo(string prefixText, int count, string contextKey)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            //parameter[2] = new SqlParameter("@DealerState", contextKey);--------------Line Commented By Paresh
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetShipTOAddSO", parameter);
            List<string> ShipTo = new List<string>();
            string SName;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                SName = row["Name"].ToString();
                ShipTo.Add(SName);
            }

            return ShipTo;
        }



        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtDiscription.Text != "" && Session["CustomerID"] != null && txtSUOMQty.Text != "" && (txtSalesPrice.Text != "" && txtSalesPrice.Text != "0"))
            {
                // ManageSession(SODTO);
                if (Session["SalesOrder"] != null && txtDiscription.Text != "" && Session["CustomerID"] != null)
                {
                    SalesOrderViewModel model = (SalesOrderViewModel)Session["SalesOrder"];
                    // BindItemGrid(model);
                    int ItemNo = Convert.ToInt32(Session["ItemNo"].ToString());
                    var obj = model.SalesOrderNew.SingleOrDefault(salesorder => salesorder.ItemNo == ItemNo);
                    obj.IsAddedToCart = true;
                    rptMyCart.DataSource = model.SalesOrderNew;
                    rptMyCart.DataBind();
                    ManageCartTotal(model, "ADD");


                    if (Session["SalesOrder"].ToString() != null && rptMyCart.Items.Count > 0 )//&& txtTaxValue.Text != ""
                    {
                        btnSubmit.Visible = true;
                        txtCustName.Enabled = false;
                        ddlSOType.Enabled = false;
                        //Commented FOR GST
                        //ddlTaxType.Enabled = false;
                        //txtTaxValue.Enabled = false;
                    }
                    else
                    {
                        btnSubmit.Visible = false;
                        txtCustName.Enabled = true;
                        ddlSOType.Enabled = true;
                        //Commented FOR GST
                        //ddlTaxType.Enabled = true;
                        //txtTaxValue.Enabled = true;
                    }
                    Reset();
                    Session.Remove("ItemNo");
                    UpdatePanel1.Update();
                    UpdatePanel3.Update();
                    upSOItems.Update();
                }
                else
                {
                    if (Session["CustomerID"] == null && txtCustName.Text != "")
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Valid Customer Or Add Customer To Master')", true);
                        uscMsgBox1.AddMessage("Please Select Valid Customer Or Add Customer To Master", uscMsgBox.enmMessageType.Attention);
                    }
                    if (Session["SalesOrder"] == null && txtDiscription.Text != "")
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Item Selected')", true);
                        uscMsgBox1.AddMessage("No Item Selected", uscMsgBox.enmMessageType.Attention);
                    }
                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Item Selected')", true);
                if (txtDiscription.Text != "")
                {
                    uscMsgBox1.AddMessage("No Item Selected", uscMsgBox.enmMessageType.Attention);
                }
                if (txtSalesPrice.Text != "" || txtSalesPrice.Text != "0")
                {
                    uscMsgBox1.AddMessage(" Price Not Available", uscMsgBox.enmMessageType.Attention);
                }
                if (txtSUOMQty.Text != "" || txtSUOMQty.Text != "0")

                {
                    uscMsgBox1.AddMessage(" Please Enter the Quantity", uscMsgBox.enmMessageType.Attention);
                }
            }
            Reset();
        }



        private void Reset()
        {

            txtItemPrice.Text = "";
            txtSearchProd.Text = "";
            txtDiscription.Text = "";
            ddlMFPLDiscType.SelectedIndex = -1;
            txtMFPLDiscount.Text = "";
            ddlDealerDiscType.SelectedIndex = -1;
            txtDealersDiscount.Text = "";
            txtSalesPrice.Text = "";
            txtSUOMQty.Text = "";
            txtDiscount.Text = "";
            txtQty.Text = "";
            ddlUOM.SelectedIndex = 0;
            txtMRP.Text = "";
            txtDSalesPrice.Text = "";
            txtSPWV.Text = "";
            lblItemTax.Text = "";
            Session.Remove("ItemNo");
            lblItemCGST.Text = "";
            lblItemSGST.Text = "";
            lblItemIGST.Text = "";
            lblItemTotal.Text = "";

        }


        protected void lnkDelete_Click(object sender, EventArgs e)
        {
            //LinkButton ctrl = (LinkButton)sender;
            //GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;//((LinkButton)sender).Parent.Parent;//
            //var itemId = (int)gvTempSOGrid.DataKeys[grdvw.RowIndex].Value;
            //InlineItemRemove(itemId);
            UpdatePanel3.Update();
            upSOItems.Update();
        }
        private void InlineItemRemove(int ItemNo)
        {
            sessionModel = (SalesOrderViewModel)Session["SalesOrder"];
            var obj = sessionModel.SalesOrderNew.SingleOrDefault(m => m.ItemNo == ItemNo);
            if (obj.AddedFromUI == true)
            {
                sessionModel.SalesOrderNew.Remove(obj);
            }
            else
            {
                obj.IsActive = false;
            }
            rptMyCart.DataSource = sessionModel.SalesOrderNew;
            rptMyCart.DataBind();
            ManageCartTotal(sessionModel, "REMOVE");
            UpdatePanel1.Update();
            upSOItems.Update();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            if (txtSearchProd.Text != "" && txtSUOMQty.Text != "" && txtQty.Text != "")
            {
                var itemCode = txtSearchProd.Text.ToUpper().Trim();
                int itemNo = 0;
                if (Session["ItemNo"] != null)
                {
                    itemNo = Convert.ToInt32(Session["ItemNo"].ToString());

                }
                sessionModel = (SalesOrderViewModel)Session["SalesOrder"];
                var obj = sessionModel.SalesOrderNew.SingleOrDefault(model => model.ItemNo == itemNo);

                RemoveValuseFromControl(itemNo);

            }
            UpdatePanel3.Update();
            txtDiscription.Focus();
            upSOItems.Update();
        }

        private void RemoveValuseFromControl(int itemCode)
        {
            sessionModel = (SalesOrderViewModel)Session["SalesOrder"];
            var obj = sessionModel.SalesOrderNew.SingleOrDefault(model => model.ItemNo == itemCode);
            if (obj.IsAddedToCart == false)
            {
                sessionModel.SalesOrderNew.Remove(obj);
            }
            rptMyCart.DataSource = sessionModel.SalesOrderNew;
            rptMyCart.DataBind();
            ManageCartTotal(sessionModel, "REMOVE");
            Reset();
        }
        protected void lnkInlineEdit_Click(object sender, EventArgs e)
        {
            //LinkButton ctrl = (LinkButton)sender;
            //GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            //var itemId = (int)gvTempSOGrid.DataKeys[grdvw.RowIndex].Value;
            //InLineItemEdit(itemId);

            //UpdatePanel3.Update();
            //upSOItems.Update();
        }

        private void InLineItemEdit(int ItemNo)
        {
            sessionModel = (SalesOrderViewModel)Session["SalesOrder"];
            var obj = sessionModel.SalesOrderNew.SingleOrDefault(m => m.ItemNo == ItemNo);
            hdnItemId.Value = obj.ModelID.ToString();
            txtSearchProd.Text = obj.ItemCode;
            txtDiscription.Text = obj.Description;
            txtQty.Text = obj.Quantity.ToString();
            txtSUOMQty.Text = obj.Quantity.ToString();
            txtSalesPrice.Text = obj.Basicprice.ToString();

            txtDSalesPrice.Text = obj.BPAD.ToString();
            txtDiscount.Text = obj.TotalDiscount.ToString();
            txtMFPLDiscount.Text = obj.DiscountValue.ToString();
            txtDealersDiscount.Text = obj.DealerDiscValue.ToString();
            txtSPWV.Text = obj.ItemPrice;
            txtItemPrice.Text = obj.ItemPrice;
            obj.MRPVAlue = obj.ItemPrice;
            txtMRP.Text = Convert.ToString(obj.MRP);
            //lblItemTax.Text = Convert.ToString(Decimal.Round((Convert.ToDecimal(txtTaxValue.Text) / 100) * Convert.ToDecimal(obj.MRPVAlue), 2));

            if (Session["CustomerState"].ToString() == Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString())
            {
                obj.SGSTValue = (Convert.ToDecimal((obj.BPAD) * (obj.SGST / 100)));
                obj.CGSTValue = (Convert.ToDecimal((obj.BPAD) * (obj.CGST / 100)));
                obj.IGST = 0;
                obj.IGSTValue = 0;
            }
            else
            {
                obj.SGSTValue = 0;
                obj.CGSTValue = 0;
                obj.IGSTValue = (Decimal.Round(Convert.ToDecimal((obj.BPAD) * (obj.IGST / 100)), 2));
            }

            txtSPWV.Text = Convert.ToString(Decimal.Round(Convert.ToDecimal(txtDSalesPrice.Text) * Convert.ToDecimal(txtQty.Text), 2));
            obj.itemprice = txtSPWV.Text;
            obj.TotalDiscount = Convert.ToDecimal((txtDiscount.Text).Replace(",", ""));

            obj.CGSTValueQty = (obj.CGSTValue) * Convert.ToDecimal(txtQty.Text);
            obj.SGSTValueQty = (obj.SGSTValue) * Convert.ToDecimal(txtQty.Text);
            obj.IGSTValueQty = (obj.IGSTValue) * Convert.ToDecimal(txtQty.Text);
            obj.UGSTValueQty = (obj.UGSTValue) * Convert.ToDecimal(txtQty.Text);

            lblItemCGST.Text = Convert.ToString(Decimal.Round(obj.CGSTValueQty, 2));
            lblItemSGST.Text = Convert.ToString(Decimal.Round(obj.SGSTValueQty, 2));
            lblItemIGST.Text = Convert.ToString(Decimal.Round(obj.IGSTValueQty, 2));
            lblItemTax.Text = Convert.ToString(Decimal.Round(((obj.CGSTValueQty) + (obj.SGSTValueQty) + (obj.IGSTValue)), 2));

            lblItemTotal.Text = Convert.ToString(Convert.ToDecimal(lblItemTax.Text) + Convert.ToDecimal(txtSPWV.Text));
            obj.MRPVAlue = lblItemTotal.Text;
            obj.ItemPrice = obj.MRPVAlue;
            try
            {
                ddlUOM.SelectedValue = obj.UOMID;
                ddlSUOM.SelectedValue = obj.UOMID;
            }
            catch
            {
            }
            Session["ItemNo"] = obj.ItemNo;
            Session["ItemId"] = obj.ModelID;
            try
            {
                ddlDealerDiscType.SelectedValue = Convert.ToString(obj.Dealerdisctype);
                ddlMFPLDiscType.SelectedValue = Convert.ToString(obj.DiscountType);

            }
            catch
            {
                throw;
            }
        }


        public DataTable createTableForPart()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");
            dtPart.Columns.Add("PartNo");
            dtPart.Columns.Add("PartDesc");
            dtPart.Columns.Add("UnitPrice");
            dtPart.Columns.Add("Qty");
            dtPart.Columns.Add("UOM");
            dtPart.Columns.Add("ItemPrice");
            dtPart.Columns.Add("DiscAmt");
            dtPart.Columns.Add("ItemId");
            dtPart.Columns.Add("AllTaxIds");
            dtPart.Columns.Add("taxprUnit");
            dtPart.AcceptChanges();
            return dtPart;


        }



        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetItems(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelNoSearch_Web", parameter);
            List<string> ItemCodes = new List<string>();
            string items;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                items = row["ItemNo"].ToString();

                ItemCodes.Add(items);
            }

            return ItemCodes;
        }

        protected void txtSearchProd_TextChanged(object sender, EventArgs e)
        {
            ItemPriceDTO itemPriceDTO = new ItemPriceDTO();//proc_CEMSRevamp_ModelNoSearch_Web
            DataSet dsDetails1 = new DataSet();

            DataSet ds = new DataSet();
            //ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtSearchProd.Text.Replace("'", "''"));
            dsDetails1 = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelNoSearch_Web", parameter);//proc_CEMSRevamp_ModelNoSearch_Web
            DataTable dt = dsDetails1.Tables[0];
            if (dt.Rows.Count > 0)
            {
                Session["ItemId"] = dt.Rows[0]["ItemID"].ToString();
                txtDiscription.Text = dt.Rows[0]["Description"].ToString();


                try
                {
                    if (dt.Rows[0]["UOMID"].ToString() != "")
                    {
                        ddlUOM.SelectedValue = dt.Rows[0]["UOMID"].ToString();
                    }
                    else
                    {
                        ddlUOM.SelectedValue = "0";
                    }
                }
                catch
                {
                }

            }
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);

            parameter[2] = new SqlParameter("@DealerId", contextKey);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductsForDealer", parameter);
            List<string> Desc = new List<string>();
            string des;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Desc.Add(des);
            }

            return Desc;
        }

        protected void txtDiscription_TextChanged(object sender, EventArgs e)
        {
            ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
            DataSet ds = new DataSet();
            string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtDiscription.Text.Replace("'", "''"));

            if (contextKey == "6")
            {
                parameter[2] = new SqlParameter("@DealerState", contextKey);
            }
            else
            {
                parameter[2] = new SqlParameter("@DealerState", "99");
            }
            //  parameter[2] = new SqlParameter("@DealerState", Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString());
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0 && dt.Rows.Count <= 1)
            {
                Session["ItemId"] = dt.Rows[0]["ItemId"].ToString();
                txtSearchProd.Text = dt.Rows[0]["ItemNo"].ToString();
                //txtUnitPrice.Text = dt.Rows[0]["basicPrice"].ToString();
                //  txtUnitPrice.Text = Convert.ToString(Decimal.Round(Convert.ToDecimal(dsDetails.Tables[1].Rows[0]["DealerSellingPrice"].ToString()), 2));

                // HiddenField hfUONID = new HiddenField();


                if (dt.Rows[0]["UOMID"].ToString() != "")
                {
                    ddlUOM.SelectedValue = dt.Rows[0]["UOMID"].ToString();
                }
                else
                {
                    ddlUOM.SelectedValue = "0";
                }
                if (Common.IsValidDataSet(dsDetails))
                {
                    ddlSUOM.DataSource = null;
                    ddlSUOM.DataBind();
                    ddlSUOM.DataSource = dsDetails.Tables[1];
                    ddlSUOM.DataValueField = "UOMID";
                    ddlSUOM.DataTextField = "UOMName";
                    ddlSUOM.DataBind();

                }
                //ddlUOM.SelectedValue = hfUONID.Value;
            }






        }

        protected void btnSubmit_Click(object sender, EventArgs e)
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

            int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
            int billNo = 0, BillNumber = 0, cashlimitCouter = 0;
            decimal StockQty = 0, BillingLimit = 0;
            DataSet dsBillNumbers = new DataSet();
            int resultSOPrice = 0, StockCounter = 0, counter = 0;
            DataSet resultPPR = new DataSet();
            if (Session["SalesOrder"] != null)
            {
                SalesOrderViewModel model = (SalesOrderViewModel)Session["SalesOrder"];
                counter = model.SalesOrderNew.Count();
                BillingLimit = SOBillingDataAccess.GetBillingLimt(DealerID.ToString());
                foreach (var item in model.SalesOrderNew)
                {
                    SODTO.ModelID = item.ModelID;
                    SODTO.DealerID = DealerID;
                    SODTO.WHID = ddlWarehouse.SelectedValue.ToString();
                    if (item.Quantity != "" && Convert.ToDecimal(item.Quantity.Replace(",", "")) > 0)
                    {
                        StockQty = SOBillingDataAccess.GetItemStockForWareHouse(SODTO.ModelID, SODTO.WHID, Convert.ToString(SODTO.DealerID));
                    }
                    else
                    {
                        StockQty = 0;

                    }
                    if (StockQty >= Convert.ToDecimal(item.Quantity.Replace(",", "")) && item.Quantity != "0")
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
            }

            if (StockCounter == counter && StockCounter > 0 && counter > 0 && cashlimitCouter == 0)
            {
                if (btnSubmit.Text == "Submit" && Session["CustomerID"] != null && Session["SalesOrder"] != null && rptMyCart.Items.Count > 0 && txtCustName.Text != "")
                {

                    decimal totamt1 = 0;
                    SalesOrderDTO salesOrderDTO = new SalesOrderDTO();
                 
                    salesOrderDTO.QuotationID = "";
                    salesOrderDTO.CustomerId = Session["CustomerID"].ToString();
                    salesOrderDTO.UserID = UID;
                    salesOrderDTO.DealerID = DealerID;
                    salesOrderDTO.HeaderComment = "";
                  
                    if (Session["ShipTOID"] != null)
                    { salesOrderDTO.ShipToID = Session["ShipTOID"].ToString(); }
                    else
                    {
                        salesOrderDTO.ShipToID = Session["CustomerID"].ToString();
                    }

                    if (Session["ShipToCustomerID"] != null)
                    {
                        salesOrderDTO.ShipToCustomerId = Session["ShipToCustomerID"].ToString();
                    }
                    else
                    {
                        salesOrderDTO.ShipToCustomerId = "";
                    }
                    salesOrderDTO.RegionID = "";
                    salesOrderDTO.SubRegion1ID = "";
                    salesOrderDTO.SubRegion2ID = "";
                    salesOrderDTO.tncIDs = "";
                    
                    salesOrderDTO.SalesOrderStatusID = "1";
                    salesOrderDTO.incotermid = ddlIncoterms.SelectedValue.ToString();
                    salesOrderDTO.paymenttermid = txtPaymentTermsDays.Text;
                    //Commented FOR GST
                    //salesOrderDTO.TaxType = ddlTaxType.SelectedValue.ToString();

                    //salesOrderDTO.taxvalue = Convert.ToDecimal(txtTaxValue.Text);
                    salesOrderDTO.Taxamt = txtTaxAmt.Text.Replace(",", "");
                    salesOrderDTO.TotNetAmt = Convert.ToDecimal(txtTotNetAmt.Text.Replace(",", ""));
                    salesOrderDTO.TotalPrice = txtTotalPrice.Text.Replace(",", "");
                    salesOrderDTO.SalesType = Convert.ToInt32(ddlSOType.SelectedValue.ToString());
                    salesOrderDTO.CreationDate = DateTime.Parse(txtSODate.Text);
                    salesOrderDTO.DeliveryDate = txtDeliveryDate.Text;
                    salesOrderDTO.ObjectType = Session["ObjectTtype"].ToString();
                    if (txtDueDate.Text != "")
                    {
                        salesOrderDTO.DueDate = DateTime.Parse(txtDueDate.Text);
                    }
                    else
                    {
                        salesOrderDTO.DueDate = null;
                    }
                    salesOrderDTO.PONO = txtBillNo.Text;

                    if (!string.IsNullOrEmpty(txtBillDate.Text.Trim()))
                    {
                        salesOrderDTO.PODate = DateTime.Parse(txtBillDate.Text);
                    }
                    else
                    {
                        salesOrderDTO.PODate = null;
                    }

                    salesOrderDTO.BillToAddress = txtAddress.Text;
                    salesOrderDTO.ShipToaddress = txtShipAddress.Text;
                    DataSet result = QSDataAccess.InsertSalesOrder(salesOrderDTO);


                    if (result.Tables[0].Rows.Count > 0)
                    {
                        string SONO = result.Tables[0].Rows[0]["SalesOrderNo"].ToString();
                        string SOID = result.Tables[0].Rows[0]["SalesOrderID"].ToString();
                        salesOrderDTO.soNo = SOID;
                        salesOrderDTO.SalesType = Convert.ToInt32(ddlSOType.SelectedValue.ToString());
                        //Commented FOR GST
                        //salesOrderDTO.taxtpye = Convert.ToInt32(ddlTaxType.SelectedValue.ToString());
                        //salesOrderDTO.TaxPercent = txtTaxValue.Text.Replace(",", "");
                        salesOrderDTO.Taxamt = txtTaxAmt.Text.Replace(",", "");
                        salesOrderDTO.NetPrice = txtTotNetAmt.Text.Replace(",", "");
                        salesOrderDTO.TotalAmt = txtTotalPrice.Text.Replace(",", "");
                        salesOrderDTO.CustomerId = Session["CustomerID"].ToString();
                        if (chkCashSale.Checked == true)
                        {
                            salesOrderDTO.CashSale = true;
                        }
                        else
                        {
                            salesOrderDTO.CashSale = false;
                        }
                        salesOrderDTO.DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
                        if (chkCashSale.Checked == true)
                        {
                            salesOrderDTO.CashSale = true;
                        }
                        else
                        {
                            salesOrderDTO.CashSale = false;
                        }

                        salesOrderDTO.uID = UID;
                        if (txtRoundOff.Text != "")
                        {
                            salesOrderDTO.RoundoffDiscount = Convert.ToDecimal(txtRoundOff.Text);
                        }
                        else
                        {
                            salesOrderDTO.RoundoffDiscount = 0;
                        }
                        salesOrderDTO.BillingDate = Convert.ToDateTime(txtSODate.Text);
                        salesOrderDTO.TotalCGSTValue = Convert.ToDecimal(lblCGST.Text);
                        salesOrderDTO.TotalSGSTValue = Convert.ToDecimal(lblSGST.Text);
                        salesOrderDTO.TotalIGSTValue = Convert.ToDecimal(lblIGST.Text);
                        dsBillNumbers = SalesOrderBillingPresenter.InsertSOBiilingData(salesOrderDTO);
                        if (Common.IsValidDataSet(dsBillNumbers))
                        {
                            billNo = Convert.ToInt32(dsBillNumbers.Tables[0].Rows[0]["BillNo"].ToString());
                            BillNumber = Convert.ToInt32(dsBillNumbers.Tables[0].Rows[0]["BillNumber"].ToString());

                        }

                        if (Session["SalesOrder"] != null)
                        {
                            SalesOrderViewModel model = (SalesOrderViewModel)Session["SalesOrder"];

                            foreach (var item in model.SalesOrderNew)
                            {

                                salesOrderDTO.SalesOrdrNo = SOID;
                                salesOrderDTO.SalesPriceID = "";
                                salesOrderDTO.ModelID = item.ModelID;
                                salesOrderDTO.SparePartID = "";
                                salesOrderDTO.ItemCode = item.ItemCode;
                                salesOrderDTO.WHID = "";
                                salesOrderDTO.ItemQuantity = item.Quantity.Replace(",", "");
                                salesOrderDTO.UOMID = item.UOMID;
                                salesOrderDTO.CurrencyID = "";
                                salesOrderDTO.TaxIDs = "";
                                salesOrderDTO.TotalDiscount = item.TotalDiscount;
                                salesOrderDTO.SubTotal = Convert.ToString(item.ItemPrice);
                                salesOrderDTO.DeliveryDate = "";
                                salesOrderDTO.Mode = "inserSOItems";
                                salesOrderDTO.TaxPerUnit = "";
                                salesOrderDTO.DiscountType = item.DiscountType;
                                salesOrderDTO.DiscountValue = item.DiscountValue;
                                salesOrderDTO.Dealerdisctype = item.Dealerdisctype;
                                salesOrderDTO.DealerDiscValue = item.DealerDiscValue;
                                salesOrderDTO.DealerDiscountAmount = item.DealerDiscountAmount;
                                salesOrderDTO.DiscountAmount = item.DiscountAmount;
                                salesOrderDTO.MFPLDiscId = item.MFPLDiscId;
                                salesOrderDTO.BPAD = item.BPAD;
                                salesOrderDTO.MRP = item.MRP;
                                salesOrderDTO.SalesOrderItemID = item.SalesOrderItemID;
                                resultPPR = QSDataAccess.InsertSalesOrderItems(salesOrderDTO);
                                if (resultPPR != null)
                                {
                                    item.SOItemID = Convert.ToInt32(resultPPR.Tables[0].Rows[0]["SalesOrderItemID"].ToString());
                                }

                                ////////////////////////////Tax Details////////////////////////////////////

                                salesOrderDTO.SOItemID = item.SOItemID;
                                salesOrderDTO.SalesPriceID = item.SalesPriceID;
                                salesOrderDTO.BasicPrice = Convert.ToString(item.Basicprice);


                                salesOrderDTO.LocalVat = Convert.ToDecimal(item.LocalVat);
                                salesOrderDTO.LocalVatValue = Convert.ToString(item.LocalVatValue);

                                salesOrderDTO.E1Commission = Convert.ToDecimal(item.E1Commission);
                                salesOrderDTO.E1CommissionPer = Convert.ToDecimal(item.E1CommissionPer);
                                salesOrderDTO.E1CommissionPerQty = Convert.ToDecimal(item.E1CommissionPerQty);

                                salesOrderDTO.CSTPerc = Convert.ToDecimal(item.CSTPerc);
                                salesOrderDTO.CST = Convert.ToDecimal(item.CST);


                                salesOrderDTO.E1Commission = Convert.ToDecimal(item.E1Commission);
                                salesOrderDTO.E1CommissionPer = Convert.ToDecimal(item.E1CommissionPer);
                                salesOrderDTO.E1CommissionPerQty = Convert.ToDecimal(item.E1CommissionPerQty);
                                salesOrderDTO.DealerMargin = Convert.ToDecimal(item.DealerMargin);

                                salesOrderDTO.soNo = SOID.ToString();
                                salesOrderDTO.DealerSellingPrice = Convert.ToDecimal(item.DealerSellingPrice);
                                salesOrderDTO.ModelID = item.ModelID;

                                salesOrderDTO.Abatement = item.Abatement;
                                salesOrderDTO.AbatementMRP = item.AbatementMRP;
                                salesOrderDTO.AbatementPercent = item.AbatementPercent;
                                salesOrderDTO.Freight = item.Freight;
                                salesOrderDTO.ExciseDuty = item.ExciseDuty;

                                salesOrderDTO.CGST = item.CGST;
                                salesOrderDTO.SGST = item.SGST;
                                salesOrderDTO.IGST = item.IGST;
                                salesOrderDTO.UGST = item.UGST;

                                salesOrderDTO.CGSTQty = item.CGSTQty;
                                salesOrderDTO.SGSTQty = item.SGSTQty;
                                salesOrderDTO.IGSTQty = item.IGSTQty;
                                salesOrderDTO.UGSTQty = item.UGSTQty;

                                salesOrderDTO.CGSTValue = item.CGSTValue;
                                salesOrderDTO.SGSTValue = item.SGSTValue;
                                salesOrderDTO.IGSTValue = item.IGSTValue;
                                salesOrderDTO.UGSTValue = item.UGSTValue;

                                salesOrderDTO.CGSTValueQty = item.CGSTValueQty;
                                salesOrderDTO.SGSTValueQty = item.SGSTValueQty;
                                salesOrderDTO.IGSTValueQty = item.IGSTValueQty;

                                resultSOPrice = QSDataAccess.InsertSalesOderPrice(salesOrderDTO);

                                salesOrderDTO.Index = item.index;
                                salesOrderDTO.itemid = item.ModelID;
                                salesOrderDTO.delQty = item.Quantity.Replace(",", "");
                                salesOrderDTO.SOItemID = item.SOItemID;
                                salesOrderDTO.UOMID = item.UOMID;
                                salesOrderDTO.ItemNetPrice = Convert.ToDecimal(item.BPAD);
                                salesOrderDTO.ItemNetAmount = Convert.ToDecimal(item.BPAD) * Convert.ToDecimal(item.Quantity.Replace(",", ""));
                                salesOrderDTO.WHID = ddlWarehouse.SelectedValue.ToString();
                                salesOrderDTO.ManufacturersTotalDiscount = Convert.ToDecimal(item.Quantity.Replace(",", "")) * Convert.ToDecimal(item.DiscountAmount);
                                salesOrderDTO.DealerDiscountAmount = Convert.ToDecimal(item.DealerDiscountAmount);
                                salesOrderDTO.TotalDiscount = salesOrderDTO.ManufacturersTotalDiscount + salesOrderDTO.DealerDiscountAmount;
                                salesOrderDTO.MFPLDiscId = Convert.ToInt32(item.MFPLDiscId);
                                salesOrderDTO.billNo = billNo;

                            
                                //siDTO.UGST = Convert.ToDecimal(lblUGST.Text);

                              
                                //    
                                int result1 = SalesOrderBillingPresenter.insertBillingItems(salesOrderDTO);

                                if (Convert.ToDecimal(item.DiscountAmount) > 0)
                                {
                                    bool chkClaimEligibility = SOBillingDataAccess.GetClaimEligibility(salesOrderDTO);
                                    if (chkClaimEligibility == true)
                                    {
                                        int result2 = SOBillingDataAccess.InsertClaimsData(salesOrderDTO);
                                    }
                                }
                            }
                         //   DownLoadPDF(billNo);
                            if (resultSOPrice > 0)
                            {
                                Session.Remove("SalesOrder");
                                Session.Remove("CustomerID");
                            }
                            ResetAll();
                            Response.Redirect("QuickSale.aspx?SOnumber=" + BillNumber, true);
                            ResetAll();
                        }
                        else
                        {
                            clrdata();
                        }
                    }
                }

                else
                {

                }
            }
            else
            {
                if ((chkCashSale.Checked == true && BillingLimit != 0 && Convert.ToDecimal(txtTotalPrice.Text) > BillingLimit))
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You have crossed your cash limit!!!')", true);
                    uscMsgBox1.AddMessage("You have crossed your cash limit!!!", uscMsgBox.enmMessageType.Attention);
                }
                if (StockCounter <= counter)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Enough Stock Available!!!')", true);
                    uscMsgBox1.AddMessage("No Enough Stock Available!!!", uscMsgBox.enmMessageType.Attention);
                }
                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Check The Data You have Entered!!!')", true);
                    uscMsgBox1.AddMessage("Please Check The Data You have Entered!!!", uscMsgBox.enmMessageType.Attention);
                }
            }
        }

        private void DownLoadPDF(int billNo)
        {
            try
            {
                DateTime PDFGenerateDate = DateTime.Now;
                DateTime Dt = DateTime.Parse(PDFGenerateDate.ToString());
                string PDFGeneratedDate = Dt.ToString("dd MMM yyyy hh-mm-ss tt");
                string urlPath = Common.GetBaseURL() + "/QuickSaleInvoicePDF.aspx?BillID=" + billNo;
                Document itextDoc = new Document(PageSize.A4, 60, 20, 20, 60);
                string FileName = "Quick Sale Invoice " + billNo + " " + PDFGeneratedDate + ".pdf";
                //PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, Response.OutputStream);
                PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, new FileStream(Server.MapPath("PDF\\Quick Sale Invoice") + "\\" + FileName, FileMode.Create));
                pdfDoc.PageEvent = new PDFFooter();
                System.Net.WebClient webClient = new System.Net.WebClient();
                Stream responseData = webClient.OpenRead(urlPath);
                StreamReader inputstream = new StreamReader(responseData);
                StringWriter sw = new StringWriter();
                HtmlTextWriter writer = new HtmlTextWriter(sw);
                writer.Write(inputstream.ReadToEnd());
                StringReader sr = new StringReader(sw.ToString());
                List<IElement> elements = iTextSharp.text.html.simpleparser.HTMLWorker.ParseToList(sr, null);
                itextDoc.Open();
                foreach (IElement el in elements)
                {
                    itextDoc.Add(el);
                }
                itextDoc.Close();
                //Response.AddHeader("content-disposition", "attachment;filename=" + FileName + "");
                //Response.End();
                responseData.Close();

                SmtpClient smtp = new SmtpClient();
                MailMessage message = new MailMessage();
                //if (billNo.ToString() != "")
                //{
                //    //message.Attachments.Add(new Attachment(@"C:\Users\abc\Downloads\Invoice 24 Aug 2016 06-13-26 PM.pdf"));
                //    message.Attachments.Add(new Attachment(Server.MapPath("PDF\\Quick Sale Invoice") + "\\" + FileName));
                //    smtp.Credentials = new NetworkCredential("cds@morde.in", "Mfpl@1234");
                //    smtp.Port = 25;
                //    smtp.Host = "smtpauth.morde.in";
                //    smtp.EnableSsl = false;
                //    message.IsBodyHtml = true;
                //    message.From = new MailAddress("cds@morde.in");
                //    //message.To.Add("archanavaidya27@gmail.com");
                //    //message.To.Add("pareshpanchal412@gmail.com,atul.p@copiacs.com,mangesh@copia,mangesh@copiacs.com");
                //    message.To.Add("pareshpanchal412@gmail.com");
                //    message.Subject = "Your Document No # " + FileName + " from Morde Foods Pvt. Ltd.";
                //    //message.Body = "<div style=\"font: 15px Calibri, arial;\">";
                //    message.Body = "<table width=100%>";
                //    message.Body += "<tr><td><p>Dear Customer,</p></td></tr>";
                //    message.Body += "<tr><td>Thank you for your business with us.</td></tr>";
                //    message.Body += "<tr><td>Please find attached document for your business with " + Session["DN"].ToString() + ".</td></tr>";
                //    message.Body += "<tr><td><p></p></td></tr>";
                //    message.Body += "<tr><td>Document Name: Quick Sale Invoice.</td></tr>";
                //    message.Body += "<tr><td><p>Document Number: <b>" + billNo + "</b>.<p/></td></tr>";
                //    message.Body += "<tr><td><b>Note: </b> This is electronically generated email and is not monitored. Please do not reply to this email.</td></tr>";
                //    message.Body += "<tr><td>For any further business or enquiries about the transaction, please contact your dealer.</td></tr>";
                //    message.Body += "</table></div>";
                //    smtp.Send(message);
                //}

            }
            catch (Exception Ex)
            {
                throw (Ex);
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

        private void ResetAll()
        {
            Session.Remove("SalesOrder");
            Session.Remove("CustomerID");
            Session.Remove("CustomerState");
            Session.Remove("ItemId");
            Session.Remove("CustomerID");
            Session.Remove("ShipTOID");
            Session.Remove("CustomerState");
            txtCustName.Enabled = true;
            
            txtCustName.Text = "";
            ddlSOType.SelectedIndex = -1;
            txtDeliveryDate.Text = "";
            txtDueDate.Text = "";
            lblTotSOQty.Text = "";
            
            txtPaymentTermsDays.Text = "";
            //Commneted For GST
            //ddlTaxType.SelectedIndex = -1;
            //txtTaxValue.Text = "0";
            txtTaxAmt.Text = "0";
            txtTotNetAmt.Text = "0";
            txtTotalPrice.Text = "0";
            ////////////////////////////////
            txtRoundOff.Text = "0";
            txtItemPrice.Text = "";
            txtSearchProd.Text = "";
            txtDiscription.Text = "";
            txtSalesPrice.Text = "";
            txtSUOMQty.Text = "";
            ddlSUOM.SelectedIndex = -1;

            txtDiscount.Text = "";
            txtQty.Text = "";
            ddlUOM.SelectedIndex = 0;
            ddlMFPLDiscType.SelectedIndex = -1;
            txtMFPLDiscount.Text = "";

            ddlDealerDiscType.SelectedIndex = -1;
            txtDealersDiscount.Text = "";


            txtMRP.Text = "";

            txtDSalesPrice.Text = "";
            txtSPWV.Text = "";
            rptMyCart.DataSource = null;
            rptMyCart.DataBind();
            UpdatePanel1.Update();
            UpdatePanel3.Update();
            UpdatePanel2.Update();
            upSOItems.Update();
            
        }

        private void clrdata()
        {
            txtBillNo.Text = "";
            txtBillDate.Text = "";
            txtCustName.Text = "";
            txtMobileNo.Text = "";
            txtCustEmailID.Text = "";
            ddlShipTo.SelectedIndex = -1;
            txtContactNumber.Text = "";
            txtShipAddress.Text = "";
            txtShiptoEmailId.Text = "";
            
            txtPaymentTermsDays.Text = "";
            ddlIncoterms.SelectedIndex = 0;
            lblTotSOQty.Text = "";
            
        }



        protected void imbtnTaxAdd_Click(object sender, ImageClickEventArgs e)
        {


        }

        private void ManageCartTotal(SalesOrderViewModel model, string mode)
        {
            decimal total = 0;
            decimal ItemTotal;
            decimal Vatvalue;
            decimal TotSOQty = 0;
            lblTotSOQty.Text = "0";
            txtTotNetAmt.Text = "0";
            txtTotalPrice.Text = "0";
            txtTaxAmt.Text = "0";
            lblSGST.Text = "0";
            lblIGST.Text = "0";
            lblCGST.Text = "0";

            foreach (var item in model.SalesOrderNew)
            {
                decimal ItemPrice = Convert.ToDecimal(item.itemprice);
                bool IsActive = item.IsActive;
                decimal Quantity = Convert.ToDecimal(item.Quantity);

                if (txtTotNetAmt.Text != "" && IsActive == true)
                {
                    if (mode == "ADD")
                    {
                        if (IsActive == true)
                        {
                            total = decimal.Round((Convert.ToDecimal(ItemPrice)) + (Convert.ToDecimal(txtTotNetAmt.Text)), 2);
                            txtTotNetAmt.Text = total.ToString("#,##0.##");
                        }
                        else if ((Convert.ToDecimal(txtTotNetAmt.Text) > 0) && IsActive == false)
                        {
                            total = decimal.Round((Convert.ToDecimal(txtTotNetAmt.Text)) - (Convert.ToDecimal(ItemPrice)), 2);
                            txtTotNetAmt.Text = total.ToString("#,##0.##");

                        }
                        else if ((txtTotNetAmt.Text == "" || txtTotNetAmt.Text == "0") && IsActive == false)
                        {
                            txtTotNetAmt.Text = "0";

                        }
                        else
                        {
                            txtTotNetAmt.Text = decimal.Round(Convert.ToDecimal(ItemPrice), 2).ToString("#,##0.##");

                        }
                    }

                    else
                    {

                        if ((Convert.ToDecimal(txtTotNetAmt.Text) > 0) && IsActive == true)
                        {
                            total = decimal.Round((Convert.ToDecimal(txtTotNetAmt.Text)) + (Convert.ToDecimal(ItemPrice)), 2);
                            txtTotNetAmt.Text = total.ToString("#,##0.##");
                        }
                        else if ((Convert.ToDecimal(txtTotNetAmt.Text) > 0) && IsActive == false)
                        {
                            total = decimal.Round((Convert.ToDecimal(txtTotNetAmt.Text)) - (Convert.ToDecimal(ItemPrice)), 2);
                            txtTotNetAmt.Text = total.ToString("#,##0.##");

                        }
                        else if ((txtTotNetAmt.Text == "" || txtTotNetAmt.Text == "0") && IsActive == false)
                        {
                            txtTotNetAmt.Text = "0";

                        }
                        else
                        {
                            txtTotNetAmt.Text = decimal.Round(Convert.ToDecimal(ItemPrice), 2).ToString("#,##0.##");

                        }

                    }



                }


                if (lblCGST.Text != "")
                {
                    lblCGST.Text = (decimal.Round((Convert.ToDecimal(lblCGST.Text) + item.CGSTValueQty), 2)).ToString("#,##0.##");
                }
                else
                {
                    lblCGST.Text = Convert.ToString(item.CGSTValueQty);
                }

                if (lblSGST.Text != "")
                {
                    lblSGST.Text = decimal.Round((Convert.ToDecimal(lblSGST.Text) + item.SGSTValueQty), 2).ToString("#,##0.##");
                }
                else
                {
                    lblSGST.Text = Convert.ToString(item.SGSTValueQty);
                }
                if (lblIGST.Text != "")
                {
                    lblIGST.Text = decimal.Round((Convert.ToDecimal(lblIGST.Text) + item.IGSTValueQty), 2).ToString("#,##0.##");
                }
                else
                {
                    lblIGST.Text = Convert.ToString(item.IGSTValueQty);
                }
                if (mode == "ADD")
                {
                    if (lblTotSOQty.Text != "")
                    {

                        TotSOQty = decimal.Round((Convert.ToDecimal(Quantity)) + (Convert.ToDecimal(lblTotSOQty.Text)), 2);
                        lblTotSOQty.Text = TotSOQty.ToString();
                    }
                    else
                    {
                        lblTotSOQty.Text = Quantity.ToString();

                    }
                }
                else
                {
                    if (lblTotSOQty.Text != "")
                    {

                        TotSOQty = decimal.Round((Convert.ToDecimal(lblTotSOQty.Text)) + (Convert.ToDecimal(Quantity)), 2);
                        lblTotSOQty.Text = TotSOQty.ToString();
                    }
                    else
                    {
                        lblTotSOQty.Text = Quantity.ToString();

                    }

                }
                txtTaxAmt.Text = Convert.ToString(Convert.ToDecimal(lblIGST.Text) + Convert.ToDecimal(lblSGST.Text) + Convert.ToDecimal(lblCGST.Text));
                item.SubTotal = decimal.Round(Convert.ToDecimal(txtTotNetAmt.Text) + Convert.ToDecimal(txtTaxAmt.Text), 2).ToString("#,##0.##");
                txtTotalPrice.Text = item.SubTotal;//Convert.ToSt

            }

            UpdatePanel1.Update();
            upSOItems.Update();
        }


        protected void chkSameAbove_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSameAbove.Checked == true)
            {
                //txtShipTo.Text = txtCustName.Text;
                txtShipAddress.Text = txtAddress.Text;
                txtContactNumber.Text = txtMobileNo.Text;
                txtShiptoEmailId.Text = txtCustEmailID.Text;
                Session["ShipTOID"] = Session["CustomerID"].ToString();
            }
            else
            {
                //txtShipTo.Text = "";
                txtShipAddress.Text = "";
                txtContactNumber.Text = "";
                txtShiptoEmailId.Text = "";
                Session["ShipTOID"] = null;
            }
        }

        protected void txtQty_TextChanged(object sender, EventArgs e)
        {
            //DataSet ds = new DataSet();
            /* ItemPriceDTO itemPriceDTO = new ItemPriceDTO();*/
            //proc_CEMSRevamp_ModelNoSearch_Web
            //string City = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerCity"];
            //string PriceGroup = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["PriceGroup"];
            //string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            //string DStateID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
            //try
            //{

            //        itemPriceDTO = QSDataAccess.FindItemPrice(Convert.ToInt32(ItemId), Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, TransactionType.SalesOrder);
            //        ds = QSDataAccess.GetDealerMarginAndDiscount(DealerID, Convert.ToInt32(ItemId), Convert.ToInt32(DStateID));
            //        if (Common.IsValidDataSet(ds))
            //        {
            //            itemPriceDTO.DealerMarginPrec = Convert.ToDecimal(ds.Tables[0].Rows[0]["Margin"].ToString());
            //            //itemPriceDTO.LocalVat = Convert.ToDecimal(ds.Tables[1].Rows[0]["Local_Vat"].ToString());
            //        }
            //        else
            //        {
            //            itemPriceDTO.DealerMarginPrec = 0;

            //        }

            //        SetsalesorderDTO(itemPriceDTO);
            //        ManageSession(SODTO);


            //    //if (ddlSOType.SelectedItem.Text == "E1 Sale")
            //    //{
            //    //    itemPriceDTO = QSDataAccess.FindItemPrice(Convert.ToInt32(ItemId), Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.E1Sales, TransactionType.SalesOrder);
            //    //    ds = QSDataAccess.GetDealerMarginAndDiscount(DealerID, Convert.ToInt32(ItemId), Convert.ToInt32(DStateID));
            //    //    if (Common.IsValidDataSet(ds))
            //    //    {
            //    //        itemPriceDTO.DealerMarginPrec = Convert.ToDecimal(ds.Tables[0].Rows[0]["Margin"].ToString());
            //    //        itemPriceDTO.LocalVat = Convert.ToDecimal(ds.Tables[1].Rows[0]["Local_Vat"].ToString());
            //    //    }
            //    //    else
            //    //    {
            //    //        itemPriceDTO.DealerMarginPrec = 0;

            //    //    }
            //    //    SetsalesorderDTO(itemPriceDTO);
            //    //    ManageSession(SODTO);
            //    //}


            //}
            //catch (Exception)
            //{
            //    throw;
            //}


        }

        protected void txtSUOMQty_TextChanged(object sender, EventArgs e)
        {
            CalculateItemPrice();

        }

        private void SetsalesorderDTO(ItemPriceDTO itemPriceDTO)
        {
            try
            {

                SODTO.Subtotal = itemPriceDTO.Subtotal;

                SODTO.MRP = itemPriceDTO.MRP;
                //Commented For GST
                //if (ddlSOType.SelectedItem.Text == "E1 Sale")
                //{
                //    SODTO.Basicprice = itemPriceDTO.DealerE1SalesPrice;
                //}
                //else
                //{
                //   SODTO.Basicprice = itemPriceDTO.Basicprice;
                //}

                //Commented For GST End
                //if (ddlSOType.SelectedItem.Text == "3rd Party Supply")
                //{
                //    obj.Basicprice = (obj.BPAD + obj.BPADE1C);
                //    txtDSalesPrice.Text = (obj.BPAD + obj.BPADE1C).ToString("#,##0.##");
                //}
                //else
                //{
                //    obj.Basicprice = obj.Basicprice;
                //    txtDSalesPrice.Text = obj.BPAD.ToString("#,##0.##");
                //}
                //SODTO.BPADE1C = SODTO.BPAD * SODTO.E1Commission;
                if (ddlSOType.SelectedItem.Text == "3rd Party Supply")
                {
                    SODTO.Basicprice = itemPriceDTO.DealerE1SalesPrice;
                }
                else
                {
                    SODTO.Basicprice = itemPriceDTO.Basicprice;
                }
                //Commented For GST
                //SODTO.ExciseDuty = 0;
                //SODTO.E1Commission = (itemPriceDTO.E1CommissionPer / 100);
                //Commented For GST End
                SODTO.DLP = itemPriceDTO.DLP;
                SODTO.GSTSetoff = itemPriceDTO.GSTSetoff;
                SODTO.DealerMarginValue = (SODTO.DLP) * (itemPriceDTO.DealerMarginPrec / 100);
                
                try
                {
                    ddlMFPLDiscType.SelectedValue = itemPriceDTO.DiscountType;
                    SODTO.DiscountType = Convert.ToInt32(itemPriceDTO.DiscountType);
                }
                catch
                {
                }

                txtMFPLDiscount.Text = Convert.ToString(itemPriceDTO.DiscountValue);
                SODTO.DiscountValue = itemPriceDTO.DiscountValue;
                if (ddlMFPLDiscType.SelectedValue == "1")
                {
                    SODTO.DiscountAmount = Convert.ToString(itemPriceDTO.DiscountValue);
                }
                else
                {

                    SODTO.DiscountAmount = Convert.ToString(SODTO.DLP * (itemPriceDTO.DiscountValue / 100));

                }

                try
                {
                    ddlDealerDiscType.SelectedValue = Convert.ToString(itemPriceDTO.Dealerdisctype);

                }

                catch
                {

                }
                if (ddlDealerDiscType.SelectedValue == "1")
                {
                    SODTO.DealerDiscountAmount = itemPriceDTO.DealerDiscValue;
                }
                else
                {

                    SODTO.DealerDiscountAmount = SODTO.DLP * (itemPriceDTO.DealerDiscValue / 100);

                }
                txtDealersDiscount.Text = Convert.ToString(itemPriceDTO.DealerDiscValue);
                SODTO.Dealerdisctype = itemPriceDTO.Dealerdisctype;
                SODTO.DealerDiscValue = itemPriceDTO.DealerDiscValue;
                SODTO.TotalDiscount = Convert.ToDecimal(SODTO.DealerDiscountAmount) + Convert.ToDecimal(SODTO.DiscountAmount);

                txtDiscount.Text = Convert.ToString(SODTO.TotalDiscount);

                //27 june 2017
                //SODTO.BPAD = Convert.ToDecimal(SODTO.DLP) - SODTO.TotalDiscount;
                if (SODTO.TotalDiscount > 0)
                {
                    SODTO.BPAD = Convert.ToDecimal(SODTO.Basicprice) - SODTO.TotalDiscount ;
                }
                else
                {
                    SODTO.BPAD = SODTO.Basicprice;
                }
                //Commented For GST
                //if (ddlSOType.SelectedValue == "4")
                //{
                //    itemPriceDTO.AbateValue = Convert.ToDecimal((SODTO.MRP) * (itemPriceDTO.AbatementPercent / 100));

                //    itemPriceDTO.AbatementMRP = (Convert.ToDecimal(SODTO.MRP - itemPriceDTO.AbateValue));

                //    itemPriceDTO.ExciseDuty1 = (Convert.ToDecimal((itemPriceDTO.AbatementMRP) * (itemPriceDTO.ExciseDuty / 100)));//

                //    SODTO.AbatementMRP = itemPriceDTO.AbatementMRP;
                //    SODTO.AbatementPercent = itemPriceDTO.AbatementPercent;
                //    SODTO.Abatement = itemPriceDTO.AbateValue;

                //    SODTO.ExciseDuty = itemPriceDTO.ExciseDuty1;

                //    SODTO.Basicprice = Decimal.Round(SODTO.BPAD + SODTO.ExciseDuty, 2);
                //    SODTO.BPAD = SODTO.Basicprice;
                //}
                //Commented For GST END
                if (Session["SEZCustomer"].ToString() == "1")
                {
                    SODTO.CGST = 0;
                    SODTO.SGST = 0;
                    SODTO.IGST = 0;
                    SODTO.UGST = 0;
                }
                else
                {
                    SODTO.CGST = itemPriceDTO.CGST;
                    SODTO.SGST = itemPriceDTO.SGST;
                    SODTO.IGST = itemPriceDTO.IGST;
                    SODTO.UGST = itemPriceDTO.UGST;


                }
                if (Session["CustomerState"].ToString() == Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString())
                {
                    SODTO.SGSTValue = (Convert.ToDecimal((SODTO.BPAD) * (itemPriceDTO.SGST / 100)));
                    SODTO.CGSTValue = (Convert.ToDecimal((SODTO.BPAD) * (itemPriceDTO.CGST / 100)));
                    SODTO.IGST = 0;
                    SODTO.IGSTValue = 0;
                }
                else
                {
                    SODTO.SGSTValue = 0;
                    SODTO.CGSTValue = 0;
                    SODTO.IGSTValue = (Decimal.Round(Convert.ToDecimal((SODTO.BPAD) * (itemPriceDTO.IGST / 100)), 2));
                }

                txtDSalesPrice.Text = Convert.ToString(SODTO.BPAD);// + SODTO.SGSTValue + SODTO.CGSTValue + SODTO.IGSTValue

                txtSalesPrice.Text = Decimal.Round(SODTO.Basicprice, 2).ToString("#,##0.##");


                txtMRP.Text = Decimal.Round(SODTO.MRP, 2).ToString("#,##0.##");

                //SODTO.MRPVAlue = Convert.ToString(Decimal.Round(Convert.ToDecimal(txtDSalesPrice.Text) * Convert.ToDecimal(txtQty.Text), 2));
                //txtItemPrice.Text = SODTO.MRPVAlue;
                txtSPWV.Text = Convert.ToString(Decimal.Round(Convert.ToDecimal(txtDSalesPrice.Text) * Convert.ToDecimal(txtQty.Text), 2));
                SODTO.itemprice = txtSPWV.Text;
                SODTO.TotalDiscount = Convert.ToDecimal((txtDiscount.Text).Replace(",", ""));
                SODTO.MFPLDiscId = itemPriceDTO.MFPLDiscId;
                SODTO.CGSTValueQty = (SODTO.CGSTValue) * Convert.ToDecimal(txtQty.Text);
                SODTO.SGSTValueQty = (SODTO.SGSTValue) * Convert.ToDecimal(txtQty.Text);
                SODTO.IGSTValueQty = (SODTO.IGSTValue) * Convert.ToDecimal(txtQty.Text);
                SODTO.UGSTValueQty = (SODTO.UGSTValue) * Convert.ToDecimal(txtQty.Text);

                lblItemCGST.Text = Convert.ToString(Decimal.Round(SODTO.CGSTValueQty, 2));
                lblItemSGST.Text = Convert.ToString(Decimal.Round(SODTO.SGSTValueQty, 2));
                lblItemIGST.Text = Convert.ToString(Decimal.Round(SODTO.IGSTValueQty, 2));
                lblItemTax.Text = Convert.ToString(Decimal.Round(((SODTO.CGSTValueQty) + (SODTO.SGSTValueQty) + (SODTO.IGSTValue)), 2));

                lblItemTotal.Text = Convert.ToString(Convert.ToDecimal(lblItemTax.Text) + Convert.ToDecimal(txtSPWV.Text));
                SODTO.MRPVAlue = lblItemTotal.Text;
                //txtItemPrice.Text = SODTO.MRPVAlue;
                upSOItems.Update();

            }
            catch (Exception)
            {

                throw;
            }
        }
        //--------------------------------Line Commented by Paresh Code 20160323--------------------------------
        //protected void ddlPaymentTerms_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DateTime dtDueDate;
        //    if (ddlPaymentTerms.SelectedIndex > 0)
        //    {
        //        if (txtDeliveryDate.Text != "")
        //        {
        //            dtDueDate = DateTime.Parse(txtDeliveryDate.Text);
        //            txtDueDate.Text = Convert.ToString(dtDueDate.AddDays(Convert.ToInt32(ddlPaymentTerms.SelectedItem.Text)).ToString("dd MMM yyyy"));
        //        }
        //        // DateTime.Now.ToString("dd MMM yyyy");
        //    }
        //}
        //------------------------------------------------------------------------------------------------------


        private void fillTempGrid(string pNumber)
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@SONumber", pNumber);
            ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMS_GetSOTaxess", param);
            
            Session["TaxDetails"] = ds.Tables[0];
        }

        private void deleteItems(string sONo, string itemId, string txId)
        {
            bool result;
            string deletequery = "Proc_CEMSRevamp_DeleteSOTaxes";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@SOnumber", sONo);
            param[1] = new SqlParameter("@ItemId", itemId);
            param[2] = new SqlParameter("@taxId", txId);
            result = Convert.ToBoolean(DBConnection.ExecuteNonQuery(deletequery, param));
            if (result == true)
            {
                DBConnection.Show("Tax Deleted Deleted");
            }
            // throw new NotImplementedException();
        }



        [WebMethod(EnableSession = true)]
        public static string DisplayItemPriceInformation(int id)
        {
            var model = (SalesOrderViewModel)HttpContext.Current.Session["SalesOrder"];
            var obj = model.SalesOrderNew.SingleOrDefault(m => m.index == id);
            return ItemPriceExtensionMethod.SOItemPriceHTML(obj);

        }
        //--------------------------------Paresh Code 20160323--------------------------------
        protected void txtPaymentTermsDays_TextChanged(object sender, EventArgs e)
        {
            CalculateDueDate();
        }
        //-------------------------------------------------------------------------------------
        protected void ddlDealerDiscType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtDealersDiscount.Enabled = true;
            CalculateDealerDiscount();
        }

        protected void txtDeliveryDate_TextChanged(object sender, EventArgs e)
        {
            CalculateDueDate();
        }

        private void CalculateDueDate()
        {
            if (txtPaymentTermsDays.Text != "")
            {
                if (txtDeliveryDate.Text != "")
                {
                    DateTime dtDueDate = DateTime.Parse(txtDeliveryDate.Text);
                    txtDueDate.Text = Convert.ToString(dtDueDate.AddDays(Convert.ToInt32(txtPaymentTermsDays.Text)).ToString("dd MMM yyyy"));

                }
                UpdatePanel3.Update();
            }
        }

        protected void rptMyCart_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string command = e.CommandName;

            string ItemNo = e.CommandArgument.ToString();
            if (command == "Edit")
            {
                InLineItemEdit(Convert.ToInt32(ItemNo));
                //RaiseBubbleEvent(e.CommandSource, new EventArgs());
            }

            if (command == "Delete")
            {
                InlineItemRemove(Convert.ToInt32(ItemNo));
            }
        }


        protected void txtRoundOff_TextChanged(object sender, EventArgs e)
        {
            decimal totAmt = 0;
            if (txtTotalPrice.Text != "")
            {
                SalesOrderViewModel model = (SalesOrderViewModel)Session["SalesOrder"];
                ManageCartTotal(model, "ADD");


                txtTotalPrice.Text = Convert.ToString(Decimal.Round(Convert.ToDecimal(txtTotalPrice.Text) - Convert.ToDecimal(txtRoundOff.Text), 0));
            }
        }

        protected void ddlShipTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet dsDetails = new DataSet();
            String CommandString = "proc_MFPL_GetShipToDetails";
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@ShipToId", ddlShipTo.SelectedValue.ToString());
            try
            {
                dsDetails = DBConnection.ExecuteDataSetSPDB(CommandString, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {

                txtShipAddress.Text = dt.Rows[0]["Address1"].ToString();

                Session["ShipTOID"] = dt.Rows[0]["shiptoid"].ToString();

            }
        }


        protected void btnCustomersubmit_Click(object sender, EventArgs e)
        {
            SaveCustomer();
        }

        private void SaveCustomer()
        {
            CustomerMaster1DataAccess customerMaster1DataAccess = new CustomerMaster1DataAccess();
            CustomerMasterDTO customermasterDTO = new CustomerMasterDTO();
            string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            customermasterDTO.DealerID = Convert.ToInt32(DealerId);
            customermasterDTO.CustomerName = txtCustomerName.Text;
            customermasterDTO.Alias = txtAlias.Text;
            customermasterDTO.Alias2 = txtAlias2.Text;
            customermasterDTO.Address1 = txtAddress1.Text;
            customermasterDTO.Address2 = txtAddress2.Text;
            customermasterDTO.Location = txtLocation.Text;
            customermasterDTO.Email = txtEmail.Text;
            customermasterDTO.MobileNo = txtMobile.Text;
            customermasterDTO.PhoneNo = txtPhone.Text;
            customermasterDTO.Pincode = txtpincode.Text;
            customermasterDTO.RegionID = Convert.ToInt32(ddlRegion.SelectedValue.ToString());
            customermasterDTO.PriceCondition = ddlPriceGroup.SelectedValue.ToString();
            customermasterDTO.CustomerStatus = "2";
            //insert
            DataSet result1 = customerMaster1DataAccess.InsertCustomer(customermasterDTO);
            CleareData();

        }

        public void CleareData()
        {
            txtCustomerName.Text = "";
            txtAlias.Text = "";
            txtAlias2.Text = "";
            txtAddress1.Text = "";
            txtAddress2.Text = "";
            txtLocation.Text = "";
            txtEmail.Text = "";
            txtMobile.Text = "";
            txtPhone.Text = "";
            txtpincode.Text = "";
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "QuickSaleHelp.aspx"));
        }

        protected void ddlSUOM_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateItemPrice();
        }

        protected void btnShiptoSumbit_Click(object sender, EventArgs e)
        {
            Saveshipto();
        }



        private void Saveshipto()
        {
            if (Session["CustomerID"] != null)
            {
                ShiptoDTO shiptodto = new ShiptoDTO();
                ShipToDataAccess shiptodataAccess = new ShipToDataAccess();
                shiptodto.shiptoName = txtShipttoName.Text;
                shiptodto.PhoneNo = txtShipPhoneNo.Text;
                shiptodto.MobileNo = txtToMobilNo.Text;
                shiptodto.StateID = ddlShipToState.SelectedValue;
                shiptodto.District = ddlshipToDstrict.SelectedValue;
                shiptodto.Location = ShipToLocation.Text;
                shiptodto.Address1 = ShipToAddress1.Text;
                shiptodto.Address2 = ShipToAddress2.Text;

                shiptodto.CustomerID = Convert.ToInt32(Session["CustomerID"]);

                DataSet result = shiptodataAccess.InsertShiptoDetails(shiptodto);
                var CustomerID = Session["CustomerID"].ToString();
                FillShipToData(CustomerID);

                ClearData();
            }
        }

        protected void rptMyCart_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                if (Request.QueryString["SOID"] != null && Request.QueryString["CommandType"] == "View")
                {
                    try
                    {
                        LinkButton lnkEdit = (LinkButton)e.Item.FindControl("lnkEdit");
                        LinkButton lnkDelete = (LinkButton)e.Item.FindControl("lnkDelete");
                        lnkEdit.Visible = false;
                        lnkDelete.Visible = false;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
        }
        private void ClearData()
        {

            ShipToAddress1.Text = "";
            ShipToAddress2.Text = "";
            txtToMobilNo.Text = "";
            txtShipPhoneNo.Text = "";
            txtShipttoName.Text = "";
            ShipToLocation.Text = "";

        }

        public void CalculateItemPrice()
        {
            if (txtSUOMQty.Text != "")
            {
                ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
                DataSet ds = new DataSet();
                DataSet dsDiscount = new DataSet();
                string CustomerId = "";
                decimal ChangeQty = 0;
                if (txtDiscription.Text != "")
                {
                    string City = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerCity"];
                    string PriceGroup = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["PriceGroup"];
                    string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                    string DStateID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
                    if (Session["CustomerID"] != null)
                    {
                        CustomerId = Session["CustomerID"].ToString();
                    }

                    else
                    {
                        CustomerId = "0";
                    }
                    try
                    {
                        int item = Convert.ToInt32(Session["ItemId"].ToString());

                        if (ddlPriceTYpe.SelectedValue == "1")
                        {
                            itemPriceDTO = QSDataAccess.FindItemPrice(item, Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, TransactionType.SalesOrder, DealerID, CustomerId);
                        }
                        else
                        {
                            itemPriceDTO = QSDataAccess.FindItemOldPrice(item, Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, TransactionType.SalesOrder, DealerID, CustomerId);
                        }
                        ds = QSDataAccess.GetDealerMarginAndDiscount(DealerID, Convert.ToInt32(Session["ItemId"].ToString()), Convert.ToInt32(DStateID), CustomerId);
                        dsDiscount = SODA.GetMFPLDiscount(Convert.ToInt32(Session["ItemId"].ToString()), CustomerId);
                        if (Common.IsValidDataSet(ds))
                        {
                            itemPriceDTO.DealerMarginPrec = Convert.ToDecimal(ds.Tables[0].Rows[0]["Margin"].ToString());


                        }
                        else
                        {
                            itemPriceDTO.DealerMarginPrec = 0;

                        }

                        if (dsDiscount.Tables[0].Rows.Count > 0)
                        {
                            if (dsDiscount.Tables[0].Rows[0]["IsDiscountApplicable"].ToString() == "1")
                            {
                                itemPriceDTO.DiscountType = dsDiscount.Tables[0].Rows[0]["DiscountType"].ToString();
                                itemPriceDTO.DiscountValue = Convert.ToDecimal(dsDiscount.Tables[0].Rows[0]["DiscountValue"].ToString());
                                itemPriceDTO.MFPLDiscId = Convert.ToInt32(dsDiscount.Tables[0].Rows[0]["DiscountID"].ToString());
                            }
                        }

                        if (ds.Tables[2].Rows.Count > 0)
                        {
                            if (ds.Tables[2].Rows[0]["IsDiscountApplicable"].ToString() == "1")
                            {
                                itemPriceDTO.Dealerdisctype = Convert.ToInt32(ds.Tables[2].Rows[0]["DiscountType"].ToString());
                                itemPriceDTO.DealerDiscValue = Convert.ToDecimal(ds.Tables[2].Rows[0]["DiscountValue"].ToString());
                            }

                        }
                        if (ddlSUOM.SelectedValue == "1")
                        {

                            txtQty.Text = txtSUOMQty.Text;

                            //ManageSession(SODTO);
                        }

                        else
                        {
                            DataSet ds1 = SODA.GetSalesQuantityForConversion(ddlSUOM.SelectedValue, Session["ItemId"].ToString(), Convert.ToInt32(DStateID));
                            if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
                            {
                                ChangeQty = Convert.ToDecimal(ds1.Tables[0].Rows[0]["SalesUnitQty"].ToString());
                            }
                            txtQty.Text = Convert.ToString(Convert.ToDecimal(txtSUOMQty.Text) * ChangeQty);

                        }
                        SetsalesorderDTO(itemPriceDTO);
                        ManageSession(SODTO);
                    }
                    catch (Exception)
                    {
                        throw;
                    }

                }
                else
                {
                    uscMsgBox1.AddMessage("Please Select Material First", uscMsgBox.enmMessageType.Attention);

                    // DisplayMeassges("Please Select Material First", "");
                    //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Material First')", true);

                }
            }

        }

        protected void ddlPriceTYpe_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateItemPrice();
        }
    }


}
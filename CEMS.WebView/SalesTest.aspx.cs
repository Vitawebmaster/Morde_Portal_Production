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
using System.Text;
using DataAccess;
using CEMS.WebView.UserControls;


namespace CEMS.WebView
{
    public partial class SalesTest : System.Web.UI.Page
    {
        SalesOrderViewModel sessionModel = new SalesOrderViewModel();
        ISalesOrderCreationPresenter salesOrderCreationPresenter = (new Resolver()).ResolveSalesOrderPresenter();
        SalesOrderCreationDataAccess SODA = new SalesOrderCreationDataAccess();
        SalesOrderDTO SODTO = new SalesOrderDTO();

        PurchaseOrderDataAccess PODA = new PurchaseOrderDataAccess();
        //static public string ItemId;
        DataTable dtPart = new DataTable();
        DataTable dtTaxDetails = new DataTable();
        DataTable dtTax = new DataTable();

        public string DStateID;

        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox2.MsgBoxAnswered += MessageAnswered1;
            //if (!this.IsPostBack)
            //{

            //}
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
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Create Sales Order";
                //GetObjectTypeId("CreateSalesOrder.aspx");
                Session.Remove("SalesOrder");
                Session.Remove("ItemNo");
                Session["DealerStateId"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                SetData();
                GetObjectTypeId("CreateSalesOrder.aspx");

                if (Request.QueryString["SalesOrderNumber"] != null)
                {
                    if (Convert.ToInt32(Request.QueryString["SalesOrderNumber"].ToString()) > 0)
                    {
                        int SONumber = Convert.ToInt32(Request.QueryString["SalesOrderNumber"].ToString());
                        hdnSalesOrderId.Value = SONumber.ToString();
                        // PurchaseOrderDTONew poDto = new PurchaseOrderDTONew();
                        SalesOrderViewModel viewModel = new SalesOrderViewModel();
                        viewModel.SalesOrderNew = SODA.GetSODetailsForEdit(SONumber);//DLPQty

                        Session["SalesOrder"] = viewModel;

                        BindItemGrid(viewModel);

                        SetData();
                        var result = viewModel.SalesOrderNew.Where(model => model.SalesOrdrNo == Request.QueryString["SalesOrderNumber"].ToString()).FirstOrDefault();
                        //ddlUOM.SelectedValue = viewModel.SalesOrderNew.Where(model => model.SalesOrdrNo == Request.QueryString["SalesOrderNumber"].ToString()).First().UOMID;
                        txtCustName.Text = result.CustomerName;
                        Session["CustomerID"] = result.CustomerId;
                        ddlSOType.SelectedValue = Convert.ToString(result.SalesType);
                        //ddlPaymentTerms.SelectedValue = result.paymenttermid;
                        txtPaymentTermsDays.Text = result.paymenttermid;
                        ddlTaxType.SelectedValue = result.TaxType;
                        Session["ShipTOID"] = result.ShipToID;

                        txtShipToCustomer.Text = result.ShipToCustomer;
                        Session["ShipToCustomerID"] = result.ShipToCustomerId;
                        txtShipAddress.Text = result.ShipToaddress;


                        //
                        lblBalance.Text = result.ARBalance.ToString("#,##0.##");
                        //
                        txtDeliveryDate.Text = Convert.ToDateTime(result.DeliveryDate).ToString("dd MMM yyyy");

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

                        txtTaxValue.Text = Convert.ToString(result.taxvalue);
                        txtTaxAmt.Text = result.Taxamt;
                        txtSODate.Text = Convert.ToDateTime(result.CreationDate).ToString("dd MMM yyyy");
                        ManageCartTotal(viewModel, "ADD");
                        //fillDealerStateID();
                        //po = GetPONumber();
                        btnSubmit.Visible = true;
                    }

                }
                else if (Request.QueryString["SOID"] != null && Request.QueryString["CommandType"] == "View")
                {
                    txtCustName.Enabled = false;
                    txtShipToCustomer.Enabled = false;
                    txtAddress.Enabled = false;
                    txtShipAddress.Enabled = false;
                    ddlTaxType.Enabled = false;
                    txtDeliveryDate.Enabled = false;
                    txtBillNo.Enabled = false;
                    txtBillDate.Enabled = false;
                    txtDueDate.Enabled = false;
                    ddlTaxType.Enabled = false;
                    txtTaxValue.Enabled = false;
                    txtPaymentTermsDays.Enabled = false;
                    txtSODate.Enabled = false;
                    ddlSOType.Enabled = false;
                    divHide.Visible = false;
                    ddlShipTo.Visible = false;

                    if (Convert.ToInt32(Request.QueryString["SOID"].ToString()) > 0)
                    {
                        int SONumber = Convert.ToInt32(Request.QueryString["SOID"].ToString());
                        hdnSalesOrderId.Value = SONumber.ToString();
                        SalesOrderViewModel viewModel = new SalesOrderViewModel();
                        viewModel.SalesOrderNew = SODA.GetSODetailsForEdit(SONumber);

                        Session["SalesOrder"] = viewModel;

                        BindItemGrid(viewModel);

                        SetData();
                        var result = viewModel.SalesOrderNew.Where(model => model.SalesOrdrNo == Request.QueryString["SOID"].ToString()).FirstOrDefault();
                        txtCustName.Text = result.CustomerName;
                        Session["CustomerID"] = result.CustomerId;
                        ddlSOType.SelectedValue = Convert.ToString(result.SalesType);
                        txtPaymentTermsDays.Text = result.paymenttermid;
                        ddlTaxType.SelectedValue = result.TaxType;
                        Session["ShipTOID"] = result.ShipToID;
                        txtShipToCustomer.Text = result.ShipToCustomer;
                        Session["ShipToCustomerID"] = result.ShipToCustomerId;
                        txtShipAddress.Text = result.ShipToaddress;
                        lblBalance.Text = result.ARBalance.ToString("#,##0.##");
                        txtDeliveryDate.Text = Convert.ToDateTime(result.DeliveryDate).ToString("dd MMM yyyy");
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

                        txtTaxValue.Text = Convert.ToString(result.taxvalue);
                        txtTaxAmt.Text = result.Taxamt;
                        txtSODate.Text = Convert.ToDateTime(result.CreationDate).ToString("dd MMM yyyy");
                        ManageCartTotal(viewModel, "ADD");
                        btnSubmit.Visible = false;
                    }

                }

                else
                {
                    txtDealersDiscount.Enabled = false;
                    btnSubmit.Visible = false;
                }

            }


        }

        private void GetObjectTypeId(string ObjectType)
        {
            int ObjectTypeId = SODA.GetObjectType(ObjectType);
            Session["ObjectTtype"] = ObjectTypeId;
        }

        private void SetData()
        {
            //hfdealerStateId.Value = Session["DealerStateId"].ToString();
            AutoCompleteExtenderDescription.ContextKey = Session["DealerID"].ToString();
            autoCustomerName.ContextKey = Session["DealerID"].ToString();
            autoCompleteShipToCust.ContextKey = Session["DealerID"].ToString();

            FillShipState();
            FillDropDown();
            fillUOM();

            ddlSOType.SelectedValue = "0";
            txtSODate.Text = DateTime.Now.ToString("dd MMM yyyy");

        }

        private void ManageSession(SalesOrderDTO salesorderDTO, String ItemDescription)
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

                    obj.Description = ItemDescription;
                    obj.ItemCode = txtSearchProd.Text;
                    obj.MRPVAlue = salesorderDTO.MRPVAlue;
                    obj.UOM = ddlUOM.SelectedItem.Text;
                    obj.UOMID = ddlUOM.SelectedValue;
                    obj.ItemPrice = salesorderDTO.MRPVAlue;
                    obj.DealerSellingPrice = salesorderDTO.DealerSellingPrice;
                    // obj.MRP = Convert.ToDecimal(txtMRP.Text);
                    obj.Quantity = txtQty.Text;
                    obj.ModelID = Session["ItemId"].ToString();
                    obj.index = 1;
                    obj.ItemNo = 1 * 10;
                    Session["ItemNo"] = obj.ItemNo;
                    //popup item price
                    obj.SalesOrdrNo = "0";
                    obj.SOItemID = 0;
                    obj.MRP = salesorderDTO.MRP;
                    obj.ItemPrice = txtItemPrice.Text;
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
                    obj.Abatement = salesorderDTO.Abatement;
                    obj.AbatementMRP = salesorderDTO.AbatementMRP;
                    obj.AbatementPercent = salesorderDTO.AbatementPercent;
                    obj.Freight = salesorderDTO.Freight;
                    obj.ExciseDuty = salesorderDTO.ExciseDuty;
                    obj.SchemeId = salesorderDTO.SchemeId;
                    // txtSalesPrice.Text = obj.Basicprice.ToString();
                    lblBalance.Text = obj.ARBalance.ToString("#,##0.##");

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

                        //update the session values
                        //var obj = sessionModel.SalesOrderNew.SingleOrDefault(model => model.index == itemId);
                        var obj = sessionModel.SalesOrderNew.SingleOrDefault(model => model.ItemNo == ItemNo);
                        obj.Description = ItemDescription;
                        obj.ItemCode = txtSearchProd.Text;
                        obj.UOM = ddlUOM.SelectedItem.Text;
                        obj.UOMID = ddlUOM.SelectedValue;
                        obj.Description = txtDiscription.Text;
                        obj.ItemCode = txtSearchProd.Text;
                        obj.Basicprice = salesorderDTO.Basicprice;
                        obj.DealerSellingPrice = salesorderDTO.DealerSellingPrice;
                        //obj.DealerSellingPrice= txtSalesPrice.Text ;
                        //obj.MRP =Convert.ToDecimal( txtMRP.Text);

                        //obj.ItemPrice = txtItemPrice.Text;
                        //  obj.ItemPrice = txtItemPrice.Text;
                        obj.ItemPrice = txtItemPrice.Text;

                        obj.Quantity = txtQty.Text;
                        obj.ModelID = Session["ItemId"].ToString();

                        txtSalesPrice.Text = obj.Basicprice.ToString("#,##0.##");

                        //txtMRP.Text = Convert.ToString(obj.MRP);
                        //txtItemPrice.Text = Convert.ToString(Convert.ToDecimal(obj.Basicprice) * (Convert.ToDecimal(txtQty.Text)));
                        //item price 

                        obj.E1Commission = salesorderDTO.E1Commission;
                        obj.E1CommissionPer = salesorderDTO.E1CommissionPer;
                        obj.E1CommissionPerQty = salesorderDTO.E1CommissionPerQty;

                        if (obj.AddedFromUI == true)
                        {
                            obj.SalesOrdrNo = "0";
                            obj.SOItemID = 0;
                            obj.IsActive = true;
                        }
                        obj.MRP = obj.MRP;

                        obj.Basicprice = obj.Basicprice;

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
                        obj.Abatement = salesorderDTO.Abatement;
                        obj.AbatementMRP = salesorderDTO.AbatementMRP;
                        obj.AbatementPercent = salesorderDTO.AbatementPercent;
                        obj.Freight = salesorderDTO.Freight;
                        obj.ExciseDuty = salesorderDTO.ExciseDuty;
                    }
                    else
                    {
                        //add new object into session
                        SalesOrderDTONew obj = new SalesOrderDTONew();
                        obj.Description = ItemDescription;
                        obj.ItemCode = txtSearchProd.Text;
                        obj.UOM = ddlUOM.SelectedItem.Text;
                        obj.UOMID = ddlUOM.SelectedValue;
                        //obj.Description = txtDiscription.Text;
                        obj.ItemCode = txtSearchProd.Text;

                        obj.DealerSellingPrice = salesorderDTO.DealerSellingPrice;

                        obj.Quantity = txtQty.Text;
                        obj.ModelID = Session["ItemId"].ToString();
                        txtQty.Text = obj.Quantity;
                        //txtSalesPrice.Text = Convert.ToString(obj.Basicprice);
                        ////txtMRP.Text = Convert.ToString(obj.MRP);
                        //txtItemPrice.Text = Convert.ToString(Convert.ToDecimal(obj.Basicprice) * (Convert.ToDecimal(txtQty.Text)));
                        // obj.Quantity = txtQty.Text;
                        //obj.ItemPrice = txtItemPrice.Text;
                        // obj.ItemPrice = salesorderDTO.MRPVAlue;
                        obj.ItemPrice = txtItemPrice.Text;
                        //obj.ModelID = ItemId;
                        obj.AddedFromUI = true;
                        obj.IsActive = true;
                        //item price 

                        if (obj.AddedFromUI == true)
                        {
                            obj.SalesOrdrNo = "0";
                            obj.SOItemID = 0;
                        }
                        obj.MRP = salesorderDTO.MRP;

                        obj.Basicprice = salesorderDTO.Basicprice;

                        //obj.DiscountValuePercent = salesorderDTO.DiscountValuePercent;

                        //obj.DiscountvalueINR = salesorderDTO.DiscountvalueINR;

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
                        // txtSalesPrice.Text = obj.Basicprice.ToString();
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
                        Session["ItemNo"] = obj.ItemNo;
                        obj.Abatement = salesorderDTO.Abatement;
                        obj.AbatementMRP = salesorderDTO.AbatementMRP;
                        obj.AbatementPercent = salesorderDTO.AbatementPercent;
                        obj.Freight = salesorderDTO.Freight;
                        obj.ExciseDuty = salesorderDTO.ExciseDuty;
                        obj.SchemeId = salesorderDTO.SchemeId;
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
            ds1 = salesOrderCreationPresenter.FillDropdown();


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

            if (ds1.Tables[4].Rows.Count > 0)
            {
                ddlTaxType.DataSource = ds1.Tables[4];
                ddlTaxType.DataTextField = "TaxType";
                ddlTaxType.DataValueField = "TaxTypeID";
                ddlTaxType.DataBind();
            }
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
        }

        private void fillUOM()
        {
            DataSet ds1 = new DataSet();
            ds1 = salesOrderCreationPresenter.GetUnitOfMeasure();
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

            //DataSet dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "Proc_CEMSRevamp_GetCustomersForSO");
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);

            List<string> customers = new List<string>();

            string CName;
            String Cid;
            string Html = "";

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                CName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                //CName = row["CustomerName"].ToString();
                customers.Add(item);
            }

            return customers;
        }

        protected void txtCustName_TextChanged(object sender, EventArgs e)
        {
            resetCustomerDetails();
            if (txtCustName.Text != "")
            {
                DataSet dsDetails = new DataSet();
                string CustId = hfCustomerId.Value;
                string contextKey = Session["DealerID"].ToString();


                SqlParameter[] parameter = new SqlParameter[3];

                parameter[0] = new SqlParameter("@prefixText", null);
                parameter[1] = new SqlParameter("@selectDetails", CustId);
                parameter[2] = new SqlParameter("@DealerID", contextKey);
                dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);
                if (dsDetails.Tables[0] != null)
                {
                    DataTable dt = dsDetails.Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        txtMobileNo.Text = dt.Rows[0]["PhoneNo"].ToString();
                        txtAddress.Text = dt.Rows[0]["Address"].ToString();
                        txtCustName.Text = dt.Rows[0]["CustomerName"].ToString();
                        txtCustEmailID.Text = dt.Rows[0]["Email"].ToString();
                        txtPaymentTermsDays.Text = dt.Rows[0]["PaymentTermID"].ToString();
                        Session["CustomerState"] = dt.Rows[0]["Region"].ToString();
                        Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();
                        hfChkCollaps.Value = "0";
                        if (Session["CustomerID"] != null)
                        {
                            FillShipToData(Session["CustomerID"].ToString());
                        }
                        if (Session["CustomerState"].ToString() == Session["DealerStateId"].ToString())
                        {
                            try
                            {
                                ddlSOType.SelectedValue = "1";

                            }
                            catch
                            {
                            }
                        }

                        else
                        {
                            try
                            {
                                ddlSOType.SelectedValue = "2";
                            }
                            catch
                            {
                            }
                        }


                        getTaxType();

                        if (dsDetails.Tables[1] != null && dsDetails.Tables[1].Rows.Count > 0)
                        {
                            lblBalance.Text = dsDetails.Tables[1].Rows[0]["Balance"].ToString();
                        }
                        else
                        {
                            lblBalance.Text = "";
                        }

                    }

                    else
                    {
                        Session.Remove("CustomerState");
                        Session.Remove("CustomerID");
                        ddlSOType.SelectedIndex = -1;
                        ddlTaxType.SelectedIndex = -1;
                        txtTaxValue.Text = "";
                    }
                }
            }
            else
            {
                hfCustomerId.Value = "0";
                hdnShipToCust.Value = "0";
                Session.Remove("CustomerState");
                Session.Remove("CustomerID");
                lblBalance.Text = "";
                Session.Remove("ShipTOID");
                Session.Remove("ShipToCustomerID");
                txtShipToCustomer.Text = "";
                ddlShipTo.Items.Clear();
                ddlSOType.SelectedIndex = -1;
                ddlTaxType.SelectedIndex = -1;
                txtTaxValue.Text = "";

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
            ds = SODA.GetShipToData(CustomerId);
            if (Common.IsValidDataSet(ds))
            {
                ddlShipTo.DataSource = ds.Tables[0];
                ddlShipTo.DataTextField = "ShipToName";
                ddlShipTo.DataValueField = "ShipTOID";
                ddlShipTo.DataBind();
                try
                {
                    ddlShipTo.SelectedIndex = 1;
                }
                catch
                {

                }

            }


        }

        protected void chkSameAbove_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSameAbove.Checked == true)
            {

                txtShipAddress.Text = txtAddress.Text;
                txtContactNumber.Text = txtMobileNo.Text;
                txtShiptoEmailId.Text = txtCustEmailID.Text;
                Session["ShipTOID"] = Session["CustomerID"].ToString();
            }
            else
            {
                ddlShipTo.SelectedIndex = -1;
                txtShipAddress.Text = "";
                txtContactNumber.Text = "";
                txtShiptoEmailId.Text = "";
                Session["ShipTOID"] = null;
            }
        }

        protected void ddlSOType_SelectedIndexChanged(object sender, EventArgs e)
        {
            getTaxType();
            if (ddlSOType.SelectedValue == "4")
            {
                ddlSOType.Enabled = false;
            }
            else
            {
                ddlSOType.Enabled = true;
            }
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetShipTo(string prefixText, int count, string contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);

            parameter[2] = new SqlParameter("@DealerState", contextKey);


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
                //ManageSession(SODTO);
                if (Session["SalesOrder"] != null && txtDiscription.Text != "" && Session["CustomerID"] != null)
                {
                    SalesOrderViewModel model = (SalesOrderViewModel)Session["SalesOrder"];
                    int ItemNo = Convert.ToInt32(Session["ItemNo"].ToString());
                    var obj = model.SalesOrderNew.SingleOrDefault(salesorder => salesorder.ItemNo == ItemNo);
                    obj.IsAddedToCart = true;
                    BindItemGrid(model);
                    ManageCartTotal(model, "ADD");

                    if (Session["SalesOrder"].ToString() != null && rptMyCart.Items.Count > 0 && txtTaxValue.Text != "")
                    {
                        btnSubmit.Visible = true;
                        txtCustName.Enabled = false;
                        ddlSOType.Enabled = false;
                        ddlTaxType.Enabled = false;
                        txtTaxValue.Enabled = false;
                    }
                    else
                    {
                        btnSubmit.Visible = false;
                        txtCustName.Enabled = true;
                        ddlSOType.Enabled = true;
                        ddlTaxType.Enabled = true;
                        txtTaxValue.Enabled = true;
                    }
                    Reset();
                    Session.Remove("ItemNo");

                    UpdatePanel1.Update();
                    upSOItems.Update();
                }
                else
                {
                    if (Session["CustomerID"] == null && txtCustName.Text != "")
                    {
                        uscMsgBox1.AddMessage("Please Select Valid Customer Or Add Customer To Master", uscMsgBox.enmMessageType.Info);

                        //  DisplayMeassges("Please Select Valid Customer Or Add Customer To Master", "");
                        // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Valid Customer Or Add Customer To Master')", true);
                    }
                    if (Session["SalesOrder"] == null && txtDiscription.Text != "")
                    {
                        uscMsgBox1.AddMessage("No Item Selected", uscMsgBox.enmMessageType.Attention);

                        //  DisplayMeassges("No Item Selected", "");
                        // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Item Selected')", true);
                    }
                }
            }
            else
            {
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
                // DisplayMeassges("No Item Selected", "");
                // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Item Selected')", true);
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
                    obj.DealerDiscountAmount = Convert.ToDecimal(txtSalesPrice.Text) * (obj.DealerDiscValue / 100);
                }
                obj.TotalDiscount = Convert.ToDecimal(obj.DealerDiscountAmount) + Convert.ToDecimal(obj.DiscountAmount);

                txtDiscount.Text = obj.TotalDiscount.ToString("#,##0.##");

                obj.BPAD = Convert.ToDecimal(txtSalesPrice.Text) - obj.TotalDiscount;
                // SODTO.BPAD = Convert.ToDecimal(txtDSalesPrice.Text);
                obj.BPADE1C = obj.BPAD * obj.E1Commission;

                if (ddlSOType.SelectedItem.Text == "E1 Sale")

                {
                    txtDSalesPrice.Text = (obj.BPAD + obj.BPADE1C).ToString("#,##0.##");
                }

                else
                {
                    txtDSalesPrice.Text = obj.BPAD.ToString("#,##0.##");
                }

                obj.MRPVAlue = Convert.ToString(Convert.ToDecimal(txtDSalesPrice.Text) * Convert.ToDecimal(txtQty.Text));
                txtItemPrice.Text = obj.MRPVAlue;
                txtSPWV.Text = (Convert.ToDecimal(obj.MRPVAlue)).ToString("#,##0.##");
                obj.ItemPrice = obj.MRPVAlue;
                obj.TotalDiscount = Convert.ToDecimal(txtDiscount.Text);
                lblItemTax.Text = Convert.ToString(Decimal.Round((Convert.ToDecimal(txtTaxValue.Text) / 100) * Convert.ToDecimal(obj.MRPVAlue), 2));
                obj.MFPLDiscId = obj.MFPLDiscId;
            }
        }

        private void BindItemGrid(SalesOrderViewModel model)
        {
            rptMyCart.DataSource = model.SalesOrderNew;
            rptMyCart.DataBind();
        }

        private void Reset()
        {

            txtItemPrice.Text = "";
            txtSearchProd.Text = "";
            txtDiscription.Text = "";
            txtSalesPrice.Text = "";
            txtSUOMQty.Text = "";
            txtDiscount.Text = "";
            txtQty.Text = "";
            ddlUOM.SelectedIndex = 0;
            txtMRP.Text = "";
            txtDSalesPrice.Text = "";
            txtSPWV.Text = "";
            lblItemTax.Text = "";
            ddlMFPLDiscType.SelectedIndex = -1;
            txtMFPLDiscount.Text = "";
            ddlDealerDiscType.SelectedIndex = -1;
            txtDealersDiscount.Text = "";
            Session.Remove("ItemNo");
        }

        protected void lnkDelete_Click(object sender, EventArgs e)
        {
            //LinkButton ctrl = (LinkButton)sender;
            //GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;//((LinkButton)sender).Parent.Parent;//
            //var itemId = (int)gvTempSOGrid.DataKeys[grdvw.RowIndex].Value;
            //InlineItemRemove(itemId);

            upSOItems.Update();

        }

        private void InlineItemRemove(int ItemNo, int SchemeId)
        {

            sessionModel = (SalesOrderViewModel)Session["SalesOrder"];
            if (SchemeId == 0)
            {
                var obj = sessionModel.SalesOrderNew.SingleOrDefault(m => m.ItemNo == ItemNo);
                if (obj.AddedFromUI == true)
                {
                    sessionModel.SalesOrderNew.Remove(obj);
                }
                else
                {
                    obj.IsActive = false;
                }
            }
            else
            {
                var obj = sessionModel.SalesOrderNew.RemoveAll(m =>  m.SchemeId==SchemeId);

               
            }
            if (sessionModel.SalesOrderNew.Count > 0)
            {
                rptMyCart.DataSource = sessionModel.SalesOrderNew;
                rptMyCart.DataBind();
            }
            else
            {
                Session["SalesOrder"] = null;
                rptMyCart.DataSource = null;
                rptMyCart.DataBind();
            }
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
            //txtDiscription.Focus();
            upSOItems.Update();
        }

        private void RemoveValuseFromControl(int ItemNo)
        {
            sessionModel = (SalesOrderViewModel)Session["SalesOrder"];
            var obj = sessionModel.SalesOrderNew.SingleOrDefault(model => model.ItemNo == ItemNo);
            if (obj.IsAddedToCart == false)
            {
                sessionModel.SalesOrderNew.Remove(obj);
            }
            if (sessionModel != null)
            {
                rptMyCart.DataSource = sessionModel.SalesOrderNew;
                rptMyCart.DataBind();
            }
            else
            {
                rptMyCart.DataSource = null;
                rptMyCart.DataBind();
            }
            ManageCartTotal(sessionModel, "REMOVE");

            Reset();
            UpdatePanel1.Update();
        }

        protected void lnkInlineEdit_Click(object sender, EventArgs e)
        {
            //LinkButton ctrl = (LinkButton)sender;
            //GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            //var itemId = (int)gvTempSOGrid.DataKeys[grdvw.RowIndex].Value;
            //InLineItemEdit(itemId);

            upSOItems.Update();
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
            lblItemTax.Text = Convert.ToString(Decimal.Round((Convert.ToDecimal(txtTaxValue.Text) / 100) * Convert.ToDecimal(obj.MRPVAlue), 2));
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
            }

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

                /////////////////////////////////////////////////////////////////////////////

                //proc_CEMSRevamp_ModelNoSearch_Web
                //string City = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerCity"];
                //string PriceGroup = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["PriceGroup"];
                //string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                //string DStateID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
                //try
                //{

                //    itemPriceDTO = salesOrderCreationPresenter.FindItemPrice(Convert.ToInt32(ItemId), Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, TransactionType.SalesOrder);
                //    ds = salesOrderCreationPresenter.GetDealerMarginAndDiscount(DealerID, Convert.ToInt32(ItemId), Convert.ToInt32(DStateID));
                //    if (Common.IsValidDataSet(ds))
                //    {
                //        itemPriceDTO.DealerMarginPrec = Convert.ToDecimal(ds.Tables[0].Rows[0]["Margin"].ToString());
                //        //itemPriceDTO.LocalVat = Convert.ToDecimal(ds.Tables[1].Rows[0]["Local_Vat"].ToString());
                //    }
                //    else
                //    {
                //        itemPriceDTO.DealerMarginPrec = 0;

                //    }

                //    SetsalesorderDTO(itemPriceDTO);
                //    ManageSession(SODTO);
                //}
                //catch (Exception)
                //{
                //    throw;
                //}

            }
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            // int DealerStateId=Convert.ToInt32();
            //DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[3];

            //parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@Product", null);
            //if (contextKey == "6")
            //{
            //    parameter[2] = new SqlParameter("@DealerState", contextKey);
            //}
            //else
            //{
            //    parameter[2] = new SqlParameter("@DealerState", "99");
            //}
            //dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            //List<string> Desc = new List<string>();
            //string des;
            //foreach (DataRow row in dsDetails.Tables[0].Rows)
            //{
            //    des = row["Description"].ToString();
            //    Desc.Add(des);
            //}

            //return Desc;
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
            PurchaseOrderDataAccess PODA = new PurchaseOrderDataAccess();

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
                CheckItemIsUnderScheme(Session["ItemId"].ToString());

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


            DataSet ds2 = new DataSet();

            ds2 = PODA.CheckItemUnderPriceChange(Session["ItemId"].ToString());
            if (ds2.Tables[0].Rows.Count > 0 && ds2 != null)
            {
                uscMsgBox2.AddMessage1("Item is under PriceChange", uscMsgBox.enmMessageType.Info, true, "");
            }
            //string City = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerCity"];
            //string PriceGroup = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["PriceGroup"];
            //string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            //string DStateID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
            //try
            //{

            //    itemPriceDTO = salesOrderCreationPresenter.FindItemPrice(Convert.ToInt32(ItemId), Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, TransactionType.SalesOrder);
            //    ds = salesOrderCreationPresenter.GetDealerMarginAndDiscount(DealerID, Convert.ToInt32(ItemId), Convert.ToInt32(DStateID));
            //    if (Common.IsValidDataSet(ds))
            //    {
            //        itemPriceDTO.DealerMarginPrec = Convert.ToDecimal(ds.Tables[0].Rows[0]["Margin"].ToString());
            //        //itemPriceDTO.LocalVat = Convert.ToDecimal(ds.Tables[1].Rows[0]["Local_Vat"].ToString());
            //    }
            //    else
            //    {
            //        itemPriceDTO.DealerMarginPrec = 0;

            //    }

            //    SetsalesorderDTO(itemPriceDTO);
            //    ManageSession(SODTO);
            //}
            //catch (Exception)
            //{
            //    throw;
            //}




        }

        private void CheckItemIsUnderScheme(string ItemId)
        {
            DataSet ds = new DataSet();
            ds = SODA.CheckCheckItemIsUnderScheme(ItemId);
            if (Common.IsValidDataSet(ds))
            {
                divlnkScheme.Visible = true;
            }
            else
            {
                divlnkScheme.Visible = false;
                rptSchemes.DataSource = null;
                rptSchemes.DataBind();
            }
            upSOItems.Update();

        }

        public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                txtDiscription.Text = "";
                Session.Remove("ItemId");
                upSOItems.Update();



            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {


            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);


            int resultSOPrice = 0;
            DataSet resultPPR = new DataSet();
            if (btnSubmit.Text == "Submit" && Session["CustomerID"] != null && Session["SalesOrder"] != null && rptMyCart.Items.Count > 0 && txtCustName.Text != "")
            {

                decimal totamt1 = 0;
                SalesOrderDTO salesOrderDTO = new SalesOrderDTO();
                //salesOrderDTO.SalesOrdrNo = "";
                salesOrderDTO.SalesOrdrNo = hdnSalesOrderId.Value;
                salesOrderDTO.QuotationID = "";
                salesOrderDTO.CustomerId = Session["CustomerID"].ToString();
                salesOrderDTO.UserID = UID;
                salesOrderDTO.DealerID = DealerID;
                salesOrderDTO.HeaderComment = "";
                ////salesOrderDTO.Description = "";
                //salesOrderDTO.Quantity = "";
                //if (Session["ShipTOID"] != null)
                //{ salesOrderDTO.ShipToID = Session["ShipTOID"].ToString(); }
                //else
                //{
                salesOrderDTO.ShipToID = ddlShipTo.SelectedValue.ToString();
                // }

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
                //salesOrderDTO.TotalPrice = totamt1.ToString();
                salesOrderDTO.SalesOrderStatusID = "1";
                salesOrderDTO.incotermid = ddlIncoterms.SelectedValue.ToString();
                //salesOrderDTO.paymenttermid = ddlPaymentTerms.SelectedValue.ToString();
                salesOrderDTO.paymenttermid = txtPaymentTermsDays.Text.ToString();
                salesOrderDTO.TaxType = ddlTaxType.SelectedValue.ToString();

                salesOrderDTO.taxvalue = Convert.ToDecimal(txtTaxValue.Text);
                salesOrderDTO.Taxamt = txtTaxAmt.Text.Replace(",", "");
                salesOrderDTO.TotNetAmt = Convert.ToDecimal(txtTotNetAmt.Text);
                salesOrderDTO.TotalPrice = txtTotalPrice.Text;
                salesOrderDTO.SalesType = Convert.ToInt32(ddlSOType.SelectedValue.ToString());
                salesOrderDTO.CreationDate = DateTime.Parse(txtSODate.Text);
                salesOrderDTO.DeliveryDate = txtDeliveryDate.Text;
                if (txtDueDate.Text != "")
                {
                    salesOrderDTO.DueDate = null;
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

                salesOrderDTO.ObjectType = Session["ObjectTtype"].ToString();
                salesOrderDTO.BillToAddress = txtAddress.Text;
                salesOrderDTO.ShipToaddress = txtShipAddress.Text;
                DataSet result = salesOrderCreationPresenter.InsertSalesOrder(salesOrderDTO);

                if (result.Tables[0].Rows.Count > 0)
                {
                    string SONO = result.Tables[0].Rows[0]["SalesOrderID"].ToString();
                    string SONumber = result.Tables[0].Rows[0]["SalesOrderNo"].ToString();

                    if (Session["SalesOrder"] != null)
                    {
                        /////////////////////////////////////////////////////////////////
                        //DataTable dtSOItems = (DataTable)Session["SelectedRecords2"];
                        //////////////////////////////////////////////////////////////////////////////////////////////
                        SalesOrderViewModel model = (SalesOrderViewModel)Session["SalesOrder"];

                        foreach (var item in model.SalesOrderNew)
                        {
                            salesOrderDTO.SalesOrdrNo = SONO;
                            salesOrderDTO.SalesPriceID = "";
                            salesOrderDTO.ModelID = item.ModelID;
                            salesOrderDTO.SparePartID = "";
                            salesOrderDTO.ItemCode = item.ItemCode;
                            salesOrderDTO.WHID = "";
                            salesOrderDTO.ItemQuantity = item.Quantity;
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
                            salesOrderDTO.IsActive = item.IsActive;
                            //  salesOrderDTO.SalesPriceID = item.SalesPriceID;
                            resultPPR = salesOrderCreationPresenter.InsertSalesOrderItems(salesOrderDTO);
                            if (resultPPR != null)
                            {
                                item.SOItemID = Convert.ToInt32(resultPPR.Tables[0].Rows[0]["SalesOrderItemID"].ToString());
                            }

                            ////////////////////////////Tax Details////////////////////////////////////

                            salesOrderDTO.SOItemID = item.SOItemID;
                            salesOrderDTO.SalesPriceID = item.SalesPriceID;
                            salesOrderDTO.BasicPrice = Convert.ToString(item.Basicprice);

                            //salesOrderDTO.DiscountValuePercent = Convert.ToDecimal(item.DiscountValuePercent);

                            //salesOrderDTO.DiscountvalueINR = Convert.ToDecimal(item.DiscountvalueINR);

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

                            salesOrderDTO.soNo = SONO.ToString();
                            salesOrderDTO.DealerSellingPrice = Convert.ToDecimal(item.DealerSellingPrice);
                            salesOrderDTO.ModelID = item.ModelID;

                            salesOrderDTO.Abatement = item.Abatement;
                            salesOrderDTO.AbatementMRP = item.AbatementMRP;
                            salesOrderDTO.AbatementPercent = item.AbatementPercent;
                            salesOrderDTO.Freight = item.Freight;
                            salesOrderDTO.ExciseDuty = item.ExciseDuty;

                            resultSOPrice = salesOrderCreationPresenter.InsertSalesOderPrice(salesOrderDTO);

                        }


                        if (resultSOPrice > 0)
                        {

                            // ResetAll();

                            uscMsgBox1.AddMessage("Sales Order Saved Successfully With No." + SONumber, uscMsgBox.enmMessageType.Success);
                            //  DisplayMeassges("Sales Order Saved Successfully With No." + SONumber, "SuccessMessage");

                            UpdatePanel1.Update();
                            // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Sales Order Created With No. " + SONumber + " Successfully')", true);
                            ResetAll();
                        }
                        //Response.Redirect("CreateSalesOrder.aspx?SOnumber=" + SONO);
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
            //gvTempSOGrid.DataSource = null;
            //gvTempSOGrid.DataBind();
            ddlTaxType.Enabled = true;
            txtCustName.Text = "";
            txtAddress.Text = "";
            ddlShipTo.SelectedIndex = -1;
            txtShipAddress.Text = "";
            ddlSOType.SelectedIndex = -1;
            ddlSOType.Enabled = true;
            txtDeliveryDate.Text = "";
            txtDueDate.Text = "";
            txtBillDate.Text = "";
            //ddlPaymentTerms.SelectedIndex = -1;
            txtPaymentTermsDays.Text = "";
            ddlTaxType.SelectedIndex = -1;
            txtTaxValue.Text = "0";
            txtTaxAmt.Text = "0";
            txtTotNetAmt.Text = "0";
            txtTotalPrice.Text = "0";
            lblTotSOQty.Text = "";
            ////////////////////////////////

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

            UpdatePanel2.Update();
            upSOItems.Update();

            // Session["ItemId"]
            // throw new NotImplementedException();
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
            lblTotSOQty.Text = "";
            txtShiptoEmailId.Text = "";
            //ddlPaymentTerms.SelectedIndex = 0;
            txtPaymentTermsDays.Text = "";
            ddlIncoterms.SelectedIndex = 0;

            //throw new NotImplementedException();
            txtItemPrice.Text = "";
            ddlSUOM.SelectedIndex = -1;
        }

        protected void ddlTaxType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetTaxValue();
        }

        public void GetTaxValue()
        {
            DataSet ds = new DataSet();
            if (Session["CustomerID"] != null && Session["CustomerState"] != null)
            {
                ds = SODA.GetTaxValue(ddlTaxType.SelectedItem.Text, Session["CustomerState"].ToString());
                if (Common.IsValidDataSet(ds))
                {
                    txtTaxValue.Text = ds.Tables[0].Rows[0]["TaxValue"].ToString();
                }

                else
                {
                    txtTaxValue.Text = "0";
                }
            }
            else
            {
                uscMsgBox1.AddMessage("Please Select Valid Customer Or Add Customer To Master", uscMsgBox.enmMessageType.Attention);

                // DisplayMeassges("Please Select Valid Customer Or Add Customer To Master", "");
                // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Valid Customer Or Add Customer To Master')", true);
            }
        }

        private void ManageCartTotal(SalesOrderViewModel model, string mode)
        {
            decimal total = 0;
            decimal ItemTotal;
            decimal Vatvalue = 0;
            decimal TotSOQty = 0;
            lblTotSOQty.Text = "0";

            txtTotNetAmt.Text = "0";
            txtTotalPrice.Text = "0";
            txtTaxAmt.Text = "0";

            foreach (var item in model.SalesOrderNew)
            {
                //if (lblTotSOQty.Text != "")
                //{
                //    TotSOQty = Convert.ToDecimal(lblTotSOQty.Text);
                //}
                //else
                //{
                //    TotSOQty = 0;
                //}
                decimal ItemPrice = Convert.ToDecimal(item.ItemPrice);
                decimal Quantity = Convert.ToDecimal(item.Quantity);
                bool IsActive = item.IsActive;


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


                if (txtTaxValue.Text != "")
                {
                    item.LocalVatValue = decimal.Round(Convert.ToDecimal(txtTotNetAmt.Text) * (Convert.ToDecimal(txtTaxValue.Text) / 100), 2).ToString("#,##0.##"); ;
                }
                else
                {
                    txtTaxValue.Text = "0";
                    item.LocalVatValue = "0";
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
                txtTaxAmt.Text = item.LocalVatValue;
                item.SubTotal = decimal.Round(Convert.ToDecimal(txtTotNetAmt.Text) + Convert.ToDecimal(item.LocalVatValue), 2).ToString("#,##0.##");
                txtTotalPrice.Text = item.SubTotal;//Convert.ToString(Convert.ToDecimal(txtTotNetAmt.Text) +Convert.ToDecimal( item.LocalVatValue));

            }

            UpdatePanel1.Update();
            upSOItems.Update();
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

            //        itemPriceDTO = salesOrderCreationPresenter.FindItemPrice(Convert.ToInt32(ItemId), Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, TransactionType.SalesOrder);
            //        ds = salesOrderCreationPresenter.GetDealerMarginAndDiscount(DealerID, Convert.ToInt32(ItemId), Convert.ToInt32(DStateID));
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
            //    //    itemPriceDTO = salesOrderCreationPresenter.FindItemPrice(Convert.ToInt32(ItemId), Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.E1Sales, TransactionType.SalesOrder);
            //    //    ds = salesOrderCreationPresenter.GetDealerMarginAndDiscount(DealerID, Convert.ToInt32(ItemId), Convert.ToInt32(DStateID));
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
                SODTO.SchemeId = itemPriceDTO.SchemeId;
                SODTO.Subtotal = itemPriceDTO.Subtotal;
                SODTO.MRP = itemPriceDTO.MRP;
                if (ddlSOType.SelectedItem.Text == "E1 Sale")
                {
                    SODTO.Basicprice = itemPriceDTO.DealerE1SalesPrice;
                }
                else
                {
                    SODTO.Basicprice = itemPriceDTO.Basicprice;
                }

                SODTO.ExciseDuty = 0;
                SODTO.E1Commission = (itemPriceDTO.E1CommissionPer / 100);
                SODTO.DealerMarginValue = (SODTO.Basicprice) * (itemPriceDTO.DealerMarginPrec / 100);

                //SODTO.DLP = SODTO.Basicprice;// + SODTO.DealerMarginValue;

                SODTO.DLP = SODTO.Basicprice;

                //if (ddlSOType.SelectedValue == "2")
                //{
                //    SODTO.CSTPerc = Convert.ToDecimal(txtTaxAmt.Text);
                //    //SODTO.CST = itemPriceDTO.CST;
                //    SODTO.CST = (SODTO.DLP) * (SODTO.CSTPerc / 100);
                //    SODTO.LocalVat = 0;
                //    SODTO.DealerSellingPrice = Convert.ToDecimal(SODTO.DLP) + Convert.ToDecimal(SODTO.CST);
                //}

                //txtSalesPrice.Text = Convert.ToString(SODTO.Basicprice);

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

                    SODTO.DiscountAmount = Convert.ToString(SODTO.Basicprice * (itemPriceDTO.DiscountValue / 100));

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

                    SODTO.DealerDiscountAmount = SODTO.Basicprice * (itemPriceDTO.DealerDiscValue / 100);

                }
                txtDealersDiscount.Text = Convert.ToString(itemPriceDTO.DealerDiscValue);
                SODTO.Dealerdisctype = itemPriceDTO.Dealerdisctype;
                SODTO.DealerDiscValue = itemPriceDTO.DealerDiscValue;
                SODTO.TotalDiscount = Convert.ToDecimal(SODTO.DealerDiscountAmount) + Convert.ToDecimal(SODTO.DiscountAmount);
                // txtDealersDiscount.Text = Convert.ToString(SODTO.DealerDiscountAmount);
                // txtDSalesPrice.Text = Convert.ToString(SODTO.DLP - SODTO.TotalDiscount);
                txtDiscount.Text = Convert.ToString(SODTO.TotalDiscount);

                SODTO.BPAD = Convert.ToDecimal(SODTO.DLP) - SODTO.TotalDiscount;


                if (ddlSOType.SelectedValue == "4")
                {
                    itemPriceDTO.AbateValue = Convert.ToDecimal((SODTO.MRP) * (itemPriceDTO.AbatementPercent / 100));

                    itemPriceDTO.AbatementMRP = (Convert.ToDecimal(SODTO.MRP - itemPriceDTO.AbateValue));

                    itemPriceDTO.ExciseDuty1 = (Convert.ToDecimal((itemPriceDTO.AbatementMRP) * (itemPriceDTO.ExciseDuty / 100)));//

                    SODTO.AbatementMRP = itemPriceDTO.AbatementMRP;
                    SODTO.AbatementPercent = itemPriceDTO.AbatementPercent;
                    SODTO.Abatement = itemPriceDTO.AbateValue;

                    SODTO.ExciseDuty = itemPriceDTO.ExciseDuty1;

                    SODTO.Basicprice = Decimal.Round(SODTO.BPAD + SODTO.ExciseDuty, 2);
                    SODTO.BPAD = SODTO.Basicprice;
                }


                //if (ddlSOType.SelectedItem.Text == "E1 Sale")
                //{
                //    txtDSalesPrice.Text = Convert.ToString(SODTO.BPAD + SODTO.BPADE1C);
                //}
                //else
                //{
                txtDSalesPrice.Text = Convert.ToString(SODTO.BPAD);
                // }
                txtSalesPrice.Text = Decimal.Round(SODTO.Basicprice, 2).ToString("#,##0.##");

                // SODTO.MRP = itemPriceDTO.MRP;
                txtMRP.Text = Decimal.Round(SODTO.MRP, 2).ToString("#,##0.##");
                SODTO.MRPVAlue = Convert.ToString(Decimal.Round(Convert.ToDecimal(txtDSalesPrice.Text) * Convert.ToDecimal(txtQty.Text), 2));
                txtItemPrice.Text = SODTO.MRPVAlue;
                txtSPWV.Text = SODTO.MRPVAlue;
                SODTO.TotalDiscount = Convert.ToDecimal((txtDiscount.Text).Replace(",", ""));
                SODTO.MFPLDiscId = itemPriceDTO.MFPLDiscId;
                // lblItemTax.Text = Convert.ToString(Decimal.Round((Convert.ToDecimal(txtTaxValue.Text) / 100) * Convert.ToDecimal(SODTO.MRPVAlue), 2));
                //if (ddlTaxType.SelectedValue != "3")
                //{
                lblItemTax.Text = Convert.ToString(Decimal.Round((Convert.ToDecimal(txtTaxValue.Text) / 100) * Convert.ToDecimal(SODTO.MRPVAlue), 2));
                //}
                //else
                //{
                //    lblItemTax.Text = "0";
                //}

                upSOItems.Update();
            }
            catch (Exception)
            {

                throw;
            }
        }


        //private void deleteItems(string SOID, int SOItemId, string SOPriceId)
        //{
        //    bool result;
        //    string deletequery = "Proc_CEMSRevamp_DeleteSOTaxes";
        //    SqlParameter[] param = new SqlParameter[3];
        //    param[0] = new SqlParameter("@SOnumber", SOID);
        //    param[1] = new SqlParameter("@SOItemId", SOItemId);
        //    param[2] = new SqlParameter("@SOPriceId", SOPriceId);
        //    result = Convert.ToBoolean(DBConnection.ExecuteNonQuery(deletequery, param));
        //    if (result == true)
        //    {
        //        DBConnection.Show("Tax Deleted Deleted");
        //    }
        //    // throw new NotImplementedException();
        //}

        [WebMethod(EnableSession = true)]
        public static string DisplayItemPriceInformation(int id)
        {
            var model = (SalesOrderViewModel)HttpContext.Current.Session["SalesOrder"];
            var obj = model.SalesOrderNew.SingleOrDefault(m => m.index == id);
            return ItemPriceExtensionMethod.SOItemPriceHTML(obj);

        }

        public void getTaxType()
        {
            DataSet ds1 = SODA.GetTaxType(ddlSOType.SelectedItem.Text);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlTaxType.DataSource = ds1.Tables[0];
                ddlTaxType.DataTextField = "TaxType";
                ddlTaxType.DataValueField = "TaxTypeID";
                ddlTaxType.DataBind();
                ddlTaxType.SelectedIndex = 1;
                GetTaxValue();
            }

            if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"] == "30" && ddlTaxType.SelectedValue == "1")
            {
                txtTaxValue.Enabled = true;
            }
            else
            {
                txtTaxValue.Enabled = false;
            }
        }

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
        //    UpdatePanel1.Update();

        //}

        protected void ddlDealerDiscType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtDealersDiscount.Enabled = true;
            CalculateDealerDiscount();
        }

        protected void rptMyCart_ItemCommand(object source, RepeaterCommandEventArgs e)
        {

            string command = e.CommandName;


            if (command == "Edit")
            {
                string ItemNo = e.CommandArgument.ToString();
                InLineItemEdit(Convert.ToInt32(ItemNo));
                //RaiseBubbleEvent(e.CommandSource, new EventArgs());
            }

            if (command == "Delete")
            {
                string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
                string ItemNo = commandArgs[0];
                int SchemeId = Convert.ToInt32(commandArgs[1]);
                InlineItemRemove(Convert.ToInt32(ItemNo), SchemeId);
            }
        }

        protected void btnok_Click(object sender, EventArgs e)
        {
            upSOItems.Update();
            UpdatePanel1.Update();
            //    Response.Redirect("CreateSalesOrder.aspx");

        }

        private void DisplayMeassges(string Message, String Messagetype)
        {
            //construct the message
            if (Messagetype == "SuccessMessage")
            {
                ConstructSuccessMessage(Message);
            }
            else
            {
                ConstructFailiureMessage(Message);
            }
            // Mp1.Show();
        }

        private void ConstructSuccessMessage(string Message)
        {

            var strMessage = new System.Text.StringBuilder();

            strMessage.Append("<div>");
            strMessage.Append("<strong>");
            strMessage.Append(Message);
            strMessage.Append("</strong>");
            strMessage.Append("</div>");

            //  lblSuccessMessage.Text = strMessage.ToString();
            //   panelSuccess.Visible = true;
            UpdatePanel1.Update();
            upSOItems.Update();
            UpdatePanel2.Update();



        }

        private void ConstructFailiureMessage(string Message)
        {

            var strMessage = new System.Text.StringBuilder();

            strMessage.Append("<div>");
            strMessage.Append("<strong>");
            strMessage.Append(Message);
            strMessage.Append("</strong>");
            strMessage.Append("</div>");

            //  lblFailureMessage.Text = strMessage.ToString();
            //   panelFailiure.Visible = true;
            UpdatePanel1.Update();
            upSOItems.Update();
            UpdatePanel2.Update();
            //   UpdatePanel2.Update();

        }

        protected void ddlShipTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            fillShiptoDetails();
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

        protected void txtPaymentTermsDays_TextChanged(object sender, EventArgs e)
        {
            if (txtPaymentTermsDays.Text != "")
            {
                if (txtDeliveryDate.Text != "")
                {
                    DateTime DueDate = Convert.ToDateTime(txtDeliveryDate.Text);
                    Int64 AddDay = Convert.ToInt64(txtPaymentTermsDays.Text);
                    DueDate.AddDays(AddDay);
                    DateTime end = DueDate;
                    DateTime Finaldate = end.AddDays(Convert.ToInt32(txtPaymentTermsDays.Text));
                    txtDueDate.Text = Finaldate.ToString("dd MMM yyyy");
                }
            }
        }

        private void FillShipState()
        {
            ShipToDataAccess shiptodataAccess = new ShipToDataAccess();
            DataSet ds1 = new DataSet();
            ds1 = shiptodataAccess.FillRegion();
            ddlShipToState.DataSource = ds1.Tables[0];
            ddlShipToState.DataTextField = "State";
            ddlShipToState.DataValueField = "Region_Code";
            ddlShipToState.DataBind();
            ddlShipToState.Items.Insert(0, new ListItem("Select State", "0"));
        }

        protected void ddlShipToState_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillShipToDistrict(ddlShipToState.SelectedValue.ToString());

        }

        private void FillShipToDistrict(string p)
        {
            ShiptoDTO shiptodto = new ShiptoDTO();
            ShipToDataAccess shiptodataAccess = new ShipToDataAccess();
            DataSet ds1 = new DataSet();
            shiptodto.p = Convert.ToInt32(p.ToString());
            ds1 = shiptodataAccess.FillDistrict(shiptodto);

            ddlshipToDstrict.DataSource = ds1.Tables[0];
            ddlshipToDstrict.DataTextField = "Name";
            ddlshipToDstrict.DataValueField = "CityCode";
            ddlshipToDstrict.DataBind();
            ddlshipToDstrict.Items.Insert(0, new ListItem("Select District", "0"));

        }

        private void Saveshipto()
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

        private void ClearData()
        {

            txtShipAddress.Text = "";
            ShipToAddress2.Text = "";
            txtToMobilNo.Text = "";
            txtShipPhoneNo.Text = "";
            txtShipttoName.Text = "";
            ShipToLocation.Text = "";

        }

        protected void btnShiptoSumbit_Click(object sender, EventArgs e)
        {
            Saveshipto();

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
                Session["CustomerState"] = dt.Rows[0]["Region"].ToString();

                hfChkCollaps.Value = "0";
                if (Session["ShipToCustomerID"] != null)
                {
                    FillShipToData(Session["ShipToCustomerID"].ToString());
                }
                if (Session["CustomerState"].ToString() == Session["DealerStateId"].ToString())
                {
                    try
                    {
                        ddlSOType.SelectedValue = "1";

                    }
                    catch
                    {
                    }
                }

                else
                {
                    try
                    {
                        ddlSOType.SelectedValue = "2";
                    }
                    catch
                    {
                    }
                }


                getTaxType();

            }


            UpdatePanel2.Update();
        }

        protected void rptMyCart_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                try
                {
                    Label lblModelNo = (Label)e.Item.FindControl("lblModelNo");
                    LinkButton lnkEdit = (LinkButton)e.Item.FindControl("lnkEdit");
                    LinkButton lnkDelete = (LinkButton)e.Item.FindControl("lnkDelete");
                    Label lblIndexNo = (Label)e.Item.FindControl("lblIndexNo");
                    Label lblSchemeID = (Label)e.Item.FindControl("lblSchemeID");

                    sessionModel = (SalesOrderViewModel)Session["SalesOrder"];
                    var obj = sessionModel.SalesOrderNew.FirstOrDefault(model => model.ItemNo == Convert.ToInt32(lblIndexNo.Text));
                    if (obj.IsActive == true)
                    {
                        lnkEdit.Visible = true;
                        lnkDelete.Visible = true;
                        e.Item.Visible = true;
                    }

                    else
                    {
                        lnkEdit.Visible = false;
                        lnkDelete.Visible = false;
                        e.Item.Visible = false;
                    }
                    if (Request.QueryString["SOID"] != null && Request.QueryString["CommandType"] == "View")
                    {
                        try
                        {
                            lnkEdit.Visible = false;
                            lnkDelete.Visible = false;
                        }
                        catch (Exception ex)
                        {
                            throw ex;
                        }
                    }
                    if (Convert.ToInt32(lblSchemeID.Text) > 0)
                    {
                        lnkEdit.Visible = false;
                    }

                }
                catch
                {
                }
            }

        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "CreateSalesOrderHelp.aspx"));
        }

        protected void ddlSUOM_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateItemPrice();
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
                itemPriceDTO.SchemeId = 0;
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
                            itemPriceDTO = salesOrderCreationPresenter.FindItemPrice(item, Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, TransactionType.SalesOrder, DealerID, CustomerId);
                        }
                        else
                        {
                            itemPriceDTO = SODA.FindItemOldPrice(item, Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, TransactionType.SalesOrder, DealerID, CustomerId);
                        }
                        ds = salesOrderCreationPresenter.GetDealerMarginAndDiscount(DealerID, Convert.ToInt32(Session["ItemId"].ToString()), Convert.ToInt32(DStateID), CustomerId);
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
                        ManageSession(SODTO, txtDiscription.Text);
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

        protected void lnkscheme_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            ds = SODA.getSchemeHeader(Session["ItemId"].ToString());
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none",
                "<script>$('#Schemes').modal('show');</script>", false);

                rptSchemes.DataSource = ds.Tables[0];
                rptSchemes.DataBind();
                divScheme.Visible = true;


            }
            else
            {
                divScheme.Visible = false;
            }
            upSOItems.Update();

        }

        protected void divSchemeDetails_Click(object sender, EventArgs e)
        {

        }

        protected void rptSchemes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string command = e.CommandName;

            string DiscountID = e.CommandArgument.ToString();
            if (command == "getScheme")
            {
                GetSchemDetails(Convert.ToInt32(DiscountID));

            }
        }

        private void GetSchemDetails(int DiscountId)
        {
            DataSet ds = new DataSet();


            ds = SODA.GetSchemDetails(DiscountId);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                gvSchemeDetails.DataSource = ds.Tables[0];
                gvSchemeDetails.DataBind();
            }
            else
            {
                gvSchemeDetails.DataSource = null;
                gvSchemeDetails.DataBind();
            }
            //throw new NotImplementedException();
        }

        protected void gvSchemeDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataSet ds = new DataSet();
                string City = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerCity"];
                string PriceGroup = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["PriceGroup"];
                string DStateID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
                Label lblItemId = (Label)e.Row.FindControl("lblItemId");
                Label lblproducttype = (Label)e.Row.FindControl("lblproducttype");
                TextBox txtGetQty = (TextBox)e.Row.FindControl("txtGetQty");
                Label lblSchemeQty = (Label)e.Row.FindControl("lblSchemeQty");
                Label lblDiscountType = (Label)e.Row.FindControl("lblDiscountType");
                Label lblDiscountValue = (Label)e.Row.FindControl("lblDiscountValue");
                if (lblDiscountType.Text != "Quantity" && lblDiscountType.Text != "Percentage")
                {
                    // ds = SODA.GetBasicPrice(lblItemId.Text, City, PriceGroup, DStateID);
                    //if (ds != null && ds.Tables[0].Rows.Count > 0)
                    //{
                    //    decimal BasicPrice = Convert.ToDecimal(ds.Tables[0].Rows[0]["BasicSalesPrice"].ToString());
                    //    lblSchemeQty.Text = Convert.ToString(Decimal.Round(Convert.ToDecimal(lblDiscountValue.Text) / BasicPrice, 2));

                    //}
                }
                else
                {

                    //lblSchemeQty.Text = Convert.ToDecimal(lblDiscountValue.Text).ToString();


                }
                //                if (lblproducttype.Text == "Get")
                //                {
                ////                    txtGetQty.Enabled = false;
                //                    e.Row.BackColor = System.Drawing.Color.Yellow;
                //                }


            }
        }

        protected void txtGetQty_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            TextBox ctrl = (TextBox)sender;
            decimal balance = 0;
            string CustomerId = "";
            String DiscountValue = "";
            string City = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerCity"];
            string PriceGroup = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["PriceGroup"];
            string DStateID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

            if (Session["CustomerID"] != null)
            {
                CustomerId = Session["CustomerID"].ToString();
            }

            else
            {
                CustomerId = "0";
            }
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;//((LinkButton)sender).Parent.Parent;//
            TextBox txtGetQty = (TextBox)grdvw.FindControl("txtGetQty");
            Label lblSchemeType = (Label)grdvw.FindControl("lblSchemeType");
            Label lblSchemeQty = (Label)grdvw.FindControl("lblSchemeQty");
            Label lblDiscountType = (Label)grdvw.FindControl("lblDiscountType");
            Label lblDiscountValue = (Label)grdvw.FindControl("lblDiscountValue");
            //Label lblproducttype = (Label)grdvw.FindControl("lblproducttype");//lblItemId
            Label lblValue = (Label)grdvw.FindControl("lblValue");//lblValue
            Label lblItemId = (Label)grdvw.FindControl("lblItemId");
            if (lblDiscountValue.Text == "")
            {
                DiscountValue = "1";
            }
            else
            {
                DiscountValue = lblDiscountValue.Text;
            }
            if (lblSchemeQty.Text != "" && (txtGetQty.Text != "" && Convert.ToDecimal(txtGetQty.Text) > 0))
            {
                if (lblSchemeType.Text == "Percentage" && lblDiscountValue.Text != "")
                {
                    balance = (Convert.ToDecimal(txtGetQty.Text) % Convert.ToDecimal(DiscountValue));
                }
                else
                {
                    if (lblDiscountValue.Text != "")
                    {
                        balance = (Convert.ToDecimal(txtGetQty.Text) % Convert.ToDecimal(DiscountValue));
                    }
                }
            }
            else
            {
                if (lblDiscountValue.Text != "")
                {

                    balance = (Convert.ToDecimal(txtGetQty.Text) % Convert.ToDecimal(DiscountValue));
                }
            }

            ds = SODA.GetBasicPrice(lblItemId.Text, City, PriceGroup, DStateID, DealerID, CustomerId);
            if (balance != 0)
            {
                txtGetQty.Text = "";
                uscMsgBox1.AddMessage("Not a valid Quantity, Please Enter Multiple of the Discount Value!!", uscMsgBox.enmMessageType.Attention);
            }

            else if (lblSchemeType.Text == "Percentage")
            {
                decimal divident = (Convert.ToDecimal(txtGetQty.Text) / Convert.ToDecimal(DiscountValue));

                if (lblDiscountValue.Text != "")
                {

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        decimal BasicPrice = Convert.ToDecimal(ds.Tables[0].Rows[0]["BasicSalesPrice"].ToString());


                        string DiscountAmount = Convert.ToString(BasicPrice * (Convert.ToDecimal(lblSchemeQty.Text) / 100));


                        lblValue.Text = Convert.ToString(Decimal.Round(BasicPrice - Convert.ToDecimal(DiscountAmount)) * Convert.ToDecimal(txtGetQty.Text));

                    }
                }
            }
            else if (lblSchemeType.Text == "Quantity")
            {
                if (lblDiscountValue.Text != "")
                {
                    decimal divident = (Convert.ToDecimal(txtGetQty.Text) / Convert.ToDecimal(DiscountValue));
                }
                if (lblDiscountValue.Text != "")
                {

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        //decimal DiscountQty = Convert.ToDecimal(lblSchemeQty.Text);
                        decimal BasicPrice = Convert.ToDecimal(ds.Tables[0].Rows[0]["BasicSalesPrice"].ToString());

                        lblValue.Text = Convert.ToString(Decimal.Round(BasicPrice) * Convert.ToDecimal(txtGetQty.Text));

                    }
                }
            }
            else
            {
                if (lblDiscountValue.Text != "")
                {
                    decimal divident = (Convert.ToDecimal(txtGetQty.Text) / Convert.ToDecimal(DiscountValue));
                }
                if (lblDiscountValue.Text != "")
                {

                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        decimal BasicPrice = Convert.ToDecimal(ds.Tables[0].Rows[0]["BasicSalesPrice"].ToString());

                        lblValue.Text = Convert.ToString(Decimal.Round(BasicPrice) * Convert.ToDecimal(txtGetQty.Text));

                    }
                }
            }

            //var itemId = (int)gvTempSOGrid.DataKeys[grdvw.RowIndex].Value;
        }

        protected void btnAdopt_Click(object sender, EventArgs e)
        {
            int count = 0, counter = 0;
            decimal balance = 0;
            decimal balance1 = 0;
            string DiscountValue = "";
            foreach (GridViewRow Item in gvSchemeDetails.Rows)
            {
                TextBox txtGetQty = (TextBox)Item.FindControl("txtGetQty");
                if (txtGetQty.Text == "")
                {
                    count++;
                }
            }

            if (count != 0)
            {
                uscMsgBox1.AddMessage("the quantity cannot be empty", uscMsgBox.enmMessageType.Info);
            }
            else
            {
                foreach (GridViewRow Item in gvSchemeDetails.Rows)
                {
                    TextBox txtGetQty = (TextBox)Item.FindControl("txtGetQty");
                    Label lblDiscountValue = (Label)Item.FindControl("lblDiscountValue");
                    if (lblDiscountValue.Text == "")
                    {
                        DiscountValue = "1";
                    }
                    else
                    {
                        DiscountValue = lblDiscountValue.Text;
                    }
                    balance = (Convert.ToDecimal(txtGetQty.Text) / Convert.ToDecimal(DiscountValue));
                    break;
                }
                foreach (GridViewRow Item in gvSchemeDetails.Rows)
                {
                    TextBox txtGetQty = (TextBox)Item.FindControl("txtGetQty");
                    Label lblDiscountValue = (Label)Item.FindControl("lblDiscountValue");
                    Label lblSchemeQty = (Label)Item.FindControl("lblSchemeQty");
                    if (lblDiscountValue.Text == "")
                    {
                        DiscountValue = "1";
                    }
                    else
                    {
                        DiscountValue = lblDiscountValue.Text;
                    }
                    if (DiscountValue != "" && DiscountValue != "1")//&&  lblDiscountValue.Text != "1"
                    {
                        balance1 = (Convert.ToDecimal(txtGetQty.Text) / Convert.ToDecimal(DiscountValue));
                        if (balance != balance1)
                        {
                            counter++;
                        }
                    }
                    else
                    {
                        if (lblDiscountValue.Text == "")
                        {
                            balance1 = (Convert.ToDecimal(txtGetQty.Text) / Convert.ToDecimal(lblSchemeQty.Text));
                            if (balance != balance1)
                            {
                                counter++;
                            }
                        }
                    }

                }
                if (counter != 0)
                {
                    uscMsgBox1.AddMessage("the Multiple Should be same", uscMsgBox.enmMessageType.Info);
                }
                else
                {
                    foreach (GridViewRow Item in gvSchemeDetails.Rows)
                    {
                        TextBox txtGetQty = (TextBox)Item.FindControl("txtGetQty");
                        Label lblSchemeType = (Label)Item.FindControl("lblSchemeType");
                        Label lblSchemeQty = (Label)Item.FindControl("lblSchemeQty");
                        Label lblItemId = (Label)Item.FindControl("lblItemId");
                        Label lblproduct = (Label)Item.FindControl("lblproduct");
                        Label lblDiscountValue = (Label)Item.FindControl("lblDiscountValue");
                        Label lblDiscountId = (Label)Item.FindControl("lblDiscountId");
                        if (lblDiscountValue.Text == "")
                        {
                            DiscountValue = "1";
                        }
                        else
                        {
                            DiscountValue = lblDiscountValue.Text;
                        }
                        //if (lblDiscountValue.Text == "")
                        //{
                        //    lblDiscountValue.Text = "1";
                        //}
                        //Session.Remove("ItemNo");
                        if (txtGetQty.Text != "")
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
                                    int item = Convert.ToInt32(lblItemId.Text);

                                    if (ddlPriceTYpe.SelectedValue == "1")
                                    {
                                        itemPriceDTO = salesOrderCreationPresenter.FindItemPrice(item, Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, TransactionType.SalesOrder, DealerID, CustomerId);
                                    }
                                    else
                                    {
                                        itemPriceDTO = SODA.FindItemOldPrice(item, Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, TransactionType.SalesOrder, DealerID, CustomerId);
                                    }
                                    ds = salesOrderCreationPresenter.GetDealerMarginAndDiscount(DealerID, Convert.ToInt32(Session["ItemId"].ToString()), Convert.ToInt32(DStateID), CustomerId);
                                    itemPriceDTO.SchemeId = Convert.ToInt32(lblDiscountId.Text);
                                    //Replace MFPL Discount With Scheme
                                    // dsDiscount = SODA.GetMFPLDiscount(Convert.ToInt32(Session["ItemId"].ToString()), CustomerId);
                                    if (Common.IsValidDataSet(ds))
                                    {
                                        itemPriceDTO.DealerMarginPrec = Convert.ToDecimal(ds.Tables[0].Rows[0]["Margin"].ToString());


                                    }
                                    else
                                    {
                                        itemPriceDTO.DealerMarginPrec = 0;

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

                                        txtQty.Text = txtGetQty.Text;

                                        //ManageSession(SODTO);
                                    }

                                    else
                                    {
                                        DataSet ds1 = SODA.GetSalesQuantityForConversion(ddlSUOM.SelectedValue, Session["ItemId"].ToString(), Convert.ToInt32(DStateID));
                                        if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
                                        {
                                            ChangeQty = Convert.ToDecimal(ds1.Tables[0].Rows[0]["SalesUnitQty"].ToString());
                                        }
                                        txtQty.Text = Convert.ToString(Convert.ToDecimal(txtGetQty.Text) * ChangeQty);

                                    }

                                    if (lblSchemeType.Text != "" && lblSchemeQty.Text != "")
                                    {
                                        if (lblSchemeType.Text == "Percentage")
                                        {
                                            itemPriceDTO.DiscountType = "2";
                                            itemPriceDTO.DiscountValue = Convert.ToDecimal(lblSchemeQty.Text);
                                        }
                                        if (lblSchemeType.Text == "Quantity")
                                        {
                                            if (lblDiscountValue.Text != "")// && lblDiscountValue.Text != "1"
                                            {
                                                itemPriceDTO.DiscountType = "2";
                                                itemPriceDTO.DiscountValue = Convert.ToDecimal(100);
                                                balance1 = (Convert.ToDecimal(txtGetQty.Text) / Convert.ToDecimal(DiscountValue));
                                                txtQty.Text = Convert.ToString(Convert.ToDecimal(lblSchemeQty.Text) * balance1);
                                                SetsalesorderDTO(itemPriceDTO);
                                                ManageSession(SODTO, lblproduct.Text);
                                                itemPriceDTO.DiscountType = "2";
                                                itemPriceDTO.DiscountValue = Convert.ToDecimal(0);
                                                txtQty.Text = Convert.ToString(Convert.ToDecimal(txtGetQty.Text));
                                            }
                                            else
                                            {
                                                //  txtGetQty.Text = DiscountValue;
                                                itemPriceDTO.DiscountType = "2";
                                                itemPriceDTO.DiscountValue = Convert.ToDecimal(100);
                                            }
                                            Session.Remove("ItemNo");


                                            //SetsalesorderDTO(itemPriceDTO);
                                            //ManageSession(SODTO, lblproduct.Text);

                                        }
                                    }
                                    else
                                    {
                                        itemPriceDTO.DiscountType = "0";
                                        itemPriceDTO.DiscountValue = Convert.ToDecimal(0);
                                    }

                                    SetsalesorderDTO(itemPriceDTO);
                                    ManageSession(SODTO, lblproduct.Text);
                                   
                                    Session.Remove("ItemNo");
                                    


                                }
                                catch (Exception)
                                {
                                    throw;
                                }
                            }
                        }
                    }
                    ////////////////////Add ItemS to cart
                    divlnkScheme.Visible = false;
                    divScheme.Visible = false;
                    rptSchemes.DataSource = null;
                    rptSchemes.DataBind();
                    gvSchemeDetails.DataSource = null;
                    gvSchemeDetails.DataBind();
                    if (Session["SalesOrder"] != null && Session["CustomerID"] != null)
                    {
                        SalesOrderViewModel model = (SalesOrderViewModel)Session["SalesOrder"];
                        //int ItemNo = Convert.ToInt32(Session["ItemNo"].ToString());
                        //var obj = model.SalesOrderNew.SingleOrDefault(salesorder => salesorder.ItemNo == ItemNo);
                        //obj.IsAddedToCart = true;
                        BindItemGrid(model);
                        ManageCartTotal(model, "ADD");

                        if (Session["SalesOrder"].ToString() != null && rptMyCart.Items.Count > 0 && txtTaxValue.Text != "")
                        {
                            btnSubmit.Visible = true;
                            txtCustName.Enabled = false;
                            ddlSOType.Enabled = false;
                            ddlTaxType.Enabled = false;
                            txtTaxValue.Enabled = false;
                        }
                        else
                        {
                            btnSubmit.Visible = false;
                            txtCustName.Enabled = true;
                            ddlSOType.Enabled = true;
                            ddlTaxType.Enabled = true;
                            txtTaxValue.Enabled = true;
                        }
                        Reset();
                        Session.Remove("ItemNo");

                        UpdatePanel1.Update();
                        upSOItems.Update();
                    }
                }

            }

            upSOItems.Update();
        }
    }

}
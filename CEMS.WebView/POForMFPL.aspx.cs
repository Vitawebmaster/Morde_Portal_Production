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
using System.Data.SqlClient;
using CEMS.WebView.Model;
using CEMS.WebView.ExtensionMethod;
using System.Web.Services;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;
using System.Web.UI.HtmlControls;

public partial class POForMFPL : System.Web.UI.Page
{
    PurchaseOrderViewModel sessionModel = new PurchaseOrderViewModel();

    PurchaseOrderDataAccess PODA = new PurchaseOrderDataAccess();
    DataTable dtItemPrice = new DataTable();
    PurchaseOrderDTO purchaseorderDTO = new PurchaseOrderDTO();
    IPurchaseOrder PurchaseOrder = (new Resolver()).ResolverPurchaseOrderPresenter();
    DataTable dtPart = new DataTable();
    // CForm Is Commented For GST

    protected void Page_Load(object sender, EventArgs e)
    {
        uscMsgBox1.MsgBoxAnswered += MessageAnswered;
        uscMsgBox2.MsgBoxAnswered += MessageAnswered1;

        if (!Page.IsPostBack)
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
            lblPagetitle.Text = " Purchase Order";
            Session.Remove("Temp");
            ddlPriceCustList.Enabled = false;
            Session["DealerStateId"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
            AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

            if (Request.QueryString["PONumber"] != null && Request.QueryString["CommandType"] != "View")
            {

                if (Convert.ToInt32(Request.QueryString["PONumber"].ToString()) > 0)
                {
                    int PONumber = Convert.ToInt32(Request.QueryString["PONumber"].ToString());


                    hdnPurchaseOrderId.Value = PONumber.ToString();
                    // PurchaseOrderDTONew poDto = new PurchaseOrderDTONew();
                    PurchaseOrderViewModel viewModel = new PurchaseOrderViewModel();
                    viewModel.PurchaseOrderNew = PODA.GetPODetailsForEdit(PONumber);//DLPQty
                    Session["Temp"] = viewModel;
                    //  txtPODelvDate.CausesValidation = false;
                    BindItemGrid(viewModel);
                    ManageCartTotal(viewModel, "ADD");

                    SetData();
                    if (viewModel != null)
                    {
                        bool IsCform = false;
                        var result = viewModel.PurchaseOrderNew.Where(model => model.POID == Request.QueryString["PONumber"].ToString()).FirstOrDefault();
                        result.DealerStateId = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
                        if (result != null)
                        {
                            lblPagetitle.Text = " Purchase Order" + " - " + result.PONumber;
                            ddlFreeofCharge.Enabled = false;
                            ddlUOM.SelectedValue = result.UOMID;
                            int POStatusID = Convert.ToInt32(result.POStatusID);
                            txtPODelvDate.Text = Convert.ToDateTime(result.DeliveryDate).ToString("dd MMM yyyy");
                            Session["POStatusID"] = result.POStatusID;
                            if (result.IsCForm != null)
                            {

                            }
                            IsCform = Convert.ToBoolean(result.IsCForm);

                            //if (IsCform == true)
                            //{
                            //    ddlIsForm.SelectedValue = "1";
                            //}
                            //else
                            //{
                            //    ddlIsForm.SelectedValue = "2";
                            //}
                            if (POStatusID != 1)
                            {
                                ddlSendToSAP.SelectedValue = "1";
                                //lblSendToSAP.Visible = true;
                                ddlSendToSAP.Enabled = false;
                                //  divReason.Visible = true;
                            }
                            else
                            {

                                divReason.Visible = false;
                                //lblSendToSAP.Visible = false;
                                ddlSendToSAP.Enabled = true;
                                try
                                {
                                    ddlSendToSAP.SelectedValue = "2";
                                }
                                catch
                                {
                                    throw;
                                }
                            }

                            fillDealerStateID();
                            //po = GetPONumber();
                            txtPODelvDate.Enabled = false;
                            ddlPOtype1.Enabled = false;
                            // ddlIsForm.Enabled = false;
                            ddlincoterm.Enabled = false;
                            ddlFactory.Enabled = false;

                            btnSubmit.Visible = true;
                        }

                        //foreach (DataControlField col in gvItems.Columns)
                        //{
                        //    if (col.HeaderText == "Reason Of Rejection")
                        //    {
                        //        col.Visible = true;
                        //    }
                        //}
                        // gvItems.Columns["Reason"].Visible = true;
                    }
                }
            }
            else if (Request.QueryString["PONumber"] != null && Request.QueryString["CommandType"] == "View")
            {
                if (Convert.ToInt32(Request.QueryString["PONumber"].ToString()) > 0)
                {
                    int PONumber = Convert.ToInt32(Request.QueryString["PONumber"].ToString());


                    hdnPurchaseOrderId.Value = PONumber.ToString();
                    // PurchaseOrderDTONew poDto = new PurchaseOrderDTONew();
                    PurchaseOrderViewModel viewModel = new PurchaseOrderViewModel();
                    viewModel.PurchaseOrderNew = PODA.GetPODetailsForEdit(PONumber);//DLPQty
                    Session["Temp"] = viewModel;
                    //  txtPODelvDate.CausesValidation = false;
                    BindItemGrid(viewModel);
                    ManageCartTotal(viewModel, "ADD");

                    SetData();
                    if (viewModel != null)
                    {
                        bool IsCform = false;
                        var result = viewModel.PurchaseOrderNew.Where(model => model.POID == Request.QueryString["PONumber"].ToString()).FirstOrDefault();
                        if (result != null)
                        {
                            ForHideView.Visible = false;
                            btnSubmit.Visible = false;

                            lblPagetitle.Text = " Purchase Order" + " - " + result.PONumber;
                            ddlFreeofCharge.Enabled = false;
                            ddlUOM.SelectedValue = result.UOMID;
                            int POStatusID = Convert.ToInt32(result.POStatusID);
                            txtPODelvDate.Text = Convert.ToDateTime(result.DeliveryDate).ToString("dd MMM yyyy");
                            Session["POStatusID"] = result.POStatusID;
                            if (result.IsCForm != null)
                            {

                            }
                            IsCform = Convert.ToBoolean(result.IsCForm);

                            //if (IsCform == true)
                            //{
                            //    ddlIsForm.SelectedValue = "1";
                            //}
                            //else
                            //{
                            //    ddlIsForm.SelectedValue = "2";
                            //}
                            if (POStatusID != 1)
                            {
                                ddlSendToSAP.SelectedValue = "2";
                                //lblSendToSAP.Visible = true;


                            }
                            else
                            {


                                //lblSendToSAP.Visible = false;

                                try
                                {
                                    ddlSendToSAP.SelectedValue = "1";
                                }
                                catch
                                {
                                    throw;
                                }
                            }
                            ddlSendToSAP.Enabled = false;
                            fillDealerStateID();
                            //po = GetPONumber();
                            txtPODelvDate.Enabled = false;
                            ddlPOtype1.Enabled = false;
                            //ddlIsForm.Enabled = false;
                            ddlincoterm.Enabled = false;
                            ddlFactory.Enabled = false;
                            divReason.Visible = false;
                            btnSubmit.Visible = false;
                        }


                    }
                }
            }
            else
            {

                divReason.Visible = false;
                hdnPurchaseOrderId.Value = "0";
                txtrevNumber.Text = "0";
                SetData();
                fillDealerStateID();
                //po = GetPONumber();
                btnSubmit.Visible = false;
                ddlSendToSAP.SelectedValue = "2";
                //lblSendToSAP.Visible = true;
                ddlSendToSAP.Enabled = true;

            }



        }
    }
    //price data
    private void ManageSession(PurchaseOrderDTO purchaseorderDTO, string modelId)
    {
        List<PurchaseOrderDTO> list = new List<PurchaseOrderDTO>();
        List<PurchaseOrderDTONew> listNew = new List<PurchaseOrderDTONew>();
        PurchaseOrderDTO poDto = new PurchaseOrderDTO();
        int ItemSAPItemNo = 0;
        var itemId = Convert.ToInt32(hdnItemId.Value);
        if (Session["SAPItemNo"] != null)
        {
            ItemSAPItemNo = Convert.ToInt32(Session["SAPItemNo"].ToString());
        }
        var itemCode = txtSearchProd.Text.ToUpper().Trim();
        try
        {

            if (Session["Temp"] == null)
            {
                sessionModel.PurchaseOrder = new List<PurchaseOrderDTO>();

                //value set
                sessionModel.PurchaseOrderNew = new List<PurchaseOrderDTONew>();
                PurchaseOrderDTONew obj = new PurchaseOrderDTONew();
                obj.Description = txtDiscription.Text;
                obj.ItemCode = txtSearchProd.Text;
                obj.UOM = ddlUOM.SelectedItem.Text;
                obj.UOMID = ddlUOM.SelectedValue;
                obj.BaseUOMKG = txtQuantityKG.Text;
                obj.altUOM = ddlAltUOM.SelectedItem.Text;

                obj.DLPG = Decimal.Round(Convert.ToDecimal(txtDLP.Text), 2);
                obj.Quantity = Convert.ToDecimal(txtQuantityKG.Text);

                obj.ModelID = modelId;
                obj.index = 1;
                obj.SAPItemNo = obj.index * 10;
                Session["SAPItemNo"] = obj.SAPItemNo;

                obj.AddedFromUI = true;
                //popup item price
                obj.PONumber = "0";
                obj.POItemID = "0";
                obj.POItemStatusId = 1;
                obj.POStatusID = "1";
                //if (ddlIsForm.SelectedValue == "1")
                //{
                //    obj.IsCForm = true;
                //}
                //else
                //{
                //    obj.IsCForm = false;
                //}




                if (ddlSendToSAP.SelectedValue != "1")
                {
                    Session["POStatusId"] = "1";
                }
                else
                {
                    Session["POStatusId"] = "2";

                }

                if (ddlFreeofCharge.SelectedValue == "0")
                {
                    obj.FreeOfCharge = false;
                }
                else
                {
                    obj.FreeOfCharge = true;
                }


                obj.POItemDownloadStatusId = 10;
                Session["PODownloadStatusId"] = "10";
                obj.MRP = purchaseorderDTO.MRP;
                obj.MRPQty = purchaseorderDTO.MRPQty;
                obj.AbatementPercent = purchaseorderDTO.AbatementPercent;
                obj.AbateValue = purchaseorderDTO.AbateValue;
                obj.AbateValueQty = purchaseorderDTO.AbateValueQty;
                obj.AbatementMRP = purchaseorderDTO.AbatementMRP;
                obj.AbatementMRPQty = purchaseorderDTO.AbatementMRPQty;
                obj.Basicprice = purchaseorderDTO.Basicprice;
                obj.BasicpriceQty = purchaseorderDTO.BasicpriceQty;
                obj.DiscountValuePercent = purchaseorderDTO.DiscountValuePercent;
                obj.BPAD1 = purchaseorderDTO.BPAD1;
                obj.BPAD1Qty = purchaseorderDTO.BPAD1Qty;
                obj.DiscountvalueINR = purchaseorderDTO.DiscountvalueINR;
                obj.DiscountvalueINRQty = purchaseorderDTO.DiscountvalueINRQty;
                obj.ExciseDuty = purchaseorderDTO.ExciseDuty;
                obj.ExciseDuty1 = purchaseorderDTO.ExciseDuty1;
                obj.ExciseDuty1Qty = purchaseorderDTO.ExciseDuty1Qty;
                obj.BPAD = purchaseorderDTO.BPAD;
                obj.BPADQty = purchaseorderDTO.BPADQty;
                obj.Freight = purchaseorderDTO.Freight;
                obj.FreightQty = purchaseorderDTO.FreightQty;
                obj.BPADEDF = purchaseorderDTO.BPADEDF;
                obj.BPADEDFQty = purchaseorderDTO.BPADEDFQty;
                obj.LocalVat = purchaseorderDTO.LocalVat;
                obj.vat = purchaseorderDTO.vat;
                obj.vatQty = purchaseorderDTO.vatQty;
                obj.Subtotal = purchaseorderDTO.Subtotal;
                obj.SubtotalQty = purchaseorderDTO.subtotalQty;
                obj.OtherTax = purchaseorderDTO.OtherTax;
                obj.OtherTax1 = purchaseorderDTO.OtherTax1;
                obj.OtherTax1Qty = purchaseorderDTO.OtherTax1Qty;
                obj.E1Commission = purchaseorderDTO.E1Commission;
                obj.E1CommissionPer = purchaseorderDTO.E1CommissionPer;
                obj.E1CommissionPerQty = purchaseorderDTO.E1CommissionPerQty;
                obj.Subtot2 = purchaseorderDTO.Subtot2;
                //New Code Added for missing item price value
                obj.Subtot2Qty = purchaseorderDTO.DLPQty;

                obj.CSTPerc = purchaseorderDTO.CSTPerc;
                obj.CST = purchaseorderDTO.CST;
                obj.CSTPercQty = purchaseorderDTO.CSTPercQty;
                obj.DLP = purchaseorderDTO.DLP;
                obj.DLPQty = purchaseorderDTO.DLPQty;
                obj.ItemPrice = Convert.ToString(purchaseorderDTO.DLPQty);
                obj.DealerID = purchaseorderDTO.DealerID;
                obj.IsActive = true;

                obj.CGST = purchaseorderDTO.CGST;
                obj.SGST = purchaseorderDTO.SGST;
                obj.IGST = purchaseorderDTO.IGST;
                obj.UGST = purchaseorderDTO.UGST;

                obj.CGSTQty = purchaseorderDTO.CGSTQty;
                obj.SGSTQty = purchaseorderDTO.SGSTQty;
                obj.IGSTQty = purchaseorderDTO.IGSTQty;
                obj.UGSTQty = purchaseorderDTO.UGSTQty;

                obj.CGSTValue = purchaseorderDTO.CGSTValue;
                obj.SGSTValue = purchaseorderDTO.SGSTValue;
                obj.IGSTValue = purchaseorderDTO.IGSTValue;
                obj.UGSTValue = purchaseorderDTO.UGSTValue;

                obj.CGSTValueQty = purchaseorderDTO.CGSTValueQty;
                obj.SGSTValueQty = purchaseorderDTO.SGSTValueQty;
                obj.IGSTValueQty = purchaseorderDTO.IGSTValueQty;

                obj.DealerStateId = Convert.ToInt32(Session["DealerStateId"].ToString());
                obj.factoryStateId = Convert.ToInt32(ddlFactory.SelectedValue);
                //insert into session
                listNew.Add(obj);
                sessionModel.PurchaseOrder = list;
                sessionModel.PurchaseOrderNew = listNew;
                Session["Temp"] = sessionModel;

            }
            else
            {
                //cast
                sessionModel = (PurchaseOrderViewModel)Session["Temp"];
                //value set    

                if (IsItemExistInSession(sessionModel, itemId, ItemSAPItemNo))
                {
                    //update the session values
                    var obj = sessionModel.PurchaseOrderNew.SingleOrDefault(model => model.SAPItemNo == ItemSAPItemNo);
                    obj.Description = txtDiscription.Text;
                    obj.ItemCode = txtSearchProd.Text;
                    obj.UOM = ddlUOM.SelectedItem.Text;
                    obj.UOMID = ddlUOM.SelectedValue;
                    obj.BaseUOMKG = txtQuantityKG.Text;
                    obj.altUOM = ddlAltUOM.SelectedItem.Text;
                    Session["SAPItemNo"] = obj.SAPItemNo;
                    obj.DLPG = Decimal.Round(Convert.ToDecimal(txtDLP.Text), 2);
                    obj.Quantity = Convert.ToDecimal(txtQuantityKG.Text);
                    obj.ModelID = modelId;

                    //item price 

                    //if (ddlIsForm.SelectedValue == "1")
                    //{
                    //    obj.IsCForm = true;
                    //}
                    //else
                    //{
                    //    obj.IsCForm = false;
                    //}
                    if (obj.AddedFromUI == true)
                    {
                        obj.PONumber = "0";
                        obj.POItemID = "0";
                        obj.POItemStatusId = 1;
                        if (ddlSendToSAP.SelectedValue != "1")
                        {
                            Session["POStatusId"] = "1";
                        }
                        else
                        {
                            Session["POStatusId"] = "2";

                        }
                        Session["POStatusId"] = "1";
                        obj.POItemDownloadStatusId = 10;
                        Session["PODownloadStatusId"] = "10";

                    }
                    else
                    {

                        obj.POItemStatusId = 1;
                        //obj.POStatusID = "1";
                        if (ddlSendToSAP.SelectedValue != "1")
                        {
                            Session["POStatusId"] = "1";
                        }
                        else if (ddlSendToSAP.SelectedValue == "1" && obj.POStatusID == "1")
                        {
                            Session["POStatusId"] = "2";

                        }
                        else
                        {
                            Session["POStatusId"] = obj.POStatusID;
                        }
                        Session["PODownloadStatusId"] = "30";

                        if (ddlReasonRejection.SelectedIndex > 0)
                        {
                            obj.IsActive = false;
                            obj.ReasonOfRejection = Convert.ToInt32(ddlReasonRejection.SelectedValue.ToString());
                        }
                        else
                        {
                            obj.IsActive = true;
                        }
                        obj.POItemDownloadStatusId = 30;
                    }

                    obj.MRP = purchaseorderDTO.MRP;
                    obj.MRPQty = purchaseorderDTO.MRPQty;
                    obj.AbatementPercent = purchaseorderDTO.AbatementPercent;
                    obj.AbateValue = purchaseorderDTO.AbateValue;
                    obj.AbateValueQty = purchaseorderDTO.AbateValueQty;
                    obj.AbatementMRP = purchaseorderDTO.AbatementMRP;
                    obj.AbatementMRPQty = purchaseorderDTO.AbatementMRPQty;
                    obj.Basicprice = purchaseorderDTO.Basicprice;
                    obj.BasicpriceQty = purchaseorderDTO.BasicpriceQty;
                    obj.DiscountValuePercent = purchaseorderDTO.DiscountValuePercent;
                    obj.BPAD1 = purchaseorderDTO.BPAD1;
                    obj.BPAD1Qty = purchaseorderDTO.BPAD1Qty;
                    obj.DiscountvalueINR = purchaseorderDTO.DiscountvalueINR;
                    obj.DiscountvalueINRQty = purchaseorderDTO.DiscountvalueINRQty;
                    obj.ExciseDuty = purchaseorderDTO.ExciseDuty;
                    obj.ExciseDuty1 = purchaseorderDTO.ExciseDuty1;
                    obj.ExciseDuty1Qty = purchaseorderDTO.ExciseDuty1Qty;
                    obj.BPAD = purchaseorderDTO.BPAD;
                    obj.BPADQty = purchaseorderDTO.BPADQty;
                    obj.Freight = purchaseorderDTO.Freight;
                    obj.FreightQty = purchaseorderDTO.FreightQty;
                    obj.BPADEDF = purchaseorderDTO.BPADEDF;
                    obj.BPADEDFQty = purchaseorderDTO.BPADEDFQty;
                    obj.LocalVat = purchaseorderDTO.LocalVat;
                    obj.vat = purchaseorderDTO.vat;
                    obj.vatQty = purchaseorderDTO.vatQty;
                    obj.Subtotal = purchaseorderDTO.Subtotal;
                    obj.SubtotalQty = purchaseorderDTO.subtotalQty;
                    obj.OtherTax = purchaseorderDTO.OtherTax;
                    obj.OtherTax1 = purchaseorderDTO.OtherTax1;
                    obj.OtherTax1Qty = purchaseorderDTO.OtherTax1Qty;
                    obj.E1Commission = purchaseorderDTO.E1Commission;
                    obj.E1CommissionPer = purchaseorderDTO.E1CommissionPer;
                    obj.E1CommissionPerQty = purchaseorderDTO.E1CommissionPerQty;
                    obj.Subtot2 = purchaseorderDTO.Subtot2;
                    obj.Subtot2Qty = purchaseorderDTO.DLPQty;
                    obj.CSTPerc = purchaseorderDTO.CSTPerc;
                    obj.CST = purchaseorderDTO.CST;
                    obj.CSTPercQty = purchaseorderDTO.CSTPercQty;
                    obj.DLP = purchaseorderDTO.DLP;
                    obj.DLPQty = purchaseorderDTO.DLPQty;
                    obj.ItemPrice = Convert.ToString(purchaseorderDTO.DLPQty);
                    obj.DealerID = purchaseorderDTO.DealerID;
                    obj.DealerStateId = Convert.ToInt32(Session["DealerStateId"].ToString());
                    obj.factoryStateId = Convert.ToInt32(ddlFactory.SelectedValue);

                    obj.CGST = purchaseorderDTO.CGST;
                    obj.SGST = purchaseorderDTO.SGST;
                    obj.IGST = purchaseorderDTO.IGST;
                    obj.UGST = purchaseorderDTO.UGST;

                    obj.CGSTQty = purchaseorderDTO.CGSTQty;
                    obj.SGSTQty = purchaseorderDTO.SGSTQty;
                    obj.IGSTQty = purchaseorderDTO.IGSTQty;
                    obj.UGSTQty = purchaseorderDTO.UGSTQty;

                    obj.CGSTValue = purchaseorderDTO.CGSTValue;
                    obj.SGSTValue = purchaseorderDTO.SGSTValue;
                    obj.IGSTValue = purchaseorderDTO.IGSTValue;
                    obj.UGSTValue = purchaseorderDTO.UGSTValue;

                    obj.CGSTValueQty = purchaseorderDTO.CGSTValueQty;
                    obj.SGSTValueQty = purchaseorderDTO.SGSTValueQty;
                    obj.IGSTValueQty = purchaseorderDTO.IGSTValueQty;

                }
                else
                {
                    //add new object into session
                    PurchaseOrderDTONew obj = new PurchaseOrderDTONew();
                    obj.Description = txtDiscription.Text;
                    obj.ItemCode = txtSearchProd.Text;
                    obj.UOM = ddlUOM.SelectedItem.Text;
                    obj.UOMID = ddlUOM.SelectedValue;

                    obj.DLPG = Decimal.Round(Convert.ToDecimal(txtDLP.Text), 2);
                    obj.Quantity = Convert.ToDecimal(txtQuantityKG.Text);
                    obj.BaseUOMKG = txtQuantityKG.Text;
                    obj.altUOM = ddlAltUOM.SelectedItem.Text;
                    obj.ModelID = modelId;
                    obj.AddedFromUI = true;
                    //manage Id's
                    //if (ddlIsForm.SelectedValue == "1")
                    //{
                    //    obj.IsCForm = true;
                    //}
                    //else
                    //{
                    //    obj.IsCForm = false;
                    //}
                    if (obj.AddedFromUI == true)
                    {
                        obj.PONumber = "0";
                        obj.POItemID = "0";
                        obj.POItemStatusId = 1;
                        obj.POStatusID = "1";
                        ddlFreeofCharge.Enabled = true;
                        if (ddlSendToSAP.SelectedValue != "1")
                        {
                            Session["POStatusId"] = "1";
                        }
                        else
                        {
                            Session["POStatusId"] = "2";

                        }
                        obj.POItemDownloadStatusId = 10;
                        Session["PODownloadStatusId"] = "10";
                    }
                    else
                    {
                        obj.POItemStatusId = 1;
                        obj.POStatusID = "1";
                        if (ddlSendToSAP.SelectedValue != "1")
                        {
                            Session["POStatusId"] = "1";
                        }
                        else
                        {
                            Session["POStatusId"] = obj.POStatusID;

                        }
                        Session["PODownloadStatusId"] = "30";
                        obj.POItemDownloadStatusId = 30;
                        if (ddlReasonRejection.SelectedIndex > 0)
                        {
                            obj.IsActive = false;
                            obj.ReasonOfRejection = Convert.ToInt32(ddlReasonRejection.SelectedValue.ToString());
                        }
                        else
                        {
                            obj.IsActive = true;
                        }
                    }
                    //item price 
                    obj.IsActive = true;
                    obj.MRP = purchaseorderDTO.MRP;
                    obj.MRPQty = purchaseorderDTO.MRPQty;
                    obj.AbatementPercent = purchaseorderDTO.AbatementPercent;
                    obj.AbateValue = purchaseorderDTO.AbateValue;
                    obj.AbateValueQty = purchaseorderDTO.AbateValueQty;
                    obj.AbatementMRP = purchaseorderDTO.AbatementMRP;
                    obj.AbatementMRPQty = purchaseorderDTO.AbatementMRPQty;
                    obj.Basicprice = purchaseorderDTO.Basicprice;
                    obj.BasicpriceQty = purchaseorderDTO.BasicpriceQty;
                    obj.DiscountValuePercent = purchaseorderDTO.DiscountValuePercent;
                    obj.BPAD1 = purchaseorderDTO.BPAD1;
                    obj.BPAD1Qty = purchaseorderDTO.BPAD1Qty;
                    obj.DiscountvalueINR = purchaseorderDTO.DiscountvalueINR;
                    obj.DiscountvalueINRQty = purchaseorderDTO.DiscountvalueINRQty;
                    obj.ExciseDuty = purchaseorderDTO.ExciseDuty;
                    obj.ExciseDuty1 = purchaseorderDTO.ExciseDuty1;
                    obj.ExciseDuty1Qty = purchaseorderDTO.ExciseDuty1Qty;
                    obj.BPAD = purchaseorderDTO.BPAD;
                    obj.BPADQty = purchaseorderDTO.BPADQty;
                    obj.Freight = purchaseorderDTO.Freight;
                    obj.FreightQty = purchaseorderDTO.FreightQty;
                    obj.BPADEDF = purchaseorderDTO.BPADEDF;
                    obj.BPADEDFQty = purchaseorderDTO.BPADEDFQty;
                    obj.LocalVat = purchaseorderDTO.LocalVat;
                    obj.vat = purchaseorderDTO.vat;
                    obj.vatQty = purchaseorderDTO.vatQty;
                    obj.Subtotal = purchaseorderDTO.Subtotal;
                    obj.SubtotalQty = purchaseorderDTO.subtotalQty;
                    obj.OtherTax = purchaseorderDTO.OtherTax;
                    obj.OtherTax1 = purchaseorderDTO.OtherTax1;
                    obj.OtherTax1Qty = purchaseorderDTO.OtherTax1Qty;
                    obj.E1Commission = purchaseorderDTO.E1Commission;
                    obj.E1CommissionPer = purchaseorderDTO.E1CommissionPer;
                    obj.E1CommissionPerQty = purchaseorderDTO.E1CommissionPerQty;
                    obj.Subtot2 = purchaseorderDTO.Subtot2;
                    obj.Subtot2Qty = purchaseorderDTO.DLPQty;
                    obj.CSTPerc = purchaseorderDTO.CSTPerc;
                    obj.CST = purchaseorderDTO.CST;
                    obj.CSTPercQty = purchaseorderDTO.CSTPercQty;
                    obj.DLP = purchaseorderDTO.DLP;
                    obj.DLPQty = purchaseorderDTO.DLPQty;

                    obj.ItemPrice = Convert.ToString(purchaseorderDTO.DLPQty);
                    obj.DealerID = purchaseorderDTO.DealerID;

                    obj.CGST = purchaseorderDTO.CGST;
                    obj.SGST = purchaseorderDTO.SGST;
                    obj.IGST = purchaseorderDTO.IGST;
                    obj.UGST = purchaseorderDTO.UGST;

                    obj.CGSTQty = purchaseorderDTO.CGSTQty;
                    obj.SGSTQty = purchaseorderDTO.SGSTQty;
                    obj.IGSTQty = purchaseorderDTO.IGSTQty;
                    obj.UGSTQty = purchaseorderDTO.UGSTQty;

                    obj.CGSTValue = purchaseorderDTO.CGSTValue;
                    obj.SGSTValue = purchaseorderDTO.SGSTValue;
                    obj.IGSTValue = purchaseorderDTO.IGSTValue;
                    obj.UGSTValue = purchaseorderDTO.UGSTValue;

                    obj.CGSTValueQty = purchaseorderDTO.CGSTValueQty;
                    obj.SGSTValueQty = purchaseorderDTO.SGSTValueQty;
                    obj.IGSTValueQty = purchaseorderDTO.IGSTValueQty;


                    var cnt = sessionModel.PurchaseOrderNew.Count;
                    if (sessionModel.PurchaseOrderNew.Any(model => model.index == cnt))
                    {
                        obj.index = (sessionModel.PurchaseOrderNew.Count + 1);
                        obj.SAPItemNo = obj.index * 10;
                    }
                    else
                    {
                        obj.index = cnt + 1;
                        obj.SAPItemNo = obj.index * 10;
                    }
                    if (IsItemExistInSession(sessionModel, Convert.ToInt32(obj.ModelID), obj.SAPItemNo))
                    {
                        obj.index = obj.index + 1;
                        obj.SAPItemNo = obj.SAPItemNo + 10;
                    }
                    obj.DealerStateId = Convert.ToInt32(Session["DealerStateId"].ToString());
                    obj.factoryStateId = Convert.ToInt32(ddlFactory.SelectedValue);
                    Session["SAPItemNo"] = obj.SAPItemNo;
                    sessionModel.PurchaseOrderNew.Add(obj);

                    Session["Temp"] = sessionModel;
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
    }

    private bool IsItemExistInSession(PurchaseOrderViewModel model, int id, int SAPItemNo)
    {
        // return false;  //
        return model.PurchaseOrderNew.Any(m => m.SAPItemNo == SAPItemNo);
    }


    private int GetPONumber()
    {
        int po;

        DataSet ds = PurchaseOrder.GetPONumber();

        if (ds.Tables[0].Rows.Count > 0)
        {

            po = Convert.ToInt32(ds.Tables[0].Rows[0]["POID"].ToString());
        }
        else
        {
            po = 0;
        }

        return po;
    }

    public void fillDealerStateID()
    {
        DataSet ds1 = new DataSet();
        string UserID1 = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
        purchaseorderDTO.UserID = UserID1;
        try
        {
            PurchaseOrderViewModel model = (PurchaseOrderViewModel)Session["Temp"];
            ds1 = PurchaseOrder.GetDealerStateID(purchaseorderDTO);
            Session["DealerStateID"] = ds1.Tables[0].Rows[0]["RegionStateID"].ToString();
            Session["DealerID"] = ds1.Tables[0].Rows[0]["DealerID"].ToString();



        }
        catch (Exception ex)
        {
            throw ex;

        }

    }

    private void SetData()
    {
        string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
        //GetCFormStatus(DealerId);
        FillPOGrid1();
        FillDropDown();
        FillPOGrid2();
        fillUOM();
        fillReasonforRejection(ddlReasonRejection);
        DataSet ds = new DataSet();
        ds = PODA.getDealersPaymentTerms(DealerId);
        if (ds.Tables[0].Rows.Count > 0)
        {
            txtPaymentterms.Text = ds.Tables[0].Rows[0]["TermOfPayment"].ToString();
        }
        else
        {
            txtPaymentterms.Text = "0";
        }
        ddlFactory.SelectedValue = "13";
        //ddlIsForm.SelectedValue = "1";
        DataSet dsDetails = new DataSet();
        SqlParameter[] parameter = new SqlParameter[0];
        dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_VendorAuto", parameter);
        DataTable dt = dsDetails.Tables[0];
        if (dt.Rows.Count > 0)
        {
            txtven.Text = dt.Rows[0]["VendorName"].ToString();
            txtvencon.Text = dt.Rows[0]["PhoneNo"].ToString();
            txtvenadd.Text = dt.Rows[0]["Address1"].ToString();
            txtvenadd2.Text = dt.Rows[0]["Address2"].ToString();

            ddlVenState.Text = dt.Rows[0]["State"].ToString();
            ddlVenDistrict.Text = dt.Rows[0]["DistrictName"].ToString();
            txtvenpincode.Text = dt.Rows[0]["Pincode"].ToString();
            Session["VendorID"] = dt.Rows[0]["VendorID"].ToString();

        }
        else
        {
            Session["VendorID"] = "0";
        }

    }

    //private void GetCFormStatus(string dealerId)
    //{
    //    DataSet ds1 = new DataSet();
    //    ds1 = PODA.GetIsCform(dealerId);
    //    if (Common.IsValidDataSet(ds1))
    //    {
    //        try
    //        {
    //            ddlIsForm.SelectedValue = ds1.Tables[0].Rows[0]["CForm"].ToString();
    //        }
    //        catch
    //        {
    //        }
    //    }
    //    else
    //    {
    //        ddlIsForm.SelectedValue = "2";
    //    }

    //}

    private void fillReasonforRejection(DropDownList ddl)
    {
        DataSet ds1 = new DataSet();
        ds1 = PODA.fillReasonforRejection();
        if (Common.IsValidDataSet(ds1))
        {
            ddl.DataSource = ds1.Tables[0];
            ddl.DataTextField = "Reason";
            ddl.DataValueField = "Id";
            ddl.DataBind();
        }
        // throw new NotImplementedException();
    }

    private void fillUOM()
    {
        DataSet ds1 = new DataSet();
        ds1 = PurchaseOrder.GetUOM();
        ddlUOM.DataSource = ds1.Tables[0];
        ddlUOM.DataTextField = "UOMName";
        ddlUOM.DataValueField = "UOMID";
        ddlUOM.DataBind();


        ds1 = PurchaseOrder.GetUOM();
        ddlAltUOM.DataSource = ds1.Tables[0];
        ddlAltUOM.DataTextField = "UOMName";
        ddlAltUOM.DataValueField = "UOMID";
        ddlAltUOM.DataBind();
    }

    private void fillEditUOM()
    {
        DataSet ds1 = new DataSet();
        ds1 = PurchaseOrder.GetUOM();

    }

    private void FillDropDown()
    {
        DataSet ds1 = new DataSet();
        ds1 = PurchaseOrder.FillDropdown();


        if (ds1.Tables[0].Rows.Count > 0)
        {
            ddlincoterm.DataSource = ds1.Tables[0];
            ddlincoterm.DataTextField = "Incoterm";
            ddlincoterm.DataValueField = "IncoId";
            ddlincoterm.DataBind();

            ddlincoterm.SelectedValue = "11";
        }
        //if (ds1.Tables[1].Rows.Count > 0)
        //{
        //    ddlPaymentTerm.DataSource = ds1.Tables[1];
        //    ddlPaymentTerm.DataTextField = "PaymentTerm";
        //    ddlPaymentTerm.DataValueField = "PTID";
        //    ddlPaymentTerm.DataBind();
        //}
    }

    private void FillDropDown1()
    {
        DataSet ds1 = new DataSet();
        ds1 = PurchaseOrder.FillDropdown();



    }

    private void FillPOGrid1()
    {
        DataSet dsDetails = new DataSet();

        SqlParameter[] parameter = new SqlParameter[2];

        dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSRevamp_POMaster");

        if (dsDetails.Tables[0].Rows.Count > 0)
        {
            ddlPOtype1.DataSource = dsDetails.Tables[0];
            ddlPOtype1.DataValueField = "PoTypeID";
            ddlPOtype1.DataTextField = "PoType";
            ddlPOtype1.DataBind();
            ddlPOtype1.SelectedValue = "1";
        }

        //if (dsDetails.Tables[1].Rows.Count > 0)
        //{
        //    ddlpoOrg1.DataSource = dsDetails.Tables[1];
        //    ddlpoOrg1.DataValueField = "PoOrgID";
        //    ddlpoOrg1.DataTextField = "POOrg";
        //    ddlpoOrg1.DataBind();
        //}


        if (dsDetails.Tables[2].Rows.Count > 0)
        {
            ddlPOStatus1.DataSource = dsDetails.Tables[2];
            ddlPOStatus1.DataValueField = "PoStatusID";
            ddlPOStatus1.DataTextField = "POStatus";
            ddlPOStatus1.DataBind();
        }
        ddlPOStatus1.SelectedValue = "1";

    }

    private void FillPOGrid2()
    {
        DataSet dsDetails = new DataSet();

        SqlParameter[] parameter = new SqlParameter[2];

        dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSRevamp_POMaster");

    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> GetItems(string prefixText, int count)
    {

        DataSet dsDetails = new DataSet();
        SqlParameter[] parameter = new SqlParameter[2];

        parameter[0] = new SqlParameter("@prefixText", prefixText);
        parameter[1] = new SqlParameter("@selectDetails", null);
        dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetItemsForPO", parameter);
        List<string> ItemCodes = new List<string>();
        string items;
        foreach (DataRow row in dsDetails.Tables[0].Rows)
        {
            items = row["ModelNo"].ToString();

            ItemCodes.Add(items);
        }

        return ItemCodes;
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> GetItemsEdit(string prefixText, int count)
    {

        DataSet dsDetails = new DataSet();
        SqlParameter[] parameter = new SqlParameter[2];

        parameter[0] = new SqlParameter("@prefixText", prefixText);
        parameter[1] = new SqlParameter("@selectDetails", null);
        dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetItemsForPO", parameter);
        List<string> ItemCodes = new List<string>();
        string items;
        foreach (DataRow row in dsDetails.Tables[0].Rows)
        {
            items = row["ModelNo"].ToString();

            ItemCodes.Add(items);
        }

        return ItemCodes;
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod(EnableSession = true)]
    public static List<string> Getdescription(string prefixText, int count, string contextKey)
    {
        // int DealerStateId=Convert.ToInt32();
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
        dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
        DataTable dt = dsDetails.Tables[0];
        if (dt.Rows.Count > 0 && dt.Rows.Count <= 1)
        {
            Session["ModelID"] = dt.Rows[0]["ItemId"].ToString();
            txtSearchProd.Text = dt.Rows[0]["ItemNo"].ToString();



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
                ddlAltUOM.DataSource = null;
                ddlAltUOM.DataBind();
                ddlAltUOM.DataSource = dsDetails.Tables[1];
                ddlAltUOM.DataValueField = "UOMID";
                ddlAltUOM.DataTextField = "UOMName";
                ddlAltUOM.DataBind();

            }

            DataSet ds2 = new DataSet();

            ds2 = PODA.CheckItemUnderPriceChange(Session["ModelID"].ToString());
            if (ds2.Tables[0].Rows.Count > 0 && ds2 != null)
            {
                uscMsgBox2.AddMessage1("Item is under PriceChange", uscMsgBox.enmMessageType.Info, true, "");
            }


        }

    }

    public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
    {
        if (e.Answer == uscMsgBox.enmAnswer.OK)
        {
            txtDiscription.Text = "";
            Session.Remove("ModelID");
            UpdatePanel3.Update();

        }

    }

    protected void txtPOCreation_Load(object sender, EventArgs e)
    {
        //txtPOCreation.Text = System.DateTime.Now.ToString();
        txtPOCreation.Text = DateTime.Now.ToString("dd MMM yyyy");
        UpdatePanel1.Update();
    }

    protected void txtSearchProd_TextChanged(object sender, EventArgs e)
    {

        DataSet dsDetails = AutoComplete.FetchAutoComplete(null, txtSearchProd.Text.Replace("'", "''"), "Proc_CEMSRevamp_GetItemsForPO");
        DataTable dt = dsDetails.Tables[0];
        if (dt.Rows.Count > 0)
        {
            hdnModelId.Value = dt.Rows[0]["ModelID"].ToString();
            txtDiscription.Text = dt.Rows[0]["ProductDescription"].ToString();


            fillUOM();
            try
            {
                ddlUOM.SelectedItem.Text = dt.Rows[0]["UOMName"].ToString();
            }
            catch
            {
            }

        }

    }

    protected void txtQty1_TextChanged(object sender, EventArgs e)
    {

        if (Convert.ToDecimal(txtQty.Text) > 0 && ddlFreeofCharge.SelectedValue != "1")
        {
            string DStateID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
            string A = ddlPriceTYpe.SelectedValue.ToString();
            decimal ChangeQty = 0;
            ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
            int customerId = 0;
            int FactoryStateID = Convert.ToInt32(ddlFactory.SelectedValue.ToString());
            string City = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerCity"];
            string PriceGroup = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["PriceGroup"];
            //var modelId = hdnModelId.Value; Session["ModelID"]

            var modelId = Session["ModelID"].ToString();
            int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
            //Commented For GST 
            //ddlPOtype1.SelectedItem.Text == "E1 Sale"
            if (ddlPOtype1.SelectedItem.Text == "3rd Party Supply")
            {
                customerId = Convert.ToInt32(ddlPriceCustList.SelectedValue);
            }

            try
            {
                if (ddlAltUOM.SelectedValue == "1")
                {
                    txtQuantityKG.Text = txtQty.Text;
                    //ManageSession(SODTO);
                }

                else
                {
                    DataSet ds1 = PODA.GetSalesQuantityForConversion(ddlAltUOM.SelectedValue, modelId.ToString(), Convert.ToInt32(DStateID));
                    if (Common.IsValidDataSet(ds1))
                    {
                        ChangeQty = Convert.ToDecimal(ds1.Tables[0].Rows[0]["SalesUnitQty"].ToString());
                    }
                    txtQuantityKG.Text = Convert.ToString(Convert.ToDecimal(txtQty.Text) * ChangeQty);
                }
                if (ddlPOtype1.SelectedItem.Text == "MFPL Purchase" || ddlPOtype1.SelectedItem.Text == "Primary Discount PO")
                {
                    if (ddlPriceTYpe.SelectedValue == "1")
                    {
                        itemPriceDTO = PurchaseOrder.FindItemPrice(Convert.ToInt32(modelId), Convert.ToInt32(Session["DealerStateID"].ToString()), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, FactoryStateID, TransactionType.PurchaseOrder, customerId, DealerID, "");
                    }
                    else
                    {
                        itemPriceDTO = PODA.FindItemOldPrice(Convert.ToInt32(modelId), Convert.ToInt32(Session["DealerStateID"].ToString()), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, FactoryStateID, TransactionType.PurchaseOrder, customerId, DealerID, "");
                    }
                    SetPurchaseOrderDTO(itemPriceDTO);
                    ManageSession(purchaseorderDTO, modelId);
                }

                if (ddlPOtype1.SelectedItem.Text == "3rd Party Supply")
                {
                    if (ddlPriceTYpe.SelectedValue == "1")
                    {
                        itemPriceDTO = PurchaseOrder.FindItemPrice(Convert.ToInt32(modelId), Convert.ToInt32(Session["DealerStateID"].ToString()), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.E1Sales, FactoryStateID, TransactionType.PurchaseOrder, customerId, DealerID, "");
                    }
                    else
                    {
                        itemPriceDTO = PODA.FindItemOldPrice(Convert.ToInt32(modelId), Convert.ToInt32(Session["DealerStateID"].ToString()), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.E1Sales, FactoryStateID, TransactionType.PurchaseOrder, customerId, DealerID, "");
                    }
                    SetPurchaseOrderDTO(itemPriceDTO);
                    ManageSession(purchaseorderDTO, modelId);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        else
        {
        }


    }

    private void SetPurchaseOrderDTO(ItemPriceDTO itemPriceDTO)
    {
        try
        {

            purchaseorderDTO.Abatement = itemPriceDTO.Abatement.ToString();
            purchaseorderDTO.AbateValue = Decimal.Round(itemPriceDTO.AbateValue, 2);
            purchaseorderDTO.AbatementMRP = Decimal.Round(itemPriceDTO.AbatementMRP, 2);
            purchaseorderDTO.ExciseDuty1 = itemPriceDTO.ExciseDuty1;
            purchaseorderDTO.BPAD1 = itemPriceDTO.BPAD1;
            purchaseorderDTO.BPAD = itemPriceDTO.BPAD;
            purchaseorderDTO.BPADEDF = Decimal.Round(itemPriceDTO.BPADEDF, 2);
            purchaseorderDTO.vat = itemPriceDTO.vat;
            purchaseorderDTO.Subtotal = Decimal.Round(itemPriceDTO.Subtotal, 2);
            purchaseorderDTO.OtherTax1 = Decimal.Round(itemPriceDTO.OtherTax1, 2);
            purchaseorderDTO.DLP = Decimal.Round(itemPriceDTO.DLP, 2);
            purchaseorderDTO.MRP = itemPriceDTO.MRP;
            purchaseorderDTO.Basicprice = itemPriceDTO.Basicprice;
            // purchaseorderDTO.AbateValue = itemPriceDTO.AbateValue;
            purchaseorderDTO.AbatementPercent = itemPriceDTO.AbatementPercent;
            // purchaseorderDTO.AbatementMRP = itemPriceDTO.AbatementMRP;
            purchaseorderDTO.CSTPerc = itemPriceDTO.CSTPerc;
            purchaseorderDTO.CST = itemPriceDTO.CST;
            purchaseorderDTO.Freight = itemPriceDTO.Freight;
            purchaseorderDTO.Qty = txtQuantityKG.Text;
            purchaseorderDTO.vat = itemPriceDTO.vat;
            purchaseorderDTO.DiscountvalueINR = itemPriceDTO.DiscountvalueINR;
            purchaseorderDTO.DiscountValuePercent = itemPriceDTO.DiscountValuePercent;
            purchaseorderDTO.ExciseDuty = itemPriceDTO.ExciseDuty;
            purchaseorderDTO.ExciseDuty1 = itemPriceDTO.ExciseDuty1;
            purchaseorderDTO.LocalVat = itemPriceDTO.LocalVat;
            // GST Tax Values//
            purchaseorderDTO.SGST = itemPriceDTO.SGST;
            purchaseorderDTO.CGST = itemPriceDTO.CGST;
            purchaseorderDTO.IGST = itemPriceDTO.IGST;
            purchaseorderDTO.UGST = itemPriceDTO.UGST;

            purchaseorderDTO.SGSTValue = itemPriceDTO.SGSTValue;
            purchaseorderDTO.CGSTValue = itemPriceDTO.CGSTValue;
            purchaseorderDTO.IGSTValue = itemPriceDTO.IGSTValue;
            purchaseorderDTO.UGSTValue = itemPriceDTO.UGSTValue;

            //Commented For GST//

            //purchaseorderDTO.OtherTax = Decimal.Round(itemPriceDTO.OtherTax, 2);
            //purchaseorderDTO.MRPQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.MRP) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.AbateValueQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.AbateValue) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.AbatementMRPQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.AbatementMRP) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.BasicpriceQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Basicprice) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.BPAD1Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPAD1) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.DiscountvalueINRQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.DiscountvalueINR) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.ExciseDuty1Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.ExciseDuty1) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.BPADQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPAD) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.FreightQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Freight) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.BPADEDFQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPADEDF) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.vatQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.vat) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.subtotalQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Subtotal) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.OtherTax1Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.OtherTax1) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            ////  purchaseorderDTO.OtherTax1Qty = (Convert.ToDecimal(purchaseorderDTO.OtherTax1) * (Convert.ToDecimal(txtQty.Text)));
            //purchaseorderDTO.E1CommissionPerQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.E1Commission) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.Subtot2Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Subtot2) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            //purchaseorderDTO.CSTPercQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.CST) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);

            //Commented For GST Ends
            purchaseorderDTO.OtherTax = Decimal.Round(itemPriceDTO.OtherTax, 2);
            purchaseorderDTO.MRPQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.MRP) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);


            purchaseorderDTO.BasicpriceQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Basicprice) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.BPAD1Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPAD1) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.DiscountvalueINRQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.DiscountvalueINR) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.BPADQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPAD) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.FreightQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Freight) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.BPADEDFQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPADEDF) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.subtotalQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Subtotal) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.OtherTax1Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.OtherTax1) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);

            purchaseorderDTO.SGSTQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.SGST) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.CGSTQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.CGST) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.IGSTQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.IGST) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.UGSTQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.UGST) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);


            purchaseorderDTO.SGSTValueQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.SGSTValue) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.CGSTValueQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.CGSTValue) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.IGSTValueQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.IGSTValue) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            purchaseorderDTO.UGSTValueQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.UGSTValue) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);

            purchaseorderDTO.Subtot2Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Subtot2) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);

            purchaseorderDTO.DLPQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.DLP) * (Convert.ToDecimal(txtQuantityKG.Text))), 0);
            txtItemPrice.Text = Decimal.Round(Convert.ToDecimal(purchaseorderDTO.DLPQty), 0).ToString();
            txtDLP.Text = Convert.ToDecimal(purchaseorderDTO.DLP).ToString();




        }
        catch (Exception)
        {

            throw;
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    
    {
        if (Session["Temp"] != null && txtDiscription.Text != "" && txtQuantityKG.Text != "" && txtQty.Text != "")
        {
            PurchaseOrderViewModel model = (PurchaseOrderViewModel)Session["Temp"];
            int ItemNo = Convert.ToInt32(Session["SAPItemNo"].ToString());
            //var obj = model.PurchaseOrderNew.SingleOrDefault(PurchaseOrder => PurchaseOrder.SAPItemNo == ItemNo);
            var obj = model.PurchaseOrderNew.SingleOrDefault(m => m.SAPItemNo == ItemNo);
            obj.IsAddedToCart = true;
            BindItemGrid(model);
            ManageCartTotal(model, "ADD");
            if (Session["Temp"].ToString() != null && rptMyCart.Items.Count > 0)
            {
                btnSubmit.Visible = true;
                ddlFreeofCharge.SelectedIndex = -1;
                ddlFreeofCharge.Enabled = true;
                ddlPOtype1.Enabled = false;
                ddlFactory.Enabled = false;
                // ddlIsForm.Enabled = false;
                ddlSendToSAP.Enabled = false;
                panelFailiure.Visible = false;
                panelSuccess.Visible = false;
                ddlPriceTYpe.Enabled = false;
            }
            else
            {
                btnSubmit.Visible = false;
                ddlPOtype1.Enabled = true;
                ddlFactory.Enabled = true;
                //ddlIsForm.Enabled = true;
                ddlSendToSAP.Enabled = true;
                panelFailiure.Visible = false;
                panelSuccess.Visible = false;
                ddlPriceTYpe.Enabled = true;
            }
            txtDLP.Enabled = false;
            Session.Remove("SAPItemNo");
            UpdatePanel1.Update();
            UpdatePanel2.Update();
            Reset();
        }

        else
        {
            panelFailiure.Visible = false;
            panelSuccess.Visible = false;
            if (txtDiscription.Text == "")
            {
                uscMsgBox1.AddMessage("Please Select Item", uscMsgBox.enmMessageType.Attention);
                //DisplayMeassges("Please Select Item", "FailuerMessage", "SamePage");
            }
            else if (txtQuantityKG.Text == "")
            {
                uscMsgBox1.AddMessage("Please Enter Quantity", uscMsgBox.enmMessageType.Attention);
                //DisplayMeassges("Please Enter Quantity", "FailuerMessage", "SamePage");
            }

            else
            {
                uscMsgBox1.AddMessage("No Item Selected", uscMsgBox.enmMessageType.Attention);
                //DisplayMeassges(" No Item Selected", "FailuerMessage", "SamePage");
            }
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select Item First')", true);
        }
    }

    private void BindItemGrid(PurchaseOrderViewModel model)
    {
        //gvItems.DataSource = model.PurchaseOrderNew;
        //gvItems.DataBind();
        rptMyCart.DataSource = model.PurchaseOrderNew;
        rptMyCart.DataBind();

    }

    private void ManageCartTotal(PurchaseOrderViewModel model, string mode)
    {
        foreach (RepeaterItem item in rptMyCart.Items)
        {
            if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
            {
                Label lbllblDLP = (Label)item.FindControl("lbllblDLP");
                Label lblBQTY = (Label)item.FindControl("lblBQTY");
                Label lblItemPrice = (Label)item.FindControl("lblItemPrice");

                Label lblIsActive = (Label)item.FindControl("IsActive");
                if (lblIsActive.Text == "False")
                {
                    lbllblDLP.Text = "0";
                    lblBQTY.Text = "0";
                    lblItemPrice.Text = "0";
                }
            }
        }
        if (Request.QueryString["PONumber"] != null && Request.QueryString["CommandType"] == "View")
        {
            decimal total = 0;
            decimal MRPTotal = 0;
            decimal Quantity = 0;
            // decimal tottaxAmt = 0;
            Label txtSumItems = (Label)rptMyCart.Controls[rptMyCart.Controls.Count - 1].Controls[0].FindControl("txtSumItems");
            Label lblTotQty = (Label)rptMyCart.Controls[rptMyCart.Controls.Count - 1].Controls[0].FindControl("lblTotQty");

            txtSumItems.Text = "0";
            lblTotQty.Text = "0";


            //foreach (RepeaterItem item in rptMyCart.Items)
            //{
            //    if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
            //    {
            //        Label lbllblDLP = (Label)(rptMyCart.Items[0].FindControl("lbllblDLP"));
            //        Label lblBQTY = (Label)(rptMyCart.Items[0].FindControl("lblBQTY"));
            //        Label lblItemPrice = (Label)(rptMyCart.Items[0].FindControl("lblItemPrice"));

            //        Label lblIsActive = (Label)(rptMyCart.Items[0].FindControl("IsActive"));
            //        if (lblIsActive.Text == "False")
            //        {
            //            lbllblDLP.Text = "0";
            //            lblBQTY.Text = "0";
            //            lblItemPrice.Text = "0";
            //        }
            //    }
            //}

            foreach (var item in model.PurchaseOrderNew)
            {
                LinkButton lnkEdit = (LinkButton)(rptMyCart.Items[0].FindControl("lnkEdit"));
                LinkButton lnkDelete = (LinkButton)(rptMyCart.Items[0].FindControl("lnkDelete"));
                Label lblIsActive = (Label)(rptMyCart.Items[0].FindControl("IsActive"));

                lnkEdit.Visible = false;
                lnkDelete.Visible = false;

                decimal ItemPrice = Convert.ToDecimal(item.DLPQty);
                decimal MRP = Convert.ToDecimal(item.MRP);
                decimal Qty = Convert.ToDecimal(item.Quantity);




                string a = lblIsActive.Text;
                if (item.IsActive != false)
                {
                    if (txtSumItems.Text != "" && item.IsActive != false)
                    {
                        if (mode == "ADD")
                        {
                            total = (Convert.ToDecimal(ItemPrice)) + (Convert.ToDecimal(txtSumItems.Text));
                            txtSumItems.Text = total.ToString("#,##0.##");
                        }
                        else
                        {
                            total = (Convert.ToDecimal(ItemPrice)) - (Convert.ToDecimal(txtSumItems.Text));
                            txtSumItems.Text = total.ToString("#,##0.##");
                        }
                    }
                    else
                    {
                        txtSumItems.Text = decimal.Round(ItemPrice, 2).ToString("#,##0.##");

                    }

                }
                else
                {


                }
                if (item.IsActive != false)
                {

                    if (lblTotQty.Text != "" && item.IsActive != false)
                    {
                        if (mode == "ADD")
                        {
                            Quantity = (Convert.ToDecimal(Qty)) + (Convert.ToDecimal(lblTotQty.Text));
                            lblTotQty.Text = Quantity.ToString();
                        }
                        else
                        {
                            Quantity = (Convert.ToDecimal(Qty)) - (Convert.ToDecimal(lblTotQty.Text));
                            lblTotQty.Text = Quantity.ToString();
                        }
                    }

                    else
                    {
                        lblTotQty.Text = Convert.ToString(Qty);

                    }

                }




            }
        }
        else
        {
            decimal total = 0;
            decimal MRPTotal = 0;
            decimal Quantity = 0;
            // decimal tottaxAmt = 0;
            Label txtSumItems = (Label)rptMyCart.Controls[rptMyCart.Controls.Count - 1].Controls[0].FindControl("txtSumItems");
            Label lblTotQty = (Label)rptMyCart.Controls[rptMyCart.Controls.Count - 1].Controls[0].FindControl("lblTotQty");
            txtSumItems.Text = "0";
            lblTotQty.Text = "0";
            foreach (var item in model.PurchaseOrderNew)
            {
                decimal ItemPrice = Convert.ToDecimal(item.DLPQty);
                decimal MRP = Convert.ToDecimal(item.MRP);
                decimal Qty = Convert.ToDecimal(item.Quantity);
                Label lblIsActive = (Label)(rptMyCart.Items[0].FindControl("IsActive"));


                // Label lblIsActive = (Label)rptMyCart.Controls[rptMyCart.Controls.Count - 1].Controls[0].FindControl("IsActive");
                string a = lblIsActive.Text;
                if (item.IsActive != false)
                {
                    if (txtSumItems.Text != "")
                    {
                        if (mode == "ADD")
                        {
                            total = (Convert.ToDecimal(ItemPrice)) + (Convert.ToDecimal(txtSumItems.Text));
                            txtSumItems.Text = total.ToString("#,##0.##");
                        }
                        else
                        {
                            total = (Convert.ToDecimal(ItemPrice)) - (Convert.ToDecimal(txtSumItems.Text));
                            txtSumItems.Text = total.ToString("#,##0.##");
                        }
                    }
                    else
                    {
                        txtSumItems.Text = decimal.Round(ItemPrice, 2).ToString("#,##0.##");

                    }

                }
                else
                {


                }
                if (item.IsActive != false)
                {
                    if (lblTotQty.Text != "")
                    {
                        if (mode == "ADD")
                        {
                            Quantity = (Convert.ToDecimal(Qty)) + (Convert.ToDecimal(lblTotQty.Text));
                            lblTotQty.Text = Quantity.ToString();
                        }
                        else
                        {
                            Quantity = (Convert.ToDecimal(Qty)) - (Convert.ToDecimal(lblTotQty.Text));
                            lblTotQty.Text = Quantity.ToString();
                        }
                    }

                    else
                    {
                        lblTotQty.Text = Convert.ToString(Qty);

                    }
                }




            }
        }
    }

    private void Reset()
    {
        hdnItemId.Value = "-1";
        txtItemPrice.Text = "";
        txtSearchProd.Text = "";
        txtDiscription.Text = "";
        Session.Remove("ModelID");
        txtQty.Text = "";
        txtQuantityKG.Text = "";
        ddlUOM.SelectedIndex = 0;
        txtDLP.Text = "";
        txtDLP.Enabled = true;
        txtItemPrice.Enabled = true;
        txtDiscription.Enabled = true;
        Session.Remove("SAPItemNo");
    }

    private void cleartext()
    {
        txtPODelvDate.Text = "";
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        panelFailiure.Visible = false;
        panelSuccess.Visible = false;
        // Purchase Header Details
        if (btnSubmit.Text == "Submit" && Session["Temp"] != null && rptMyCart.Items.Count > 0)
        {
            Label txtSumItems = (Label)rptMyCart.Controls[rptMyCart.Controls.Count - 1].Controls[0].FindControl("txtSumItems");
            purchaseorderDTO.POID = hdnPurchaseOrderId.Value;
            purchaseorderDTO.POTypeID = ddlPOtype1.SelectedValue;
            purchaseorderDTO.UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            purchaseorderDTO.POStatusID = ddlPOStatus1.SelectedValue.ToString();
            purchaseorderDTO.TotalPrice = txtSumItems.Text.Replace(",", "");
            if (Session["VendorID"] != null)
            {
                purchaseorderDTO.VendorID = Session["VendorID"].ToString();
            }
            else
            {
                purchaseorderDTO.VendorID = "";
            }
            purchaseorderDTO.POCuurentDate = txtPOCreation.Text;
            purchaseorderDTO.PaymentTermID = txtPaymentterms.Text;
            purchaseorderDTO.incotermID = ddlincoterm.SelectedValue;
            purchaseorderDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
            purchaseorderDTO.factoryStateId = Convert.ToInt32(ddlFactory.SelectedValue);
            if (ddlPriceCustList.SelectedIndex > 0 && ddlPriceCustList.Enabled == true)
            {
                purchaseorderDTO.ShiptoID = Convert.ToInt32(ddlPriceCustList.SelectedValue);
            }
            else
            {
                purchaseorderDTO.ShiptoID = 0;
            }
            purchaseorderDTO.PODownloadStatusId = Convert.ToInt32(Session["PODownloadStatusId"]);
            purchaseorderDTO.DeliveryDate = txtPODelvDate.Text;
            if (Session["POStatusId"] != null && ddlSendToSAP.Enabled == false)
            {
                if (ddlSendToSAP.SelectedValue != "1")
                {
                    purchaseorderDTO.POStatusID = "1";
                }
                else
                {
                    purchaseorderDTO.POStatusID = "2";
                }
            }

            else if (ddlSendToSAP.Enabled == true && ddlSendToSAP.Visible == true)
            {
                if (ddlSendToSAP.SelectedValue != "1")
                {
                    purchaseorderDTO.POStatusID = "1";
                }
                else if (ddlSendToSAP.SelectedIndex > 0)
                {
                    purchaseorderDTO.POStatusID = "2";
                }
                //   purchaseorderDTO.POStatusID = Session["POStatusID"].ToString();
            }
            else
            {
                purchaseorderDTO.POStatusID = Session["POStatusID"].ToString();
            }

            //if (ddlIsForm.SelectedValue == "1")
            //{
            //    purchaseorderDTO.IsCForm = true;
            //}
            //else
            //{
            //    purchaseorderDTO.IsCForm = false;
            //}

            DataSet result = PurchaseOrder.InsertPurchaseOrderHDR(purchaseorderDTO);
            if (result != null)
            {
                Session["PONumber"] = result.Tables[0].Rows[0]["POID"].ToString();
                purchaseorderDTO.PurchaseOrderNumber = result.Tables[0].Rows[0]["PONumber"].ToString();
            }


            if (Session["Temp"] != null)
            {
                PurchaseOrderViewModel model = (PurchaseOrderViewModel)Session["Temp"];
                DataSet resultDTL1 = new DataSet();
                foreach (var item in model.PurchaseOrderNew)
                {
                    //function to call data access (item)
                    purchaseorderDTO.SAPItemNo = item.SAPItemNo;
                    purchaseorderDTO.POID = Session["PONumber"].ToString();
                    purchaseorderDTO.ModelID = item.ModelID;
                    purchaseorderDTO.UOMID = item.UOMID;
                    purchaseorderDTO.RevisionNumber = txtrevNumber.Text;
                    purchaseorderDTO.POStatusID = ddlPOStatus1.SelectedValue;
                    purchaseorderDTO.Qty = Convert.ToDecimal(item.Quantity).ToString();
                    purchaseorderDTO.POItemID = Convert.ToString(item.POItemID);
                    purchaseorderDTO.POItemPriceID = Convert.ToString(item.POItemPriceID);
                    purchaseorderDTO.POItemStatusId = item.POItemStatusId;
                    purchaseorderDTO.POItemDownloadStatusId = item.POItemDownloadStatusId;
                    purchaseorderDTO.ItemDeliveryDate = txtPODelvDate.Text;
                    purchaseorderDTO.FreeOfCharge = item.FreeOfCharge;
                    purchaseorderDTO.IsActive = item.IsActive;
                    purchaseorderDTO.ReasonOfRejection = item.ReasonOfRejection;

                    DataSet resultDTL = PurchaseOrder.InsertPurchaseOrderDTL(purchaseorderDTO);
                    if (resultDTL != null)
                    {
                        item.POItemID = resultDTL.Tables[0].Rows[0]["POItemID"].ToString();
                        purchaseorderDTO.POItemID = item.POItemID;
                    }

                    purchaseorderDTO.MRP = item.MRP;
                    purchaseorderDTO.MRPQty = item.MRPQty; //Convert.ToDecimal(dtPOItemsPrice.Rows[l]["MRPQty"]);
                    purchaseorderDTO.AbatementPercent = item.AbatementPercent; //Convert.ToDecimal(dtPOItemsPrice.Rows[l]["AbatementPercent"]);
                    purchaseorderDTO.AbateValue = Convert.ToDecimal(item.AbateValue);//Convert.ToDecimal(dtPOItemsPrice.Rows[l]["AbateValue"]);
                    purchaseorderDTO.AbateValueQty = Convert.ToDecimal(item.AbateValueQty); //Convert.ToDecimal(dtPOItemsPrice.Rows[l]["AbateValueQty"]);
                    purchaseorderDTO.AbatementMRP = Convert.ToDecimal(item.AbatementMRP);
                    purchaseorderDTO.AbatementMRPQty = Convert.ToDecimal(item.AbatementMRPQty);
                    purchaseorderDTO.Basicprice = Convert.ToDecimal(item.Basicprice);
                    purchaseorderDTO.BasicpriceQty = Convert.ToDecimal(item.BasicpriceQty);
                    purchaseorderDTO.DiscountValuePercent = Convert.ToDecimal(item.DiscountValuePercent);
                    purchaseorderDTO.BPAD1 = Convert.ToDecimal(item.BPAD1);
                    purchaseorderDTO.BPAD1Qty = Convert.ToDecimal(item.BPAD1Qty);
                    purchaseorderDTO.DiscountvalueINR = Convert.ToDecimal(item.DiscountvalueINR);
                    purchaseorderDTO.DiscountvalueINRQty = Convert.ToDecimal(item.DiscountvalueINRQty);
                    purchaseorderDTO.ExciseDuty = Convert.ToDecimal(item.ExciseDuty);
                    purchaseorderDTO.ExciseDuty1 = Convert.ToDecimal(item.ExciseDuty1);
                    purchaseorderDTO.ExciseDuty1Qty = Convert.ToDecimal(item.ExciseDuty1Qty);
                    purchaseorderDTO.BPAD = Convert.ToDecimal(item.BPAD);
                    purchaseorderDTO.BPADQty = Convert.ToDecimal(item.BPADQty);
                    purchaseorderDTO.Freight = Convert.ToDecimal(item.Freight);
                    purchaseorderDTO.FreightQty = Convert.ToDecimal(item.FreightQty);
                    purchaseorderDTO.BPADEDF = Convert.ToDecimal(item.BPADEDF);
                    purchaseorderDTO.BPADEDFQty = Convert.ToDecimal(item.BPADEDFQty);
                    purchaseorderDTO.LocalVat = Convert.ToDecimal(item.LocalVat);
                    purchaseorderDTO.vat = Convert.ToDecimal(item.vat);
                    purchaseorderDTO.vatQty = Convert.ToDecimal(item.vatQty);
                    purchaseorderDTO.Subtotal = Convert.ToDecimal(item.Subtotal);
                    purchaseorderDTO.SubtotalQty = Convert.ToDecimal(item.SubtotalQty);
                    purchaseorderDTO.OtherTax = Convert.ToDecimal(item.OtherTax);
                    purchaseorderDTO.OtherTax1 = Convert.ToDecimal(item.OtherTax1);
                    purchaseorderDTO.OtherTax1Qty = Convert.ToDecimal(item.OtherTax1Qty);
                    purchaseorderDTO.E1Commission = Convert.ToDecimal(item.E1Commission);
                    purchaseorderDTO.E1CommissionPer = Convert.ToDecimal(item.E1CommissionPer);
                    purchaseorderDTO.E1CommissionPerQty = Convert.ToDecimal(item.E1CommissionPerQty);
                    purchaseorderDTO.Subtot2 = Convert.ToDecimal(item.Subtot2);
                    purchaseorderDTO.Subtot2Qty = Convert.ToDecimal(item.DLPQty);
                    purchaseorderDTO.CSTPerc = Convert.ToDecimal(item.CSTPerc);
                    purchaseorderDTO.CST = Convert.ToDecimal(item.CST);
                    purchaseorderDTO.CSTPercQty = Convert.ToDecimal(item.CSTPercQty);
                    purchaseorderDTO.DLP = Convert.ToDecimal(item.DLP);
                    purchaseorderDTO.E1Commission = Convert.ToDecimal(item.E1Commission);
                    purchaseorderDTO.E1CommissionPer = Convert.ToDecimal(item.E1CommissionPer);
                    purchaseorderDTO.E1CommissionPerQty = Convert.ToDecimal(item.E1CommissionPerQty);
                    purchaseorderDTO.PONumber = Session["PONumber"].ToString();
                    purchaseorderDTO.ModelID = item.ModelID;

                    purchaseorderDTO.CGST = item.CGST;
                    purchaseorderDTO.SGST = item.SGST;
                    purchaseorderDTO.IGST = item.IGST;
                    purchaseorderDTO.UGST = item.UGST;

                    purchaseorderDTO.CGSTQty = item.CGSTQty;
                    purchaseorderDTO.SGSTQty = item.SGSTQty;
                    purchaseorderDTO.IGSTQty = item.IGSTQty;
                    purchaseorderDTO.UGSTQty = item.UGSTQty;

                    purchaseorderDTO.CGSTValue = item.CGSTValue;
                    purchaseorderDTO.SGSTValue = item.SGSTValue;
                    purchaseorderDTO.IGSTValue = item.IGSTValue;
                    purchaseorderDTO.UGSTValue = item.UGSTValue;

                    purchaseorderDTO.CGSTValueQty = item.CGSTValueQty;
                    purchaseorderDTO.SGSTValueQty = item.SGSTValueQty;
                    purchaseorderDTO.IGSTValueQty = item.IGSTValueQty;


                    resultDTL1 = PurchaseOrder.InsertPurchaseOrderPriceDTL(purchaseorderDTO);

                }
                if (resultDTL1 != null)
                {
                    uscMsgBox1.AddMessage1("Purchase Order No " + purchaseorderDTO.PurchaseOrderNumber + " Saved  Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                    //DisplayMeassges("Purchase Order No " + purchaseorderDTO.PurchaseOrderNumber + " Saved  Successfully", "SuccessMessage", "NewPage");
                    rptMyCart.DataSource = null;
                    rptMyCart.DataBind();
                    txtPODelvDate.Text = "";
                    //  Response.Redirect("PurchaseOrderList.aspx");
                }
                btnSubmit.Visible = false;
                ddlPOtype1.Enabled = true;
                ddlFactory.Enabled = true;
                //ddlIsForm.Enabled = true;
                txtPODelvDate.Enabled = true;
                ddlPOtype1.Enabled = true;
                ddlincoterm.Enabled = true;


                cleartext();
                Session.Remove("Temp");
                Session.Remove("PONumber");
                Session.Remove("POStatusId");
                UpdatePanel4.Update();
            }
        }

        else
        {
            panelFailiure.Visible = false;
            panelSuccess.Visible = false;
            //if (Convert.ToDateTime(txtPODelvDate.Text) < Convert.ToDateTime(DateTime.Now.ToShortDateString()))
            //{
            //    DisplayMeassges("Please Select Delivery Date Greater than or Equal to Todays Date", "FailuerMessage", "SamePage");
            //}
        }

    }

    public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
    {
        if (e.Answer == uscMsgBox.enmAnswer.OK)
        {
            Response.Redirect("PurchaseOrderList.aspx");
        }
        else
        {
            Response.Redirect("POForMFPL.aspx");
        }
    }

    protected void lnkDelete_Click(object sender, EventArgs e)
    {

    }

    private void InlineItemRemove(int ItemNo)
    {
        sessionModel = (PurchaseOrderViewModel)Session["Temp"];
        var obj = sessionModel.PurchaseOrderNew.SingleOrDefault(m => m.SAPItemNo == ItemNo);
        if (obj.AddedFromUI == true)
        {
            sessionModel.PurchaseOrderNew.Remove(obj);
        }
        else
        {
            obj.IsActive = false;

            int i = DeleteItemFromPurchaseOrder(obj.POID, obj.POItemID, obj.POItemPriceID);
            if (i > 0)
            {

            }
        }
        if (sessionModel.PurchaseOrderNew.Count == 0)
        {
            Session.Remove("Temp");
        }
        rptMyCart.DataSource = sessionModel.PurchaseOrderNew;
        rptMyCart.DataBind();
        ManageCartTotal(sessionModel, "REMOVE");
    }

    private int DeleteItemFromPurchaseOrder(string POID, string POItemID, string POItemPriceId)
    {
        int i = 0;
        i = PODA.DeleteItemFromPurchaseOrder(POID, POItemID, POItemPriceId);
        return i;
        //throw new NotImplementedException();

    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        var itemCode = txtSearchProd.Text.ToUpper().Trim();
        int itemNo = 0;
        if (Session["SAPItemNo"] != null)
        {
            itemNo = Convert.ToInt32(Session["SAPItemNo"].ToString());

        }
        if (Session["Temp"] != null)
        {
            sessionModel = (PurchaseOrderViewModel)Session["Temp"];

            var obj = sessionModel.PurchaseOrderNew.SingleOrDefault(model => model.SAPItemNo == itemNo);
        }
        RemoveValuseFromControl(itemNo);
        if (sessionModel == null && sessionModel.PurchaseOrderNew.Count == 0)
        {
            Session.Remove("Temp");
        }
        txtDiscription.Focus();
        UpdatePanel3.Update();

        // upSOItems.Update();
    }

    private void RemoveValuseFromControl(int itemCode)
    {
        if (Session["Temp"] != null)
        {
            sessionModel = (PurchaseOrderViewModel)Session["Temp"];
            var obj = sessionModel.PurchaseOrderNew.SingleOrDefault(model => model.SAPItemNo == itemCode);
            if (obj.IsAddedToCart == false)
            {
                sessionModel.PurchaseOrderNew.Remove(obj);
            }
            rptMyCart.DataSource = sessionModel.PurchaseOrderNew;
            rptMyCart.DataBind();
            ManageCartTotal(sessionModel, "REMOVE");
        }
        Reset();
    }

    protected void lnkInlineEdit_Click(object sender, EventArgs e)
    {


    }

    protected void lnkViewItemPrice_Click(object sender, EventArgs e)
    {

    }

    private void InLineItemEdit(int id)
    {
        sessionModel = (PurchaseOrderViewModel)Session["Temp"];
        var obj = sessionModel.PurchaseOrderNew.SingleOrDefault(m => m.SAPItemNo == id);
        hdnItemId.Value = obj.ModelID;

        Session["ModelID"] = obj.ModelID;

        Session["SAPItemNo"] = obj.SAPItemNo;

        txtSearchProd.Text = obj.ItemCode;
        txtDiscription.Text = obj.Description;
        txtDiscription.Enabled = false;
        txtQty.Text = obj.BaseUOMKG.ToString();
        txtQuantityKG.Text = obj.BaseUOMKG.ToString();
        obj.Quantity = Convert.ToDecimal(obj.BaseUOMKG);
        txtDLP.Text = obj.DLP.ToString();
        obj.ItemPrice = Convert.ToString(obj.DLPQty);

        try
        {
            if (obj.FreeOfCharge == false)
                ddlFreeofCharge.SelectedValue = "0";
            else
                ddlFreeofCharge.SelectedValue = "1";
        }
        catch
        {
        }


        obj.PODownloadStatusId = 30;
        txtItemPrice.Text = obj.ItemPrice;
        ddlUOM.SelectedValue = obj.UOMID;
        ddlAltUOM.SelectedValue = obj.UOMID;

        if (obj.AddedFromUI == true)
        {
            Session["PODownloadStatusId"] = "10";
            obj.POItemDownloadStatusId = 10;

        }
        else
        {
            Session["PODownloadStatusId"] = "30";
            obj.POItemDownloadStatusId = 30;

        }
        if (ddlSendToSAP.SelectedValue == "1" && obj.AddedFromUI == false)
        {
            divReason.Visible = true;
        }
        else
        {
            divReason.Visible = false;
        }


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
        dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);

        if (Common.IsValidDataSet(dsDetails))
        {
            ddlAltUOM.DataSource = null;
            ddlAltUOM.DataBind();
            ddlAltUOM.DataSource = dsDetails.Tables[1];
            ddlAltUOM.DataValueField = "UOMID";
            ddlAltUOM.DataTextField = "UOMName";
            ddlAltUOM.DataBind();

        }
        UpdatePanel3.Update();
    }

    protected void ddlPOtype1_SelectedIndexChanged(object sender, EventArgs e)
    {
        purchaseorderDTO.DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
        DataSet ds1 = new DataSet();
        //Commented For GST 
        //ddlPOtype1.SelectedItem.Text == "E1 Sale"
        if (ddlPOtype1.SelectedItem.Text == "3rd Party Supply")
        {

            ddlPriceCustList.Enabled = true;
            ds1 = PurchaseOrder.fillCustomer(purchaseorderDTO, "3rd Party Supply");

            ddlPriceCustList.DataSource = ds1.Tables[0];
            ddlPriceCustList.DataTextField = "CustomerName";
            ddlPriceCustList.DataValueField = "CustomerID";
            ddlPriceCustList.DataBind();
            ddlPriceCustList.SelectedIndex = -1;

        }
        else if (ddlPOtype1.SelectedItem.Text == "Primary Discount PO") //Primary Discount PO
        {
            ddlPriceCustList.Enabled = true;
            ds1 = PurchaseOrder.fillCustomer(purchaseorderDTO, "Primary Discount PO");

            ddlPriceCustList.DataSource = ds1.Tables[0];
            ddlPriceCustList.DataTextField = "CustomerName";
            ddlPriceCustList.DataValueField = "CustomerID";
            ddlPriceCustList.DataBind();
            ddlPriceCustList.SelectedIndex = -1;
        }
        else
        {
            ddlPriceCustList.Enabled = false;
            ddlPriceCustList.DataSource = null;
            ddlPriceCustList.DataBind();
            ddlPriceCustList.SelectedIndex = -1;
            ddlPriceCustList.Items.Clear();
        }
        UpdatePanel1.Update();
        UpdatePanel4.Update();
        UpdatePanel2.Update();
    }

    protected void btnItemDetails_Click1(object sender, EventArgs e)
    {

    }

    [WebMethod(EnableSession = true)]
    public static string DisplayItemPriceInformation(int id)
    {
        var model = (PurchaseOrderViewModel)HttpContext.Current.Session["Temp"];


        var obj = model.PurchaseOrderNew.SingleOrDefault(m => m.index == id);

        return ItemPriceExtensionMethod.ItemPriceHTML(obj);

    }

    protected void txtPODelvDate_TextChanged(object sender, EventArgs e)
    {
        //if (Convert.ToDateTime(txtPOCreation.Text) < Convert.ToDateTime(txtPODelvDate.Text))
        //{
        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Delivery Date Can not be Less than PO Date')", true);
        //    btnSubmit.Visible = false;
        //}

        //else
        //{
        //    btnSubmit.Visible = true;
        //}
        //UpdatePanel2.Update();
    }

    protected void gvItems_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    try
        //    {

        //        Label lblItemStatusID = (Label)e.Row.FindControl("lblPOItemStatusId");
        //        LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
        //        LinkButton lnkDelete = (LinkButton)e.Row.FindControl("lnkDelete");

        //        sessionModel = (PurchaseOrderViewModel)Session["Temp"];
        //        Label lblModelNo = (Label)e.Row.FindControl("lblModelNo");



        //        if (lblItemStatusID.Text == "1" || lblItemStatusID.Text == "2")
        //        {
        //            lnkEdit.Visible = true;
        //            lnkDelete.Visible = true;
        //        }
        //        else
        //        {
        //            lnkEdit.Visible = false;
        //            lnkDelete.Visible = false;
        //        }
        //        var obj = sessionModel.PurchaseOrderNew.FirstOrDefault(model => model.ItemCode.ToUpper().Trim() == lblModelNo.Text);
        //        if (obj.IsActive == false)
        //        {
        //            // ddlReason.Visible = false;
        //            lnkDelete.Visible = false;
        //        }

        //        else
        //        {
        //            // ddlReason.Visible = true;
        //            lnkDelete.Visible = true;
        //        }
        //        if (obj.AddedFromUI == true)
        //        {
        //            // ddlReason.Visible = false;
        //            lnkDelete.Visible = true;
        //        }
        //        else
        //        {
        //            // ddlReason.Visible = true;
        //            lnkDelete.Visible = false;
        //        }
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}
    }

    protected void ddlFreeofCharge_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetFOCPrice();
    }

    public void GetFOCPrice()
    {
        sessionModel = (PurchaseOrderViewModel)Session["Temp"];
        var obj = sessionModel.PurchaseOrderNew.FirstOrDefault(model => model.SAPItemNo == Convert.ToInt32(Session["SAPItemNo"].ToString()));
        if (ddlFreeofCharge.SelectedValue == "0")
        {
            obj.FreeOfCharge = false;
            txtQty.Text = "";
        }
        else
        {
            obj.FreeOfCharge = true;
            obj.Abatement = "0";
            obj.AbateValue = 0;
            obj.AbatementMRP = 0;
            obj.ExciseDuty1 = 0;
            obj.BPAD1 = 0;
            obj.BPAD = 0;
            obj.BPADEDF = 0;
            obj.vat = 0;
            obj.Subtotal = 0;
            obj.OtherTax1 = 0;
            obj.DLP = 0;
            obj.AbatementPercent = 0;
            // purchaseorderDTO.AbatementMRP = itemPriceDTO.AbatementMRP;
            obj.CSTPerc = 0;
            obj.CST = 0;
            obj.Freight = 0;
            obj.Qty = "0";
            obj.vat = 0;
            obj.DiscountvalueINR = 0;
            obj.DiscountValuePercent = 0;
            obj.ExciseDuty = 0;
            obj.ExciseDuty1 = 0;
            obj.LocalVat = 0;
            obj.OtherTax = 0;
            obj.MRPQty = 0;
            obj.AbateValueQty = 0;
            obj.AbatementMRPQty = 0;
            obj.BasicpriceQty = 0;
            obj.BPAD1Qty = 0;
            obj.DiscountvalueINRQty = 0;
            obj.ExciseDuty1Qty = 0;
            obj.BPADQty = 0;
            obj.FreightQty = 0;
            obj.BPADEDFQty = 0;
            obj.vatQty = 0;
            obj.SubtotalQty = 0;
            obj.OtherTax1Qty = 0;
            //  purchaseorderDTO.OtherTax1Qty = (Convert.ToDecimal(purchaseorderDTO.OtherTax1) * (Convert.ToDecimal(txtQty.Text)));
            obj.E1CommissionPerQty = 0;
            obj.Subtot2Qty = 0;
            obj.CSTPercQty = 0;
            obj.DLPQty = 0;
            obj.OtherTax1Qty = 0;
            obj.CGST = 0;
            obj.SGST = 0;
            obj.IGST = 0;
            obj.UGST = 0;

            obj.CGSTValue = 0;
            obj.SGSTValue = 0;
            obj.IGSTValue = 0;
            obj.UGSTValue = 0;

            obj.CGSTValueQty = 0;
            obj.SGSTValueQty = 0;
            obj.IGSTValueQty = 0;
            obj.UGSTValueQty = 0;

            obj.CGSTQty = 0;
            obj.SGSTQty = 0;
            obj.IGSTQty = 0;
            obj.UGSTQty = 0;
            txtItemPrice.Text = "0";
            txtDLP.Text = "0";


        }
    }

    protected void ddlReasonRejection_SelectedIndexChanged(object sender, EventArgs e)
    {
        //sessionModel = (PurchaseOrderViewModel)Session["Temp"];
        //var obj = sessionModel.PurchaseOrderNew.FirstOrDefault(model => model.ItemCode.ToUpper().Trim() == txtSearchProd.Text.ToUpper().Trim());
        int ItemNo = Convert.ToInt32(Session["SAPItemNo"].ToString());
        sessionModel = (PurchaseOrderViewModel)Session["Temp"];
        var obj = sessionModel.PurchaseOrderNew.SingleOrDefault(m => m.SAPItemNo == ItemNo);
        if (ddlReasonRejection.SelectedIndex > 0)
        {
            obj.IsActive = false;
            obj.ReasonOfRejection = Convert.ToInt32(ddlReasonRejection.SelectedValue.ToString());
        }
        else
        {
            obj.IsActive = true;
        }
    }

    protected void rpChild_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string command = e.CommandName;

        string itemId = e.CommandArgument.ToString();
        if (command == "Edit")
        {
            InLineItemEdit(Convert.ToInt32(itemId));
            //RaiseBubbleEvent(e.CommandSource, new EventArgs());
        }
        if (command == "Delete")
        {
            InlineItemRemove(Convert.ToInt32(itemId));
            //RaiseBubbleEvent(e.CommandSource, new EventArgs());
        }
    }

    protected void rptMyCart_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            try
            {


                Label lblItemStatusID = (Label)e.Item.FindControl("lblPOItemStatusId");
                LinkButton lnkEdit = (LinkButton)e.Item.FindControl("lnkEdit");
                LinkButton lnkDelete = (LinkButton)e.Item.FindControl("lnkDelete");
                Label lblSAPItemNo = (Label)e.Item.FindControl("lblSAPItemNo");
                sessionModel = (PurchaseOrderViewModel)Session["Temp"];
                Label lblModelNo = (Label)e.Item.FindControl("lblModelNo");
                // lnkEdit.Visible = false;
                lnkDelete.Visible = false;

                //if (lblItemStatusID.Text == "1" || lblItemStatusID.Text == "2")
                //{
                //    lnkEdit.Visible = true;
                //    lnkDelete.Visible = true;
                //}
                //else
                //{
                //    lnkEdit.Visible = false;
                //    lnkDelete.Visible = false;
                //}

                if (lblSAPItemNo.Text != "")
                {
                    int ItemNo = Convert.ToInt32(lblSAPItemNo.Text);
                    var obj = sessionModel.PurchaseOrderNew.SingleOrDefault(m => m.SAPItemNo == ItemNo);

                    //   var obj = sessionModel.PurchaseOrderNew.FirstOrDefault(model => model.ItemCode.ToUpper().Trim() == lblModelNo.Text.ToUpper());


                    if (obj.POStatusID == "1")
                    {
                        lnkDelete.Visible = true;
                    }


                    if (obj.IsActive != false)
                    {
                        // ddlReason.Visible = true;
                        lnkEdit.Visible = true;
                        // lnkDelete.Visible = true;
                    }
                    if (obj.AddedFromUI == true)
                    {

                        lnkDelete.Visible = true;
                    }

                    if (obj.IsActive == false)
                    {
                        // ddlReason.Visible = false;
                        lnkEdit.Visible = false;
                        lnkDelete.Visible = false;
                    }
                }
                if (Request.QueryString["PONumber"] != null && Request.QueryString["CommandType"] != null && Request.QueryString["CommandType"] == "View")
                {
                    LinkButton lnkEdit1 = (LinkButton)e.Item.FindControl("lnkEdit");
                    LinkButton lnkDelete1 = (LinkButton)e.Item.FindControl("lnkDelete");
                    lnkEdit1.Visible = false;
                    lnkDelete1.Visible = false;
                }

            }
            catch
            {
                throw;
            }
        }

    }

    protected void btnok_Click(object sender, EventArgs e)
    {
        if (Session["IsRedirect"].ToString() == "True")
        {
            // Session.RemoveAll();
            Response.Redirect("PurchaseOrderList.aspx");
        }


    }

    protected void imgHelp_Click(object sender, ImageClickEventArgs e)
    {
        Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "PurchaseOrderHelp.aspx"));
    }
}
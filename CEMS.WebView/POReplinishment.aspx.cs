using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CEMS.IPresenter;
using CEMS.DTO;
using CEMS.Presenter.Resolver;
using System.Configuration;
using CEMS.WebView.Model;
using CEMS.WebView.ExtensionMethod;
using System.Web.Services;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class POReplinishment : System.Web.UI.Page
    {
        PurchaseOrderViewModel sessionModel = new PurchaseOrderViewModel();
        DataTable dtItemPrice = new DataTable();
        // POReplinishmentDTO purchaseorderDTO = new POReplinishmentDTO();
        IPurchaseOrder PurchaseOrder = (new Resolver()).ResolverPurchaseOrderPresenter();
        //IPurchaseOrder PurchaseOrder = (new Resolver()).ResolverPurchaseOrderPresenter();
        IPoReplenishmentPresenter pOReplinishmentPresenter = (new Resolver()).ResolvePoReplinishment();
        POReplinishmentDataAccess poReplinishmentDataAccess = new POReplinishmentDataAccess();
        POReplinishmentDTO pOreplinishmentDTO = new POReplinishmentDTO();
        PurchaseOrderViewModel viewModel = new PurchaseOrderViewModel();
        static string VendorID;
        static string DealerID;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                GetDealerRelanishment();
                GetVendorDetails();
                FillPODetails();
                ddlFactory.SelectedValue = "13";
                Session["DealerStateID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
                txtPOCreation.Text = DateTime.Now.ToString("dd MMM yyyy");
            }
        }



        private void ManageSession(POReplinishmentDTO pOreplinishmentDTO, string modelId, string ItemCode)
        {

            List<POReplinishmentDTO> list = new List<POReplinishmentDTO>();
            List<POReplinishmentDTO> listNew = new List<POReplinishmentDTO>();
            POReplinishmentDTO poDto = new POReplinishmentDTO();
            var itemId = Convert.ToInt32(hdnItemId.Value);
            var itemCode = ItemCode.ToUpper().Trim();
            try
            {

                if (Session["ReplishmentPO"] == null)
                {
                    sessionModel.POReplinishment = new List<POReplinishmentDTO>();

                    //value set
                    sessionModel.POReplinishment = new List<POReplinishmentDTO>();

                    POReplinishmentDTO obj = new POReplinishmentDTO();
                    //obj.Description = txtDiscription.Text;
                     obj.ItemCode = itemCode;
                    //obj.UOM = ddlUOM.SelectedItem.Text;
                    //obj.UOMID = ddlUOM.SelectedValue;
                    //obj.ItemPrice = Convert.ToString(pOreplinishmentDTO.DLPQty);
                    //obj.DLPG = Convert.ToDecimal(txtDLP.Text);
                    //obj.Quantity = Convert.ToInt32(txtQty.Text);
                    obj.ModelID = modelId;
                    obj.index = 0;


                    //popup item price
                    obj.PONumber = "0";
                    obj.POItemID = "0";
                    obj.MRP = pOreplinishmentDTO.MRP;
                    obj.MRPQty = pOreplinishmentDTO.MRPQty;
                    obj.AbatementPercent = pOreplinishmentDTO.AbatementPercent;
                    obj.AbateValue = pOreplinishmentDTO.AbateValue;
                    obj.AbateValueQty = pOreplinishmentDTO.AbateValueQty;
                    obj.AbatementMRP = pOreplinishmentDTO.AbatementMRP;
                    obj.AbatementMRPQty = pOreplinishmentDTO.AbatementMRPQty;
                    obj.Basicprice = pOreplinishmentDTO.Basicprice;
                    obj.BasicpriceQty = pOreplinishmentDTO.BasicpriceQty;
                    obj.DiscountValuePercent = pOreplinishmentDTO.DiscountValuePercent;
                    obj.BPAD1 = pOreplinishmentDTO.BPAD1;
                    obj.BPAD1Qty = pOreplinishmentDTO.BPAD1Qty;
                    obj.DiscountvalueINR = pOreplinishmentDTO.DiscountvalueINR;
                    obj.DiscountvalueINRQty = pOreplinishmentDTO.DiscountvalueINRQty;
                    obj.ExciseDuty = pOreplinishmentDTO.ExciseDuty;
                    obj.ExciseDuty1 = pOreplinishmentDTO.ExciseDuty1;
                    obj.ExciseDuty1Qty = pOreplinishmentDTO.ExciseDuty1Qty;
                    obj.BPAD = pOreplinishmentDTO.BPAD;
                    obj.BPADQty = pOreplinishmentDTO.BPADQty;
                    obj.Freight = pOreplinishmentDTO.Freight;
                    obj.FreightQty = pOreplinishmentDTO.FreightQty;
                    obj.BPADEDF = pOreplinishmentDTO.BPADEDF;
                    obj.BPADEDFQty = pOreplinishmentDTO.BPADEDFQty;
                    obj.LocalVat = pOreplinishmentDTO.LocalVat;
                    obj.vat = pOreplinishmentDTO.vat;
                    obj.vatQty = pOreplinishmentDTO.vatQty;
                    obj.Subtotal = pOreplinishmentDTO.Subtotal;
                    obj.SubtotalQty = pOreplinishmentDTO.SubtotalQty;
                    obj.OtherTax = pOreplinishmentDTO.OtherTax;
                    obj.OtherTax1 = pOreplinishmentDTO.OtherTax1;
                    obj.OtherTax1Qty = pOreplinishmentDTO.OtherTax1Qty;
                    obj.E1Commission = pOreplinishmentDTO.E1Commission;
                    obj.E1CommissionPer = pOreplinishmentDTO.E1CommissionPer;
                    obj.E1CommissionPerQty = pOreplinishmentDTO.E1CommissionPerQty;
                    obj.Subtot2 = pOreplinishmentDTO.Subtot2;
                    //New Code Added for missing item price value
                    obj.Subtot2Qty = pOreplinishmentDTO.DLPQty;

                    obj.CSTPerc = pOreplinishmentDTO.CSTPerc;
                    obj.CST = pOreplinishmentDTO.CST;
                    obj.CSTPercQty = pOreplinishmentDTO.CSTPercQty;
                    obj.DLP = pOreplinishmentDTO.DLP;
                    obj.DLPQty = pOreplinishmentDTO.DLPQty;
                    obj.DealerID = pOreplinishmentDTO.DealerID;

                    //insert into session
                    listNew.Add(obj);
                    sessionModel.POReplinishment = list;
                    sessionModel.POReplinishment = listNew;
                    Session["ReplishmentPO"] = sessionModel;

                }
                else
                {
                    //cast
                    sessionModel = (PurchaseOrderViewModel)Session["ReplishmentPO"];
                    //value set    

                    if (IsItemExistInSession(sessionModel, itemId, itemCode))
                    {
                        //update the session values
                        var obj = sessionModel.POReplinishment.SingleOrDefault(model => model.ItemCode.ToUpper().Trim() == itemCode);

                        //obj.Description = txtDiscription.Text;
                        obj.ItemCode = itemCode;
                        //obj.UOM = ddlUOM.SelectedItem.Text;
                        //obj.UOMID = ddlUOM.SelectedValue;
                        //obj.ItemPrice = Convert.ToString(pOreplinishmentDTO.DLPQty);
                        //obj.DLPG = Convert.ToDecimal(txtDLP.Text);
                        //obj.Quantity = Convert.ToInt32(txtQty.Text);
                        obj.ModelID = modelId;

                        //item price 
                        if (obj.AddedFromUI == true)
                        {
                            obj.PONumber = "0";
                            obj.POItemID = "0";
                        }


                        obj.MRP = pOreplinishmentDTO.MRP;
                        obj.MRPQty = pOreplinishmentDTO.MRPQty;
                        obj.AbatementPercent = pOreplinishmentDTO.AbatementPercent;
                        obj.AbateValue = pOreplinishmentDTO.AbateValue;
                        obj.AbateValueQty = pOreplinishmentDTO.AbateValueQty;
                        obj.AbatementMRP = pOreplinishmentDTO.AbatementMRP;
                        obj.AbatementMRPQty = pOreplinishmentDTO.AbatementMRPQty;
                        obj.Basicprice = pOreplinishmentDTO.Basicprice;
                        obj.BasicpriceQty = pOreplinishmentDTO.BasicpriceQty;
                        obj.DiscountValuePercent = pOreplinishmentDTO.DiscountValuePercent;
                        obj.BPAD1 = pOreplinishmentDTO.BPAD1;
                        obj.BPAD1Qty = pOreplinishmentDTO.BPAD1Qty;
                        obj.DiscountvalueINR = pOreplinishmentDTO.DiscountvalueINR;
                        obj.DiscountvalueINRQty = pOreplinishmentDTO.DiscountvalueINRQty;
                        obj.ExciseDuty = pOreplinishmentDTO.ExciseDuty;
                        obj.ExciseDuty1 = pOreplinishmentDTO.ExciseDuty1;
                        obj.ExciseDuty1Qty = pOreplinishmentDTO.ExciseDuty1Qty;
                        obj.BPAD = pOreplinishmentDTO.BPAD;
                        obj.BPADQty = pOreplinishmentDTO.BPADQty;
                        obj.Freight = pOreplinishmentDTO.Freight;
                        obj.FreightQty = pOreplinishmentDTO.FreightQty;
                        obj.BPADEDF = pOreplinishmentDTO.BPADEDF;
                        obj.BPADEDFQty = pOreplinishmentDTO.BPADEDFQty;
                        obj.LocalVat = pOreplinishmentDTO.LocalVat;
                        obj.vat = pOreplinishmentDTO.vat;
                        obj.vatQty = pOreplinishmentDTO.vatQty;
                        obj.Subtotal = pOreplinishmentDTO.Subtotal;
                        obj.SubtotalQty = pOreplinishmentDTO.SubtotalQty;
                        obj.OtherTax = pOreplinishmentDTO.OtherTax;
                        obj.OtherTax1 = pOreplinishmentDTO.OtherTax1;
                        obj.OtherTax1Qty = pOreplinishmentDTO.OtherTax1Qty;
                        obj.E1Commission = pOreplinishmentDTO.E1Commission;
                        obj.E1CommissionPer = pOreplinishmentDTO.E1CommissionPer;
                        obj.E1CommissionPerQty = pOreplinishmentDTO.E1CommissionPerQty;
                        obj.Subtot2 = pOreplinishmentDTO.Subtot2;
                        obj.Subtot2Qty = pOreplinishmentDTO.DLPQty;
                        obj.CSTPerc = pOreplinishmentDTO.CSTPerc;
                        obj.CST = pOreplinishmentDTO.CST;
                        obj.CSTPercQty = pOreplinishmentDTO.CSTPercQty;
                        obj.DLP = pOreplinishmentDTO.DLP;
                        obj.DLPQty = pOreplinishmentDTO.DLPQty;
                        obj.DealerID =Convert.ToString(pOreplinishmentDTO.DealerID);
                    }
                    else
                    {
                        //add new object into session
                        POReplinishmentDTO obj = new POReplinishmentDTO();

                        //obj.Description = txtDiscription.Text;
                          obj.ItemCode = itemCode;
                        //obj.UOM = ddlUOM.SelectedItem.Text;
                        //obj.UOMID = ddlUOM.SelectedValue;
                        //obj.ItemPrice = Convert.ToString(pOreplinishmentDTO.DLPQty);
                        //obj.DLPG = Convert.ToDecimal(txtDLP.Text);
                        //obj.Quantity = Convert.ToInt32(txtQty.Text);
                        obj.ModelID = modelId;
                        obj.AddedFromUI = true;
                        //manage Id's

                        if (obj.AddedFromUI == true)
                        {
                            obj.PONumber = "0";
                            obj.POItemID = "0";
                        }

                        //item price 
                        obj.MRP = pOreplinishmentDTO.MRP;
                        obj.MRPQty = pOreplinishmentDTO.MRPQty;
                        obj.AbatementPercent = pOreplinishmentDTO.AbatementPercent;
                        obj.AbateValue = pOreplinishmentDTO.AbateValue;
                        obj.AbateValueQty = pOreplinishmentDTO.AbateValueQty;
                        obj.AbatementMRP = pOreplinishmentDTO.AbatementMRP;
                        obj.AbatementMRPQty = pOreplinishmentDTO.AbatementMRPQty;
                        obj.Basicprice = pOreplinishmentDTO.Basicprice;
                        obj.BasicpriceQty = pOreplinishmentDTO.BasicpriceQty;
                        obj.DiscountValuePercent = pOreplinishmentDTO.DiscountValuePercent;
                        obj.BPAD1 = pOreplinishmentDTO.BPAD1;
                        obj.BPAD1Qty = pOreplinishmentDTO.BPAD1Qty;
                        obj.DiscountvalueINR = pOreplinishmentDTO.DiscountvalueINR;
                        obj.DiscountvalueINRQty = pOreplinishmentDTO.DiscountvalueINRQty;
                        obj.ExciseDuty = pOreplinishmentDTO.ExciseDuty;
                        obj.ExciseDuty1 = pOreplinishmentDTO.ExciseDuty1;
                        obj.ExciseDuty1Qty = pOreplinishmentDTO.ExciseDuty1Qty;
                        obj.BPAD = pOreplinishmentDTO.BPAD;
                        obj.BPADQty = pOreplinishmentDTO.BPADQty;
                        obj.Freight = pOreplinishmentDTO.Freight;
                        obj.FreightQty = pOreplinishmentDTO.FreightQty;
                        obj.BPADEDF = pOreplinishmentDTO.BPADEDF;
                        obj.BPADEDFQty = pOreplinishmentDTO.BPADEDFQty;
                        obj.LocalVat = pOreplinishmentDTO.LocalVat;
                        obj.vat = pOreplinishmentDTO.vat;
                        obj.vatQty = pOreplinishmentDTO.vatQty;
                        obj.Subtotal = pOreplinishmentDTO.Subtotal;
                        obj.SubtotalQty = pOreplinishmentDTO.SubtotalQty;
                        obj.OtherTax = pOreplinishmentDTO.OtherTax;
                        obj.OtherTax1 = pOreplinishmentDTO.OtherTax1;
                        obj.OtherTax1Qty = pOreplinishmentDTO.OtherTax1Qty;
                        obj.E1Commission = pOreplinishmentDTO.E1Commission;
                        obj.E1CommissionPer = pOreplinishmentDTO.E1CommissionPer;
                        obj.E1CommissionPerQty = pOreplinishmentDTO.E1CommissionPerQty;
                        obj.Subtot2 = pOreplinishmentDTO.Subtot2;
                        obj.Subtot2Qty = pOreplinishmentDTO.DLPQty;
                        obj.CSTPerc = pOreplinishmentDTO.CSTPerc;
                        obj.CST = pOreplinishmentDTO.CST;
                        obj.CSTPercQty = pOreplinishmentDTO.CSTPercQty;
                        obj.DLP = pOreplinishmentDTO.DLP;
                        obj.DLPQty = pOreplinishmentDTO.DLPQty;
                        obj.DealerID = pOreplinishmentDTO.DealerID;


                        var cnt = sessionModel.POReplinishment.Count;
                        if (sessionModel.POReplinishment.Any(model => model.index == cnt))
                        {
                            obj.index = (sessionModel.POReplinishment.Count + 1);
                        }
                        else
                        {
                            obj.index = cnt;
                        }
                        sessionModel.POReplinishment.Add(obj);

                        Session["ReplishmentPO"] = sessionModel;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private bool IsItemExistInSession(PurchaseOrderViewModel model, int id, string itemCode)
        {
            return model.POReplinishment.Any(m => m.ItemCode.ToUpper().Trim() == itemCode);
        }

        private void FillPODetails()
        {
            DataSet dsDetails = new DataSet();

            //SqlParameter[] parameter = new SqlParameter[2];

            dsDetails = pOReplinishmentPresenter.FillPODetails();

            if (dsDetails.Tables[0].Rows.Count > 0)
            {
                ddlPOtype1.DataSource = dsDetails.Tables[0];
                ddlPOtype1.DataValueField = "PoTypeID";
                ddlPOtype1.DataTextField = "PoType";
                ddlPOtype1.DataBind();
                ddlPOtype1.SelectedValue = "1";
            }

            if (dsDetails.Tables[1].Rows.Count > 0)
            {
                ddlpoOrg1.DataSource = dsDetails.Tables[1];
                ddlpoOrg1.DataValueField = "PoOrgID";
                ddlpoOrg1.DataTextField = "POOrg";
                ddlpoOrg1.DataBind();
            }


            if (dsDetails.Tables[2].Rows.Count > 0)
            {
                ddlPOStatus1.DataSource = dsDetails.Tables[2];
                ddlPOStatus1.DataValueField = "PoStatusID";
                ddlPOStatus1.DataTextField = "POStatus";
                ddlPOStatus1.DataBind();
            }
            ddlPOStatus1.SelectedValue = "1";

        }
        public void GetVendorDetails()
        {
            DataSet dsDetails = pOReplinishmentPresenter.GetVendorDetails();
            if (dsDetails.Tables[0].Rows.Count > 0)
            {
                txtven.Text = dsDetails.Tables[0].Rows[0]["VendorName"].ToString();
                txtvencon.Text = dsDetails.Tables[0].Rows[0]["PhoneNo"].ToString();
                txtvenadd.Text = dsDetails.Tables[0].Rows[0]["Address1"].ToString();
                txtvenadd2.Text = dsDetails.Tables[0].Rows[0]["Address2"].ToString();

                ddlVenState.Text = dsDetails.Tables[0].Rows[0]["State"].ToString();
                ddlVenDistrict.Text = dsDetails.Tables[0].Rows[0]["DistrictName"].ToString();
                txtvenpincode.Text = dsDetails.Tables[0].Rows[0]["Pincode"].ToString();
                VendorID = dsDetails.Tables[0].Rows[0]["VendorID"].ToString();

            }

        }
        public void GetDealerRelanishment()
        {
            PurchaseOrderViewModel viewModel = new PurchaseOrderViewModel();
            viewModel.POReplinishment = poReplinishmentDataAccess.FillProductGrid1();
            Session["ReplishmentPO"] = viewModel;

            //if (dsDetails.Tables[0].Rows.Count > 0)
            //{
            gvItems.DataSource = viewModel.POReplinishment;
            gvItems.DataBind();
            gvItems.UseAccessibleHeader = true;
            gvItems.HeaderRow.TableSection = TableRowSection.TableHeader;
            // }
            //else
            //{
            //    gvItems.DataSource = null;
            //    gvItems.DataBind();
            //}
        }

        protected void gvItems_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblItemID = (Label)e.Row.FindControl("lblItemID");
                Label lblOpenPOQty = (Label)e.Row.FindControl("lblOpenPOQty");
                Label lblOpenOrderQty = (Label)e.Row.FindControl("lblOpenOrderQty");
                Label lblNetReq = (Label)e.Row.FindControl("lblNetReq");
                TextBox txtPOQty = (TextBox)e.Row.FindControl("txtPOQty");
                Label lblStock = (Label)e.Row.FindControl("lblStock");

                Label lblLeadTimeInWrk = (Label)e.Row.FindControl("lblLeadTimeInWrk");
                Label lblReOrderPoint = (Label)e.Row.FindControl("lblReOrderPoint");
                Label lblMinStock = (Label)e.Row.FindControl("lblMinStock");
                ;
                pOreplinishmentDTO.ItemId = lblItemID.Text;
                pOreplinishmentDTO.DealerID = DealerID;
                DataSet ds = pOReplinishmentPresenter.GetReplinishmentCalculation(pOreplinishmentDTO);
                int OpenPOQty = 0;
                int OpenOrderQty = 0;
                int NetReq = 0;
                int POQty = 0;
                int Stock1 = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow DrEditUser = ds.Tables[0].Rows[0];
                    if (DrEditUser["OpenPOQty"] == DBNull.Value || DrEditUser["OpenPOQty"].ToString() == "")
                    {
                        OpenPOQty = 0;
                        lblOpenPOQty.Text = Convert.ToInt32(OpenPOQty).ToString();
                    }
                    else
                    {
                        OpenPOQty = Convert.ToInt32(DrEditUser["OpenPOQty"]);
                        lblOpenPOQty.Text = Convert.ToInt32(OpenPOQty).ToString();
                    }
                    if (DrEditUser["OpenOrderQty"] == DBNull.Value || DrEditUser["OpenOrderQty"].ToString() == "")
                    {
                        OpenOrderQty = 0;
                        lblOpenOrderQty.Text = Convert.ToInt32(OpenOrderQty).ToString();
                    }
                    else
                    {
                        OpenOrderQty = Convert.ToInt32(DrEditUser["OpenOrderQty"]);
                        lblOpenOrderQty.Text = Convert.ToInt32(OpenOrderQty).ToString();
                    }

                    if (DrEditUser["Stock"] == DBNull.Value || DrEditUser["Stock"].ToString() == "")
                    {
                        Stock1 = 0;
                        lblStock.Text = Convert.ToInt32(Stock1).ToString();
                    }
                    else
                    {
                        Stock1 = Convert.ToInt32(DrEditUser["Stock"]);
                        lblStock.Text = Convert.ToInt32(Stock1).ToString();
                    }
                    NetReq = Convert.ToInt32(lblStock.Text) + Convert.ToInt32(lblOpenPOQty.Text) - Convert.ToInt32(lblOpenOrderQty.Text);
                    lblNetReq.Text = Convert.ToInt32(NetReq).ToString();
                    txtPOQty.Text = Convert.ToInt32(NetReq).ToString();


                }
                if (ds.Tables[1].Rows.Count > 0)
                {
                    DataRow DrEditUser = ds.Tables[1].Rows[0];
                    if (DrEditUser["LeadTimeInWrk"] == DBNull.Value || DrEditUser["LeadTimeInWrk"].ToString() == "")
                    {
                        lblLeadTimeInWrk.Text = "0";
                    }
                    else
                    {
                        lblLeadTimeInWrk.Text = DrEditUser["LeadTimeInWrk"].ToString();
                    }




                    if (DrEditUser["ReOrderPoint"] == DBNull.Value)
                    {
                        lblReOrderPoint.Text = "0";
                    }
                    else
                    {
                        lblReOrderPoint.Text = DrEditUser["ReOrderPoint"].ToString();

                        //lblOpenPOQty.Text = Convert.ToInt32(OpenPOQty).ToString();
                    }
                    if (DrEditUser["MinStock"] == DBNull.Value || DrEditUser["MinStock"].ToString() == "")
                    {
                        lblMinStock.Text = "0";
                    }
                    else
                    {
                        lblMinStock.Text = DrEditUser["MinStock"].ToString();


                    }


                    // lblOpenPOQty.Text = Convert.ToInt32(OpenOrderQty).ToString();




                }
                else
                {

                }

            }
        }

        protected void txtPOQty_TextChanged(object sender, EventArgs e)
        {
            TextBox ctrl = (TextBox)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            //lblItemID
            ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
            Label lblItemID = (Label)grdvw.FindControl("lblItemID");
            Label lblModelNo = (Label)grdvw.FindControl("lblItemNo");
            TextBox txtPOQty = (TextBox)grdvw.FindControl("txtPOQty");
            //hdnModelId.Value = lblItemID.Text;
            int FactoryStateID = Convert.ToInt32(ddlFactory.SelectedValue.ToString());
            string City = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerCity"];
            string PriceGroup = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["PriceGroup"];
            var modelId = lblItemID.Text;
            pOreplinishmentDTO.Qty = txtPOQty.Text;
            int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
            int customerId =0;
            try
            {
                if (ddlPOtype1.SelectedItem.Text == "MFPL Purchase")
                {
                    itemPriceDTO = PurchaseOrder.FindItemPrice(Convert.ToInt32(modelId), Convert.ToInt32(Session["DealerStateID"].ToString()), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, FactoryStateID, TransactionType.PurchaseOrder, customerId,  DealerID, ddlIsForm.SelectedValue.ToString());
                    SetPurchaseOrderDTO(itemPriceDTO);
                    ManageSession(pOreplinishmentDTO, modelId, lblModelNo.Text);
                }

                if (ddlPOtype1.SelectedItem.Text == "E1 Sale")
                {
                    itemPriceDTO = PurchaseOrder.FindItemPrice(Convert.ToInt32(modelId), Convert.ToInt32(Session["DealerStateID"].ToString()), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.E1Sales, FactoryStateID, TransactionType.PurchaseOrder,  customerId,  DealerID, ddlIsForm.SelectedValue.ToString());
                    SetPurchaseOrderDTO(itemPriceDTO);
                    ManageSession(pOreplinishmentDTO, modelId, lblModelNo.Text);
                }


            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SetPurchaseOrderDTO(ItemPriceDTO itemPriceDTO)
        {
            try
            {

                pOreplinishmentDTO.Abatement = itemPriceDTO.Abatement.ToString();
                pOreplinishmentDTO.AbateValue = itemPriceDTO.AbateValue;
                pOreplinishmentDTO.ExciseDuty1 = itemPriceDTO.ExciseDuty1;
                pOreplinishmentDTO.BPAD1 = itemPriceDTO.BPAD1;
                pOreplinishmentDTO.BPAD = itemPriceDTO.BPAD;
                pOreplinishmentDTO.BPADEDF = itemPriceDTO.BPADEDF;
                pOreplinishmentDTO.vat = itemPriceDTO.vat;
                pOreplinishmentDTO.Subtotal = itemPriceDTO.Subtotal;
                pOreplinishmentDTO.OtherTax1 = itemPriceDTO.OtherTax1;
                pOreplinishmentDTO.DLP = itemPriceDTO.DLP;
                pOreplinishmentDTO.MRP = itemPriceDTO.MRP;
                pOreplinishmentDTO.Basicprice = itemPriceDTO.Basicprice;
                pOreplinishmentDTO.AbateValue = itemPriceDTO.AbateValue;
                pOreplinishmentDTO.AbatementPercent = itemPriceDTO.AbatementPercent;
                pOreplinishmentDTO.AbatementMRP = itemPriceDTO.AbatementMRP;
                pOreplinishmentDTO.CSTPerc = itemPriceDTO.CSTPerc;
                pOreplinishmentDTO.CST = itemPriceDTO.CST;
                pOreplinishmentDTO.Freight = itemPriceDTO.Freight;
                //pOreplinishmentDTO.Qty = Convert.ToString(itemPriceDTO.Qty);
                pOreplinishmentDTO.vat = itemPriceDTO.vat;

                pOreplinishmentDTO.DLPQty = (Convert.ToDecimal(pOreplinishmentDTO.DLP) * (Convert.ToDecimal(pOreplinishmentDTO.Qty)));
                //txtItemPrice.Text = Convert.ToDecimal(pOreplinishmentDTO.DLPQty).ToString();
                //txtDLP.Text = Convert.ToDecimal(pOreplinishmentDTO.DLP).ToString();
            }
            catch (Exception)
            {

                throw;
            }
        }


        private void ManageCartTotal(PurchaseOrderViewModel model, string mode)
        {
            decimal total = 0;
            foreach (var item in model.PurchaseOrderNew)
            {
                decimal ItemPrice = Convert.ToDecimal(item.ItemPrice);
                TextBox txtSumItems = (TextBox)gvItems.FooterRow.FindControl("txtSumItems");


                if (txtSumItems.Text != "")
                {
                    if (mode == "ADD")
                    {
                        total = (Convert.ToDecimal(ItemPrice)) + (Convert.ToDecimal(txtSumItems.Text));
                        txtSumItems.Text = total.ToString();
                    }
                    else
                    {
                        total = (Convert.ToDecimal(ItemPrice)) - (Convert.ToDecimal(txtSumItems.Text));
                        txtSumItems.Text = total.ToString();
                    }
                }
                else
                {
                    txtSumItems.Text = Convert.ToString(decimal.Round(ItemPrice, 2));

                }

            }
        }

        [WebMethod(EnableSession = true)]
        public static string DisplayItemPriceInformation(int id)
        {
            var model = (PurchaseOrderViewModel)HttpContext.Current.Session["ReplishmentPO"];
            var obj = model.POReplinishment.SingleOrDefault(m => m.index == id);
            return ItemPriceExtensionMethod.POReplinishmentPriceHTML(obj);

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

        }
    }
}
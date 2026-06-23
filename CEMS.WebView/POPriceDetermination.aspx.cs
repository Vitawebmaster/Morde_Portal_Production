using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class POPriceDetermination : System.Web.UI.Page
    {
        POPriceDeterminationDataAccess PPDDA = new POPriceDeterminationDataAccess();

        PurchaseOrderDTO purchaseorderDTO = new PurchaseOrderDTO();

        POPriceDeterminationDTO PPDDTO = new POPriceDeterminationDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack)
            {
                FillStatus();
                GetDealerName();
               
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "PO Price Determination";
            }
        }

        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
               

            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            FilterValues();
        }

        private void FilterValues()
        {
            string WhereText = "";
            DataSet dsDetails = new DataSet();


            if (ddlDistributorName.SelectedIndex > 0)
            {

                WhereText += " and DealerMaster.DealerName = '" + ddlDistributorName.SelectedValue.ToString() + "'";

            }

            if (txtPoNo.Text != "")
            {

                WhereText += " and PurchaseOrder.PONumber ='" + txtPoNo.Text + "'";

            }

            if (txtdesc.Text != "")
            {

                WhereText += " and ItemMaster.itemid ='" + Session["PartNumber"].ToString() + "'";

            }
            if (ddlPOStatus1.SelectedIndex > 0)
            {

                WhereText += " and POStatusMaster.POStatusID = '" + ddlPOStatus1.SelectedValue.ToString() + "'";



            }

            string str = " select PurchaseOrderItem.POItemID,PurchaseOrder.PONumber,ItemMaster.Description, " +
                            " PurchaseOrderItem.Qty,DealerMaster.DealerName,SapItemNo,POStatusMaster.POStatus from PurchaseOrderItem " +
                            " left join PurchaseOrder on PurchaseOrderItem.POID = PurchaseOrder.POID " +
                            " left join ItemMaster on ItemMaster.ItemID = PurchaseOrderItem.ModelID " +
                            " left join POStatusMaster on POStatusMaster.POStatusID=PurchaseOrderItem.ItemStatusID " +
                            " left join DealerMaster on DealerMaster.DealerID = PurchaseOrder.DealerID where POStatusMaster.POStatusID in (1,2) " + WhereText;


            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);

            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvPOItemList.DataSource = dsDetails;
                gvPOItemList.DataBind();
            }
            else
            {
                gvPOItemList.DataSource = null;
                gvPOItemList.DataBind();

            }

        }

        protected void txtdesc_TextChanged(object sender, EventArgs e)
        {

            DataSet ds = new DataSet();
            string Cid = hfitemid.Value;

            ds = PPDDA.getitemdescription(Cid);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                Session["PartNumber"] = ds.Tables[0].Rows[0]["ItemID"].ToString();
                txtdesc.Text = ds.Tables[0].Rows[0]["Description"].ToString();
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

            parameter[2] = new SqlParameter("@itemno", "");

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProducts_samplerequest", parameter);
            List<string> Desc = new List<string>();
            string des, Cid;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();

                Cid = row["ItemID"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["ItemID"].ToString());
                Desc.Add(des);


            }

            return Desc;

        }

        private void FillStatus()
        {

            DataSet ds1 = new DataSet();
            ds1 = PPDDA.GetPoStatus();
            if (ds1.Tables[0].Rows.Count > 0 && ds1 != null)
            {
                ddlPOStatus1.DataSource = ds1;
                ddlPOStatus1.DataTextField = "POStatus";
                ddlPOStatus1.DataValueField = "POStatusID";
                ddlPOStatus1.DataBind();
            }
            else
            {
                ddlPOStatus1.DataSource = null;
                ddlPOStatus1.DataBind();
            }


        }

        private void GetDealerName()
        {
            Dealer_360DataAccess d360ds = new Dealer_360DataAccess();
            Dealer_360DTO d360DTO = new Dealer_360DTO();

            d360DTO.UserId = "";

            DataSet ds = d360ds.FillDealerName(d360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlDistributorName.DataSource = ds;
                    ddlDistributorName.DataTextField = "DealerName";
                    ddlDistributorName.DataValueField = "DealerID";
                    ddlDistributorName.DataBind();
                }
                else
                {
                    ddlDistributorName.DataSource = null;
                    ddlDistributorName.DataBind();
                }
            }
            catch
            {

            }


        }

        protected void btnChangePrice_Click(object sender, EventArgs e)
        {
            int CountItemChecked = 0, CountResult = 0;
            foreach (GridViewRow item in gvPOItemList.Rows)
            {

                ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
                DataSet ds = new DataSet();
                Label lblPOItemID = (Label)item.FindControl("lblPOItemID");
                CheckBox chboxGrid = (CheckBox)item.FindControl("chboxGrid");

                if (chboxGrid.Checked == true)
                {
                    CountItemChecked++;
                    ds = PPDDA.GetPOItemDetails(lblPOItemID.Text);
                    if (Common.IsValidDataSet(ds))
                    {
                        string FactoryStateID = "", customerId="";
                        string IsCForm = "";
                        string POID = ds.Tables[0].Rows[0]["POID"].ToString();
                        string POItemPriceID = ds.Tables[0].Rows[0]["POItemPriceID"].ToString();
                        string DStateID = ds.Tables[0].Rows[0]["RegionStateID"].ToString();
                        string City = ds.Tables[0].Rows[0]["DealerCity"].ToString();
                        if (ds.Tables[0].Rows[0]["CustomerID"].ToString() != "")
                        {
                            customerId = ds.Tables[0].Rows[0]["CustomerID"].ToString();
                        }
                        else
                        {
                            customerId = "0";
                        }
                        string PriceGroup = ds.Tables[0].Rows[0]["PriceGroup"].ToString();
                        string modelId = ds.Tables[0].Rows[0]["ModelID"].ToString();
                        string DealerID = ds.Tables[0].Rows[0]["DealerID"].ToString();
                        if(ds.Tables[0].Rows[0]["factoryStateId"].ToString()=="")
                        {
                             FactoryStateID = "13";
                        }
                        else
                        { 
                         FactoryStateID = ds.Tables[0].Rows[0]["factoryStateId"].ToString();
                        }
                        string POtyoe = ds.Tables[0].Rows[0]["POType"].ToString();
                        string FreeOfCharge = ds.Tables[0].Rows[0]["FreeOfCharge"].ToString();
                        string Quantity = ds.Tables[0].Rows[0]["Qty"].ToString();
                        if (ds.Tables[0].Rows[0]["IsCForm"].ToString() == "False" || ds.Tables[0].Rows[0]["IsCForm"].ToString() == "false")
                        {
                            IsCForm = ds.Tables[0].Rows[0]["IsCForm"].ToString();
                        }
                        else
                        {

                        }

                        //if (POtyoe == "E1 Sale")
                        //{
                        //    customerId = customerId;
                        //}
                        if (POtyoe == "MFPL Purchase" || POtyoe == "Primary Discount PO")
                        {
                            itemPriceDTO = PPDDA.FindItemPrice(Convert.ToInt32(modelId), Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.MFPLPurchase, Convert.ToInt32(FactoryStateID), TransactionType.PurchaseOrder, Convert.ToInt32(customerId), Convert.ToInt32(DealerID), IsCForm);
                            int Result = SetPurchaseOrderDTO(itemPriceDTO, Quantity, lblPOItemID.Text, POItemPriceID, POID);
                            if (Result > 0)
                            {
                                CountResult++;
                             }
                        }
                        if (POtyoe == "E1 Sale")
                        {
                            itemPriceDTO = PPDDA.FindItemPrice(Convert.ToInt32(modelId), Convert.ToInt32(DStateID), Convert.ToInt32(City), PriceGroup, PurchaseOrderType.E1Sales,Convert.ToInt32( FactoryStateID), TransactionType.PurchaseOrder, Convert.ToInt32(customerId), Convert.ToInt32(DealerID), IsCForm);
                            int Result1 = SetPurchaseOrderDTO(itemPriceDTO, Quantity, lblPOItemID.Text, POItemPriceID, POID);
                            if (Result1 > 0)
                            {
                                CountResult++;
                            }
                        }
                      

                    }



                }
            }

            if (CountItemChecked == CountResult)
            {
                uscMsgBox1.AddMessage1("Price Updated  Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                FilterValues();
            }
            else
            {
                uscMsgBox1.AddMessage1("Price Updation  Failed!!!", uscMsgBox.enmMessageType.Success, true, "");
            }

        }

        private int SetPurchaseOrderDTO(ItemPriceDTO itemPriceDTO, string Quantity, string POItemId, string POItemPriceID, string POId)
        {
            int i = 0;
            try
            {
                purchaseorderDTO.PONumber = POId;
                purchaseorderDTO.POItemID = POItemId;
                purchaseorderDTO.POItemPriceID = POItemPriceID;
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
                purchaseorderDTO.Qty = Quantity;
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
                //purchaseorderDTO.MRPQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.MRP) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.AbateValueQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.AbateValue) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.AbatementMRPQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.AbatementMRP) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.BasicpriceQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Basicprice) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.BPAD1Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPAD1) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.DiscountvalueINRQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.DiscountvalueINR) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.ExciseDuty1Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.ExciseDuty1) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.BPADQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPAD) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.FreightQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Freight) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.BPADEDFQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPADEDF) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.vatQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.vat) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.Subtotal = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Subtotal) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.OtherTax1Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.OtherTax1) * (Convert.ToDecimal(Quantity))), 0);
                ////purchaseorderDTO.OtherTax1Qty = (Convert.ToDecimal(purchaseorderDTO.OtherTax1) * (Convert.ToDecimal(txtQty.Text)));
                //purchaseorderDTO.E1CommissionPerQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.E1Commission) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.Subtot2Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.DLP) * (Convert.ToDecimal(Quantity))), 0);
                //purchaseorderDTO.CSTPercQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.CST) * (Convert.ToDecimal(Quantity))), 0);
                //Commented For GST Ends

                purchaseorderDTO.OtherTax = Decimal.Round(itemPriceDTO.OtherTax, 2);
                purchaseorderDTO.MRPQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.MRP) * (Convert.ToDecimal(Quantity))), 0);


                purchaseorderDTO.BasicpriceQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Basicprice) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.BPAD1Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPAD1) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.DiscountvalueINRQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.DiscountvalueINR) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.BPADQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPAD) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.FreightQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Freight) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.BPADEDFQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.BPADEDF) * (Convert.ToDecimal(Quantity))), 0);
                
                purchaseorderDTO.subtotalQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Subtotal) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.OtherTax1Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.OtherTax1) * (Convert.ToDecimal(Quantity))), 0);

                purchaseorderDTO.SGSTQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.SGST) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.CGSTQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.CGST) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.IGSTQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.IGST) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.UGSTQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.UGST) * (Convert.ToDecimal(Quantity))), 0);


                purchaseorderDTO.SGSTValueQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.SGSTValue) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.CGSTValueQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.CGSTValue) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.IGSTValueQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.IGSTValue) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.UGSTValueQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.UGSTValue) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.Subtotal = Convert.ToDecimal(purchaseorderDTO.BPADEDF) + purchaseorderDTO.SGSTValue + purchaseorderDTO.CGSTValue + purchaseorderDTO.IGSTValue;
                purchaseorderDTO.SubtotalQty = purchaseorderDTO.Subtotal * Convert.ToDecimal(Quantity);
                //purchaseorderDTO.Subtot2Qty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.Subtot2) * (Convert.ToDecimal(Quantity))), 0);

                purchaseorderDTO.DLPQty = Decimal.Round((Convert.ToDecimal(purchaseorderDTO.DLP) * (Convert.ToDecimal(Quantity))), 0);
                purchaseorderDTO.Subtot2Qty = purchaseorderDTO.DLPQty;
                i = PPDDA.UpdatePurchaseOrderPrice(purchaseorderDTO);

            }
            catch (Exception)
            {

                throw;
            }
            return i;
        }

    }
}
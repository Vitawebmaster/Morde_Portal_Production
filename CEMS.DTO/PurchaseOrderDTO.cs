using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.Utility.DataAccessUtility;

namespace CEMS.DTO
{
    public class PurchaseOrderDTONew
    {
        public PurchaseOrderDTONew() { }
        public PurchaseOrderDTONew(DataSet dsCalculation)
        {
            if (Common.IsValidDataSet(dsCalculation))
            {
                VendorID = dsCalculation.Tables[0].Rows[0]["VendorID"].ToString();
                UserID = dsCalculation.Tables[0].Rows[0]["UserID"].ToString();
                POCuurentDate = dsCalculation.Tables[0].Rows[0]["POCuurentDate"].ToString();
                POOrgID = dsCalculation.Tables[0].Rows[0]["POOrgID"].ToString();
                DealerID = Convert.ToInt32(dsCalculation.Tables[0].Rows[0]["DealerID"].ToString());
                incotermID = dsCalculation.Tables[0].Rows[0]["IncoTermID"].ToString();
                PaymentTermID = dsCalculation.Tables[0].Rows[0]["PaymentTermID"].ToString();

                ///Item Details

                POItemID = dsCalculation.Tables[1].Rows[0]["POItemId"].ToString();
                POID = dsCalculation.Tables[1].Rows[0]["POID"].ToString();
                ModelID = dsCalculation.Tables[1].Rows[0]["ModelID"].ToString();
                Qty = dsCalculation.Tables[1].Rows[0]["Qty"].ToString();
                UOMID = dsCalculation.Tables[1].Rows[0]["UOMID"].ToString();
                POStatusID = dsCalculation.Tables[1].Rows[0]["StatusID"].ToString();
                FreeOfCharge = Convert.ToBoolean(dsCalculation.Tables[1].Rows[0]["FreeOfCharge"].ToString());




                POItemPriceID = dsCalculation.Tables[2].Rows[0]["POItemPriceID"].ToString();
                POItemID = dsCalculation.Tables[2].Rows[0]["POItemID"].ToString();
                MRP = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["MRP"].ToString());
                MRPQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["MRPQty"].ToString());
                AbatementPercent = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["AbatementPercent"].ToString());
                AbateValue = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["AbateValue"].ToString());
                AbateValueQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["AbateValueQty"].ToString());
                AbatementMRP = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["AbatementMRP"].ToString());
                AbatementMRPQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["AbatementMRPQty"].ToString());
                Basicprice = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["Basicprice"].ToString());
                BasicpriceQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["BasicpriceQty"].ToString());
                DiscountValuePercent = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["DiscountValuePercent"].ToString());
                BPAD1 = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["BPAD1"].ToString());
                BPAD = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["BPAD"].ToString());
                BPAD1Qty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["BPAD1Qty"].ToString());
                DiscountvalueINR = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["DiscountValueINR"].ToString());
                DiscountvalueINRQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["DiscountvalueINRQty"].ToString());
                ExciseDuty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["ExciseDuty"].ToString());
                ExciseDuty1 = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["ExciseDuty1"].ToString());
                ExciseDuty1Qty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["ExciseDuty1Qty"].ToString());
                BPADQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["BPADQty"].ToString());
                Freight = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["Freight"].ToString());
                FreightQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["FreightQty"].ToString());
                BPADEDF = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["BPADEDF"].ToString());
                BPADEDFQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["BPADEDFQty"].ToString());

                //localVat,vat,vatqty,Subtotal,SubtotalQty,OtherTax,OtherTax1,E1Commission,
                //E1CommissionPer,E1CommissionPerQty,Subtot2,Subtot2Qty,CSTPerc,CSTPercQty,DLP

                LocalVat = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["localVat"].ToString());
                vat = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["vat"].ToString());
                vatQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["vatqty"].ToString());
                subtotal = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["Subtotal"].ToString());
                SubtotalQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["SubtotalQty"].ToString());
                OtherTax = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["OtherTax"].ToString());
                OtherTax1 = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["OtherTax1"].ToString());
                E1Commission = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["E1Commission"].ToString());
                E1CommissionPer = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["E1CommissionPer"].ToString());
                E1CommissionPerQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["E1CommissionPerQty"].ToString());
                Subtot2 = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["Subtot2"].ToString());
                Subtot2Qty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["Subtot2Qty"].ToString());
                CSTPerc = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["CSTPerc"].ToString());
                CSTPercQty = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["CSTPercQty"].ToString());
                DLP = Convert.ToDecimal(dsCalculation.Tables[2].Rows[0]["DLP"].ToString());

            }


        }
        public int DealerStateId { get; set; }
        public int factoryStateId { get; set; }
        public int SAPItemNo { get; set; }
        public int ReasonOfRejection { get; set; }
        public bool IsActive { get; set; }
        public bool IsCForm { get; set; }
        public string Description { get; set; }
        public string UOM { get; set; }
        public string BaseUOMKG { get; set; }
        public string altUOM { get; set; }
        public string ItemCode { get; set; }
        public decimal Quantity { get; set; }
        public decimal DLPG { get; set; }


        public int index { get; set; }
        public bool AddedFromUI { get; set; }

        public int POItemStatusId { get; set; }
        public int PODownloadStatusId { get; set; }
        public int POItemDownloadStatusId { get; set; }

        public string p1 { get; set; }
        public string p2 { get; set; }
        public string p3 { get; set; }
        public string searchTearm1 { get; set; }
        public string searchType1 { get; set; }
        public string strVendor { get; set; }
        public string strPONumber { get; set; }
        public string StrStatus { get; set; }
        public string strFromDate { get; set; }
        public string strToDate { get; set; }
        public string p { get; set; }
        public string PONumber { get; set; }
        public string ProdNo { get; set; }
        public string PO { get; set; }
        public string purchaseNo { get; set; }
        public string UserID { get; set; }


        public string POTypeID { get; set; }
        public string VendorID { get; set; }
        public string POOrgID { get; set; }
        public string TotalPrice { get; set; }
        public string POStatusID { get; set; }
        public string POCuurentDate { get; set; }
        public string PaymentTermID { get; set; }
        public string incotermID { get; set; }
        public string RevisionNumber { get; set; }
        public string Model { get; set; }
        public decimal Total { get; set; }
        public string POID { get; set; }

        public string ModelID { get; set; }
        public string PartDesc { get; set; }
        public string UnitPrice { get; set; }
        public string Qty { get; set; }
        public string UOMID { get; set; }
        public string StateIDMRP { get; set; }


        public string StatusID { get; set; }
        public string ItemPrice { get; set; }

        public string PriceListID { get; set; }
        public string RegionID { get; set; }
        public string StateID { get; set; }
        public string CustomerName { get; set; }
        public decimal MRP { get; set; }
        public string Abatement { get; set; }
        public string AbatementValue { get; set; }
        public string EXMRPWithAbatement { get; set; }
        public string ED { get; set; }
        public string EDwithAbatementValue { get; set; }
        //public string BasicPrice { get; set; }
        public decimal Freight { get; set; }
        public string VAT { get; set; }
        public string VatValue { get; set; }
        public decimal DLP { get; set; }
        public string Octroi { get; set; }
        public string OctroiValue { get; set; }
        public string DLPplusOctroi { get; set; }
        public string DealerMargin { get; set; }
        public string DealerMarginValue { get; set; }
        public string DeductVat { get; set; }
        public string DealerSellingPrice { get; set; }
        public decimal LocalVat { get; set; }
        public string LocalVatValue { get; set; }
        public string MRPValue { get; set; }
        public string POItemID { get; set; }
        public string EditRegionID { get; set; }
        public string EditStateID { get; set; }
        public string EditProdNo { get; set; }
        public string EditModelID { get; set; }
        public int documentType { get; set; }
        public decimal DiscountValuePercent { get; set; }
        public decimal DiscountvalueINR { get; set; }
        public decimal TotExciseDuty { get; set; }
        public decimal BPAD { get; set; }
        public decimal LocVat { get; set; }
        public decimal AbateValue { get; set; }
        public decimal AbatementMRP { get; set; }
        public decimal ExciseDuty1 { get; set; }
        public decimal BPAD1 { get; set; }
        public decimal BPADEDF { get; set; }
        public decimal vat { get; set; }
        public decimal Subtotal { get; set; }
        public decimal OtherTax1 { get; set; }
        public decimal FinalSubTot { get; set; }
        public decimal CST { get; set; }
        public decimal BPADPer { get; set; }

        public decimal MRPQty { get; set; }
        public decimal AbateValueQty { get; set; }
        public decimal AbatementMRPQty { get; set; }
        public decimal BasicpriceQty { get; set; }
        public decimal BPAD1Qty { get; set; }
        public decimal DiscountvalueINRQty { get; set; }
        public decimal ExciseDuty1Qty { get; set; }
        public decimal BPADQty { get; set; }
        public decimal FreightQty { get; set; }
        public decimal BPADEDFQty { get; set; }
        public decimal SubtotalQty { get; set; }
        public decimal FinalSubTotQty { get; set; }
        public decimal CSTPercQty { get; set; }
        public decimal E1CommissionPerQty { get; set; }
        public decimal vatQty { get; set; }
        public decimal Subtot2Qty { get; set; }
        public decimal AbatementMRP1Qty { get; set; }
        public decimal BasicPriceQty { get; set; }
        public decimal DicountPerceQty { get; set; }
        public decimal E1commQty { get; set; }
        public decimal BPADEDE1CQty { get; set; }
        public decimal cst1Qty { get; set; }
        public decimal subtotalQty { get; set; }
        public decimal Subtotal1Qty { get; set; }
        public decimal DLPQty { get; set; }

        public decimal Basicprice { get; set; }

        public decimal AbatementPercent { get; set; }
        public decimal ExciseDuty { get; set; }

        public string DiscountType { get; set; }
        public decimal OtherTax { get; set; }
        public decimal CSTPerc { get; set; }
        public decimal E1Commission { get; set; }
        public decimal E1CommissionPer { get; set; }
        public decimal Subtot2 { get; set; }
        //decimal Abatemnent { get; set; }

        public decimal Othertax { get; set; }
        public decimal AbatementMRP1 { get; set; }
        public decimal DicountPerce { get; set; }
        public decimal E1comm { get; set; }
        public decimal BPADEDE1C { get; set; }
        public decimal cst1 { get; set; }
        public decimal subtotal { get; set; }
        public decimal Subtotal1 { get; set; }
        public decimal OtherTax1Qty { get; set; }
        public int DealerID { get; set; }
        public bool FreeOfCharge { get; set; }
        public string POItemPriceID { get; set; }
        public string DeliveryDate { get; set; }
        public string ItemDeliveryDate { get; set; }
        public string ChaseSale { get; set; }
        public bool IsAddedToCart { get; set; }
        public int ShiptoID { get; set; }
        public bool IsItemActive { get; set; }



        public decimal IGST { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal UGST { get; set; }

        public decimal IGSTQty { get; set; }
        public decimal CGSTQty { get; set; }
        public decimal SGSTQty { get; set; }
        public decimal UGSTQty { get; set; }

        public decimal IGSTValue { get; set; }
        public decimal CGSTValue { get; set; }
        public decimal SGSTValue { get; set; }
        public decimal UGSTValue { get; set; }

        public decimal IGSTValueQty { get; set; }
        public decimal CGSTValueQty { get; set; }
        public decimal SGSTValueQty { get; set; }
        public decimal UGSTValueQty { get; set; }

    }
    public class PurchaseOrderDTO
    {
        public int DealerStateId { get; set; }
        public int factoryStateId { get; set; }
        public int SAPItemNo { get; set; }
        public bool IsCForm { get; set; }
        public string ItemDeliveryDate { get; set; }
        public string DeliveryDate { get; set; }
        public bool FreeOfCharge { get; set; }
        public int DealerID;
        public int index;
        public string p1;
        public string p2;
        public string p3;
        public string searchTearm1;
        public string searchType1;
        public string strVendor;
        public string strPONumber;
        public string StrStatus;
        public string strFromDate;
        public string strToDate;
        public string p;
        public string PONumber;
        public string ProdNo;
        public string PO;
        public string purchaseNo;
        public string UserID;

        public bool ChaseSale;
        public string POTypeID;
        public string VendorID;
        public string POOrgID;
        public string TotalPrice;
        public string POStatusID;
        public string POCuurentDate;
        public string PaymentTermID;
        public string incotermID;
        public string RevisionNumber;
        public string Model;

        public string POID;
        public string ItemID;
        public string ModelID;
        public string PartDesc;
        public string UnitPrice;
        public string Qty;
        public string UOMID;
        public string ItemPrice;
        public string StatusID;
        public string PriceListID;
        public string RegionID;
        public string StateID;
        public string CustomerName;
        public decimal MRP;
        public string Abatement;
        public string AbatementValue;
        public string EXMRPWithAbatement;
        public string ED;
        public string EDwithAbatementValue;
        //public string BasicPrice;
        public decimal Freight;
        public string VAT;
        public string VatValue;
        public decimal DLP;
        public string Octroi;
        public string OctroiValue;
        public string DLPplusOctroi;
        public string DealerMargin;
        public string DealerMarginValue;
        public string DeductVat;
        public string DealerSellingPrice;
        public decimal LocalVat;
        public string LocalVatValue;
        public string MRPValue;
        public string POItemID;
        public string EditRegionID;
        public string EditStateID;
        public string EditProdNo;
        public string EditModelID;

        public decimal DiscountValuePercent;
        public decimal DiscountvalueINR;
        public decimal TotExciseDuty;
        public decimal BPAD;
        public decimal LocVat;
        public decimal AbateValue;
        public decimal AbatementMRP;
        public decimal ExciseDuty1;
        public decimal BPAD1;
        public decimal BPADEDF;
        public decimal vat;
        public decimal Subtotal;
        public decimal OtherTax1;
        public decimal FinalSubTot;
        public decimal CST;
        public decimal BPADPer;

        public decimal MRPQty;
        public decimal AbateValueQty;
        public decimal AbatementMRPQty;
        public decimal BasicpriceQty;
        public decimal BPAD1Qty;
        public decimal DiscountvalueINRQty;
        public decimal ExciseDuty1Qty;
        public decimal BPADQty;
        public decimal FreightQty;
        public decimal BPADEDFQty;
        public decimal SubtotalQty;
        public decimal FinalSubTotQty;
        public decimal CSTPercQty;
        public decimal E1CommissionPerQty;
        public decimal vatQty;
        public decimal Subtot2Qty;
        public decimal AbatementMRP1Qty;
        public decimal BasicPriceQty;
        public decimal DicountPerceQty;
        public decimal E1commQty;
        public decimal BPADEDE1CQty;
        public decimal cst1Qty;
        public decimal subtotalQty;
        public decimal Subtotal1Qty;
        public decimal DLPQty;

        public decimal Basicprice;

        public decimal AbatementPercent;
        public decimal ExciseDuty;

        public string DiscountType;
        public decimal OtherTax;
        public decimal CSTPerc;
        public decimal E1Commission;
        public decimal E1CommissionPer;
        public decimal Subtot2;
        //decimal Abatemnent;

        public decimal Othertax;
        public decimal AbatementMRP1;
        public decimal DicountPerce;
        public decimal E1comm;
        public decimal BPADEDE1C;
        public decimal cst1;
        public decimal subtotal;
        public decimal Subtotal1;
        public decimal OtherTax1Qty;
        public string searchType;
        public string searchTearm;

        public string POItemPriceID { get; set; }
        public string PurchaseOrderNumber { get; set; }
        public int POItemStatusId { get; set; }
        public int PODownloadStatusId { get; set; }
        public int POItemDownloadStatusId { get; set; }
        public bool IsActive { get; set; }
        public int ReasonOfRejection { get; set; }
        public bool IsAddedToCart { get; set; }
        public int ShiptoID { get; set; }
        public bool IsItemActive { get; set; }

        public decimal IGST { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal UGST { get; set; }

        public decimal IGSTQty { get; set; }
        public decimal CGSTQty { get; set; }
        public decimal SGSTQty { get; set; }
        public decimal UGSTQty { get; set; }

        public decimal IGSTValue { get; set; }
        public decimal CGSTValue { get; set; }
        public decimal SGSTValue { get; set; }
        public decimal UGSTValue { get; set; }

        public decimal IGSTValueQty { get; set; }
        public decimal CGSTValueQty { get; set; }
        public decimal SGSTValueQty { get; set; }
        public decimal UGSTValueQty { get; set; }
    }
}

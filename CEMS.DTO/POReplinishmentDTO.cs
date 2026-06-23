using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class POReplinishmentDTO
    {
        public string DealerID { get; set;}
        public string ItemId { get; set; }
        public string MinimumStock { get; set;}
        public string ReorderPoint { get; set; }
        public string WareHouseNo { get; set; }
        public string LeadPoint { get; set; }
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public int UOMID { get; set; }
        public string UOMName { get; set; }
        public string Stock { get; set; }
        public string OpenPOQty { get; set; }
        public string OpenSOQty { get; set; }
        public string MinStock { get; set; }
        public string ReOrderPoint { get; set; }
        public string LeadTimeInWrk { get; set; }
        public string NetReq { get; set; }
        public int index { get; set; }


       
        public string UOM { get; set; }
        public string ItemCode { get; set; }
        public int Quantity { get; set; }
        public decimal DLPG { get; set; }


     //  public int index { get; set; }
        public bool AddedFromUI { get; set; }
        //public string p1 { get; set; }
        //public string p2 { get; set; }
        //public string p3 { get; set; }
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
       
        public string FreeOfCharge { get; set; }
        public string POItemPriceID { get; set; }

    }
}

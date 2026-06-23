using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CEMS.DTO
{
    public class ItemPriceDTO
    {
        public ItemPriceDTO() { }

        public ItemPriceDTO(DataSet dsCalculation)
        {
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["BasicPrice"].ToString() != "")
            {
                Basicprice = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["BasicPrice"]);
            }
            else
            {
                Basicprice = 0;
            }
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["Fright"].ToString() != "")
            {
                Freight = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["Fright"]);
            }
            else
            {
                Freight = 0;
            }


            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["StateID"].ToString() != "")
            {
                MRPstateID = Convert.ToInt32(dsCalculation.Tables[0].Rows[0]["StateID"]);
            }
            else
            {
                MRPstateID = 0;
            }
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["MRP"].ToString() != "")
            {
                MRP = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["MRP"]);
            }
            else
            {
                MRP = 0;
            }

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["Abetment"].ToString() != "")
            {
                AbatementPercent = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["Abetment"]);
            }
            else
            {
                AbatementPercent = 0;
            }
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["ExciseDuty"].ToString() != "")
            {
                ExciseDuty = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["ExciseDuty"]);
            }
            else
            {
                ExciseDuty = 0;
            }
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["LocalVat"].ToString() != "")
            {
                LocalVat = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["LocalVat"]);
            }
            else
            {
                LocalVat = 0;
            }
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["Othertax"].ToString() != "")
            {
                OtherTax = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["Othertax"]);
            }
            else
            {
                OtherTax = 0;
            }

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["DealerMargin"].ToString() != "")
            {
                DealerMarginPrec = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["DealerMargin"]);
            }
            else
            {
                DealerMarginPrec = 0;
            }

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["E1Margin"].ToString() != "")
            {
                E1CommissionPer = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["E1Margin"]);
            }
            else
            {
                E1CommissionPer = 0;
            }

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["DiscountPercent"].ToString() != "")
            {
                DiscountValuePercent = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["DiscountPercent"]);
            }
            else
            {
                DiscountValuePercent = 0;
            }

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["DiscountINR"].ToString() != "")
            {
                DiscountvalueINR = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["DiscountINR"]);
            }
            else
            {
                DiscountvalueINR = 0;
            }


            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["CST"].ToString() != "")
            {
                CSTPerc = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["CST"]);
            }
            else
            {
                CSTPerc = 0;
            }

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["DealerStateID"].ToString() != "")
            {
                dealerStateId = Convert.ToInt32(dsCalculation.Tables[0].Rows[0]["DealerStateID"]);
            }
            else
            {
                dealerStateId = 0;
            }
            //----------GST---------------------//
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["IGST"].ToString() != "")
            {
                IGST = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["IGST"]);
            }
            else
            {
                IGST = 0;
            }

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["CGST"].ToString() != "")
            {
                CGST = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["CGST"]);
            }
            else
            {
                CGST = 0;
            }
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["SGST"].ToString() != "")
            {
                SGST = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["SGST"]);
            }
            else
            {
                SGST = 0;
            }
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["UGST"].ToString() != "")
            {
                UGST = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["UGST"]);
            }
            else
            {
                UGST = 0;
            }
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["DistributorLandedPrice"].ToString() != "")
            {
                DLP = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["DistributorLandedPrice"]);
            }
            else
            {
                DLP = 0;
            }
        }


        public ItemPriceDTO(DataSet dsCalculation, string SalesOrder)
        {
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["BasicPrice"].ToString() != "")
            {
                Basicprice = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["BasicPrice"]);
            }
            else
            {
                Basicprice = 0;
            }



            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["MRP"].ToString() != "")
            {
                MRP = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["MRP"]);
            }
            else
            {
                MRP = 0;
            }


            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["LocalVat"].ToString() != "")
            {
                LocalVat = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["LocalVat"]);
            }
            else
            {
                LocalVat = 0;
            }



            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["CST"].ToString() != "")
            {
                CSTPerc = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["CST"]);
            }
            else
            {
                CSTPerc = 0;
            }

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["DealerStateID"].ToString() != "")
            {
                dealerStateId = Convert.ToInt32(dsCalculation.Tables[0].Rows[0]["DealerStateID"]);
            }
            else
            {
                dealerStateId = 0;
            }

            //if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["BasicPriceForExice"].ToString() != "")
            //{
            //    BasicPriceForExice = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["BasicPriceForExice"].ToString());
            //}
            //else
            //{
            //    BasicPriceForExice = 0;
            //}

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["ExciseDuty"].ToString() != "")
            {
                ExciseDuty = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["ExciseDuty"]);
            }
            else
            {
                ExciseDuty = 0;
            }


            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["E1Margin"].ToString() != "")
            {
                E1CommissionPer = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["E1Margin"]);
            }
            else
            {
                E1CommissionPer = 0;
            }


            //if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["Fright"].ToString() != "")
            //{
            //    Freight = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["Fright"]);
            //}
            //else
            //{
            //    Freight = 0;
            //}


            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["Abetment"].ToString() != "")
            {
                AbatementPercent = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["Abetment"]);
            }
            else
            {
                AbatementPercent = 0;
            }

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["DealerE1SalesPrice"].ToString() != "")
            {
                DealerE1SalesPrice = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["DealerE1SalesPrice"]);
            }
            else
            {
                DealerE1SalesPrice = 0;
            }

            //----------GST---------------------//
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["IGST"].ToString() != "")
            {
                IGST = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["IGST"]);
            }
            else
            {
                IGST = 0;
            }

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["CGST"].ToString() != "")
            {
                CGST = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["CGST"]);
            }
            else
            {
                CGST = 0;
            }
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["SGST"].ToString() != "")
            {
                SGST = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["SGST"]);
            }
            else
            {
                SGST = 0;
            }
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["UGST"].ToString() != "")
            {
                UGST = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["UGST"]);
            }
            else
            {
                UGST = 0;
            }

            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["GSTSetoff"].ToString() != "")
            {
                GSTSetoff = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["GSTSetoff"]);
            }
            else
            {
                GSTSetoff = 0;
            }
            if (dsCalculation.Tables[0].Rows.Count > 0 && dsCalculation.Tables[0].Rows[0]["DistributorLandedPrice"].ToString() != "")
            {
                DLP = Convert.ToDecimal(dsCalculation.Tables[0].Rows[0]["DistributorLandedPrice"]);
            }
            else
            {
                DLP = 0;
            }
        }

        public bool IsOutSideMaharashtra { get; set; }

        public string potype;

        public int MRPstateID;
        public decimal ItemPrice { get; set; }
        public string PriceListID { get; set; }
        public string RegionID { get; set; }
        public string StateID { get; set; }
        public string CustomerName { get; set; }
        public decimal MRP { get; set; }
        public decimal Abatement { get; set; }
        public decimal AbatementValue { get; set; }
        public decimal EXMRPWithAbatement { get; set; }
        public decimal ED { get; set; }
        public decimal EDwithAbatementValue { get; set; }
        //public string BasicPrice { get; set; }
        public decimal Freight { get; set; }
        public decimal VAT { get; set; }
        public decimal VatValue { get; set; }
        public decimal DLP { get; set; }
        public decimal Octroi { get; set; }
        public decimal OctroiValue { get; set; }
        public decimal DLPplusOctroi { get; set; }
        public decimal DealerMarginPrec { get; set; }
        public decimal DealerMarginValue { get; set; }
        public decimal DeductVat { get; set; }
        public decimal DealerSellingPrice { get; set; }
        public decimal LocalVat { get; set; }
        public decimal LocalVatValue { get; set; }
        public decimal MRPValue { get; set; }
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
        public decimal BPADED { get; set; }
        public decimal Basicprice { get; set; }

        public decimal AbatementPercent { get; set; }
        public decimal ExciseDuty { get; set; }
        public string DiscountType { get; set; }
        public decimal OtherTax { get; set; }
        public decimal CSTPerc { get; set; }
        public decimal E1Commission { get; set; }
        public decimal E1CommissionPer { get; set; }
        public decimal Subtot2 { get; set; }
        public decimal BPADE1C { get; set; }
        public decimal BPADE1 { get; set; }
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
        public string DiscountType1 { get; set; }
        public string DiscountTypePercentage { get; set; }
        public int Qty { get; set; }
        public Decimal TotalDiscount { get; set; }
        public Decimal DiscountValue { get; set; }
        public decimal dISCInINR { get; set; }
        public int Dealerdisctype { get; set; }
        public decimal DealerDiscValue { get; set; }
        public int MFPLDiscId { get; set; }
        public decimal DealerDiscountAmount { get; set; }
        public decimal BasicPriceForExice { get; set; }
        public decimal DealerE1SalesPrice { get; set; }

        public int itemId;
        public int dealerStateId;
        public string priceGroup;
        public int city;
        public int ModelID;
        public int SchemeId { get; set; }

        public decimal IGST { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal UGST { get; set; }

        public decimal IGSTValue { get; set; }
        public decimal CGSTValue { get; set; }
        public decimal SGSTValue{ get; set; }
        public decimal UGSTValue { get; set; }
        public decimal GSTSetoff { get; set; }
        // public PurchaseOrderType poType;
        // public BasePurchaseOrderType basePOType;

    }
}

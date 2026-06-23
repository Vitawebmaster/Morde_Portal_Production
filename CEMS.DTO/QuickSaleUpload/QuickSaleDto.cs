using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CEMS.DTO.QuickSaleUpload
{
    public class QuickSaleDto
    {
        public QuickSaleDto()
        {

        }

        public QuickSaleDto(DataRow row)
        {
            ItemNo = row["SAP Code"].ToString().Trim();
            Description = row["Product Description"].ToString().Trim();
            Quantity = Convert.ToDecimal(row["quantity"].ToString());
            UOM = "1";

            if (!string.IsNullOrEmpty(row["Delivery Date"].ToString().Trim()))
            {
                if (row["Delivery Date"].ToString().Trim() == "00.00.0000" || row["Delivery Date"].ToString().Trim() == "")
                {
                    DeliveryDate = null;
                }
                else
                {
                    var tempInvDate = row["Delivery Date"].ToString();


                    DateTime dateTime;
                    if (DateTime.TryParse(tempInvDate, out dateTime))
                    {
                        DeliveryDate = dateTime;
                    }
                }
            }
            else
            {
                DeliveryDate = null;
            }

            if (row["MFPL Discount amount"].ToString().Trim() == "")
            {
                MFPLDiscountAmount = "0";
            }
            else
            {
                MFPLDiscountAmount = row["MFPL Discount amount"].ToString();
            }




            if (row["Basic Sales price"].ToString().Trim() == "")
            {
                BasicSalesPrice = "0";
                SubTotal = "0";
            }
            else
            {
                BasicSalesPrice = Convert.ToDecimal(row["Basic Sales price"].ToString()).ToString();
                SubTotal = Convert.ToString(Convert.ToDecimal(BasicSalesPrice) * Quantity);
            }

            if (row["Dealer Discount Amount"].ToString().Trim() == "")
            {
                DealerDiscountAmount = "0";
            }
            else
            {
                DealerDiscountAmount = row["Dealer Discount Amount"].ToString();
            }

            if (DealerDiscountAmount != "" || MFPLDiscountAmount != "")
            {
                if (DealerDiscountAmount == "")
                {
                    DealerDiscountAmount = "0";
                }
                if (MFPLDiscountAmount == "")
                {
                    MFPLDiscountAmount = "0";
                }

                TotalDiscountAmt = Convert.ToString(Convert.ToDecimal(DealerDiscountAmount) + Convert.ToDecimal(MFPLDiscountAmount));
            }
            //GST Values
            if (row["CGST%"].ToString().Trim() == "")
            {
                CGST = 0;
            }
            else
            {
                CGST = Convert.ToDecimal(row["CGST%"].ToString());
            }

            if (row["SGST%"].ToString().Trim() == "")
            {
                SGST = 0;
            }
            else
            {
                SGST = Convert.ToDecimal(row["SGST%"].ToString());
            }
            if (row["IGST%"].ToString().Trim() == "")
            {
                IGST = 0;
            }
            else
            {
                IGST = Convert.ToDecimal(row["IGST%"].ToString());
            }
            BPAD = Convert.ToDecimal(BasicSalesPrice) - Convert.ToDecimal(TotalDiscountAmt);


            try
            {
                SGSTValue = (Convert.ToDecimal((BPAD) * (SGST / 100)));
            }
            catch
            {
                SGSTValue = 0;
            }
            try
            {
                CGSTValue = (Convert.ToDecimal((BPAD) * (CGST / 100)));
            }
            catch
            {
                CGSTValue = 0;
            }
            try
            {
                IGSTValue = (Decimal.Round(Convert.ToDecimal((BPAD) * (IGST / 100)), 2));
            }
            catch
            {
                IGSTValue = 0;
            }
            try
            {
                TotalNetAmt = BPAD * Quantity;
            }
            catch
            {
            }

            CGSTValueQty = (CGSTValue) * Convert.ToDecimal(Quantity);
            SGSTValueQty = (SGSTValue) * Convert.ToDecimal(Quantity);
            IGSTValueQty = (IGSTValue) * Convert.ToDecimal(Quantity);
            UGSTValueQty = (UGSTValue) * Convert.ToDecimal(Quantity);

            TotalTax= CGSTValueQty + SGSTValueQty + IGSTValueQty + UGSTValueQty;
            ItemTotalPrice = TotalNetAmt + CGSTValueQty + SGSTValueQty + IGSTValueQty + UGSTValueQty;
        }

        public string WareHouse { get; set; }

        public string BillTo { get; set; }

        public string ShipToCustomer { get; set; }

        public string SoType { get; set; }

        public string PONo { get; set; }

        public DateTime? PODate { get; set; }

        public string TaxType { get; set; }

        public decimal TaxValue { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public DateTime? SODate { get; set; }

        public String ItemNo { get; set; }

        public decimal Quantity { get; set; }

        public string UOM { get; set; }

        public string BasicSalesPrice { get; set; }

        public decimal TotalTax { get; set; }

        public decimal ItemTotalPrice { get; set; }

        public string CashSale { get; set; }

        public string Description { get; set; }

        public string MFPLDiscountType { get; set; }

        public string MFPLDiscountValue { get; set; }

        public string MFPLDiscountAmount { get; set; }

        public string DealerDiscountType { get; set; }

        public string DealerDiscountValue { get; set; }

        public string DealerDiscountAmount { get; set; }

        public string ShipToAddress { get; set; }

        public string PaymentTerm { get; set; }

        public decimal TotalNetAmt { get; set; }

        public string SalesOrderID { get; set; }

        public string SalesOrderItemID { get; set; }

        public string SubTotal { get; set; }

        public string TaxPerUnit { get; set; }

        public string LocalVatValue { get; set; }

        public string TotalDiscountAmt { get; set; }
        public decimal BPAD { get; set; }

        public decimal IGST { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal UGST { get; set; }


        public decimal IGSTValue { get; set; }
        public decimal CGSTValue { get; set; }
        public decimal SGSTValue { get; set; }
        public decimal UGSTValue { get; set; }

        public decimal IGSTValueQty { get; set; }
        public decimal CGSTValueQty { get; set; }
        public decimal SGSTValueQty { get; set; }
        public decimal UGSTValueQty { get; set; }



        public List<QuickSalePriceDTO> SODetails { get; set; }

    }
}

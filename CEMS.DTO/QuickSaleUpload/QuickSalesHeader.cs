using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO.QuickSaleUpload
{
    public class QuickSalesHeader
    {
        public QuickSalesHeader(DataRow row)
        {
            InvoiceNo = row["Invoice #"].ToString().Trim();
            BillTo = row["customerName"].ToString().Trim();
            if (BillTo == "Cash Sale")
            {
                CashSale = "1";
            }
            else
            {
                CashSale = "0";
            }
            ShipToCustomer = row["Ship To Customer"].ToString().Trim();
            ShipToAddress = row["Ship To Customer"].ToString().Trim();
            SoType = row["OrderType"].ToString();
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

            PONo = row["customer Po number"].ToString();
            if (!string.IsNullOrEmpty(row["Po date"].ToString().Trim()))
            {
                if (row["Po date"].ToString().Trim() == "00.00.0000" || row["Po date"].ToString().Trim() == "")
                {
                    PODate = null;
                }
                else
                {
                    var tempInvDate = row["PO Date"].ToString();


                    DateTime dateTime;
                    if (DateTime.TryParse(tempInvDate, out dateTime))
                    {
                        PODate = dateTime;
                    }
                }
            }
            else
            {
                PODate = null;
            }

            if (!string.IsNullOrEmpty(row["So date"].ToString().Trim()))
            {
                if (row["So date"].ToString().Trim() == "00.00.0000" || row["So date"].ToString().Trim() == "")
                {
                    SODate = null;
                }
                else
                {
                    var tempInvDate = row["So date"].ToString();
                    DateTime dateTime;
                    if (DateTime.TryParse(tempInvDate, out dateTime))
                    {
                        SODate = dateTime;
                    }
                }
            }
            else
            {
                SODate = null;
            }

           
            TaxType = "";
          
            TaxValue = 0;
         
         
            SODetails = new List<QuickSaleDto>();
            if (SODetails.Count == 0)
                SODetails.Add(new QuickSaleDto(row));


        }
        public string InvoiceNo { get; set; }

        public string ShipToAddress { get; set; }

        public string PaymentTerm { get; set; }

        public decimal TotalNetAmt { get; set; }

        public string SalesOrderID { get; set; }

        public string SalesOrderItemID { get; set; }

        public decimal TotalTax { get; set; }

        public decimal NetPrice { get; set; }

        public string CashSale { get; set; }

        public string BillTo { get; set; }

        public string ShipToCustomer { get; set; }

        public string SoType { get; set; }

        public string PONo { get; set; }

        public DateTime? PODate { get; set; }

        public string TaxType { get; set; }

        public decimal TaxValue { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public DateTime? SODate { get; set; }

        public decimal TotalPrice { get; set; }

        public decimal TotalCGSTValue { get; set; }
        public decimal TotalSGSTValue { get; set; }
        public decimal TotalIGSTValue { get; set; }
        public decimal TotalUGSTValue { get; set; }

        public List<QuickSaleDto> SODetails { get; set; }
    }
}

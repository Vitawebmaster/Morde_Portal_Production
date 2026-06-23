using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Globalization;

namespace CEMS.DTO.Invoice
{
    public class InvoiceDetailsDto
    {
        public InvoiceDetailsDto()
        {

        }
        public InvoiceDetailsDto(DataRow row,string InvoiceType)
        {
            ////fill all the details

            //InvoiceNo = row["Invoice No ID"].ToString();

            InvoiceNo = row["SAP Invoice No"].ToString();
            if (row["SAP Item No"].ToString().Trim() == "")
            {
                SAPItemNo = 0;
            }
            else
            {
                SAPItemNo = Convert.ToInt32(row["SAP Item No"].ToString());

            }

            if (row["Portal Item No"].ToString().Trim() == "")
            {
                PortalPOItemNo = 0;
            }
            else
            {
                PortalPOItemNo = Convert.ToInt32(row["Portal Item No"].ToString());

            }

            if (row["Divn"].ToString().Trim() == "")
            {
                Division = 0;
            }
            else
            {
                Division = Convert.ToInt32(row["Divn"].ToString());
            }

            MaterialCode = row["Material Code"].ToString();

            if (row["Inv Qty"].ToString().Trim() == "")
            {
                InvoiceQty = 0;
            }
            else
            {
                InvoiceQty = Convert.ToDecimal(row["Inv Qty"].ToString());
            }

            UOM = row["UOM"].ToString();

            if (row["Target Qty"].ToString().Trim() == "")

            {
                TargetQunatity = 0;
            }
            else
            {
                TargetQunatity = Convert.ToDecimal(row["Target Qty"].ToString());
            }


            if (row["BASE Price (PR03)"].ToString().Trim() == "")
            {
                BasePrice = 0;
            }
            else
            {
                BasePrice = Convert.ToDecimal(row["BASE Price (PR03)"].ToString());
            }


            if (row["Discounts (Total Dis"].ToString().Trim() == "")
            {
                Discount = 0;
            }
            else
            {
                Discount = Convert.ToDecimal(row["Discounts (Total Dis"].ToString());
            }


            if (row["E1 Comission (ZSUR)"].ToString().Trim() == "")
            {
                E1Comission = 0;
            }
            else
            {
                E1Comission = Convert.ToDecimal(row["E1 Comission (ZSUR)"].ToString());
            }


            if (row["Price Less Disc+ZSUR"].ToString().Trim() == "")
            {
                PriceLessDiscount = 0;
            }
            else
            {
                PriceLessDiscount = Convert.ToDecimal(row["Price Less Disc+ZSUR"].ToString());
            }


            if (row["MRP"].ToString().Trim() == "")
            {
                MRP = 0;
            }
            else
            {
                MRP = Convert.ToDecimal(row["MRP"].ToString());
            }

            if (row["CST"].ToString().Trim() == "")
            {
                CST = 0;
            }
            else
            {
                CST = Convert.ToDecimal(row["CST"].ToString());
            }


            if (row["VAT"].ToString().Trim() == "")
            {
                VAT = 0;
            }
            else
            {
                VAT = Convert.ToDecimal(row["VAT"].ToString());
            }


            if (row["Net Val Rs"].ToString().Trim() == "")
            {

                NetValue = 0;
            }
            else
            {
                NetValue = Convert.ToDecimal(row["Net Val Rs"].ToString());
            }


            if (row["Tax Rs"].ToString().Trim() == "")
            {
                Tax = 0;
            }
            else
            {
                Tax = Convert.ToDecimal(row["Tax Rs"].ToString());
            }
            Currency = row["Currency"].ToString();
            MultipleTaxClass = row["Matl Tax Class"].ToString();
            Delivery = row["Delivery"].ToString();
            SAPSalesOrder = row["SAP Sales Order"].ToString();
            if (row["SAP SO Item"].ToString().Trim() == "")
            {
                //set default value
                SAPItemNo = 0;
            }
            else
            {
                SAPItemNo = Convert.ToInt32(row["SAP SO Item"].ToString());
            }
            ItemCategory = row["Item Catg"].ToString();
            Batch = row["Batch"].ToString();
            PortalId = row["Portal PO ID"].ToString();
            //ManufactureDate = Convert.ToDateTime(row["Date of Manuf."].ToString());

            if (!string.IsNullOrEmpty(row["Date of Manuf."].ToString().Trim()))
            {
                if (row["Date of Manuf."].ToString().Trim() == "00.00.0000" || row["Date of Manuf."].ToString().Trim() == "" || row["Date of Manuf."].ToString().Trim() == "00/00/0000")
                {
                    ManufactureDate = null;
                }
                else
                {
                    var tempManufacturerDate = row["Date of Manuf."].ToString();
                    var format = new string[] { "yyyy-MM-dd", "MM/dd/yyyy", "yyyyMMdd", "MM-dd-yy", "dd.MM.yyyy", "dd/mm/yyyy", "dd/M/yyyy", "dd-M-yyyy", "dd/mm/yy", "dd/mm/yyyy", "dd-mm-yy", "dd-mm-yyyy" };
                    string d = "" + tempManufacturerDate + "";
                    DateTime dt = DateTime.ParseExact(d, format, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    string newString = dt.ToString("yyyy-MM-dd 00:00:00.000");
                    DateTime dateTime;
                    if (DateTime.TryParse(newString, out dateTime))
                    {
                        ManufactureDate = dateTime;
                    }

                }
            }
            else
            {
                ManufactureDate = null;
            }

            if (InvoiceType == "BV")
            {
                QtyForReport = InvoiceQty * 1;
                ValueForReport = PriceLessDiscount * 0;
            }
            else if (InvoiceType == "F2")
            {
                QtyForReport = InvoiceQty * 1;
                ValueForReport = PriceLessDiscount * 1;
            }
            else if (InvoiceType == "F5")
            {
                //QtyForReport = InvoiceQty * 0;
                //ValueForReport = PriceLessDiscount * 0;
            }
            else if (InvoiceType == "F6")
            {
                //QtyForReport = InvoiceQty * 0;
                //ValueForReport = PriceLessDiscount * 0;
            }
            else if (InvoiceType == "F8")
            {
                //QtyForReport = InvoiceQty * 0;
                //ValueForReport = PriceLessDiscount * 0;
            }
            else if (InvoiceType == "G2")
            {
                QtyForReport = InvoiceQty * 0;
                ValueForReport = PriceLessDiscount * -1;

            }
            else if (InvoiceType == "L2")
            {
                QtyForReport = InvoiceQty * 0;
                ValueForReport = PriceLessDiscount * 1;
            }
            else if (InvoiceType == "RE")
            {
                QtyForReport = InvoiceQty * -1;
                ValueForReport = PriceLessDiscount * -1;
            }
            else if (InvoiceType == "S2")
            {
                QtyForReport = InvoiceQty * 1;
                ValueForReport = PriceLessDiscount * 1;
            }
            else if (InvoiceType == "S4")
            {
                QtyForReport = InvoiceQty * -1;
                ValueForReport = PriceLessDiscount * -1;
            }
            else if (InvoiceType == "S5")
            {
                QtyForReport = InvoiceQty * -1;
                ValueForReport = PriceLessDiscount * -1;
            }
            else if (InvoiceType == "S7")
            {
                QtyForReport = InvoiceQty * 0;
                ValueForReport = PriceLessDiscount * 1;
            }
            else if (InvoiceType == "S8")
            {
                QtyForReport = InvoiceQty * 0;
                ValueForReport = PriceLessDiscount * -1;
            }
            else if (InvoiceType == "S9")
            {
                QtyForReport = InvoiceQty * 0;
                ValueForReport = PriceLessDiscount * 0;
            }
            else if (InvoiceType == "ZF2")
            {
                QtyForReport = InvoiceQty * 1;
                ValueForReport = PriceLessDiscount * 1;

            }
            else if (InvoiceType == "ZG4")
            {
                QtyForReport = InvoiceQty * 0;
                ValueForReport = PriceLessDiscount * -1;
            }
            else if (InvoiceType == "ZL3")
            {
                //QtyForReport = InvoiceQty * 0;
                //ValueForReport = PriceLessDiscount * 1;
            }
            else if (InvoiceType == "ZL4")
            {
                QtyForReport = InvoiceQty * 0;
                ValueForReport = PriceLessDiscount * 1;
            }
            


        }


        public long InvoiceDetailsId { get; set; }
        public long InvoiceHeaderId { get; set; }
        public int InvoiceID { get; set; }
        public string InvoiceNo { get; set; }
        public int SAPItemNo { get; set; }
        public int PortalPOItemNo { get; set; }
        public string ItemID { get; set; }
        public string ItemDes { get; set; }
        public decimal InvoiceQty { get; set; }
        public int Division { get; set; }
        public string MaterialCode { get; set; }
        public string MaterialDescription { get; set; }
        public decimal Qunatity { get; set; }
        public string UOM { get; set; }
        public decimal TargetQunatity { get; set; }
        public decimal PriceLessDiscount { get; set; }
        public decimal MRP { get; set; }
        public decimal CST { get; set; }
        public decimal VAT { get; set; }
        public decimal NetValue { get; set; }
        public decimal Tax { get; set; }
        public string Currency { get; set; }
        public string MultipleTaxClass { get; set; }
        public string Delivery { get; set; }
        public string SAPSalesOrder { get; set; }
        public string SAPItem { get; set; }
        public string ItemCategory { get; set; }
        public string Batch { get; set; }
        public string PortalId { get; set; }

        public decimal BasePrice { get; set; }
        public decimal Discount { get; set; }
        public decimal E1Comission { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public decimal QtyForReport { get; set; }
        public decimal ValueForReport { get; set; }

    }
}

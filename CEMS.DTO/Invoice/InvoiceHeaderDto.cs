using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Globalization;

namespace CEMS.DTO.Invoice
{
    public class InvoiceHeaderDto
    {
        public InvoiceHeaderDto()
        {

        }
        public InvoiceHeaderDto(DataRow row)
        {

            //fill all the header  

            InvoiceNo = row["SAP Invoice No"].ToString();
            InvoiceType = row["Inv Type"].ToString();

            //Invoice Date Logic

            if (!string.IsNullOrEmpty(row["Inv Date"].ToString().Trim()))
            {
                if (row["Inv Date"].ToString().Trim() == "00.00.0000" || row["Inv Date"].ToString().Trim() == "" || row["Inv Date"].ToString().Trim() == "00/00/0000")
                {
                    InvoiceDate = null;
                }
                else
                {
                    //var tempInvDate = row["Inv Date"].ToString();


                    //DateTime dateTime;
                    //if (DateTime.TryParse(tempInvDate, out dateTime))
                    //{
                    //    InvoiceDate = dateTime ;
                    //}

                    var tempInvDate = row["Inv Date"].ToString();
                    var formats1 = new string[] { "yyyy-MM-dd", "MM/dd/yyyy", "yyyyMMdd", "MM-dd-yy", "dd.MM.yyyy", "dd/mm/yyyy", "dd/M/yyyy", "dd-M-yyyy", "dd/mm/yy", "dd/mm/yyyy", "dd-mm-yy", "dd-mm-yyyy" };
                    string d = "" + tempInvDate + "";
                    DateTime dt = DateTime.ParseExact(d, formats1, CultureInfo.InvariantCulture,DateTimeStyles.None);
                    // for both "1/1/2000" or "25/1/2000" formats
                    string newString = dt.ToString("yyyy-MM-dd 00:00:00.000");


                    DateTime dateTime;
                    if (DateTime.TryParse(newString, out dateTime))
                    {
                        InvoiceDate = dateTime;
                    }

                }
            }
            else
            {
                InvoiceDate = null;
            }





            SOrgn = row["Sales Orgn"].ToString();
            Dchannel = row["Distribution Chnl"].ToString();
            Division = row["Division"].ToString();

            Payer = row["Payer"].ToString();
            PONumber = row["PO No"].ToString();

            //PO Date Logic            
            if (!string.IsNullOrEmpty(row["PO date"].ToString().Trim()))
            {
                if (row["PO date"].ToString().Trim() == "00.00.0000" || row["PO date"].ToString().Trim() == "" || row["PO date"].ToString().Trim() == "00/00/0000")
                {
                    PODate = null;
                }
                else
                {
                    //var tempPODate = row["PO date"].ToString();

                    //DateTime dateTime;
                    //if (DateTime.TryParse(tempPODate, out dateTime))
                    //{
                    //    PODate = dateTime;
                    //}

                    var tempPODate = row["PO date"].ToString();
                    var formats1 = new string[] { "yyyy-MM-dd", "MM/dd/yyyy", "yyyyMMdd", "MM-dd-yy", "dd.MM.yyyy", "dd/mm/yyyy", "dd/M/yyyy", "dd-M-yyyy", "dd/mm/yy", "dd/mm/yyyy", "dd-mm-yy", "dd-mm-yyyy" };
                    string d = "" + tempPODate + "";
                    DateTime dt = DateTime.ParseExact(d, formats1, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    // for both "1/1/2000" or "25/1/2000" formats
                    string newString = dt.ToString("yyyy-MM-dd 00:00:00.000");

                    DateTime dateTime;
                    if (DateTime.TryParse(newString, out dateTime))
                    {
                        PODate = dateTime;
                    }

                }
            }
            else
            {
                PODate = null;
            }




            CustTaxClass = row["Cust Tax Class 1"].ToString();

            Cancle = row["Cancel"].ToString();
            PostingString = row["Posting St"].ToString();
            PortalId = row["Portal ID"].ToString();
            if (row["Invoice amt (Net val"].ToString().Trim() == "")
            {
                InvoiceAmount = 0;
            }
            else
            {
                InvoiceAmount = Convert.ToDecimal(row["Invoice amt (Net val"].ToString());

            }



            //fill details
            InvoiceDetails = new List<InvoiceDetailsDto>();
            if (InvoiceDetails.Count == 0)
                InvoiceDetails.Add(new InvoiceDetailsDto(row, InvoiceType));
        }
        public long InvoiceHeaderId { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceType { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string SOrgn { get; set; }
        public string Dchannel { get; set; }
        public string Payer { get; set; }
        public string PONumber { get; set; }
        public DateTime? PODate { get; set; }
        public string CustTaxClass { get; set; }
        public string PortalId { get; set; }
        public string Cancle { get; set; }
        public string PostingString { get; set; }
        public int InvoiceID { get; set; }

        public string Division { get; set; }
        public decimal InvoiceAmount { get; set; }


        public List<InvoiceDetailsDto> InvoiceDetails { get; set; }
    }
}

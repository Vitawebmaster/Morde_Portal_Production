using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;


namespace CEMS.DTO.AccountStatement
{
    public class AccountStatementForCloseItemDTo
    {

        public AccountStatementForCloseItemDTo()
        {

        }
        public AccountStatementForCloseItemDTo(DataRow row)
        {

            if (row["Account"].ToString().Trim() == "")
            {
                CustomerAccount = 0;
            }
            else
            {
                CustomerAccount = Convert.ToInt32(row["Account"].ToString());
            }

            if (row["Document Number"].ToString().Trim() == "")
            {
                DocNumber = 0;
            }
            else
            {
                DocNumber = Convert.ToInt32(row["Document Number"].ToString());
            }

            //PortalNo = Convert.ToInt32(row["Portal PO No"].ToString());

            DocType = row["Document Type"].ToString();

            //DocName = row["Doc Name"].ToString();
            //DocumentDate = Convert.ToDateTime(row["Document Date"].ToString());


            //Logic for DocementDate

            if (!string.IsNullOrEmpty(row["Document Date"].ToString().Trim()))
            {
                if (row["Document Date"].ToString().Trim() == "00.00.0000")
                {
                    DocumentDate = null;
                }
                else
                {
                    var tempDocDate = row["Document Date"].ToString();
                    DateTime dateTime;
                    if (DateTime.TryParse(tempDocDate, out dateTime))
                    {
                        DocumentDate = dateTime;
                    }


                }
            }
            else
            {
                DocumentDate = null;
            }





            // Logic for NetDueDate

            // NetDueDate = Convert.ToDateTime(row["Net due date"].ToString());

            if (!string.IsNullOrEmpty(row["Net due date"].ToString().Trim()))
            {
                if (row["Net due date"].ToString().Trim() == "00.00.0000")
                {
                    NetDueDate = null;
                }
                else
                {
                    var tempNetdueDate = row["Net due date"].ToString();

                    DateTime dateTime;
                    if (DateTime.TryParse(tempNetdueDate, out dateTime))
                    {
                        NetDueDate = dateTime;
                    }

                }
            }
            else
            {
                NetDueDate = null;
            }



            TermsofPayment = row["Terms of Payment"].ToString();

            if (row["Arrears after net due date"].ToString().Trim() == "")
            {
                ArrearsDays = 0;
            }
            else
            {
                ArrearsDays = Convert.ToInt32(row["Arrears after net due date"].ToString());
            }

            SpecailGL = row["Special G/L ind."].ToString();

            if (row["Amount in local currency"].ToString().Trim() == "")
            {
                AmountInLocalCurr = 0;
            }
            else
            {
                AmountInLocalCurr = Convert.ToDecimal(row["Amount in local currency"].ToString());
            }

            LocalCurrency = row["Local Currency"].ToString();
            Text = row["Text"].ToString();

            if (row["Invoice reference"].ToString().Trim() == "")
            {
                Invoiceref = 0;
            }
            else
            {
                Invoiceref = Convert.ToInt32(row["Invoice reference"].ToString());
            }

            ClearingDoc = row["Clearing Document"].ToString();



            // CreatedOn = Convert.ToDateTime(row["Entry Date"].ToString()); 

            // CretedBy = row["User name"].ToString();


            //Logic for Entry Date

            if (!string.IsNullOrEmpty(row["Entry Date"].ToString().Trim()))
            {
                if (row["Entry Date"].ToString().Trim() == "00.00.0000")
                {
                    EntryDate = null;
                }
                else
                {
                    var tempEntryDate = row["Entry Date"].ToString();

                    DateTime dateTime;
                    if (DateTime.TryParse(tempEntryDate, out dateTime))
                    {
                        EntryDate = dateTime;
                    }

                    //tempEntryDate = tempEntryDate.Replace('.', '/');
                    // EntryDate = DateTime.ParseExact(tempEntryDate, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                }
            }
            else
            {
                EntryDate = null;
            }

            UserName = row["User name"].ToString();
        }

        public int CustomerAccount { get; set; }
        public int DocNumber { get; set; }
        public int PortalNo { get; set; }
        public string DocType { get; set; }
        public string DocName { get; set; }
        public DateTime? DocumentDate { get; set; }
        public DateTime? NetDueDate { get; set; }
        public string TermsofPayment { get; set; }
        public int ArrearsDays { get; set; }
        public string SpecailGL { get; set; }
        public decimal AmountInLocalCurr { get; set; }
        public string LocalCurrency { get; set; }
        public string Text { get; set; }
        public int Invoiceref { get; set; }
        public string ClearingDoc { get; set; }

        // public DateTime CreatedOn { get; set; }
        // public string CretedBy { get; set; }

        public DateTime? EntryDate { get; set; }
        public string UserName { get; set; }


    }
}


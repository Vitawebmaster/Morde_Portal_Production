using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CEMS.DTO.AccountStatement
{
    public class AccountStatementForOpenItemDto
    {
        public AccountStatementForOpenItemDto()
        {

        }
        public AccountStatementForOpenItemDto(DataRow row) ///, string accountType
        {
            CustomerAccount = Convert.ToInt32(row["Account"].ToString());
            if (row["Document Number"].ToString().Trim() == "")
            {
                DocNumber = 0;
            }
            else
            {
                DocNumber = Convert.ToInt32(row["Document Number"].ToString());
            }

            //if (row["Portal PO No"].ToString().Trim() == "")
            //{
            //    PortalNo = 0;
            //}
            //else
            //{
            //    PortalNo = Convert.ToInt32(row["Portal PO No"].ToString());
            //}


            Assignment = row["Assignment"].ToString();
            DocType = row["Document Type"].ToString();
            // DocName = row["Doc Name "].ToString();



            //DocumentDate = Convert.ToDateTime(row["Document Date"].ToString());
            //NetDueDate = Convert.ToDateTime(row["Net due date"].ToString());

            //Logic for DocumentDate

            if (!string.IsNullOrEmpty(row["Document Date"].ToString().Trim()))
            {
                try
                {

                    if (row["Document Date"].ToString().Trim() == "00.00.0000" || row["Document Date"].ToString().Trim() == "")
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

                        // tempDocDate = tempDocDate.Replace('.', '/');
                        //DocumentDate = DateTime.ParseExact(tempDocDate, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    }

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                DocumentDate = null;
            }


            //Logic for NetDueDate


            if (!string.IsNullOrEmpty(row["Net due date"].ToString().Trim()))
            {
                try
                {
                    if (row["Net due date"].ToString().Trim() == "00.00.0000" || row["Net due date"].ToString().Trim() == "")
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

                        // tempNetdueDate = tempNetdueDate.Replace('.', '/');
                        // NetDueDate = DateTime.ParseExact(tempNetdueDate, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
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
        public int DealerID;
        public string Assignment;

    }
}

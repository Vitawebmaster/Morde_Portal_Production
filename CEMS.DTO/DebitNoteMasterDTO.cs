using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class DebitNoteMasterDTO
    {
        public string CustomerName;
        public string hfUserID;
        public string Date;
        public string Reference;
        public string Number;
        public string CreditAmt;
        public string SoNo;
        public string DebitDate;
        public string DebitAmount;
        public string billno;
        public string deliveryno;
        public string CustomerID;
        public string strSearch = "";
        public string SearchType = "";
        public string TransactionType;
        public string Id;
        public string DealerID;
        public string Comments;

        public string itemid { get; set; }
        public string CreditNoteQty { get; set; }
        public string UOMID { get; set; }
        public string ItemNetPrice { get; set; }
        public string ItemNetAmount { get; set; }
        public string ManufacturersTotalDiscount { get; set; }
        public string DealerDiscountAmount { get; set; }
        public string TotalDiscount { get; set; }
        public string CGST { get; set; }
        public string SGST { get; set; }
        public string IGST { get; set; }
        public string CGSTValueQty { get; set; }
        public string SGSTValueQty { get; set; }
        public string IGSTValueQty { get; set; }
        public string DebitNoteID { get; set; }
        public string BilledQty { get; set; }
    }
}

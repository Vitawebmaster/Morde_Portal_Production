using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class StockDispositionApprovalDTO
    {
        public string status;
        public string ApproveComment;
        public int StockAppID;
        public int ItemID;
        public int WarehouseNo;
        public string PartNumber;
        public string WHID;
        public int UID;
        public string DealerID;

        public string InvoiceNo;
        public string lblPortalPOItemID;
        public string ReasonCode { get; set; }

    }
}

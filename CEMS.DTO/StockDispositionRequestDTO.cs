using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class StockDispositionRequestDTO
    {
        public string searchType;
        public string searchTearm;
        public string WHID;
        public string Status;
        public string PartNumber;
        public string CurrentStock;
        public string StockUOMID;
        public string DisposeQty;
        public string DisposeUOM1;
        public string ReasonCode1;
        public string RequestDate;
        public string DistributoreComment;
        public string DocumentType;
        public int StockDispositionNo;
        public string DealerID;
    }
}

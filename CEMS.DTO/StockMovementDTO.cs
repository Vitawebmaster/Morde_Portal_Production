using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class StockMovementDTO
    {
        public int FromWHID;
        public int ToWHID;
        public int ItemID;
        public int DealerID;
        public int Qty;
        public int StockMovementNo;
        public string InvoiceNo;
        public string stock;
       
    }
}

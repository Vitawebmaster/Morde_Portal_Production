using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
   public class PurchaseOrderItemListDTO
    {
        public bool status;
        public string POID;
        public string DealerId;
        public string searchtearm;
        public string searchtearm1;
        public string searchval;
        public Nullable<DateTime> Fromdate;
        public Nullable<DateTime> Todate;

        public string Status;
        public string POItemID;
        public string ReasonOfRejection;
    }
}

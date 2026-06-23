using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
   public class DealerReplenishmentDTO
    {
        public string DealerReplenishmentID;
        public string DealerID;
        public string DealerName;
        public string ItemCode;
        public string Description;
        public string WarehouseName;
        public string BaseUOM;
        public string MinStock;
        public string MaxStock;
        public string ReOrderPoint;
       // public string EndDate;
        public bool status;
        public int ItemID { get; set; }

        public int Dealereid;
    }
}

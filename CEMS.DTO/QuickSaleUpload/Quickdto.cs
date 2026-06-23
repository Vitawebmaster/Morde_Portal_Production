using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO.QuickSaleUpload
{
   public class Quickdto
    {
        public Quickdto()
        {

        }

        public List<QuickSalesHeader> QuickSaleinformation { get; set; }

        public int UserId;
        public DateTime datetime;
        public string erromessage;
        public string type;
    }
}

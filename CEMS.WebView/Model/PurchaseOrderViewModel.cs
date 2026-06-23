
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using CEMS.DTO;


namespace CEMS.WebView.Model
{
    public class PurchaseOrderViewModel
    {
        public List<PurchaseOrderDTO> PurchaseOrder { get; set; }
        public List<PurchaseOrderDTONew> PurchaseOrderNew { get; set; }

        public List<POReplinishmentDTO> POReplinishment { get; set; }
        
        
    }
}
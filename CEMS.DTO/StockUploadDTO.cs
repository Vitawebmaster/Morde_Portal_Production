using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class StockUploadDTO
    {
        public string warehouse { get; set; }
        public string DealerID { get; set; }
        public StockUploadDTO()
        {
        }
        public StockUploadDTO(DataRow row)
        {
            closingstock =Convert.ToDecimal(row["Closing Stock"].ToString());
            //    warehouse = row["warehouse"].ToString();
            Description = row["Description"].ToString();
            MAP = row["MAP"].ToString();

            Stockvalue =Convert.ToDecimal( row["Stock value"].ToString());
            SAPCODE = row["SAP Code"].ToString();
        }
        public List<StockUploadDTO> StockDetails { get; set; }
        public decimal closingstock { get; set; }
        
        public string Description { get; set; }
        public string MAP { get; set; }
        public string SAPCODE { get; set; }
        public decimal Stockvalue { get; set; }
    }
}


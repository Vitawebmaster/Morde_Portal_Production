using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CEMS.DTO.SalesOrderUpload
{
    public class SODatadto
    {
        public SODatadto()
        {

        }
        public SODatadto(DataRow row)
        {
            SAPSONo = row["Sales Document Number"].ToString();
            SAPSOItemNo = row["Sales Document Item"].ToString();
            PONoID = row["Portal Id"].ToString();
            POItemNoID = row["Portal Item No"].ToString();
        }

        public string SAPSONo { get; set; }
        public string SAPSOItemNo { get; set; }
        public string PONoID { get; set; }
        public string POItemNoID { get; set; }

    }
}

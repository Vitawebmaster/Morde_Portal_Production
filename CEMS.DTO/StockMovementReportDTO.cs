using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class StockMovementReportDTO
    {
        public string searchval;
        public string searchtearm;
        public string searchtearm1;
        public Nullable<DateTime> Fromdate;
        public Nullable<DateTime> Todate;
        public int WHID;
        public string WHName;
        public string FrmDate;
        public string TDate;
    }
}

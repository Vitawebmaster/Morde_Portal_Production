using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class TourPlanDTO
    {
        public string TourName;
        public string Agenda;
        public string Location;
        public string StartDate;
        public string EndDate;
        public string Customerid;
        public string UserID;
        public string HeaderId;

        public string id;
        public string detailid;
        public string CustomerName;
        public string city;
        public string state;
        
        public string todate;
        public string status;
        public string iddetail { get; set; }


        public string gvagenta { get; set; }
        public string starttime { get; set; }
        public string endtime { get; set; }
        public string fromdate { get; set; }
        public int Index { get; set; }
        public string ChefRequired { get; set; }
        public string Customer { get; set; }

        public string chefreq_show { get; set; }
        public string ChefId { get; set; }
        public string ChefId_show { get; set; }
        public string customername { get; set; }


    }
}

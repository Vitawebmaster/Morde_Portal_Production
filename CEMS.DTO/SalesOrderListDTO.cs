using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class SalesOrderListDTO
    {
        public string Dealername;
        public string Customername;
        public int Status;
        public string Createdby;
        public int Salesorderno;
        public int Billno;
        public int Range;
        public int userID;
        public string DDLlStatus;
        public Nullable<DateTime> FromDate;
        public Nullable<DateTime> ToDate;
        public Nullable<DateTime> OnlyDate;
        public string FrmDate;
        public string TDate;
        public string ObjectType;
        //public DateTime FromDate;
        //public DateTime ToDate;

    }
}

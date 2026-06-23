using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class CreateDistributorTargetDto
    {
        public int ID;
        public int ASMTargetID;
        public int DistributorID;
        public int SEID;
        public int MethodID;
        public int LevelID;
        public int FromYearID;
        public int ToYearID;
        public int StatusID;
        public int DTHeaderID;
        public int ProductID;
        public decimal Percentage;
        public decimal Tonns;
        public decimal Revenue;
        public decimal BalancePercentage;
        public decimal OriginalTonns;
        public decimal OrginalRevenue;


        public int FromMonthID;
        public int ToMonthID;

      
    }
}

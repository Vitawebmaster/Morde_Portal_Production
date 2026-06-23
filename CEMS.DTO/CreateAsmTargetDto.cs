using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class CreateAsmTargetDto
    {
        public int ID;
        public int NationalTargetID;
        public int ASMID;
        public int MethodID;
        public int LevelID;
        public int FromYearID;
        public int ToYearID;
        public int StatusID;
        public DateTime WhenEntered;
        public DateTime WhenModified;
        public bool IsActive;
        public int AsmTargetID;
        public int ASMFeedBackHeaderID;
        public int ProductID;
        public decimal Tonns;
        public decimal Revenue;

        public decimal OriginalTonns;
        public decimal OriginalRevenue;

        public decimal percentage;
        public decimal BalancePercentage;
        public int AssignToLevelID;
        public string  LockStatus;
        public string LockBy;
        public int UserID;
        public int targetid;

        public int FromMonthID;
        public int ToMonthID;

    }
}

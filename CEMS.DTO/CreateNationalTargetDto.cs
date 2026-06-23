using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
   public class CreateNationalTargetDto
    {
        public int ID;
        public string TargetName;
        public int MethodID;
        public int LevelID;
        public int FromYearID;
        public int ToYearID;
     
        public int StatusID;
        public int FromMonthID;
        public int ToMonthID;
        public DateTime WhenEntered;
        public DateTime WhenModified;
        public bool IsActive;
        public int NationalTargetID;
        public int ProductID;
        public decimal Tonns;
        public decimal Revenue;
        public decimal CurrentyearTonns;
        public decimal LastyearPercentage;
        public int StateID;
        public int ItemID;
        public int AssignToLevelID;

    }
}

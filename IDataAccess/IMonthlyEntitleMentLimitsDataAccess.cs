using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface IMonthlyEntitleMentLimitsDataAccess
    {
       
        DataSet FillGrid();
        bool InsertMEL(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO);
        DataSet FillDesignationDropdown();
        bool UpdateMEL(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO);
        DataSet GetDescription(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO);
        bool ActivateDeactivate(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO);
        DataSet FillMonthlyEntitlements();
    }
}

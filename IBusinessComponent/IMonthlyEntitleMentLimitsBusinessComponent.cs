using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
    public interface IMonthlyEntitleMentLimitsBusinessComponent
    {
       
        DataSet FillGrid();
        bool InsertMEL(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO);
        DataSet FillDesignationDropdown();
        bool UpdateMEL(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO);
        DataSet GetDescription(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO);
        bool ActivateDeactivate(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO);
        //DataSet FillMonthlyEntitlements(object monthlyEntitleMentLimitsDTO);
        DataSet FillMonthlyEntitlements();
    }
}

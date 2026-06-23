using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;


namespace CEMS.BusinessComponent
{
    public class MonthlyEntitleMentLimitsBusinessComponent:IMonthlyEntitleMentLimitsBusinessComponent
    {
        IMonthlyEntitleMentLimitsDataAccess monthlyEntitleMentLimitsDataAccess = (new Resolver()).ResolverMonthlyEntitleMentLimitsDataAccess();
        public DataSet FillGrid()
        {
            return monthlyEntitleMentLimitsDataAccess.FillGrid();
        }
        public bool InsertMEL(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            return monthlyEntitleMentLimitsDataAccess.InsertMEL(monthlyEntitleMentLimitsDTO);
        }
        public DataSet FillDesignationDropdown()
        {
            return monthlyEntitleMentLimitsDataAccess.FillDesignationDropdown();

        }
        public bool UpdateMEL(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            return monthlyEntitleMentLimitsDataAccess.UpdateMEL(monthlyEntitleMentLimitsDTO);

        }
        public DataSet GetDescription(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            return monthlyEntitleMentLimitsDataAccess.GetDescription(monthlyEntitleMentLimitsDTO);
        }
       public bool ActivateDeactivate(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            return monthlyEntitleMentLimitsDataAccess.ActivateDeactivate(monthlyEntitleMentLimitsDTO);
        }
        public DataSet FillMonthlyEntitlements()
        {
            return monthlyEntitleMentLimitsDataAccess.FillMonthlyEntitlements();
        }
    }
}

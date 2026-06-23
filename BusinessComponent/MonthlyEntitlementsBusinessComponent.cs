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
   public class MonthlyEntitlementsBusinessComponent:IMonthlyEntitlementsBusinessComponent
    {
        IMonthlyEntitlementsDataAccess monthlyEntitlementsDataAccess = (new Resolver()).ResolverMonthlyEntitlementsDataAccess();

        public bool InsertMonthlyEntitlements(MonthlyEntitlementsDTO monthlyEntitlementsDTO)
        {
            return monthlyEntitlementsDataAccess.InsertMonthlyEntitlements(monthlyEntitlementsDTO);
        }

        public bool UpdateMonthlyEntitlements(MonthlyEntitlementsDTO monthlyEntitlementsDTO)
        {
            return monthlyEntitlementsDataAccess.UpdateMonthlyEntitlements(monthlyEntitlementsDTO);
        }

        public DataSet MonthlyEntitlementsDetails()
        {
            return monthlyEntitlementsDataAccess.MonthlyEntitlementsDetails();
        }

        public bool ActivateDeactivate(MonthlyEntitlementsDTO monthlyEntitlementsDTO)
        {
            return monthlyEntitlementsDataAccess.ActivateDeactivate(monthlyEntitlementsDTO);
        }
    }
}

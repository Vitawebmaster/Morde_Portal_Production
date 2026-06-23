using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface IMonthlyEntitlementsBusinessComponent
    {
        bool InsertMonthlyEntitlements(MonthlyEntitlementsDTO monthlyEntitlementsDTO);
        bool UpdateMonthlyEntitlements(MonthlyEntitlementsDTO monthlyEntitlementsDTO);
        DataSet MonthlyEntitlementsDetails();
        bool ActivateDeactivate(MonthlyEntitlementsDTO monthlyEntitlementsDTO);
    }
}

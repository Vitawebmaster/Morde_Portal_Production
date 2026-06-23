using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
    public class MonthlyEntitlementsPresenter : IMonthlyEntitlementsPresenter
    {
        IMonthlyEntitlementsBusinessComponent monthlyEntitlementsBusinessComponent = (new Resolver()).ResolverMonthlyEntitlementsBusinessComponent();

        public bool InsertMonthlyEntitlements(MonthlyEntitlementsDTO monthlyEntitlementsDTO)
        {
            return monthlyEntitlementsBusinessComponent.InsertMonthlyEntitlements(monthlyEntitlementsDTO);
        }

        public bool UpdateMonthlyEntitlements(MonthlyEntitlementsDTO monthlyEntitlementsDTO)
        {
            return monthlyEntitlementsBusinessComponent.UpdateMonthlyEntitlements(monthlyEntitlementsDTO);
        }

        public DataSet MonthlyEntitlementsDetails()
        {
            return monthlyEntitlementsBusinessComponent.MonthlyEntitlementsDetails();
        }

        public bool ActivateDeactivate(MonthlyEntitlementsDTO monthlyEntitlementsDTO)
        {
            return monthlyEntitlementsBusinessComponent.ActivateDeactivate(monthlyEntitlementsDTO);
        }
    }
}

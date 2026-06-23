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
     public class MonthlyEntitleMentLimitsPresenter:IMonthlyEntitleMentLimitsPresenter
    {
        
        IMonthlyEntitleMentLimitsBusinessComponent monthlyEntitleMentLimitsBusinessComponent = (new Resolver()).ResolverMonthlyEntitleMentLimitsBusinessComponent();
        public DataSet FillGrid()
        {
            return monthlyEntitleMentLimitsBusinessComponent.FillGrid();
        }
        public bool InsertMEL(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            return monthlyEntitleMentLimitsBusinessComponent.InsertMEL(monthlyEntitleMentLimitsDTO);
        }
        public DataSet FillDesignationDropdown()
        {
            return monthlyEntitleMentLimitsBusinessComponent.FillDesignationDropdown();
        }
        public bool UpdateMEL(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            return monthlyEntitleMentLimitsBusinessComponent.UpdateMEL(monthlyEntitleMentLimitsDTO);
        }
        public DataSet GetDescription(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            return monthlyEntitleMentLimitsBusinessComponent.GetDescription(monthlyEntitleMentLimitsDTO);
        }
      public  bool ActivateDeactivate(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            return monthlyEntitleMentLimitsBusinessComponent.ActivateDeactivate(monthlyEntitleMentLimitsDTO);
        }
     public DataSet FillMonthlyEntitlements()
        {
            return monthlyEntitleMentLimitsBusinessComponent.FillMonthlyEntitlements();
        }
    }
   
}

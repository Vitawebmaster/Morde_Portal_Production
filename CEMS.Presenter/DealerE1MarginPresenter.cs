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
   public class DealerE1MarginPresenter:IDealerE1MarginPresenter
    {
        IDealerE1MarginBusinessComponent dealerE1MarginBusinessComponent = (new Resolver()).ResolverDealerE1MarginBusinessComponent();

        public DataSet FillDropCustomerName(DealerE1MarginDTO dealerE1MarginDTO)
        {
            return dealerE1MarginBusinessComponent.FillDropCustomerName(dealerE1MarginDTO);
        }

        public bool InsertDealerE1Margin(DealerE1MarginDTO dealerE1MarginDTO)
        {
            return dealerE1MarginBusinessComponent.InsertDealerE1Margin(dealerE1MarginDTO);
        }

        public bool UpdateDealerE1Margin(DealerE1MarginDTO dealerE1MarginDTO)
        {
            return dealerE1MarginBusinessComponent.UpdateDealerE1Margin(dealerE1MarginDTO);
        }

        public DataSet DealerE1MarginDetails()
        {
            return dealerE1MarginBusinessComponent.DealerE1MarginDetails();
        }

        public bool ActivateDeactivate(DealerE1MarginDTO dealerE1MarginDTO)
        {
            return dealerE1MarginBusinessComponent.ActivateDeactivate(dealerE1MarginDTO);
        }
    }
}

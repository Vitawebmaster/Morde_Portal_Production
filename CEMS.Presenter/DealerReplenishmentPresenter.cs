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
    public class DealerReplenishmentPresenter : IDealerReplenishmentPresenter
    {
        IDealerReplenishmentBusinessComponent dealerReplenishmentBusinessComponent = (new Resolver()).ResolveDealerReplenishmentBusinessComponent();

        public DataSet FillDropDownWarehouse(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            return dealerReplenishmentBusinessComponent.FillDropDownWarehouse(dealerReplenishmentDTO);
        }

        public DataSet GetDealerName(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            return dealerReplenishmentBusinessComponent.GetDealerName(dealerReplenishmentDTO);
        }

        public bool InsertDealerReplenishment(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            return dealerReplenishmentBusinessComponent.InsertDealerReplenishment(dealerReplenishmentDTO);
        }

        public bool UpdateDealerReplenishment(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            return dealerReplenishmentBusinessComponent.UpdateDealerReplenishment(dealerReplenishmentDTO);
        }

        public bool ActivateDeactivate(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            return dealerReplenishmentBusinessComponent.ActivateDeactivate(dealerReplenishmentDTO);
        }

        public DataSet DealerReplenishmentDetails()
        {
            return dealerReplenishmentBusinessComponent.DealerReplenishmentDetails();
        }

       
    }
}

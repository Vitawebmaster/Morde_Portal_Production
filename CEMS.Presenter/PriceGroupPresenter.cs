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
   public class PriceGroupPresenter:IPriceGroupPresenter
    {
        IPriceGroupBusinessComponent priceGroupBusinessComponent = (new Resolver()).ResolverPriceGroupBusinessComponent();

        public DataSet PriceGroupDetails()
        {
            return priceGroupBusinessComponent.PriceGroupDetails();
        }

        public bool InsertPriceGroup(PriceGroupDTO priceGroupDTO)
        {
            return priceGroupBusinessComponent.InsertPriceGroup(priceGroupDTO);
        }

        public bool UpdatePriceGroup(PriceGroupDTO priceGroupDTO)
        {
            return priceGroupBusinessComponent.UpdatePriceGroup(priceGroupDTO);
        }

        public bool ActivateDeactivate(PriceGroupDTO priceGroupDTO)
        {
            return priceGroupBusinessComponent.ActivateDeactivate(priceGroupDTO);
        }
    }
}

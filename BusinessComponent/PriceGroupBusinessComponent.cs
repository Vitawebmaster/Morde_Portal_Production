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
   public class PriceGroupBusinessComponent:IPriceGroupBusinessComponent
    {
        IPriceGroupDataAccess priceGroupDataAccess = (new Resolver()).ResolverPriceGroupDataAccess();

        public DataSet PriceGroupDetails()
        {
            return priceGroupDataAccess.PriceGroupDetails();
        }

        public bool InsertPriceGroup(PriceGroupDTO priceGroupDTO)
        {
            return priceGroupDataAccess.InsertPriceGroup(priceGroupDTO);
        }

        public bool UpdatePriceGroup(PriceGroupDTO priceGroupDTO)
        {
            return priceGroupDataAccess.UpdatePriceGroup(priceGroupDTO);
        }

        public bool ActivateDeactivate(PriceGroupDTO priceGroupDTO)
        {
            return priceGroupDataAccess.ActivateDeactivate(priceGroupDTO);
        }
    }
}

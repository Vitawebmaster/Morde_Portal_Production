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
   public class DealerReplenishmentBusinessComponent:IDealerReplenishmentBusinessComponent
    {
        IDealerReplenishmentDataAccess dealerReplenishmentDataAccess = (new Resolver()).ResolveDealerReplenishmentDataAccess();

        public DataSet FillDropDownWarehouse(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            return dealerReplenishmentDataAccess.FillDropDownWarehouse(dealerReplenishmentDTO);
        }

        public DataSet GetDealerName(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            return dealerReplenishmentDataAccess.GetDealerName(dealerReplenishmentDTO);
        }

        public bool InsertDealerReplenishment(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            return dealerReplenishmentDataAccess.InsertDealerReplenishment(dealerReplenishmentDTO);
        }

        public bool UpdateDealerReplenishment(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            return dealerReplenishmentDataAccess.UpdateDealerReplenishment(dealerReplenishmentDTO);
        }

        public bool ActivateDeactivate(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            return dealerReplenishmentDataAccess.ActivateDeactivate(dealerReplenishmentDTO);
        }

        public DataSet DealerReplenishmentDetails()
        {
            return dealerReplenishmentDataAccess.DealerReplenishmentDetails();
        }

    }
}

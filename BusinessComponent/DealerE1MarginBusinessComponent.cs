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
   public class DealerE1MarginBusinessComponent:IDealerE1MarginBusinessComponent
    {
        IDealerE1MarginDataAccess dealerE1MarginDataAccess = (new Resolver()).ResolverDealerE1MarginDataAccess();

        public DataSet FillDropCustomerName(DealerE1MarginDTO dealerE1MarginDTO)
        {
            return dealerE1MarginDataAccess.FillDropCustomerName(dealerE1MarginDTO);
        }

        public bool InsertDealerE1Margin(DealerE1MarginDTO dealerE1MarginDTO)
        {
            return dealerE1MarginDataAccess.InsertDealerE1Margin(dealerE1MarginDTO);
        }

        public bool UpdateDealerE1Margin(DealerE1MarginDTO dealerE1MarginDTO)
        {
            return dealerE1MarginDataAccess.UpdateDealerE1Margin(dealerE1MarginDTO);
        }

        public DataSet DealerE1MarginDetails()
        {
            return dealerE1MarginDataAccess.DealerE1MarginDetails();
        }

        public bool ActivateDeactivate(DealerE1MarginDTO dealerE1MarginDTO)
        {
            return dealerE1MarginDataAccess.ActivateDeactivate(dealerE1MarginDTO);
        }
    }
}

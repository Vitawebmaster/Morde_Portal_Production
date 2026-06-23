using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface IDealerReplenishmentBusinessComponent
    {
        DataSet FillDropDownWarehouse(DealerReplenishmentDTO dealerReplenishmentDTO);
        DataSet GetDealerName(DealerReplenishmentDTO dealerReplenishmentDTO);
        bool InsertDealerReplenishment(DealerReplenishmentDTO dealerReplenishmentDTO);
        bool UpdateDealerReplenishment(DealerReplenishmentDTO dealerReplenishmentDTO);
        bool ActivateDeactivate(DealerReplenishmentDTO dealerReplenishmentDTO);
        DataSet DealerReplenishmentDetails();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface IDealerE1MarginDataAccess
    {
        DataSet FillDropCustomerName(DealerE1MarginDTO dealerE1MarginDTO);
        bool InsertDealerE1Margin(DealerE1MarginDTO dealerE1MarginDTO);
        bool UpdateDealerE1Margin(DealerE1MarginDTO dealerE1MarginDTO);
        DataSet DealerE1MarginDetails();
        bool ActivateDeactivate(DealerE1MarginDTO dealerE1MarginDTO);
    }
}

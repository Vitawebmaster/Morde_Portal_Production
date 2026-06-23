using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface IPriceGroupDataAccess
    {
        DataSet PriceGroupDetails();
        bool InsertPriceGroup(PriceGroupDTO priceGroupDTO);
        bool UpdatePriceGroup(PriceGroupDTO priceGroupDTO);
        bool ActivateDeactivate(PriceGroupDTO priceGroupDTO);
    }
}

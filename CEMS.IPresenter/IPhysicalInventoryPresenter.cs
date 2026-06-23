using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IPhysicalInventoryPresenter
    {
        DataSet GetWareHouseName(PhysicalInventoryDTO physicalinventory);
        DataSet GetSearchWareHouseName(PhysicalInventoryDTO physicalinventory);
        int ActivateDeactivate(PhysicalInventoryDTO physicalinventorydto);
        DataSet GetPhyStatus();
        DataSet GetDeactivateRecord(PhysicalInventoryDTO physicalinventorydto);
    }
}

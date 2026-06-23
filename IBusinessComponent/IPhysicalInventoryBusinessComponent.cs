using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface IPhysicalInventoryBusinessComponent
    {
        DataSet GetWareHouseName(PhysicalInventoryDTO physicalinventory);
        DataSet GetSearchWareHouseName(PhysicalInventoryDTO physicalinventory);
        int ActivateDeactivate(PhysicalInventoryDTO physicalinventory);

        DataSet GetDeactivateRecord(PhysicalInventoryDTO physicalinventory);
        DataSet GetPhyStatus();
    }
}

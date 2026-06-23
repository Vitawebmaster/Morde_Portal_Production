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
    public class PhysicalInventoryBusinessComponent : IPhysicalInventoryBusinessComponent
    {
        IPhysicalInventoryDataAccess physicalinventoryDataAccess = (new Resolver()).ResolverPhysicalInventoryDataAccess();

        public DataSet  GetWareHouseName(PhysicalInventoryDTO physicalinventory)
        {
            return physicalinventoryDataAccess.GetWareHouseName(physicalinventory);
        }


        public DataSet GetSearchWareHouseName(PhysicalInventoryDTO physicalinventory)
        {
            return physicalinventoryDataAccess.GetSearchWareHouseName(physicalinventory);
        }

        public DataSet GetPhyStatus()
        {
            return physicalinventoryDataAccess.GetPhyStatus();
        }
        public int ActivateDeactivate(PhysicalInventoryDTO physicalinventory)
        {
            return physicalinventoryDataAccess.ActivateDeactivate(physicalinventory);
        }
        public DataSet GetDeactivateRecord(PhysicalInventoryDTO physicalinventory)
        {
            return physicalinventoryDataAccess.GetDeactivateRecord(physicalinventory);
        }
    }
}

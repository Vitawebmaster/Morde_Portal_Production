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
    public class PhysicalInventoryPresenter : IPhysicalInventoryPresenter
    {
        IPhysicalInventoryBusinessComponent physicalinventoryBusinessComponent = (new Resolver()).ResolverPhysicalInventoryBusinessComponent();

        public DataSet GetWareHouseName(PhysicalInventoryDTO physicalinventory)
        {
            return physicalinventoryBusinessComponent.GetWareHouseName(physicalinventory);
        }


        public DataSet GetSearchWareHouseName(PhysicalInventoryDTO physicalinventory)
        {
            return physicalinventoryBusinessComponent.GetSearchWareHouseName(physicalinventory);
        }
        public DataSet GetPhyStatus()
        {
            return physicalinventoryBusinessComponent.GetPhyStatus();
        }
        public int ActivateDeactivate(PhysicalInventoryDTO physicalinventory)
        {
            return physicalinventoryBusinessComponent.ActivateDeactivate(physicalinventory);
        }
        public DataSet GetDeactivateRecord(PhysicalInventoryDTO physicalinventory)
        {
            return physicalinventoryBusinessComponent.GetDeactivateRecord(physicalinventory);
        }
    }
}

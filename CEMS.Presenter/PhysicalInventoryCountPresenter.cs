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
    public class PhysicalInventoryCountPresenter : IPhysicalInventoryCountPresenter
    {
        IPhysicalInventoryCountBusinessComponent physicalinventoryCountBusinessComponent = (new Resolver()).ResolverPhysicalInventoryCountBusinessComponent();
        public DataSet GetPhysicalInventoryNo(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            return physicalinventoryCountBusinessComponent.GetPhysicalInventoryNo(physicalinventoryCountdto);
        }
        public DataSet GetSearchPIDetails(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            return physicalinventoryCountBusinessComponent.GetSearchPIDetails(physicalinventoryCountdto);
        }
        public DataSet UPdatePIHDR(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            return physicalinventoryCountBusinessComponent.UPdatePIHDR(physicalinventoryCountdto);
        }
        public DataSet UPdatePIDetail(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            return physicalinventoryCountBusinessComponent.UPdatePIDetail(physicalinventoryCountdto);
        }
        public DataSet InsertStock(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            return physicalinventoryCountBusinessComponent.InsertStock(physicalinventoryCountdto);
        }
    }
}

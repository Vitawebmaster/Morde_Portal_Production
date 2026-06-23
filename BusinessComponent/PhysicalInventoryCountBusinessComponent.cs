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
    public class PhysicalInventoryCountBusinessComponent : IPhysicalInventoryCountBusinessComponent
    {
        IPhysicalInventoryCountDataAccess physicalinventoryCountDataAccess = (new Resolver()).ResolverPhysicalInventoryCountDataAccess();
        public DataSet GetPhysicalInventoryNo(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            return physicalinventoryCountDataAccess.GetPhysicalInventoryNo(physicalinventoryCountdto);
        }
        public DataSet GetSearchPIDetails(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            return physicalinventoryCountDataAccess.GetSearchPIDetails(physicalinventoryCountdto);
        }
        public DataSet UPdatePIHDR(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            return physicalinventoryCountDataAccess.UPdatePIHDR(physicalinventoryCountdto);
        }
        public DataSet UPdatePIDetail(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            return physicalinventoryCountDataAccess.UPdatePIDetail(physicalinventoryCountdto);
        }
        public DataSet InsertStock(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            return physicalinventoryCountDataAccess.InsertStock(physicalinventoryCountdto);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IPhysicalInventoryCountPresenter
    {
       DataSet GetPhysicalInventoryNo(PhysicalInventoryCountDTO physicalinventoryCountdto);
        DataSet GetSearchPIDetails(PhysicalInventoryCountDTO physicalinventoryCountdto);
        DataSet UPdatePIHDR(PhysicalInventoryCountDTO physicalinventoryCountdto);
        DataSet UPdatePIDetail(PhysicalInventoryCountDTO physicalinventoryCountdto);
        DataSet InsertStock(PhysicalInventoryCountDTO physicalinventoryCountdto);
    }
}

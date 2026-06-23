using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface IPhysicalInventoryApprovalBusinessComponent
    {
        DataSet GetPIDetailsNo(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto);

        DataSet GetSearchPIApprove(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto);

        DataSet ApprovePIHDR(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto);

        DataSet ApprovePIDetails(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto);
        DataSet GETMAP(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto);

        int ActivateDeactivate(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto);
    }
}

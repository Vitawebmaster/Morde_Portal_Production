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
    public class PhysicalInventoryApprovalBusinessComponent : IPhysicalInventoryApprovalBusinessComponent
    {
        IPhysicalInventoryApprovalDataAccess physicalinventoryapprovalDataAccess = (new Resolver()).ResolverPhysicalInventoryApprovalDataAccess();
        public DataSet GetPIDetailsNo(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalDataAccess.GetPIDetailsNo(physicalinventoryapprovaldto);
        }

        public DataSet GetSearchPIApprove(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalDataAccess.GetSearchPIApprove(physicalinventoryapprovaldto);
        }
        public DataSet ApprovePIHDR(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalDataAccess.ApprovePIHDR(physicalinventoryapprovaldto);
        }
        public DataSet ApprovePIDetails(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalDataAccess.ApprovePIDetails(physicalinventoryapprovaldto);
        }

        public DataSet GETMAP(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalDataAccess.GETMAP(physicalinventoryapprovaldto);
        }

        public int ActivateDeactivate(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalDataAccess.ActivateDeactivate(physicalinventoryapprovaldto);
        }
    }
}

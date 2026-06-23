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
    public class PhysicalInventoryApprovalPresenter : IPhysicalInventoryApprovalPresenter
    {
        IPhysicalInventoryApprovalBusinessComponent physicalinventoryapprovalBusinessComponent = (new Resolver()).ResolverPhysicalInventoryApprovalBusinessComponent();
        public DataSet GetPIDetailsNo(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalBusinessComponent.GetPIDetailsNo(physicalinventoryapprovaldto);
        }
        public DataSet GetSearchPIApprove(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalBusinessComponent.GetSearchPIApprove(physicalinventoryapprovaldto);
        }
        public DataSet ApprovePIHDR(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalBusinessComponent.ApprovePIHDR(physicalinventoryapprovaldto);
        }
        public DataSet ApprovePIDetails(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalBusinessComponent.ApprovePIDetails(physicalinventoryapprovaldto);
        }

        public DataSet GETMAP(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalBusinessComponent.GETMAP(physicalinventoryapprovaldto);
        }

        public int ActivateDeactivate(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            return physicalinventoryapprovalBusinessComponent.ActivateDeactivate(physicalinventoryapprovaldto);
        }
    }
}

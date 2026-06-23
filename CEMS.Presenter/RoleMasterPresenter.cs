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
    public class RoleMasterPresenter : IRoleMasterPresenter
    {
        IRoleMasterBusinessComponent roleMasterBusinessComponent = (new Resolver()).ResolveRoleMasterBusinessComponent();
        public bool ActivateDeactivate(RoleMasterDTO roleMasterDTO)
        {
            return roleMasterBusinessComponent.ActivateDeactivate(roleMasterDTO);
        }
        public DataSet GetDealerID()
        {
            return roleMasterBusinessComponent.GetDealerID();
        }
        public DataSet GetRolesDetails()
        {
            return roleMasterBusinessComponent.GetRolesDetails();
        }
        public bool InsertRoleDetails(RoleMasterDTO roleMasterDTO)
        {
            return roleMasterBusinessComponent.InsertRoleDetails(roleMasterDTO);
        }
        public bool UpdateRoleDetails(RoleMasterDTO roleMasterDTO)
        {
            return roleMasterBusinessComponent.UpdateRoleDetails(roleMasterDTO);
        }
    }
}

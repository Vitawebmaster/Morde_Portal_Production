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
    public class RoleMasterBusinessComponent : IRoleMasterBusinessComponent
    {
        IRoleMasterDataAccess roleMasterDataAccessComponent = (new Resolver()).ResolverRoleMasterDataAccess();
        public bool ActivateDeactivate(RoleMasterDTO roleMasterDTO)
        {
            return roleMasterDataAccessComponent.ActivateDeactivate(roleMasterDTO);
        }

        public DataSet GetDealerID()
        {
            return roleMasterDataAccessComponent.GetDealerID();
        }

        public DataSet GetRolesDetails()
        {
            return roleMasterDataAccessComponent.GetRolesDetails();
        }

        public bool InsertRoleDetails(RoleMasterDTO roleMasterDTO)
        {
            return roleMasterDataAccessComponent.InsertRoleDetails(roleMasterDTO);
        }

        public bool UpdateRoleDetails(RoleMasterDTO roleMasterDTO)
        {
            return roleMasterDataAccessComponent.UpdateRoleDetails(roleMasterDTO);
        }
    }
}

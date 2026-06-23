using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CEMS.IDataAccess
{
   public interface IRoleMasterDataAccess
    {
        bool ActivateDeactivate(DTO.RoleMasterDTO roleMasterDTO);

        System.Data.DataSet GetDealerID();

        System.Data.DataSet GetRolesDetails();

        bool InsertRoleDetails(DTO.RoleMasterDTO roleMasterDTO);

        bool UpdateRoleDetails(DTO.RoleMasterDTO roleMasterDTO);
    }
}

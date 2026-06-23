using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;


namespace CEMS.IBusinessComponent
{
    public interface IRoleMasterBusinessComponent
    {
        bool ActivateDeactivate(RoleMasterDTO roleMasterDTO);

        DataSet GetDealerID();

        DataSet GetRolesDetails();

        bool InsertRoleDetails(RoleMasterDTO roleMasterDTO);

        bool UpdateRoleDetails(RoleMasterDTO roleMasterDTO);
    }
}

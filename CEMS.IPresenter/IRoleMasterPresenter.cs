using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface IRoleMasterPresenter
    {
        bool ActivateDeactivate(RoleMasterDTO roleMasterDTO);
        DataSet GetDealerID();
        DataSet GetRolesDetails();
        bool InsertRoleDetails(RoleMasterDTO roleMasterDTO);
        bool UpdateRoleDetails(RoleMasterDTO roleMasterDTO);
    }
}

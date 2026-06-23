using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface IAccessModuleMasterPresenter
    {
        bool DeleteRoleAccessRelation(AccessModuleMasterDTO accessmodulemasterdto);
        DataSet GetModuleGridData();
        DataSet GetModules(AccessModuleMasterDTO accessmodulemasterdto);
        DataSet GetRole();
        DataSet GetTotalModules();
        bool InsertRoleAccessRelation(AccessModuleMasterDTO accessmodulemasterdto);
        bool Userrolemapping(AccessModuleMasterDTO accessmodulemasterdto);
      
    }
}

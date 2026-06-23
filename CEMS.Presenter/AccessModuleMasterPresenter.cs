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
    public class AccessModuleMasterPresenter : IAccessModuleMasterPresenter
    {
        IAccessModuleMasterBusinessComponent accessmodulemasterBusinessComponent = (new Resolver()).ResolverAccessModuleMasterBusinessComponent();
        public bool DeleteRoleAccessRelation(AccessModuleMasterDTO accessmodulemasterdto)
        {
            return accessmodulemasterBusinessComponent.DeleteRoleAccessRelation(accessmodulemasterdto);
        }
        public DataSet GetModuleGridData()
        {
            return accessmodulemasterBusinessComponent.GetModuleGridData();
        }
        public DataSet GetModules(AccessModuleMasterDTO accessmodulemasterdto)
        {
            return accessmodulemasterBusinessComponent.GetModules(accessmodulemasterdto);
        }
        public DataSet GetRole()
        {
            return accessmodulemasterBusinessComponent.GetRole();
        }
        public DataSet GetTotalModules()
        {
            return accessmodulemasterBusinessComponent.GetTotalModules();
        }
        public bool InsertRoleAccessRelation(AccessModuleMasterDTO accessmodulemasterdto)
        {
            return accessmodulemasterBusinessComponent.InsertRoleAccessRelation(accessmodulemasterdto);
        }

        public bool Userrolemapping(AccessModuleMasterDTO accessmodulemasterdto)
        {
            return accessmodulemasterBusinessComponent.Userrolemapping(accessmodulemasterdto);
        }


    }
}

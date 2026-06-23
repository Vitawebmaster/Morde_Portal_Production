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
    public class AccessModuleMasterBusinessComponent : IAccessModuleMasterBusinessComponent
    {
        IAccessModuleMasterDataAccess accessmodulemasterDataAcces = (new Resolver()).ResolverAccessModuleMasterDataAccess();
        public bool DeleteRoleAccessRelation(AccessModuleMasterDTO accessmodulemasterdto)
        {
            return accessmodulemasterDataAcces.DeleteRoleAccessRelation(accessmodulemasterdto);
        }

        public DataSet GetModuleGridData()
        {
            return accessmodulemasterDataAcces.GetModuleGridData();
        }   

        public DataSet GetModules(AccessModuleMasterDTO accessmodulemasterdto)
        {
            return accessmodulemasterDataAcces.GetModules(accessmodulemasterdto);
        }

        public DataSet GetRole()
        {
            return accessmodulemasterDataAcces.GetRole();
        }

        public DataSet GetTotalModules()
        {
            return accessmodulemasterDataAcces.GetTotalModules();
        }

        public bool InsertRoleAccessRelation(AccessModuleMasterDTO accessmodulemasterdto)
        {
            return accessmodulemasterDataAcces.InsertRoleAccessRelation(accessmodulemasterdto);
        }

        public bool Userrolemapping(AccessModuleMasterDTO accessmodulemasterdto)
        {
            return accessmodulemasterDataAcces.Userrolemapping(accessmodulemasterdto);
        }


       
    }
}

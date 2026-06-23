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
    public class BuildMasterBusinessComponent: IBuildMasterBusinessComponent
    {
        IBuilMasterDataAccess buildMastersDataAccessComponent = (new Resolver()).ResolveBuilMasterDataAccess();

       public DataSet GetBuildDetails()
        {
            return buildMastersDataAccessComponent.GetBuildDetails();
        }

        public bool UploadBuild(BuildMasterDTO buildmasterDTO)
        {
            return buildMastersDataAccessComponent.UploadBuild(buildmasterDTO);
        }

        public string ValidateAPKFile(BuildMasterDTO buildmasterDTO)
        {
            return buildMastersDataAccessComponent.ValidateAPKFile(buildmasterDTO);
        }


    }
}

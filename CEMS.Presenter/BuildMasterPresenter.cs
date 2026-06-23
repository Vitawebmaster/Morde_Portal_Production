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
   public class BuildMasterPresenter : IBuildMasterPresenter
    {
        IBuildMasterBusinessComponent BuildMasterBusinessComponent = (new Resolver()).ResolveBuildMasterBusinessComponent();
        public DataSet GetBuildDetails()
        {
            return BuildMasterBusinessComponent.GetBuildDetails();
        }

        public bool UploadBuild(BuildMasterDTO buildMasterDTO)
        {
            return BuildMasterBusinessComponent.UploadBuild(buildMasterDTO);
        }

        public string ValidateAPKFile(BuildMasterDTO buildMasterDTO)
        {
            return BuildMasterBusinessComponent.ValidateAPKFile(buildMasterDTO);
        }
    }

}

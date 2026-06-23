using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;


namespace CEMS.IBusinessComponent
{
   public interface IBuildMasterBusinessComponent
    {
        DataSet GetBuildDetails();
        bool UploadBuild(BuildMasterDTO buildmasterDTO);
        string ValidateAPKFile(BuildMasterDTO buildmasterDTO);
    }
}

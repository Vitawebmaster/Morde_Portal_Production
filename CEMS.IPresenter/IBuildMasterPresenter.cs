using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using CEMS.DTO;


namespace CEMS.IPresenter
{
    public interface IBuildMasterPresenter
    {
        DataSet GetBuildDetails();
        bool UploadBuild(BuildMasterDTO buildMasterDTO);
        string ValidateAPKFile(BuildMasterDTO buildMasterDTO);
    }
}

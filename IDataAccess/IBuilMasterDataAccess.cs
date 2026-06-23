using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface IBuilMasterDataAccess
    {
        DataSet GetBuildDetails();
        bool UploadBuild(BuildMasterDTO buildmasterDTO);
        string ValidateAPKFile(BuildMasterDTO buildmasterDTO);
    }
}

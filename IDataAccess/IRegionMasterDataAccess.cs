using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
   public interface IRegionMasterDataAccess
    {
        //bool ActivateDeactivate(RegionMasterDTO regionMasterDTO);//string RegionID, bool status

        System.Data.DataSet GetRegionDetails();

        System.Data.DataSet GetSearchRegion(RegionMasterDTO regionMasterDTO);//string searchTearm, string searchType

        bool InsertRegionDetails(RegionMasterDTO regionMasterDTO);//string RegionName

        bool UpdateRegionDetails(RegionMasterDTO regionMasterDTO);//string RegionID, string RegionName

        bool ActivateDeactivate(RegionMasterDTO regionMasterDTO);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
   public interface IRegionMasterBusinessComponent
    {
       bool ActivateDeactivate(RegionMasterDTO regionMasterDTO);

        System.Data.DataSet GetRegionDetails();

        System.Data.DataSet GetSearchRegion(RegionMasterDTO regionMasterDTO);

        bool InsertRegionDetails(RegionMasterDTO regionMasterDTO);

        bool UpdateRegionDetails(RegionMasterDTO regionMasterDTO);
    }
}

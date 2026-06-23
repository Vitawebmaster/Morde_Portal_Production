using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IRegionMasterPresenter
    {
       bool ActivateDeactivate(RegionMasterDTO regionMasterDTO);
        DataSet GetRegionDetails();
        DataSet GetSearchRegion(RegionMasterDTO regionMasterDTO);
        bool InsertRegionDetails(RegionMasterDTO regionMasterDTO);
        bool UpdateRegionDetails(RegionMasterDTO regionMasterDTO);
    }
}

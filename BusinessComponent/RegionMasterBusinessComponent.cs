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
    public class RegionMasterBusinessComponent : IRegionMasterBusinessComponent
    {
        IRegionMasterDataAccess regionMasterDataAccessComponent = (new Resolver()).resolverRegionMasterDataAccess();
        public bool ActivateDeactivate(RegionMasterDTO regionMasterDTO)
        {
            return regionMasterDataAccessComponent.ActivateDeactivate(regionMasterDTO);
        }
        public DataSet GetRegionDetails()
        {
            return regionMasterDataAccessComponent.GetRegionDetails();
        }
        public DataSet GetSearchRegion(RegionMasterDTO regionMasterDTO)
        {
            return regionMasterDataAccessComponent.GetSearchRegion(regionMasterDTO);
        }
        public bool InsertRegionDetails(RegionMasterDTO regionMasterDTO)
        {
            return regionMasterDataAccessComponent.InsertRegionDetails(regionMasterDTO);
        }
        public bool UpdateRegionDetails(RegionMasterDTO regionMasterDTO)
        {
            return regionMasterDataAccessComponent.UpdateRegionDetails(regionMasterDTO);
        }
    }
}

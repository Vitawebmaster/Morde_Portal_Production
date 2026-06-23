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
    public class RegionMasterPresenter : IRegionMasterPresenter
    {
        IRegionMasterBusinessComponent regionMasterBusinessComponent = (new Resolver()).ResolveRegionMasterBusinessComponent();

        public bool ActivateDeactivate(RegionMasterDTO regionMasterDTO)//string RegionID, bool status
        {
            return regionMasterBusinessComponent.ActivateDeactivate(regionMasterDTO);
        }

        public DataSet GetRegionDetails()
        {
            return regionMasterBusinessComponent.GetRegionDetails();
        }

        public DataSet GetSearchRegion(RegionMasterDTO regionMasterDTO)
        {
            return regionMasterBusinessComponent.GetSearchRegion(regionMasterDTO);
        }

        public bool InsertRegionDetails(RegionMasterDTO regionMasterDTO)
        {
            return regionMasterBusinessComponent.InsertRegionDetails(regionMasterDTO);
        }
        public bool UpdateRegionDetails(RegionMasterDTO regionMasterDTO)
        {
            return regionMasterBusinessComponent.UpdateRegionDetails(regionMasterDTO);
        }
    }
}

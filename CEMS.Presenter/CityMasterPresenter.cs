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
   public class CityMasterPresenter:ICityMasterPresenter
    {
        ICityMasterBusinessComponent cityMasterBusinessComponent = (new Resolver()).ResolverCityMasterBusinessComponent();

        public bool InsertCityDetails(CityMasterDTO cityMasterDTO)
        {
            return cityMasterBusinessComponent.InsertCityDetails(cityMasterDTO);
        }

        public bool UpdateCityDetails(CityMasterDTO cityMasterDTO)
        {
            return cityMasterBusinessComponent.UpdateCityDetails(cityMasterDTO);
        }

        public DataSet CitySearchDetails()
        {
            return cityMasterBusinessComponent.CitySearchDetails();
        }

        public bool ActivateDeactivate(CityMasterDTO cityMasterDTO)
        {
            return cityMasterBusinessComponent.ActivateDeactivate(cityMasterDTO);
        }

        public DataSet FillDropDownState()
        {
            return cityMasterBusinessComponent.FillDropDownState();
        }

        public DataSet CheckRegionCodeID(CityMasterDTO cityMasterDTO)
        {
            return cityMasterBusinessComponent.CheckRegionCodeID(cityMasterDTO);
        }
    }
}

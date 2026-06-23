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
    public class CityMasterBusinessComponent : ICityMasterBusinessComponent
    {
        ICityMasterDataAccess cityMasterDataAccess = (new Resolver()).ResolverCityMasterDataAccess();

        public bool InsertCityDetails(CityMasterDTO cityMasterDTO)
        {
            return cityMasterDataAccess.InsertCityDetails(cityMasterDTO);
        }

        public bool UpdateCityDetails(CityMasterDTO cityMasterDTO)
        {
            return cityMasterDataAccess.UpdateCityDetails(cityMasterDTO);
        }

        public DataSet CitySearchDetails()
        {
            return cityMasterDataAccess.CitySearchDetails();
        }

        public bool ActivateDeactivate(CityMasterDTO cityMasterDTO)
        {
            return cityMasterDataAccess.ActivateDeactivate(cityMasterDTO);
        }

        public DataSet FillDropDownState()
        {
            return cityMasterDataAccess.FillDropDownState();
        }

        public DataSet CheckRegionCodeID(CityMasterDTO cityMasterDTO)
        {
            return cityMasterDataAccess.CheckRegionCodeID(cityMasterDTO);
        }
    }
}

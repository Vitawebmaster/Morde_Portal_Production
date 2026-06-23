using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface ICityMasterDataAccess
    {
        bool InsertCityDetails(CityMasterDTO cityMasterDTO);
        bool UpdateCityDetails(CityMasterDTO cityMasterDTO);
        DataSet CitySearchDetails();
        bool ActivateDeactivate(CityMasterDTO cityMasterDTO);
        DataSet FillDropDownState();
        DataSet CheckRegionCodeID(CityMasterDTO cityMasterDTO);
    }
}

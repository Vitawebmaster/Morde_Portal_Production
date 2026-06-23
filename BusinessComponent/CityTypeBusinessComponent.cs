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
   public class CityTypeBusinessComponent : ICityTypeBusinessComponent
    {


        ICityTypeDataAccess cityTypeDataAccess = (new Resolver()).ResolveCityTypeDataAccess();

        public  bool InsertCityType(CityTypeDTO cityTypeDTO)
        {
            return cityTypeDataAccess.InsertCityType(cityTypeDTO);
        }
        public bool UpdateCityType(CityTypeDTO cityTypeDTO)
        {
            return cityTypeDataAccess.UpdateCityType(cityTypeDTO);
        }

        public DataSet CityTypeDetails()
        {
            return cityTypeDataAccess.CityTypeDetails();
        }
        public bool ActivateDeactivate(CityTypeDTO cityTypeDTO)
        {
            return cityTypeDataAccess.ActivateDeactivate(cityTypeDTO);
        }
    }
}

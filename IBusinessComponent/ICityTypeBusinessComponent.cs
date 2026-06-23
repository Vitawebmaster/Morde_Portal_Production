using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface ICityTypeBusinessComponent
    {
        bool InsertCityType(CityTypeDTO cityTypeDTO);
        bool UpdateCityType(CityTypeDTO cityTypeDTO);
        DataSet CityTypeDetails();
        bool ActivateDeactivate(CityTypeDTO cityTypeDTO);
    }
}

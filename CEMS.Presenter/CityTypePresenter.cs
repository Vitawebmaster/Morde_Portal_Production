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
    public class CityTypePresenter : ICityTypePresenter
    {
        ICityTypeBusinessComponent cityTypeBusinessComponent = (new Resolver()).ResolveCityTypeBusinessComponent();

        public bool InsertCityType(CityTypeDTO cityTypeDTO)
        {
            return cityTypeBusinessComponent.InsertCityType(cityTypeDTO);
        }


        public bool UpdateCityType(CityTypeDTO cityTypeDTO)
        {
            return cityTypeBusinessComponent.UpdateCityType(cityTypeDTO);
        }

        public DataSet CityTypeDetails()
        {
            return cityTypeBusinessComponent.CityTypeDetails();
        }

        public bool ActivateDeactivate(CityTypeDTO cityTypeDTO)
        {
            return cityTypeBusinessComponent.ActivateDeactivate(cityTypeDTO);
        }


    }           
                    
            
}

    


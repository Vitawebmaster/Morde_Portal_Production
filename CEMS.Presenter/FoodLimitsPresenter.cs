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
  public  class FoodLimitsPresenter:IFoodLimitsPresenter
    {
        IFoodLimitsBusinessComponent foodLimitsBusinessComponentt = (new Resolver()).ResolverFoodLimitsBusinessComponent();

        public   DataSet DesignationBind()
        {
            return foodLimitsBusinessComponentt.DesignationBind();
        }
        public DataSet FoodLimit()
        {
            return foodLimitsBusinessComponentt.FoodLimit();
        }
        public bool INSERTFoodLimits(FoodLimitsDTO foodLimitsDTO)
        {
            return foodLimitsBusinessComponentt.INSERTFoodLimits(foodLimitsDTO);
        }
        public bool UpdateFoodLimits(FoodLimitsDTO foodLimitsDTO)
        {
            return foodLimitsBusinessComponentt.UpdateFoodLimits(foodLimitsDTO);
        }
        public int ActivateDeactivate(FoodLimitsDTO foodLimitsDTO)
        {
            return foodLimitsBusinessComponentt.ActivateDeactivate(foodLimitsDTO);
        }
    }
}

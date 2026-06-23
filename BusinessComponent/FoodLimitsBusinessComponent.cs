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
   public class FoodLimitsBusinessComponent:IFoodLimitsBusinessComponent
    {
        IFoodLimitsDataAccess foodLimitsDataAccess = (new Resolver()).ResolveFoodLimitsDataAccess();
        public DataSet DesignationBind()
        {
            return foodLimitsDataAccess.DesignationBind();
        }
        public DataSet FoodLimit()
        {
            return foodLimitsDataAccess.FoodLimit();
        }
        public bool INSERTFoodLimits(FoodLimitsDTO foodLimitsDTO)
        {
            return foodLimitsDataAccess.INSERTFoodLimits(foodLimitsDTO);
        }
        public bool UpdateFoodLimits(FoodLimitsDTO foodLimitsDTO)
        {
            return foodLimitsDataAccess.UpdateFoodLimits(foodLimitsDTO);
        }
        public int ActivateDeactivate(FoodLimitsDTO foodLimitsDTO)
        {
            return foodLimitsDataAccess.ActivateDeactivate(foodLimitsDTO);
        }
    }
}

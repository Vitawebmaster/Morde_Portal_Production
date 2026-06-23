using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;


namespace CEMS.IPresenter
{
    public interface IFoodLimitsPresenter
    {
        DataSet DesignationBind();
        DataSet FoodLimit();
        bool INSERTFoodLimits(FoodLimitsDTO foodLimitsDTO);
        bool UpdateFoodLimits(FoodLimitsDTO foodLimitsDTO);
        int ActivateDeactivate(FoodLimitsDTO foodLimitsDTO);
    }
}

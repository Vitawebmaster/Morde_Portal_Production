using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IDataAccess
{
    public interface IFoodLimitsDataAccess
    {
        DataSet DesignationBind();
        DataSet FoodLimit();
        bool INSERTFoodLimits(FoodLimitsDTO foodLimitsDTO);
        bool UpdateFoodLimits(FoodLimitsDTO foodLimitsDTO);
        int ActivateDeactivate(FoodLimitsDTO foodLimitsDTO);
    }
}

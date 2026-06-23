using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface ILodgingLimitsDataAccess
    {
        DataSet DesignationBind();
        DataSet LodgingTypeBind();
        DataSet CityTypeBind();
        bool INSERTLodgingLimits(LodgingLimitsDTO lodgingLimitsDTO);
        bool UpdateLodgingLimits(LodgingLimitsDTO lodgingLimitsDTO);
        DataSet LodgingLimitsBind();
        int ActivateDeactivate(LodgingLimitsDTO lodgingLimitsDTO);
    }
}

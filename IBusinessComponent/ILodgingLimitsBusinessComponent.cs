using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
    public interface ILodgingLimitsBusinessComponent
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

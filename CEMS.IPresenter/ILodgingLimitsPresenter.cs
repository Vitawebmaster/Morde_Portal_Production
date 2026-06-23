using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface ILodgingLimitsPresenter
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

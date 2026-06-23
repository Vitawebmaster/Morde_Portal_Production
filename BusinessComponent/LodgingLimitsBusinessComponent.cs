using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using CEMS.DataAccessResolver;
using System.Data;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
    public class LodgingLimitsBusinessComponent : ILodgingLimitsBusinessComponent
    {
        ILodgingLimitsDataAccess lodgingLimitsDataAccess = (new Resolver()).ResolveLodgingLimitsDataAccess();
        public DataSet DesignationBind()
        {
            return lodgingLimitsDataAccess.DesignationBind();
        }
        public DataSet LodgingTypeBind()
        {
            return lodgingLimitsDataAccess.LodgingTypeBind();
        }
        public DataSet CityTypeBind()
        {
            return lodgingLimitsDataAccess.CityTypeBind();
        }
        public bool INSERTLodgingLimits(LodgingLimitsDTO lodgingLimitsDTO)
        {
            return lodgingLimitsDataAccess.INSERTLodgingLimits(lodgingLimitsDTO);
        }
        public bool UpdateLodgingLimits(LodgingLimitsDTO lodgingLimitsDTO)
        {
            return lodgingLimitsDataAccess.UpdateLodgingLimits(lodgingLimitsDTO);
        }
        public DataSet LodgingLimitsBind()
        {
            return lodgingLimitsDataAccess.LodgingLimitsBind();
        }
        public int ActivateDeactivate(LodgingLimitsDTO lodgingLimitsDTO)
        {
            return lodgingLimitsDataAccess.ActivateDeactivate(lodgingLimitsDTO);
        }
    }
}

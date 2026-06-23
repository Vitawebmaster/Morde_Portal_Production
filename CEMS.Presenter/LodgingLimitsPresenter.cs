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
    public class LodgingLimitsPresenter : ILodgingLimitsPresenter
    {
        ILodgingLimitsBusinessComponent lodgingLimitsBusinessComponent = (new Resolver()).ResolverLodgingLimitsBusinessComponent();
        public DataSet DesignationBind()
        {
            return lodgingLimitsBusinessComponent.DesignationBind();
        }
        public DataSet LodgingTypeBind()
        {
            return lodgingLimitsBusinessComponent.LodgingTypeBind();
        }
       public DataSet CityTypeBind()
        {
            return lodgingLimitsBusinessComponent.CityTypeBind();
        }
        public bool INSERTLodgingLimits(LodgingLimitsDTO lodgingLimitsDTO)
        {
            return lodgingLimitsBusinessComponent.INSERTLodgingLimits(lodgingLimitsDTO);
        }
       public  bool UpdateLodgingLimits(LodgingLimitsDTO lodgingLimitsDTO)
        {
            return lodgingLimitsBusinessComponent.UpdateLodgingLimits(lodgingLimitsDTO);
        }
       public DataSet LodgingLimitsBind()
        {
            return lodgingLimitsBusinessComponent.LodgingLimitsBind();
        }
        public int ActivateDeactivate(LodgingLimitsDTO lodgingLimitsDTO)
        {
            return lodgingLimitsBusinessComponent.ActivateDeactivate(lodgingLimitsDTO);
        }
    }
}

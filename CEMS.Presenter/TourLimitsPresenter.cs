using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.IBusinessComponent;
using CEMS.BusinessComponent.Resolver;

namespace CEMS.Presenter
{
   public class TourLimitsPresenter : ITourLimtsPresenter
    {
        ITourLimitsBusinessComponent tourLimitsBusinessComponent = (new Resolver()).ResolverTourLimitsBusinessComponent();
        public DataSet FillGrid()
        {
            return tourLimitsBusinessComponent.FillGrid();
        }
        public DataSet FillTourLimitsDropdown()
        {
            return tourLimitsBusinessComponent.FillTourLimitsDropdown();
        }

        public DataSet FillTourType()
        {
            return tourLimitsBusinessComponent.FillTourType();
        }
      public DataSet FillTransportType()
        {
            return tourLimitsBusinessComponent.FillTransportType();

        }

        public DataSet ModeOfTransportBind()
        {
            return tourLimitsBusinessComponent.ModeOfTransportBind();
        }
        public DataSet GetDescription(TourLimitsDTO tourLimitsDTO)
        {
            return tourLimitsBusinessComponent.GetDescription(tourLimitsDTO);
        }
        public bool INSERTTourLimits(TourLimitsDTO tourLimitsDTO)
        {
            return tourLimitsBusinessComponent.INSERTTourLimits(tourLimitsDTO);
        }
        public bool UpdateTourLimits(TourLimitsDTO tourLimitsDTO)
        {
            return tourLimitsBusinessComponent.UpdateTourLimits(tourLimitsDTO);
        }
        public int ActivateDeactivate(TourLimitsDTO tourLimitsDTO)
        {
            return tourLimitsBusinessComponent.ActivateDeactivate(tourLimitsDTO);
        }
        //public DataSet CheckData(TourLimitsDTO tourLimitsDTO)
        //{
        //    return tourLimitsBusinessComponent.CheckData(tourLimitsDTO);
        //}
    }
    

}

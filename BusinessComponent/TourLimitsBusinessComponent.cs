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
    public class TourLimitsBusinessComponent : ITourLimitsBusinessComponent

    {
        ITourLimitsDataAccess tourLimitsDataAccess = (new Resolver()).ResovlerTourLimitsDataAccess();
        public DataSet FillGrid()
        {
            return tourLimitsDataAccess.FillGrid();
        }
        public DataSet FillTourLimitsDropdown()
        {
            return tourLimitsDataAccess.FillTourLimitsDropdown();

        }
        public DataSet FillTourType()
        {
            return tourLimitsDataAccess.FillTourType();
        }
        public DataSet FillTransportType()
        {
            return tourLimitsDataAccess.FillTransportType();
        }
        public DataSet ModeOfTransportBind()
        {
            return tourLimitsDataAccess.ModeOfTransportBind();
        }
      public  DataSet GetDescription(TourLimitsDTO tourLimitsDTO)
        {
            return tourLimitsDataAccess.GetDescription(tourLimitsDTO);
        }
      public  bool INSERTTourLimits(TourLimitsDTO tourLimitsDTO)
        {
            return tourLimitsDataAccess.INSERTTourLimits(tourLimitsDTO);
        }
         public bool UpdateTourLimits(TourLimitsDTO tourLimitsDTO)
        {
            return tourLimitsDataAccess.UpdateTourLimits(tourLimitsDTO);
        }
      public  int ActivateDeactivate(TourLimitsDTO tourLimitsDTO)
        {
            return tourLimitsDataAccess.ActivateDeactivate(tourLimitsDTO);
        }
        //public DataSet CheckData(TourLimitsDTO tourLimitsDTO)
        //{
        //    return tourLimitsDataAccess.CheckData(tourLimitsDTO);
        //}
    }

}

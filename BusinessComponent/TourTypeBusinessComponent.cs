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
    public class TourTypeBusinessComponent : ITourTypeBusinessComponent
    {
        ITourTypeDataAccess tourTypeDataAccess = (new Resolver()).ResolverTypeTourDataAccess();

        public object TourTypeDataAccess { get; private set; }

        public bool INSERTTourType(TourTypeDTO tourTypeDTO)
        {
            return tourTypeDataAccess.INSERTTourType(tourTypeDTO);
        }
        public DataSet gridlines()
        {
            return tourTypeDataAccess.gridlines();
        }
      public  bool UpdateTourType(TourTypeDTO tourTypeDTO)
        {
            return tourTypeDataAccess.UpdateTourType(tourTypeDTO);
        }
        public bool ActivateDeactivate(TourTypeDTO tourTypeDTO)
        {
            return tourTypeDataAccess.ActivateDeactivate(tourTypeDTO);
        }
    }
}
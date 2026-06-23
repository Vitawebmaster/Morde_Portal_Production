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
    public class TourTypePresenter : ITourTypePresenter
    {
        ITourTypeBusinessComponent tourTypeBusinessComponent = (new Resolver()).ResolverTourTypeBusinessComponent();

        public bool INSERTTourType(TourTypeDTO tourTypeDTO)
        {
            return tourTypeBusinessComponent.INSERTTourType(tourTypeDTO);
        }
        public DataSet gridlines()
        {
            return tourTypeBusinessComponent.gridlines();
        }
      public  bool UpdateTourType(TourTypeDTO tourTypeDTO)
        {
            return tourTypeBusinessComponent.UpdateTourType(tourTypeDTO);

        }
        public bool ActivateDeactivate(TourTypeDTO tourTypeDTO)
        {
            return tourTypeBusinessComponent.ActivateDeactivate(tourTypeDTO);
        }
    }
}

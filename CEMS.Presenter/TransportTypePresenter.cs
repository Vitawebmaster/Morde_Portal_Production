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
   public class TransportTypePresenter:ITransportTypePresenter
    {
        ITransportTypeBusinessComponent transportTypeBusinessComponent = (new Resolver()).ResolverTransportTypeBusinessComponent();

        public bool InsertTransportType(TransportTypeDTO transportTypeDTO)
        {
            return transportTypeBusinessComponent.InsertTransportType(transportTypeDTO);
        }

        public bool UpdateTransportType(TransportTypeDTO transportTypeDTO)
        {
            return transportTypeBusinessComponent.UpdateTransportType(transportTypeDTO);
        }

        public DataSet TransportTypeDetails()
        {
            return transportTypeBusinessComponent.TransportTypeDetails();
        }

        public bool ActivateDeactivate(TransportTypeDTO transportTypeDTO)
        {
            return transportTypeBusinessComponent.ActivateDeactivate(transportTypeDTO);
        }
    }
}

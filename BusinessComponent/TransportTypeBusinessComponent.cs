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
   public class TransportTypeBusinessComponent:ITransportTypeBusinessComponent
    {
        ITransportTypeDataAccess transportTypeDataAccess = (new Resolver()).ResolverTransportTypeDataAccess();

        public bool InsertTransportType(TransportTypeDTO transportTypeDTO)
        {
            return transportTypeDataAccess.InsertTransportType(transportTypeDTO);
        }

        public bool UpdateTransportType(TransportTypeDTO transportTypeDTO)
        {
            return transportTypeDataAccess.UpdateTransportType(transportTypeDTO);
        }

        public DataSet TransportTypeDetails()
        {
            return transportTypeDataAccess.TransportTypeDetails();
        }

        public bool ActivateDeactivate(TransportTypeDTO transportTypeDTO)
        {
            return transportTypeDataAccess.ActivateDeactivate(transportTypeDTO);
        }
    }
}

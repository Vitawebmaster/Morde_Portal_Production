using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface ITransportTypeBusinessComponent
    {
        bool InsertTransportType(TransportTypeDTO transportTypeDTO);
        bool UpdateTransportType(TransportTypeDTO transportTypeDTO);
        DataSet TransportTypeDetails();
        bool ActivateDeactivate(TransportTypeDTO transportTypeDTO);
    }
}

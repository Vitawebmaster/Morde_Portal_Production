using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface IModeofTransportPresenter
    {
        DataSet ModeofTrans();
        bool Insert(ModeofTransferDTO modeofTransferDTO);
        bool Update(ModeofTransferDTO modeofTransferDTO);
        bool ActivateDeactivate(ModeofTransferDTO modeofTransferDTO);
        DataSet Transportype();
    }
}

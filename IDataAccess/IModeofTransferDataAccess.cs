using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CEMS.IDataAccess
{
    public interface IModeofTransferDataAccess
    {
        DataSet ModeofTrans();
        bool Insert(ModeofTransferDTO modeofTransferDTO);
        bool Update(ModeofTransferDTO modeofTransferDTO);
        bool ActivateDeactivate(ModeofTransferDTO modeofTransferDTO);
        DataSet Transportype();
    }
}

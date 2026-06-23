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
   public class ModeofTransportBusinessComponent:IModeofTransportBusinessComponent
    {
        IModeofTransferDataAccess modeofTransferDataAccess = (new Resolver()).ResolveModeofTransferDataAccess();


        public DataSet ModeofTrans()
        {
            return modeofTransferDataAccess.ModeofTrans();
        }

        public DataSet Transportype()
        {
            return modeofTransferDataAccess.Transportype();
        }

        public bool Insert(ModeofTransferDTO modeofTransferDTO)
        {
            return modeofTransferDataAccess.Insert(modeofTransferDTO);
        }
        public bool Update(ModeofTransferDTO modeofTransferDTO)
        {
            return modeofTransferDataAccess.Update(modeofTransferDTO);
        }
        public bool ActivateDeactivate(ModeofTransferDTO modeofTransferDTO)
        {
            return modeofTransferDataAccess.ActivateDeactivate(modeofTransferDTO);
        }
    }
}

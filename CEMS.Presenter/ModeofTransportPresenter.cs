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
    public class ModeofTransportPresenter:IModeofTransportPresenter
    {
        IModeofTransportBusinessComponent modeofTransportBusinessComponent = (new Resolver()).ResolverModeofTransportBusinessComponent();

        public DataSet ModeofTrans()
        {
            return modeofTransportBusinessComponent.ModeofTrans();
        }
        public bool Insert(ModeofTransferDTO modeofTransferDTO)
        {
            return modeofTransportBusinessComponent.Insert(modeofTransferDTO);
        }
        public bool Update(ModeofTransferDTO modeofTransferDTO)
        {
            return modeofTransportBusinessComponent.Update(modeofTransferDTO);
        }
        public bool ActivateDeactivate(ModeofTransferDTO modeofTransferDTO)
        {
            return modeofTransportBusinessComponent.ActivateDeactivate(modeofTransferDTO);
        }
        public DataSet Transportype()
        {
            return modeofTransportBusinessComponent.Transportype();
        }

    }
}

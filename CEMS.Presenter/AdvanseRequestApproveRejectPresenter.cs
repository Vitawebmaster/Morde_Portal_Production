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
    public class AdvanseRequestApproveRejectPresenter : IAdvanseRequestApproveRejectPresenter
    {
        IAdvanseRequestApproveRejectBusinessComponent AdvanseRequestApproveRejectBusinessComponent = (new Resolver()).ResolveAdvanseRequestApproveRejectBusinessComponent();
        public DataSet FillDataInControls()
        {
            return AdvanseRequestApproveRejectBusinessComponent.FillDataInControls();
        }

        public DataSet FillDataInDropDown()
        {
            return AdvanseRequestApproveRejectBusinessComponent.FillDataInDropDown();
        }

        public DataSet FillDataInGrid(String UID)
        {
            return AdvanseRequestApproveRejectBusinessComponent.FillDataInGrid(UID);
        }

        public bool UpdateManagerStatus(AdvanseRequestApproveRejectDTO advanseRequestApproveRejectDTO)
        {
            return AdvanseRequestApproveRejectBusinessComponent.UpdateManagerStatus(advanseRequestApproveRejectDTO);
        }
    }
}

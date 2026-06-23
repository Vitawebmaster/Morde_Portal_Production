using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IAdvanseRequestApproveRejectPresenter
    {
        DataSet FillDataInControls();

        DataSet FillDataInDropDown();

        DataSet FillDataInGrid(String UID);

        bool UpdateManagerStatus(AdvanseRequestApproveRejectDTO advanseRequestApproveRejectDTO);//string AdvReqId, string MngrStatusText, string ManagerComment, string MngrStatusID

    }
}

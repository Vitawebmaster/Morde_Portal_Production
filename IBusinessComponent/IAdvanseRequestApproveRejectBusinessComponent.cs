using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
   public interface IAdvanseRequestApproveRejectBusinessComponent
    {
        DataSet FillDataInControls();

        DataSet FillDataInDropDown();

        DataSet FillDataInGrid(String UID);

        bool UpdateManagerStatus(AdvanseRequestApproveRejectDTO advanseRequestApproveRejectDTO);
    }
}

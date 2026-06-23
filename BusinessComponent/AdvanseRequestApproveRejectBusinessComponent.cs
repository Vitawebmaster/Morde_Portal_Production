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
    public class AdvanseRequestApproveRejectBusinessComponent : IAdvanseRequestApproveRejectBusinessComponent
    {
        IAdvanseRequestApproveRejectDataAccess advanseRequestApproveRejectDataAccess = (new Resolver()).resolveAdvanseRequestApproveRejectDataAccess();
        public DataSet FillDataInControls()
        {
            return advanseRequestApproveRejectDataAccess.FillDataInControls();
        }

        public DataSet FillDataInDropDown()
        {
            return advanseRequestApproveRejectDataAccess.FillDataInDropDown();
        }
        public DataSet FillDataInGrid(String UID)
        {
            return advanseRequestApproveRejectDataAccess.FillDataInGrid(UID);
        }
        public bool UpdateManagerStatus(AdvanseRequestApproveRejectDTO advanseRequestApproveRejectDTO)
        {
            return advanseRequestApproveRejectDataAccess.UpdateManagerStatus(advanseRequestApproveRejectDTO);
        }
    }
}

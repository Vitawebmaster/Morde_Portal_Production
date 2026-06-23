using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
   public interface ILeave_ApprovalBusinessComponent
    {
        DataSet FillDatainGrid(string userID);

        DataSet FillDD();

        DataSet FillDataInControls(string LeaveID);

        bool UpdateManagerStatus(Leave_ApprovalDTO leave_ApprovalDTO);

        bool UpdateLeaveCount(Leave_ApprovalDTO leave_ApprovalDTO);
    }
}

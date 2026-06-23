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
    public class Leave_ApprovalBusinessComponent : ILeave_ApprovalBusinessComponent
    {

        ILeave_ApprovalDataAccess leave_ApprovalDataAccess = (new Resolver()).ResolverLeave_ApprovalDataAccess(); 
        public DataSet FillDatainGrid(string userID)
        {
            return leave_ApprovalDataAccess.FillDatainGrid(userID);
        }

        public DataSet FillDD()
        {
            return leave_ApprovalDataAccess.FillDD();
        }

        public DataSet FillDataInControls(string LeaveID)
        {
            return leave_ApprovalDataAccess.FillDataInControls(LeaveID);
        }

        public bool UpdateManagerStatus(Leave_ApprovalDTO leave_ApprovalDTO)
        {
            return leave_ApprovalDataAccess.UpdateManagerStatus(leave_ApprovalDTO);
        }

        public bool UpdateLeaveCount(Leave_ApprovalDTO leave_ApprovalDTO)
        {
            return leave_ApprovalDataAccess.UpdateLeaveCount(leave_ApprovalDTO);
        }
    }
}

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
   public class Leave_ApprovalPresenter : ILeave_ApprovalPresenter
    {
       ILeave_ApprovalBusinessComponent leave_ApprovalBusinessComponent = (new Resolver()).ResolverLeave_ApprovalBusinessComponent();
        
       public DataSet FillDatainGrid(string userID)
       {
           return leave_ApprovalBusinessComponent.FillDatainGrid(userID);
       }

       public DataSet FillDD()
       {
           return leave_ApprovalBusinessComponent.FillDD();
       }

       public DataSet FillDataInControls(string LeaveID)
       {
           return leave_ApprovalBusinessComponent.FillDataInControls(LeaveID);
       }

       public bool UpdateManagerStatus(Leave_ApprovalDTO leave_ApprovalDTO)
       {
           return leave_ApprovalBusinessComponent.UpdateManagerStatus(leave_ApprovalDTO);
       }

       public bool UpdateLeaveCount(Leave_ApprovalDTO leave_ApprovalDTO)
       {
           return leave_ApprovalBusinessComponent.UpdateLeaveCount(leave_ApprovalDTO);
       }
    }
}

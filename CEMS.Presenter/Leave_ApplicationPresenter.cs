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
    public class Leave_ApplicationPresenter : ILeave_ApplicationPresenter
    {
        //IAssignLeaveBusinessComponent assignLeaveBusinessComponent = (new Resolver()).ReolveAssignLeaveBusinessComponent();
        ILeave_ApplicationBusinessComponent leave_ApplicationBusinessComponent = (new Resolver()).ResolveLeave_ApplicationBusinessComponent();
        public DataSet FillDD()
        {
            return leave_ApplicationBusinessComponent.FillDD();
        }

        public DataSet FillDropDownList()
        {
            return leave_ApplicationBusinessComponent.FillDropDownList();
        }

        public bool InsLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            return leave_ApplicationBusinessComponent.InsLeaveApplication(leave_ApplicationDTO);
        }

        public DataSet ShowMyLeaveBalace(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            return leave_ApplicationBusinessComponent.ShowMyLeaveBalace(leave_ApplicationDTO);
        }


       public bool ActivateDeactivate(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            return leave_ApplicationBusinessComponent.ActivateDeactivate(leave_ApplicationDTO);
        }


       public bool UpdateLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            return leave_ApplicationBusinessComponent.UpdateLeaveApplication(leave_ApplicationDTO);
        }

       public DataSet CheckData(Leave_ApplicationDTO leave_ApplicationDTO)
       {
           return leave_ApplicationBusinessComponent.CheckData(leave_ApplicationDTO);
       }
    }
}

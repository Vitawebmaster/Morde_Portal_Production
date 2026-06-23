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
    public class AssignLeavePresenter : IAssignLeavePresenter
    {
        IAssignLeaveBusinessComponent assignLeaveBusinessComponent = (new Resolver()).ReolveAssignLeaveBusinessComponent();
        public DataSet FillDataInDropDown()
        {
            return assignLeaveBusinessComponent.FillDataInDropDown();
        }

        public bool InsertAssignLeave(AssignLeaveDTO assignLeaveDTO)//string Name, string AddLeaveForYear, string LeaveType, string LeaveTypeId, string LeaveDays1
        {
            return assignLeaveBusinessComponent.InsertAssignLeave(assignLeaveDTO);
        }

        public DataSet SearchData(AssignLeaveDTO assignLeaveDTO)//string LeaveType, string AddLeaveForYear, string Name
        {
            return assignLeaveBusinessComponent.SearchData(assignLeaveDTO);
        }

        public DataSet FillDataInGrid()
        {
            return assignLeaveBusinessComponent.FillDataInGrid();
        }

        public bool ActivateDeactivate(AssignLeaveDTO assignLeaveDTO)
        {
            return assignLeaveBusinessComponent.ActivateDeactivate(assignLeaveDTO);
        }
    }
}

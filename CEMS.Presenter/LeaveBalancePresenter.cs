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
    public class LeaveBalancePresenter : ILeaveBalancePresenter
    {
        ILeaveBalanceBusinessComponent leaveBalanceBusinessComponent = (new Resolver()).ReolveLeaveBalanceBusinessComponent();
        public DataSet FillDD(LeaveBalanceDTO leaveBalanceDTO)
        {
            return leaveBalanceBusinessComponent.FillDD(leaveBalanceDTO);
        }

        public DataSet ShowLeaveWithAssign(LeaveBalanceDTO leaveBalanceDTO)
        {
            return leaveBalanceBusinessComponent.ShowLeaveWithAssign(leaveBalanceDTO);
        }

        public DataSet FillDataInGrid(LeaveBalanceDTO leaveBalanceDTO)
        {
            return leaveBalanceBusinessComponent.FillDataInGrid(leaveBalanceDTO);
        }
    }
}

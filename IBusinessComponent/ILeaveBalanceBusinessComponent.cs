using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
   public interface ILeaveBalanceBusinessComponent
    {
        DataSet FillDD(LeaveBalanceDTO leaveBalanceDTO);

        DataSet ShowLeaveWithAssign(LeaveBalanceDTO leaveBalanceDTO);

        DataSet FillDataInGrid(LeaveBalanceDTO leaveBalanceDTO);
    }
}

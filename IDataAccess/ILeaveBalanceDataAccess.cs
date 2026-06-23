using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
   public interface ILeaveBalanceDataAccess
    {
        System.Data.DataSet FillDD(LeaveBalanceDTO leaveBalanceDTO);

        System.Data.DataSet ShowLeaveWithAssign(LeaveBalanceDTO leaveBalanceDTO);

        System.Data.DataSet FillDataInGrid(LeaveBalanceDTO leaveBalanceDTO);
    }


}

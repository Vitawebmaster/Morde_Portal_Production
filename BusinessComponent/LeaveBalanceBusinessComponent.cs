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
   public class LeaveBalanceBusinessComponent : ILeaveBalanceBusinessComponent
    {
       ILeaveBalanceDataAccess leaveBalanceDataAccess = (new Resolver()).ResolveLeaveBalanceDataAccess();
       public DataSet FillDD(LeaveBalanceDTO leaveBalanceDTO)
       {
           return leaveBalanceDataAccess.FillDD(leaveBalanceDTO);
       }

      public DataSet ShowLeaveWithAssign(LeaveBalanceDTO leaveBalanceDTO)
       {
           return leaveBalanceDataAccess.ShowLeaveWithAssign(leaveBalanceDTO);
       }

      public DataSet FillDataInGrid(LeaveBalanceDTO leaveBalanceDTO)
      {
          return leaveBalanceDataAccess.FillDataInGrid(leaveBalanceDTO);
      }
    }
}

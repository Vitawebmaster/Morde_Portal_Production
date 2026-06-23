using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
   public interface ILeave_ApplicationBusinessComponent
    {

        DataSet FillDD();

        DataSet FillDropDownList();

        bool InsLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO);

        DataSet ShowMyLeaveBalace(Leave_ApplicationDTO leave_ApplicationDTO);

        bool ActivateDeactivate(Leave_ApplicationDTO leave_ApplicationDTO);

        bool UpdateLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO);

        DataSet CheckData(Leave_ApplicationDTO leave_ApplicationDTO);
    }
}

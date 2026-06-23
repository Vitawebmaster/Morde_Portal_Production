using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface ILeave_ApplicationDataAccess
    {

        System.Data.DataSet FillDD();

        System.Data.DataSet FillDropDownList();

        bool InsLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO);

        System.Data.DataSet ShowMyLeaveBalace(Leave_ApplicationDTO leave_ApplicationDTO);

        bool ActivateDeactivate(Leave_ApplicationDTO leave_ApplicationDTO);

        bool UpdateLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO);

        System.Data.DataSet CheckData(Leave_ApplicationDTO leave_ApplicationDTO);
    }
}

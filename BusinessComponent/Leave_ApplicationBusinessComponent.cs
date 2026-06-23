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
    public class Leave_ApplicationBusinessComponent : ILeave_ApplicationBusinessComponent
    {
        ILeave_ApplicationDataAccess leave_ApplicationDataAccess = (new Resolver()).resolveLeave_ApplicationDataAccess();
        public DataSet FillDD()
        {
            return leave_ApplicationDataAccess.FillDD();
        }

        public DataSet FillDropDownList()
        {
            return leave_ApplicationDataAccess.FillDropDownList();
        }

        public bool InsLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            return leave_ApplicationDataAccess.InsLeaveApplication(leave_ApplicationDTO);
        }

        public DataSet ShowMyLeaveBalace(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            return leave_ApplicationDataAccess.ShowMyLeaveBalace(leave_ApplicationDTO);
        }


        public bool ActivateDeactivate(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            return leave_ApplicationDataAccess.ActivateDeactivate(leave_ApplicationDTO);
        }


        public bool UpdateLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            return leave_ApplicationDataAccess.UpdateLeaveApplication(leave_ApplicationDTO);
        }

        public DataSet CheckData(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            return leave_ApplicationDataAccess.CheckData(leave_ApplicationDTO);
        }
    }
}

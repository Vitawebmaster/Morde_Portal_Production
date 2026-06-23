using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;
using System.Data;
namespace CEMS.IPresenter
{
   public interface ILeave_ApplicationPresenter
    {
        DataSet FillDD();

        DataSet FillDropDownList();

        bool InsLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO);//string txtName, string txtAppliedDate, string txtDesignation, string ddlStatus, string txtLeaveFrom, string txtLeaveTo, string txtNoOfDays, string ddlDayType, string ddlHalfType, string ddlLeaveTypes, string ddlLeaveTypesID, string txtComment, string LeaveDays, string UID

        DataSet ShowMyLeaveBalace(Leave_ApplicationDTO leave_ApplicationDTO);//string UserName

        bool ActivateDeactivate(Leave_ApplicationDTO leave_ApplicationDTO);

        bool UpdateLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO);

        DataSet CheckData(Leave_ApplicationDTO leave_ApplicationDTO);
    }
}

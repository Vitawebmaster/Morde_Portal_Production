using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
    public interface IAssignLeaveBusinessComponent
    {
        DataSet FillDataInDropDown();

        bool InsertAssignLeave(AssignLeaveDTO assignLeaveDTO);

        DataSet SearchData(AssignLeaveDTO assignLeaveDTO);

        DataSet FillDataInGrid();

        bool ActivateDeactivate(AssignLeaveDTO assignLeaveDTO);
    }
}

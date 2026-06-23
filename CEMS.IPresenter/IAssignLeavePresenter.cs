using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IAssignLeavePresenter
    {
        DataSet FillDataInDropDown();

        bool InsertAssignLeave(AssignLeaveDTO assignLeaveDTO);

        DataSet SearchData(AssignLeaveDTO assignLeaveDTO);

        DataSet FillDataInGrid();

        bool ActivateDeactivate(AssignLeaveDTO assignLeaveDTO);
    }
}

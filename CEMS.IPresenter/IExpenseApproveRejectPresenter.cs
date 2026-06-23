using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IExpenseApproveRejectPresenter
    {
        DataSet FillDataInGrid(string ManagerID);

        bool UpdateManagerStatus(ExpenseApproveRejectDTO expenseApproveRejectDTO);
    }
}

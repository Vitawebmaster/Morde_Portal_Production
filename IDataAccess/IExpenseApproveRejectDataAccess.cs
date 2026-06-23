using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
   public interface IExpenseApproveRejectDataAccess
    {
        System.Data.DataSet FillDataInGrid(string ManagerID);

        bool UpdateManagerStatus(ExpenseApproveRejectDTO expenseApproveRejectDTO);//string ReportID, string MngrStatus, string ManagerComment

    }
}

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
    public class ExpenseApproveRejectBusinessComponent : IExpenseApproveRejectBusinessComponent
    {
        IExpenseApproveRejectDataAccess expenseApproveRejectDataAccessComponent = (new Resolver()).resolveExpenseApproveRejectDataAccess();
        public DataSet FillDataInGrid(string ManagerID)
        {
            return expenseApproveRejectDataAccessComponent.FillDataInGrid(ManagerID);
        }

        public bool UpdateManagerStatus(ExpenseApproveRejectDTO expenseApproveRejectDTO)
        {
            return expenseApproveRejectDataAccessComponent.UpdateManagerStatus(expenseApproveRejectDTO);
        }
    }
}

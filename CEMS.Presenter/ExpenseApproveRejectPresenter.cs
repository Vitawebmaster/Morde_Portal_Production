using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
    public class ExpenseApproveRejectPresenter : IExpenseApproveRejectPresenter
    {
        IExpenseApproveRejectBusinessComponent expenseApproveRejectBusinessComponent = (new Resolver()).ResolveExpenseApproveRejectBusinessComponent();
        public DataSet FillDataInGrid(string ManagerID)
        {
            return expenseApproveRejectBusinessComponent.FillDataInGrid(ManagerID);
        }

        public bool UpdateManagerStatus(ExpenseApproveRejectDTO expenseApproveRejectDTO)
        {
            return expenseApproveRejectBusinessComponent.UpdateManagerStatus(expenseApproveRejectDTO);
        }
    }
}

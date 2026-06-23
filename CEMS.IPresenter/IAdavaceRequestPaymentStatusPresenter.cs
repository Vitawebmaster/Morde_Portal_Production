using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IAdavaceRequestPaymentStatusPresenter
    {
        DataSet FillDataGrid();

        DataSet FillDataInDropDown();

        bool UpdateManagerPaymentStatus(AdavaceRequestPaymentStatusDTO adavaceRequestPaymentStatusDTO);//string AdvReqId, string FinanceStatus, string FinanceAmount, string FinanceComment, string FinanceStatusID
    }
}

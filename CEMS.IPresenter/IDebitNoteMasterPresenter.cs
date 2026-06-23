using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface IDebitNoteMasterPresenter
    {
        DataSet FillDDInvoiceNo();
        DataSet FillDDCustomerName();
        DataSet FillDDPoNo();

        DataSet InsertDebit(DebitNoteMasterDTO debitnotemasterDTO);

        DataSet GetDebitGrid(DebitNoteMasterDTO debitnotemasterDTO);

        DataSet FillTransaction();
    }
}

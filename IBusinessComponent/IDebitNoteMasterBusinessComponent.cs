using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
    public interface IDebitNoteMasterBusinessComponent
    {
        DataSet FillDDInvoiceNo();

        DataSet FillDDCustomerName();

        DataSet FillDDPoNo();

        DataSet InsertDebit(DebitNoteMasterDTO debitnotemasterDTO);

        DataSet GetDebitGrid(DebitNoteMasterDTO debitnotemasterDTO);

        DataSet FillTransaction();
    }
}

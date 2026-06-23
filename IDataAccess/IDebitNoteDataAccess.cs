using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
   public interface IDebitNoteDataAccess
    {
        DataSet GetVendorsInvoice(DebitNoteDTO debitnotedto);

        DataSet GetInvoicePO(DebitNoteDTO debitnotedto);

        int UpdateDebit(DebitNoteDTO debitnotedto);
    }
}

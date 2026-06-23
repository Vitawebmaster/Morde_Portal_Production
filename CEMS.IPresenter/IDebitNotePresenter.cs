using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IPresenter
{
   public interface IDebitNotePresenter
    {
       DataSet GetVendorsInvoice(DebitNoteDTO debitnotedto);
       DataSet GetInvoicePO(DebitNoteDTO debitnotedto);
       int UpdateDebit(DebitNoteDTO debitnotedto);
    }
}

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
    public class DebitNoteBusinessComponent : IDebitNoteBusinessComponent
    {
        IDebitNoteDataAccess debitnoteDataAcces = (new Resolver()).ResolverDebitNoteDataAccess();
       public DataSet GetVendorsInvoice(DebitNoteDTO debitnotedto)
         {
             return debitnoteDataAcces.GetVendorsInvoice(debitnotedto);
         }
       public DataSet GetInvoicePO(DebitNoteDTO debitnotedto)
       {
           return debitnoteDataAcces.GetInvoicePO(debitnotedto);
       }
       public int UpdateDebit(DebitNoteDTO debitnotedto)
       {
           return debitnoteDataAcces.UpdateDebit(debitnotedto);
       }

    }
}

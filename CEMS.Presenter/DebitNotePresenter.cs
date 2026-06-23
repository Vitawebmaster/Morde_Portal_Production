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
    public class DebitNotePresenter : IDebitNotePresenter
    {
        IDebitNoteBusinessComponent debitnoteBusinessComponent = (new Resolver()).ResolverDebitNoteBusinessComponent();
        public DataSet GetVendorsInvoice(DebitNoteDTO debitnotedto)
        {
            return debitnoteBusinessComponent.GetVendorsInvoice(debitnotedto);
        }
       public DataSet GetInvoicePO(DebitNoteDTO debitnotedto)
        {
            return debitnoteBusinessComponent.GetInvoicePO(debitnotedto);
        }
       public int UpdateDebit(DebitNoteDTO debitnotedto)
       {
           return debitnoteBusinessComponent.UpdateDebit(debitnotedto);
       }
    }
}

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
    public class CreditNotePresenter : ICreditNotePresenter
    {
        ICreditNoteBusinessComponent creditnoteBusinessComponent = (new Resolver()).ResolverCreditNoteBusinessComponent();
        public DataSet InsertCreditNote(CreditNoteDTO creditnotedto)
        {
            return creditnoteBusinessComponent.InsertCreditNote(creditnotedto);
        }
        public DataSet GetDeliveryNo(CreditNoteDTO creditnotedto)
        {
            return creditnoteBusinessComponent.GetDeliveryNo(creditnotedto);
        }
        public DataSet Getsalesorderno(CreditNoteDTO creditnotedto)
        {
            return creditnoteBusinessComponent.Getsalesorderno(creditnotedto);
        }
        public DataSet GetSearchCrDr(CreditNoteDTO creditnotedto)
        {
            return creditnoteBusinessComponent.GetSearchCrDr(creditnotedto);
        }
        public DataSet GetCustomerID(CreditNoteDTO creditnotedto)
        {
            return creditnoteBusinessComponent.GetCustomerID(creditnotedto);
        }
        public DataSet GetCreditGrid(CreditNoteDTO creditnotedto)
        {
            return creditnoteBusinessComponent.GetCreditGrid(creditnotedto);
        }
        public DataSet GetTranstionType(CreditNoteDTO creditnotedto)
        {
            return creditnoteBusinessComponent.GetTranstionType(creditnotedto);
        }
    }
}

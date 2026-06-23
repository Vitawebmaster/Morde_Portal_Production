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
    public class CreditNoteBuisinessComponent : ICreditNoteBusinessComponent
    {
        ICreditNoteDataAccess creditnoteDataAcces = (new Resolver()).ResolverCreditNoteDataAccess();
        public DataSet InsertCreditNote(CreditNoteDTO creditnotedto)
        {
            return creditnoteDataAcces.InsertCreditNote(creditnotedto);
        }
        public DataSet GetDeliveryNo(CreditNoteDTO creditnotedto)
        {
            return creditnoteDataAcces.GetDeliveryNo(creditnotedto);
        }
        public DataSet Getsalesorderno(CreditNoteDTO creditnotedto)
        {
            return creditnoteDataAcces.Getsalesorderno(creditnotedto);
        }
        public DataSet GetSearchCrDr(CreditNoteDTO creditnotedto)
        {
            return creditnoteDataAcces.GetSearchCrDr(creditnotedto);
        }
        public DataSet GetCustomerID(CreditNoteDTO creditnotedto)
        {
            return creditnoteDataAcces.GetCustomerID(creditnotedto);
        }
        public DataSet GetCreditGrid(CreditNoteDTO creditnotedto)
        {
            return creditnoteDataAcces.GetCreditGrid(creditnotedto);
        }
        public DataSet GetTranstionType(CreditNoteDTO creditnotedto)
        {
            return creditnoteDataAcces.GetTranstionType(creditnotedto);
        }
    }
}
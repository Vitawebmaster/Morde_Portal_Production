using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;
namespace CEMS.IDataAccess
{
    public interface ICreditNoteDataAccess
    {
        DataSet InsertCreditNote(CreditNoteDTO creditnotedto);

        DataSet GetDeliveryNo(CreditNoteDTO creditnotedto);

        DataSet Getsalesorderno(CreditNoteDTO creditnotedto);

        DataSet GetSearchCrDr(CreditNoteDTO creditnotedto);

        DataSet GetCustomerID(CreditNoteDTO creditnotedto);
        DataSet GetCreditGrid(CreditNoteDTO creditnotedto);
        DataSet GetTranstionType(CreditNoteDTO creditnotedto);
    }
}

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
   public class DebitNoteMasterPresenter : IDebitNoteMasterPresenter
    {
        IDebitNoteMasterBusinessComponent debitNoteMasterBusinessComponent = (new Resolver()).ResolverDebitNoteMasterBusinessComponent();
        public DataSet FillDDInvoiceNo()
        {
            return debitNoteMasterBusinessComponent.FillDDInvoiceNo();
        }
        public DataSet FillDDCustomerName()
       
        {
            return debitNoteMasterBusinessComponent.FillDDCustomerName();
        }
       public DataSet FillDDPoNo()
        {
            return debitNoteMasterBusinessComponent.FillDDPoNo();
        }
       public DataSet InsertDebit(DebitNoteMasterDTO debitnotemasterDTO)
       {
           return debitNoteMasterBusinessComponent.InsertDebit(debitnotemasterDTO);
       }

       public DataSet GetDebitGrid(DebitNoteMasterDTO debitnotemasterDTO)
       {
           return debitNoteMasterBusinessComponent.GetDebitGrid(debitnotemasterDTO);
       }

       public DataSet FillTransaction()
       {
           return debitNoteMasterBusinessComponent.FillTransaction();
       }
    }
}

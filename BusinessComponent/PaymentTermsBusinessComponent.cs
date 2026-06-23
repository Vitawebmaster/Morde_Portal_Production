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
   public class PaymentTermsBusinessComponent : IPaymentTermsBusinessComponent
    {
        IPaymentTermsDataAccess paymentTermsDataAccessComponent = (new Resolver()).ResolvePaymentTermsDataAccess();
        public DataSet GetSearchPT(PaymentTermsDTO paymenttermsDTO)
        {
            return paymentTermsDataAccessComponent.GetSearchPT(paymenttermsDTO);
        }
        public bool ActivateDeactivate(PaymentTermsDTO paymenttermsDTO)
        {
            return paymentTermsDataAccessComponent.ActivateDeactivate(paymenttermsDTO);
        }
        public bool InsertPT(PaymentTermsDTO paymenttermsDTO)
        {
            return paymentTermsDataAccessComponent.InsertPT(paymenttermsDTO);
        }
        public DataSet UOMDetails()
        {
            return paymentTermsDataAccessComponent.UOMDetails();
        }
        public bool UpdatePT(PaymentTermsDTO paymenttermsDTO)
        {
            return paymentTermsDataAccessComponent.UpdatePT(paymenttermsDTO);
        }
    }
}

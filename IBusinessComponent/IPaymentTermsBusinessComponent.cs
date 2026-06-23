using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface IPaymentTermsBusinessComponent
    {
        DataSet GetSearchPT(PaymentTermsDTO paymenttermsDTO);
        bool ActivateDeactivate(PaymentTermsDTO paymenttermsDTO);
        bool InsertPT(PaymentTermsDTO paymenttermsDTO);
        DataSet UOMDetails();
        bool UpdatePT(PaymentTermsDTO paymenttermsDTO);
    }
}

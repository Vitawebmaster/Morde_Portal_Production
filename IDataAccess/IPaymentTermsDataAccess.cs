using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface IPaymentTermsDataAccess
    {
        DataSet GetSearchPT(PaymentTermsDTO paymenttermsDTO);
        bool ActivateDeactivate(PaymentTermsDTO paymenttermsDTO);
        bool InsertPT(PaymentTermsDTO paymenttermsDTO);
       
        bool UpdatePT(PaymentTermsDTO paymenttermsDTO);
        DataSet UOMDetails();
    }
}

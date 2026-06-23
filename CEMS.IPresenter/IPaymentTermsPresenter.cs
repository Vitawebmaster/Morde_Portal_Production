using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using CEMS.DTO;
namespace CEMS.IPresenter
{
    public interface IPaymentTermsPresenter
    {
        bool ActivateDeactivate(PaymentTermsDTO paymenttermsDTO);
        DataSet GetSearchPT(PaymentTermsDTO paymenttermsDTO);
        bool InsertPT(PaymentTermsDTO paymenttermsDTO);
        DataSet UOMDetails();
        bool UpdatePT(PaymentTermsDTO paymenttermsDTO);
    }
}

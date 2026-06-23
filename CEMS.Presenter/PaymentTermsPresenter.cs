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
    public class PaymentTermsPresenter: IPaymentTermsPresenter
    {
        IPaymentTermsBusinessComponent paymenttermsBusinessComponent = (new Resolver()).ResolvePaymentTermsBusinessComponent();
        public bool ActivateDeactivate(PaymentTermsDTO paymenttermsDTO)
        {
            return paymenttermsBusinessComponent.ActivateDeactivate(paymenttermsDTO);
        }
        public DataSet GetSearchPT(PaymentTermsDTO paymenttermsDTO)
        {
            return paymenttermsBusinessComponent.GetSearchPT(paymenttermsDTO);
        }
        public bool InsertPT(PaymentTermsDTO paymenttermsDTO)
        {
            return paymenttermsBusinessComponent.InsertPT(paymenttermsDTO);
        }
        public DataSet UOMDetails()
        {
            return paymenttermsBusinessComponent.UOMDetails();
        }
        public bool UpdatePT(PaymentTermsDTO paymenttermsDTO)
        {
            return paymenttermsBusinessComponent.UpdatePT(paymenttermsDTO);
        }

    }
}


using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.BusinessComponent.Resolver;

namespace CEMS.Presenter
{
    public class DealerPOPaymentPresenter : IDealerPOPaymentPresenter
    {
        IDealerPOPaymentBusinessComponent dealerPOPaymentBusinessComponent = (new Resolver()).ResolverDealerPOPaymentBusinessComponent();
        public DataSet POPaymentDetails(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            return dealerPOPaymentBusinessComponent.POPaymentDetails(dealerpopaymentDTO);
        }
        public DataSet GetPaymentMode()
        {
            return dealerPOPaymentBusinessComponent.GetPaymentMode();
        }

        public DataSet GetStatusddl()
        {
            return dealerPOPaymentBusinessComponent.GetStatusddl();
        }
        public bool InsertPOPayment(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            return dealerPOPaymentBusinessComponent.InsertPOPayment(dealerpopaymentDTO);
        }
        public DataSet GetBalanceAmount(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            return dealerPOPaymentBusinessComponent.GetBalanceAmount(dealerpopaymentDTO);
        }
        public DataSet InsertIntoPOPayment(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            return dealerPOPaymentBusinessComponent.InsertIntoPOPayment(dealerpopaymentDTO);
        }
    }
}

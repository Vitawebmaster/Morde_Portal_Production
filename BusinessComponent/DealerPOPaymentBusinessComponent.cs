using CEMS.DataAccessResolver;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.BusinessComponent
{
    public class DealerPOPaymentBusinessComponent : IDealerPOPaymentBusinessComponent
    {
        IDealerPOPaymentDataAccess dealerPOPaymentDataAccess = (new Resolver()).ResolverDealerPOPaymentDataAccess();
        public DataSet POPaymentDetails(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            return dealerPOPaymentDataAccess.POPaymentDetails(dealerpopaymentDTO);
        }

        public DataSet GetPaymentMode()
        {
            return dealerPOPaymentDataAccess.GetPaymentMode();
        }

        public DataSet GetStatusddl()
        {
            return dealerPOPaymentDataAccess.GetStatusddl();
        }
        public bool InsertPOPayment(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            return dealerPOPaymentDataAccess.InsertPOPayment(dealerpopaymentDTO);
        }
        public DataSet GetBalanceAmount(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            return dealerPOPaymentDataAccess.GetBalanceAmount(dealerpopaymentDTO);
        }

        public DataSet InsertIntoPOPayment(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            return dealerPOPaymentDataAccess.InsertIntoPOPayment(dealerpopaymentDTO);
        }
    }
}

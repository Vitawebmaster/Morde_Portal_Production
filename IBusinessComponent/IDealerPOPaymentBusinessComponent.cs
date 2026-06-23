using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface IDealerPOPaymentBusinessComponent
    {
       DataSet POPaymentDetails(DealerPOPaymentDTO dealerpopaymentDTO);

        DataSet GetPaymentMode();

        DataSet GetStatusddl();

        bool InsertPOPayment(DealerPOPaymentDTO dealerpopaymentDTO);

        DataSet GetBalanceAmount(DealerPOPaymentDTO dealerpopaymentDTO);

        DataSet InsertIntoPOPayment(DealerPOPaymentDTO dealerpopaymentDTO);
    }
}

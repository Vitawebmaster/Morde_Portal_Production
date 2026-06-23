using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
   public interface IDealerPOPaymentDataAccess
    {
       DataSet POPaymentDetails(DealerPOPaymentDTO dealerpopaymentDTO);

        DataSet GetPaymentMode();

        DataSet GetStatusddl();
        bool InsertPOPayment(DealerPOPaymentDTO dealerpopaymentDTO);

        DataSet GetBalanceAmount(DealerPOPaymentDTO dealerpopaymentDTO);

        DataSet InsertIntoPOPayment(DealerPOPaymentDTO dealerpopaymentDTO);
    }
}

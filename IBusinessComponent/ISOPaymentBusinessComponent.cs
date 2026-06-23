using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface ISOPaymentBusinessComponent
    {
        DataSet GetPaymentMode();

       // DataSet GetSearch(SOPaymentDTO sopaymentdto);

      //  DataSet SOPaydetail();

        DataSet SOPaymentDetails(SOPaymentDTO sopaymentdto);

        DataSet GetBalnceSOPayment(SOPaymentDTO sopaymentdto);

       
        bool GetDMLSOPayment(SOPaymentDTO sopaymentdto);

        DataSet GetCustomerPaymentHistory(SOPaymentDTO sopaymentdto);

        DataSet GetStatusddl();
    }
}

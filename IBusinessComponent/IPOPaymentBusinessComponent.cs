using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;


namespace CEMS.IBusinessComponent
{
   public interface IPOPaymentBusinessComponent
    {
        DataSet GetSearchPayment(POPaymentDTO pOPaymentDTO);

        DataSet GetPOPaymentDetails();

        DataSet GetPaymentMode();

        DataSet GetVendors_POPayment(POPaymentDTO pOPaymentDTO);

        int InsertPOPayment(POPaymentDTO pOPaymentDTO);

        DataSet FillDataInGrid();
    }
}

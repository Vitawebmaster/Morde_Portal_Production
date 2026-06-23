using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IDataAccess
{
    public interface IPOPaymentDataAccess
    {
        DataSet GetSearchPayment(POPaymentDTO pOPaymentDTO);

        DataSet GetPOPaymentDetails();

        DataSet GetPaymentMode();

        DataSet GetVendors_POPayment(POPaymentDTO pOPaymentDTO);

        int InsertPOPayment(POPaymentDTO pOPaymentDTO);

        DataSet FillDataInGrid();
    }
}

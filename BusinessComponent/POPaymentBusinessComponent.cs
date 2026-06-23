using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
    public class POPaymentBusinessComponent :IPOPaymentBusinessComponent
    {
        IPOPaymentDataAccess pOPaymentDataAccess = (new Resolver()).ResolverPOPaymentDataAccess();
        public DataSet GetPOPaymentDetails()
        {
            return pOPaymentDataAccess.GetPOPaymentDetails();
        }
        public DataSet GetSearchPayment(POPaymentDTO pOPaymentDTO)
        
        {
            return pOPaymentDataAccess.GetSearchPayment(pOPaymentDTO);
        }

        public DataSet GetPaymentMode()
        {
            return pOPaymentDataAccess.GetPaymentMode();
        }

        public DataSet GetVendors_POPayment(POPaymentDTO pOPaymentDTO)
        {
            return pOPaymentDataAccess.GetVendors_POPayment(pOPaymentDTO);
        }

        public int InsertPOPayment(POPaymentDTO pOPaymentDTO)
        {
            return pOPaymentDataAccess.InsertPOPayment(pOPaymentDTO);
        }

        public DataSet FillDataInGrid()
        {
            return pOPaymentDataAccess.FillDataInGrid();
        }
    }
}

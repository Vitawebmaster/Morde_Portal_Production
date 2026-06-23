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
    public class SOPaymentBusinessComponent : ISOPaymentBusinessComponent
    {
        ISOPaymentDataAccess soPaymentDataAcces = (new Resolver()).ResolverSOPaymentDataAccess();
        public DataSet GetPaymentMode()
        {
            return soPaymentDataAcces.GetPaymentMode();
        }

        //public DataSet GetSearch(SOPaymentDTO sopaymentdto)
        //{
        //    return soPaymentDataAcces.GetSearch(sopaymentdto);
        //}

        //public DataSet SOPaydetail()
        //{
        //    return soPaymentDataAcces.SOPaydetail();
        //}

        public DataSet SOPaymentDetails(SOPaymentDTO sopaymentdto)
        {
            return soPaymentDataAcces.SOPaymentDetails(sopaymentdto);
        }
        public DataSet GetBalnceSOPayment(SOPaymentDTO sopaymentdto)
        {
            return soPaymentDataAcces.GetBalnceSOPayment(sopaymentdto);
        }
    

        public bool GetDMLSOPayment(SOPaymentDTO sopaymentdto)
        {
            return soPaymentDataAcces.GetDMLSOPayment(sopaymentdto);
        }

        public DataSet GetCustomerPaymentHistory(SOPaymentDTO sopaymentdto)
        {
            return soPaymentDataAcces.GetCustomerPaymentHistory(sopaymentdto);
        }

        public DataSet GetStatusddl()
        {
            return soPaymentDataAcces.GetStatusddl();
        }
    }
}

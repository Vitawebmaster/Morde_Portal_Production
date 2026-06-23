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
    public class SOPaymentPresenter : ISOPaymentPresenter
    {
        ISOPaymentBusinessComponent soPaymentBusinessComponent = (new Resolver()).ResolverSOPaymentBusinessComponent();
       public DataSet GetPaymentMode()
        {
            return soPaymentBusinessComponent.GetPaymentMode();
        }
       //public DataSet GetSearch(SOPaymentDTO sopaymentdto)
       // {
       //     return soPaymentBusinessComponent.GetSearch(sopaymentdto);
       // }
       //public DataSet SOPaydetail()
       // {
       //     return soPaymentBusinessComponent.SOPaydetail();
       // }
       public DataSet SOPaymentDetails(SOPaymentDTO sopaymentdto)
        {
            return soPaymentBusinessComponent.SOPaymentDetails(sopaymentdto);
        }
       public DataSet GetBalnceSOPayment(SOPaymentDTO sopaymentdto)
       {
           return soPaymentBusinessComponent.GetBalnceSOPayment(sopaymentdto);
       }
     

        public bool  GetDMLSOPayment(SOPaymentDTO sopaymentdto)
       {
           return soPaymentBusinessComponent.GetDMLSOPayment(sopaymentdto);
       }
        public DataSet GetCustomerPaymentHistory(SOPaymentDTO sopaymentdto)
        {
            return soPaymentBusinessComponent.GetCustomerPaymentHistory(sopaymentdto);
        }
        public DataSet GetStatusddl()
        {
            return soPaymentBusinessComponent.GetStatusddl();
        }
    }
}

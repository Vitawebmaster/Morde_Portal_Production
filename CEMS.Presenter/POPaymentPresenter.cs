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
    public class POPaymentPresenter : IPOPaymentPresenter
    {
        IPOPaymentBusinessComponent pOPaymentBusinessComponent = (new Resolver()).ResolverPOPaymentBusinessComponent();

        public DataSet GetPOPaymentDetails()
        {
            return pOPaymentBusinessComponent.GetPOPaymentDetails();
        }

        public DataSet GetSearchPayment(POPaymentDTO pOPaymentDTO)
        {
            return pOPaymentBusinessComponent.GetSearchPayment(pOPaymentDTO);
        }

        public DataSet GetPaymentMode()
        {
            return pOPaymentBusinessComponent.GetPaymentMode();
        }

        public DataSet GetVendors_POPayment(POPaymentDTO pOPaymentDTO)
        {
            return pOPaymentBusinessComponent.GetVendors_POPayment(pOPaymentDTO);
        }

        public int InsertPOPayment(POPaymentDTO pOPaymentDTO)
        {
            return pOPaymentBusinessComponent.InsertPOPayment(pOPaymentDTO);
        }

        public DataSet FillDataInGrid()
        {
            return pOPaymentBusinessComponent.FillDataInGrid();
        }
    }
}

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
   public class BillingListPresenter:IBillingListPresenter
    {
       IBillingListBusinessComponent billingListBusinessComponent = (new Resolver()).ResolverBillingListBusinessComponent();
       public DataSet FillGV(BillingListDTO billingListDTO)
       {
           return billingListBusinessComponent.FillGV(billingListDTO);
       }
    }
}

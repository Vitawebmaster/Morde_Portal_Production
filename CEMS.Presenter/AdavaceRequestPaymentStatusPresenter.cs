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
   public class AdavaceRequestPaymentStatusPresenter : IAdavaceRequestPaymentStatusPresenter
    {
       IAdavaceRequestPaymentStatusBusinessComponent adavaceRequestPaymentStatusBusinessComponent = (new Resolver()).ResolveAdavaceRequestPaymentStatusBusinessComponent();
       public DataSet FillDataGrid()
       {
           return adavaceRequestPaymentStatusBusinessComponent.FillDataGrid();
       }
       public DataSet FillDataInDropDown()
       {
           return adavaceRequestPaymentStatusBusinessComponent.FillDataInDropDown();
       }

       public bool UpdateManagerPaymentStatus(AdavaceRequestPaymentStatusDTO adavaceRequestPaymentStatusDTO)
       {
           return adavaceRequestPaymentStatusBusinessComponent.UpdateManagerPaymentStatus(adavaceRequestPaymentStatusDTO);
       }

    }
}

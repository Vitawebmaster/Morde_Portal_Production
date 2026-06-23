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
    public class PurchaseOrderListPresenter : IPurchaseOrderListPresenter
    {
        IPurchaseOrderListBusinessComponent purchaseOrderListBusinessComponent = (new Resolver()).ResolverPurchaseOrderListBusinessComponent();
        public DataSet GetPOlistDetails(PurchaseOrderListDTO purchaseOrderListDTO)
        {
            return purchaseOrderListBusinessComponent.GetPOlistDetails(purchaseOrderListDTO);
        }

        public DataSet GetPoStatus()
        {
            return purchaseOrderListBusinessComponent.GetPoStatus();
        }

    }
}

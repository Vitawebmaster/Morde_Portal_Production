using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System.Data;
using CEMS.DTO;

namespace CEMS.Presenter
{
  public  class CreateDeliveryPresenter:ICreateDeliveryPresenter
    {
        ICreateDeliveryBussinessComponent createdeliveryBussinessComponent = (new Resolver()).ResolveCreateDeliveryBusinessComponent();

        public DataSet FillGrid()
        {
            return createdeliveryBussinessComponent.FillGrid();
        }

        public DataSet FillGridCreateDelivery(CreateDeliveryDTO createDelivery)
        {
            // throw new NotImplementedException();
            return createdeliveryBussinessComponent.FillGridCreateDelivery(createDelivery);
        }

        public DataSet GetDeliveryItemDetails(CreateDeliveryDTO createDelivery)
        {
            //throw new NotImplementedException();
            return createdeliveryBussinessComponent.GetDeliveryItemDetails(createDelivery);
        }

        public DataSet InsertDeliveryHeader(CreateDeliveryDTO createDelivery)
        {
            //  throw new NotImplementedException();
            return createdeliveryBussinessComponent.InsertDeliveryHeader(createDelivery);
        }

        public DataSet InsertDeliveryItems(CreateDeliveryDTO createDelivery)
        {
            //  throw new NotImplementedException();
            return createdeliveryBussinessComponent.InsertDeliveryItems(createDelivery);
        }
    }
}

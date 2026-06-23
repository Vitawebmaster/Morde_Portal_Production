using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using CEMS.DataAccessResolver;
using System.Data;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
    public class CreateDeliveryBussinesComponent : ICreateDeliveryBussinessComponent
    {
        ICreateDeliveryDataAccess  createdeliveryDataAccess = (new Resolver()).ResolveCreateDeliveryDataAccess();
        public DataSet FillGrid()
        {
            //throw new NotImplementedException();
            return createdeliveryDataAccess.FillGrid();
        }

        public DataSet FillGridCreateDelivery(CreateDeliveryDTO createDelivery)
        {
            //throw new NotImplementedException();
            return createdeliveryDataAccess.FillGridCreateDelivery(createDelivery);
        }

        public DataSet GetDeliveryItemDetails(CreateDeliveryDTO createDelivery)
        {
            //throw new NotImplementedException();
            return createdeliveryDataAccess.GetDeliveryItemDetails(createDelivery);

        }

        public DataSet InsertDeliveryHeader(CreateDeliveryDTO createDelivery)
        {
            //throw new NotImplementedException();
            return createdeliveryDataAccess.InsertDeliveryHeader(createDelivery);
        }

        public DataSet InsertDeliveryItems(CreateDeliveryDTO createDelivery)
        {
            // throw new NotImplementedException();
            return createdeliveryDataAccess.InsertDeliveryItems(createDelivery);
        }
    }
}

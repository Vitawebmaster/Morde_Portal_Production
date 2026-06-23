using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
  public interface ICreateDeliveryPresenter
    {
        DataSet FillGrid();
        DataSet FillGridCreateDelivery(DTO.CreateDeliveryDTO createDelivery);
        DataSet InsertDeliveryHeader(DTO.CreateDeliveryDTO createDelivery);
        DataSet InsertDeliveryItems(DTO.CreateDeliveryDTO createDelivery);
        DataSet GetDeliveryItemDetails(DTO.CreateDeliveryDTO createDelivery);
    }
}

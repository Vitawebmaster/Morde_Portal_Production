using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IPurchaseOrderListPresenter
    {
       DataSet GetPOlistDetails(PurchaseOrderListDTO purchaseOrderListDTO );
        DataSet GetPoStatus();
    }
}

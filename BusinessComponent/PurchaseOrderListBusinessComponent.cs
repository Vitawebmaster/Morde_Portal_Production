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
    public class PurchaseOrderListBusinessComponent : IPurchaseOrderListBusinessComponent
    {
        IPurchaseOrderListDataAccess purchaseorderlistDataAccesst = (new Resolver()).ResolverPurchaseOrderListDataAccess();
        public DataSet GetPOlistDetails(PurchaseOrderListDTO purchaseOrderListDTO)
        {
            return purchaseorderlistDataAccesst.GetPOlistDetails(purchaseOrderListDTO);
        }
       public DataSet GetPoStatus()
        {
            return purchaseorderlistDataAccesst.GetPoStatus();
        }
    }
}

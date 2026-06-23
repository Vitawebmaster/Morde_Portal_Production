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
   public class BillingListBusinessComponent:IBillingListBusinessComponent
    {
       IBillingListDataAccess billingListDataAccess = (new Resolver()).ResolverBillingListDataAccess();
        public DataSet FillGV(BillingListDTO billingListDTO)
        {
            return billingListDataAccess.FillGV(billingListDTO);
        }
    }
}

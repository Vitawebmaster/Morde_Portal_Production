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
    public class GoodsIssueReversalBusinessComponent : IGoodsIssueReversalBusinessComponent
    {
        IGoodsIssueReversalDataAccess goodsissuereversalDataAcces = (new Resolver()).ResolverGoodsIssueReversalDataAccess();
        public DataSet InsertDeliveryID(GoodsIssueReversalDTO goodsissuereversaldto)
        {
            return goodsissuereversalDataAcces.InsertDeliveryID(goodsissuereversaldto);
        }
        public DataSet GIReversal_Web(GoodsIssueReversalDTO goodsissuereversaldto)
        {
            return goodsissuereversalDataAcces.GIReversal_Web(goodsissuereversaldto);
        }
       
    }
}

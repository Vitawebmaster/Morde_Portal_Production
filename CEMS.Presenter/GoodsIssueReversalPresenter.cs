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
    public class GoodsIssueReversalPresenter : IGoodsIssueReversalPresenter
    {
        IGoodsIssueReversalBusinessComponent goodsIssueReversalBusinessComponent = (new Resolver()).ResolverGoodsIssueReversalBusinessComponent();
        public DataSet InsertDeliveryID(GoodsIssueReversalDTO goodsissuereversaldto)
        {
            return goodsIssueReversalBusinessComponent.InsertDeliveryID(goodsissuereversaldto);
        }
        public DataSet GIReversal_Web(GoodsIssueReversalDTO goodsissuereversaldto)
        {
            return goodsIssueReversalBusinessComponent.GIReversal_Web(goodsissuereversaldto);
        }
        
    }
}

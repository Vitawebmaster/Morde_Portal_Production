using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using CEMS.IPresenter;
using System.Data;
using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;


namespace CEMS.Presenter
{
    public class GoodsIssuePresenter:IGoodIssuePresenter
    {
        IGoodsIssueBussinessComponent goodsIssueBusinessComponent = (new Resolver()).ResolveGoodsIssueBussinessCOmponent();
        public bool InsertGoodsIssue(DTO.GoodsIssueDTO giDTO)
        {
            return goodsIssueBusinessComponent.InsertGoodsIssue(giDTO);
        }

        public DataSet FillGridCreateDelivery(GoodsIssueDTO giDTO)
        {
            return goodsIssueBusinessComponent.FillGridCreateDelivery(giDTO);
        }
    }
}

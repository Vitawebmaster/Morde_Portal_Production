using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.IBusinessComponent;
using CEMS.DataAccessResolver;
using System.Data;

using CEMS.IDataAccess;
namespace CEMS.BusinessComponent
{
  public class GoodsIssueBussinessComponent:IGoodsIssueBussinessComponent
    {
        IGoodsIssueDataAccess giDataAccess = (new Resolver()).ResolveGoodsIssueDataAccess();
        public bool InsertGoodsIssue(DTO.GoodsIssueDTO giDTO)
        {
            return giDataAccess.InsertGoodsIssue(giDTO);
        }

        public DataSet FillGridCreateDelivery(DTO.GoodsIssueDTO giDTO)
        {
            return giDataAccess.FillGridCreateDelivery(giDTO);
        }
    }
}

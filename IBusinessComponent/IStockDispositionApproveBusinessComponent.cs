using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface IStockDispositionApproveBusinessComponent
    {
        DataSet getWareHouse();

        DataSet StockDisposeDispay1(StockDispositionApprovalDTO stockDispositionApprovalDTO);

        DataSet GetUOM();

        DataSet GetReasonCode();

        DataSet StockDispositionRequestReject(StockDispositionApprovalDTO stockDispositionApprovalDTO);

        DataSet StockDispositionRequestAprrove(StockDispositionApprovalDTO stockDispositionApprovalDTO);

        DataSet GETMAP(StockDispositionApprovalDTO stockDispositionApprovalDTO);
    }
}

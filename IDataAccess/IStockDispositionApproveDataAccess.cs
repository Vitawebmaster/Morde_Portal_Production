using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IDataAccess
{
    public interface IStockDispositionApproveDataAccess
    {
        DataSet GetUOM();



        DataSet getWareHouse();

        //DataSet StockDisposeDispay1();

        DataSet GetReasonCode();

        DataSet StockDispositionRequestReject(StockDispositionApprovalDTO stockDispositionApprovalDTO);

        DataSet StockDispositionRequestAprrove(StockDispositionApprovalDTO stockDispositionApprovalDTO);
        DataSet GETMAP(StockDispositionApprovalDTO stockDispositionApprovalDTO);
        DataSet StockDisposeDispay1(StockDispositionApprovalDTO stockDispositionApprovalDTO);
    }
}

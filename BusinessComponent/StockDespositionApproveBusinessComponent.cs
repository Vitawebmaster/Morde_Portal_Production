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
    public class StockDespositionApproveBusinessComponent : IStockDispositionApproveBusinessComponent
    {
        IStockDispositionApproveDataAccess stockDispositionApproveDataAccess = (new Resolver()).ResolverstockdispositionApproveDataAccess();
        public DataSet GetUOM()
        {
            return stockDispositionApproveDataAccess.GetUOM();
        }
        public DataSet getWareHouse()
        {
            return stockDispositionApproveDataAccess.getWareHouse();
        }
        public DataSet StockDisposeDispay1(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            return stockDispositionApproveDataAccess.StockDisposeDispay1(stockDispositionApprovalDTO);
        }

        public DataSet GetReasonCode()
        {
            return stockDispositionApproveDataAccess.GetReasonCode();
        }
        public DataSet StockDispositionRequestReject(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            return stockDispositionApproveDataAccess.StockDispositionRequestReject(stockDispositionApprovalDTO);
        }
        public DataSet StockDispositionRequestAprrove(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            return stockDispositionApproveDataAccess.StockDispositionRequestAprrove(stockDispositionApprovalDTO);
        }
        public DataSet GETMAP(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            return stockDispositionApproveDataAccess.GETMAP(stockDispositionApprovalDTO);
        }

    }
}

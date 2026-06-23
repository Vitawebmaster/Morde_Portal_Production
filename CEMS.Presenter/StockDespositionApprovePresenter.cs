using CEMS.BusinessComponent.Resolver;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.Presenter
{

    public class StockDespositionApprovePresenter : IStockDespositionApprovePresenter
    {
        IStockDispositionApproveBusinessComponent IstockDespositionApprovePresenter = (new Resolver()).ResolveStockDispositionApproveBusinessComponent();
        public DataSet getWareHouse()
        {
            return IstockDespositionApprovePresenter.getWareHouse();
        }
        public DataSet StockDisposeDispay1(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            return IstockDespositionApprovePresenter.StockDisposeDispay1(stockDispositionApprovalDTO);
        }
        public DataSet GetUOM()
        {
            return IstockDespositionApprovePresenter.GetUOM();
        }
        public DataSet GetReasonCode()
        {
            return IstockDespositionApprovePresenter.GetReasonCode();
        }
        public DataSet StockDispositionRequestReject(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            return IstockDespositionApprovePresenter.StockDispositionRequestReject(stockDispositionApprovalDTO);
        }
        public DataSet StockDispositionRequestAprrove(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            return IstockDespositionApprovePresenter.StockDispositionRequestAprrove(stockDispositionApprovalDTO);
        }
        public DataSet GETMAP(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            return IstockDespositionApprovePresenter.GETMAP(stockDispositionApprovalDTO);
        }
    }
}

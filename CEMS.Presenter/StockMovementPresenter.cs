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
   public class StockMovementPresenter : IStockMovementPresenter
    {
       IStockMovementBusinessComponent IstockDespositionApprovePresenter = (new Resolver()).ResolveIStockMovementBusinessComponent();
        public DataSet getWareHouse(StockMovementDTO stockMovementDTO)
        {
            return IstockDespositionApprovePresenter.getWareHouse(stockMovementDTO);
        }
        public DataSet GetStockMovementListGrid(StockMovementDTO stockMovementDTO)
        {
            return IstockDespositionApprovePresenter.GetStockMovementListGrid(stockMovementDTO);
        }
        public DataSet InsertStockMovement(StockMovementDTO stockMovementDTO)
        {
            return IstockDespositionApprovePresenter.InsertStockMovement(stockMovementDTO);
        }
    }
}

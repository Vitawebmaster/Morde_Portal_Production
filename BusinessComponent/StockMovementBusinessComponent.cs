using CEMS.DataAccessResolver;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.BusinessComponent
{
    public class StockMovementBusinessComponent : IStockMovementBusinessComponent
    {
        IStockMovementDataAccess StockDispositionRequestDataAccess = (new Resolver()).ResolvestockMovementDataAccess();
        public DataSet getWareHouse(StockMovementDTO stockMovementDTO)
        {
            return StockDispositionRequestDataAccess.getWareHouse(stockMovementDTO);
        }
        public DataSet GetStockMovementListGrid(StockMovementDTO stockMovementDTO)
        {
            return StockDispositionRequestDataAccess.GetStockMovementListGrid(stockMovementDTO);
        }
        public DataSet InsertStockMovement(StockMovementDTO stockMovementDTO)
        {
            return StockDispositionRequestDataAccess.InsertStockMovement(stockMovementDTO);
        }
    }
}

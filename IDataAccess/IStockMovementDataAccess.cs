using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IDataAccess
{
   public interface IStockMovementDataAccess
    {
       DataSet getWareHouse(StockMovementDTO stockMovementDTO);

       DataSet GetStockMovementListGrid(StockMovementDTO stockMovementDTO);

       DataSet InsertStockMovement(StockMovementDTO stockMovementDTO);
    }
}

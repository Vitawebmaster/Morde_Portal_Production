using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IBusinessComponent
{
  public interface IStockMovementBusinessComponent
    {
       DataSet getWareHouse(StockMovementDTO stockMovementDTO);

       DataSet GetStockMovementListGrid(StockMovementDTO stockMovementDTO);

       DataSet InsertStockMovement(StockMovementDTO stockMovementDTO);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
   public interface IStockDisplayDataAccess
    {
        DataSet SearchStockDisplay(StockDisplayDTO stocklistingdto);

        DataSet SearchWHNameNo();

        
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
   public interface IStockDispositionRequestDataAccess
    {
        DataSet GetUOM();

        DataSet getWareHouse(StockDispositionRequestDTO stockdispositionrequestdto);

        DataSet StockDisposeDispay(StockDispositionRequestDTO stockdispositionrequestdto);

        DataSet StockDisposeSearch(StockDispositionRequestDTO stockdispositionrequestdto);

        DataSet GetReasonCode();

        DataSet InsertStockDispose(StockDispositionRequestDTO stockdispositionrequestdto);
    }
}

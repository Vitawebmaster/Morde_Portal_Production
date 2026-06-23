using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface IStockDispositionRequestBusinessComponent
    {
        DataSet GetUOM();

        DataSet getWareHouse(StockDispositionRequestDTO stockdispositionrequestdto);

        DataSet StockDisposeDispay(StockDispositionRequestDTO stockdispositionrequestdto);

        DataSet StockDisposeSearch(StockDispositionRequestDTO stockdispositionrequestdto);

        DataSet GetReasonCode();

        DataSet InsertStockDispose(StockDispositionRequestDTO stockdispositionrequestdto);
    }
}

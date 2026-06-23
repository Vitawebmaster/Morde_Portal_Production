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
    public class StockDispositionRequestBusinessComponent : IStockDispositionRequestBusinessComponent
    {

        IStockDispositionRequestDataAccess StockDispositionRequestDataAccess = (new Resolver()).ResolverStockDispositionRequestDataAccess();
       public DataSet GetUOM()
        {
            return StockDispositionRequestDataAccess.GetUOM();
       }

       public DataSet getWareHouse(StockDispositionRequestDTO stockdispositionrequestdto)
       {
           return StockDispositionRequestDataAccess.getWareHouse(stockdispositionrequestdto);
       }
       public DataSet StockDisposeDispay(StockDispositionRequestDTO stockdispositionrequestdto)
       {
           return StockDispositionRequestDataAccess.StockDisposeDispay(stockdispositionrequestdto);
       }
       public DataSet StockDisposeSearch(StockDispositionRequestDTO stockdispositionrequestdto)
       {
           return StockDispositionRequestDataAccess.StockDisposeSearch(stockdispositionrequestdto);
       }
       public DataSet GetReasonCode()
       {
           return StockDispositionRequestDataAccess.GetReasonCode();
       }
       public DataSet InsertStockDispose(StockDispositionRequestDTO stockdispositionrequestdto)
       {
           return StockDispositionRequestDataAccess.InsertStockDispose(stockdispositionrequestdto);
       }
    }
}

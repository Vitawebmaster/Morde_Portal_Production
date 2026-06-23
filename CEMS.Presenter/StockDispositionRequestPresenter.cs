using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;


namespace CEMS.Presenter
{
    public class StockDispositionRequestPresenter : IStockDispositionRequestPresenter
    {
        IStockDispositionRequestBusinessComponent stockdispositionrequestBusinessComponent = (new Resolver()).ResolverStockDispositionRequestBusinessComponent();
        public DataSet GetUOM()
        {
            return stockdispositionrequestBusinessComponent.GetUOM();
        }
        public DataSet getWareHouse(StockDispositionRequestDTO stockdispositionrequestdto)
        {
            return stockdispositionrequestBusinessComponent.getWareHouse(stockdispositionrequestdto);
        }
      public  DataSet StockDisposeDispay(StockDispositionRequestDTO stockdispositionrequestdto)
        { 
         return stockdispositionrequestBusinessComponent.StockDisposeDispay(stockdispositionrequestdto);
        }
      public DataSet StockDisposeSearch(StockDispositionRequestDTO stockdispositionrequestdto)
      {
          return stockdispositionrequestBusinessComponent.StockDisposeSearch(stockdispositionrequestdto);
      }
      public DataSet GetReasonCode()
      {
          return stockdispositionrequestBusinessComponent.GetReasonCode();
      }
      public DataSet InsertStockDispose(StockDispositionRequestDTO stockdispositionrequestdto)
      {
          return stockdispositionrequestBusinessComponent.InsertStockDispose(stockdispositionrequestdto);
      }
    }
}

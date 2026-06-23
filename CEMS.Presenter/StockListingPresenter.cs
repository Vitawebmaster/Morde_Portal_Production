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
    public class StockListingPresenter : IStockListingPresenter
    {
        IStockListingBusinessComponent stocklistingBusinessComponent = (new Resolver()).ResolverStockListingBusinessComponent();

        public DataSet GetStockFill(StockListingDTO stocklistingdto)
        {
            return stocklistingBusinessComponent.GetStockFill(stocklistingdto);
        }
       public DataSet SearchStockList(StockListingDTO stocklistingdto)
       {
           return stocklistingBusinessComponent.SearchStockList(stocklistingdto);
       }
       public DataSet SearchPartNo(StockListingDTO stocklistingdto)
       {
           return stocklistingBusinessComponent.SearchPartNo(stocklistingdto);
       }
       public DataSet Warehousename(StockListingDTO stocklistingdto)
       {
           return stocklistingBusinessComponent.Warehousename(stocklistingdto);
       }
       public DataSet SearchDes(StockListingDTO stocklistingdto)
       {
           return stocklistingBusinessComponent.SearchDes(stocklistingdto);
       }
    }
}

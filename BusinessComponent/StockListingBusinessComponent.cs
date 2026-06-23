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
    public class StockListingBusinessComponent : IStockListingBusinessComponent
    {
        IStockListingDataAccess stocklistingDataAccessComponent = (new Resolver()).ResolverStockListingDataAccess();

        public DataSet GetStockFill(StockListingDTO stocklistingdto)
        {
            return stocklistingDataAccessComponent.GetStockFill(stocklistingdto);
        }
       public DataSet SearchStockList(StockListingDTO stocklistingdto)
       {
           return stocklistingDataAccessComponent.SearchStockList(stocklistingdto);
       }
       public DataSet SearchPartNo(StockListingDTO stocklistingdto)
       {
           return stocklistingDataAccessComponent.SearchPartNo(stocklistingdto);
       }
       public DataSet Warehousename(StockListingDTO stocklistingdto)
       {
           return stocklistingDataAccessComponent.Warehousename(stocklistingdto);
       }
       public DataSet SearchDes(StockListingDTO stocklistingdto)
       {
           return stocklistingDataAccessComponent.SearchDes(stocklistingdto);
       }
    }
}

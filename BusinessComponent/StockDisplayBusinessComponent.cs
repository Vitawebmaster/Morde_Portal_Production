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
    public class StockDisplayBusinessComponent : IStockDisplayBusinessComponent
    {
        IStockDisplayDataAccess stockDisplayDataAccessComponent = (new Resolver()).ResolverStockDisplayDataAccess();
        public DataSet SearchStockDisplay(StockDisplayDTO stockdisplaydto)
        {
            return stockDisplayDataAccessComponent.SearchStockDisplay(stockdisplaydto);
        }
        public DataSet SearchWHNameNo()
        {
            return stockDisplayDataAccessComponent.SearchWHNameNo();
        }
       

    }
}

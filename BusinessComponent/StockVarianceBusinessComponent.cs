using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CEMS.DTO;
using CEMS.BusinessComponent;
using CEMS.DataAccessResolver;
using CEMS.IDataAccess;
using CEMS.IBusinessComponent;
using System.Data;
using System.Data.SqlClient;

namespace CEMS.BusinessComponent
{
    public class StockVarianceBusinessComponent : IStockVarianceBusinessComponent
    {
        IStockVarianceDataAccess stockvarianceDataAccess = (new Resolver()).ResolverStockVarianceDataAccess();

        public DataSet FillChart(StockVarianceDTO stockVariancedto)
        {
            return stockvarianceDataAccess.FillChart(stockVariancedto);
        }

        public DataSet FillddlWHN(StockVarianceDTO stockVariancedto)
        {
            return stockvarianceDataAccess.FillddlWHN(stockVariancedto);
        }

        public  DataSet FillGrid(string WareHouseId, string Product, string FromDate, string ToDate, string UserId)
        {
            return stockvarianceDataAccess.FillGrid(WareHouseId,  Product,  FromDate,  ToDate,  UserId);
        }
       
        


    }
}

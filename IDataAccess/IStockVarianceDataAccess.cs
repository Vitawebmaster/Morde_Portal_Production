using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;
using System.Data.SqlClient;


namespace CEMS.IDataAccess
{
   public interface IStockVarianceDataAccess
    {        
        DataSet FillGrid(string WareHouseId, string Product, string FromDate, string ToDate, string UserId);
        DataSet FillChart(StockVarianceDTO stockVariancedto);
        DataSet FillddlWHN(StockVarianceDTO stockVariancedto);
    }
}

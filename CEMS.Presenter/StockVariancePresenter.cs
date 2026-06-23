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
    public class StockVariancePresenter : IStockVariencePresenter
    {
        IStockVarianceBusinessComponent stockvariancebusinesscomponent = (new Resolver()).ResolverStockVarianceBusinessComponent();

        public DataSet FillChart(StockVarianceDTO stockVariancedto)
        {
            return stockvariancebusinesscomponent.FillChart(stockVariancedto);
        }

        public DataSet FillddlWHN(StockVarianceDTO stockVariancedto)
        {
            return stockvariancebusinesscomponent.FillddlWHN(stockVariancedto);
        }

        public  DataSet FillGrid(string WareHouseId, string Product, string FromDate, string ToDate, string UserId)
        {
            return stockvariancebusinesscomponent.FillGrid(WareHouseId,  Product,  FromDate,  ToDate,  UserId);

        }
        


    }
}

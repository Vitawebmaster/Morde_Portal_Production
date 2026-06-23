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
    public class StockDisplayPresenter : IStockDisplayPresenter
    {
        IStockDisplayBusinessComponent stockDisplayBusinessComponent = (new Resolver()).ResolverStockDisplayBusinessComponent();
        public DataSet SearchStockDisplay(StockDisplayDTO stocklistingdto)
        {
            return stockDisplayBusinessComponent.SearchStockDisplay(stocklistingdto);
        }
        public DataSet SearchWHNameNo()
        {
            return stockDisplayBusinessComponent.SearchWHNameNo();
        }
       
    }
}

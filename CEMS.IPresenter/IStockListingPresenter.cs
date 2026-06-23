using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface IStockListingPresenter 
    {
        DataSet GetStockFill(StockListingDTO stocklistingdto);
        DataSet SearchStockList(StockListingDTO stocklistingdto);
        DataSet SearchPartNo(StockListingDTO stocklistingdto);
        DataSet Warehousename(StockListingDTO stocklistingdto);
        DataSet SearchDes(StockListingDTO stocklistingdto);
    }
}

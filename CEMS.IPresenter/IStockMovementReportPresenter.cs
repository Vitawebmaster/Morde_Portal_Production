using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;


namespace CEMS.IPresenter
{
    public interface IStockMovementReportPresenter
    {
       DataSet GetWHDetails();
        DataSet FillGV(StockMovementReportDTO  stockMovementReportDTO);
       // DataSet fillWH();
    }
}

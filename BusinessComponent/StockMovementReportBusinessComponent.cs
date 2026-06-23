using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
   public class StockMovementReportBusinessComponent : IStockMovementReportBusinessComponent
    {
       IStockMovementReportDataAccess stockMovementReportDataAccess = (new Resolver()).ResolverStockMovementReportDataAccess();
       public DataSet FillGV(StockMovementReportDTO stockMovementReportDTO)
        {
            return stockMovementReportDataAccess.FillGV(stockMovementReportDTO);
        }
        public DataSet GetWHDetails()
        {
            return stockMovementReportDataAccess.GetWHDetails();
        }
        //public DataSet fillWH()
        //{
        //    return stockMovementReportDataAccess.fillWH();
        //}
    }
}

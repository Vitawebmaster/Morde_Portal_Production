using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;


namespace CEMS.Presenter
{
    public class StockMovementReportPresenter : IStockMovementReportPresenter
    {
        IStockMovementReportBusinessComponent StockMovementReportBusinessComponent = (new Resolver()).ResolverStockMovementReportBusinessComponent();
        public DataSet FillGV(StockMovementReportDTO stockMovementReportDTO)
        {
            return StockMovementReportBusinessComponent.FillGV(stockMovementReportDTO);
        }
        public DataSet GetWHDetails()
        {
            return StockMovementReportBusinessComponent.GetWHDetails();
        }
        //public DataSet fillWH()
        //{
        //    return StockMovementReportBusinessComponent.fillWH();
        //}
    }
}

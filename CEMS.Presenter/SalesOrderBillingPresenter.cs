using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;
using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;

namespace CEMS.Presenter
{
    public class SalesOrderBillingPresenter : ISalesOrderBillingPresenter
    {
        ISalesOrderBillingBussinessComponent salesorderbillingPresenter = (new Resolver()).ResolveSalesOrderBillingComponent();
        public DataSet GetData(SalesOrderDTO siDTO)
        {
            return salesorderbillingPresenter.GetData(siDTO);
        }

        public DataSet getSOBillingDetails(SalesOrderDTO siDTO)
        {
            return salesorderbillingPresenter.getSOBillingDetails(siDTO);
        }

        public int insertBillingItems(SalesOrderDTO siDTO)
        {
            return salesorderbillingPresenter.insertBillingItems(siDTO);
        }

        public DataSet InsertSOBiilingData(SalesOrderDTO siDTO)
        {
            return salesorderbillingPresenter.InsertSOBiilingData(siDTO);
        }
    }
}

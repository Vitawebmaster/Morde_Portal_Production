using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using CEMS.DataAccessResolver;

namespace CEMS.BusinessComponent
{
    public class SalesOrderBillingBussinessComponent : ISalesOrderBillingBussinessComponent
    {
        ISalesOrderBillingDataAccess salesorderBillingDA= (new Resolver()).ResolveSalesOrderBillingDataAccess();
        public DataSet GetData(SalesOrderDTO siDTO)
        {
            return salesorderBillingDA.GetData(siDTO);
        }

        public DataSet getSOBillingDetails(SalesOrderDTO siDTO)
        {
            return salesorderBillingDA.getSOBillingDetails(siDTO);
        }

        public int insertBillingItems(SalesOrderDTO siDTO)
        {
            return salesorderBillingDA.insertBillingItems(siDTO);
        }

        public DataSet InsertSOBiilingData(SalesOrderDTO siDTO)
        {
            return salesorderBillingDA.InsertSOBiilingData(siDTO);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
   public interface ISalesOrderBillingDataAccess
    {
        int insertBillingItems(SalesOrderDTO siDTO);
        DataSet InsertSOBiilingData(SalesOrderDTO siDTO);
        DataSet GetData(SalesOrderDTO siDTO);
        DataSet getSOBillingDetails(SalesOrderDTO siDTO);

    }
}

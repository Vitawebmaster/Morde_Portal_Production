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
     public interface IsalesOrderListDataAccess
    {
        DataSet FillSOLGrid(SalesOrderListDTO salesOrderLiistDTO);
    }
}

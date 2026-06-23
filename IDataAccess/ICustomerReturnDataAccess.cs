using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IDataAccess
{
   public interface ICustomerReturnDataAccess
    {
        DataSet GetCustomerbillDetails(CustomerReturnDTO customerReturnDTO);

        DataSet GetReasonName();

        DataSet GetWareHouseName(string DealerID);

        bool UpdateStockItem(CustomerReturnDTO customerReturnDTO);

        DataSet InsertCustomerReturnDTL(CustomerReturnDTO customerReturnDTO);

        DataSet InsertCustomerReturnHDR(CustomerReturnDTO customerReturnDTO);

        DataSet getBalanceQtyDetails(CustomerReturnDTO customerReturnDTO);

        DataSet GETMAP(CustomerReturnDTO customerReturnDTO);
    }
}

using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBusinessComponent
{
  public  interface ICustomerReturnBusinessComponent
    {
          DataSet GetCustomerbillDetails(CustomerReturnDTO customerReturnDTO);

          DataSet GetReasonName();

          DataSet GetWareHouseName(string DealerID);

          DataSet InsertCustomerReturnHDR(CustomerReturnDTO customerReturnDTO);

          DataSet InsertCustomerReturnDTL(CustomerReturnDTO customerReturnDTO);

          bool UpdateStockItem(CustomerReturnDTO customerReturnDTO);

          DataSet getBalanceQtyDetails(CustomerReturnDTO customerReturnDTO);

          DataSet GETMAP(CustomerReturnDTO customerReturnDTO);
    }
}

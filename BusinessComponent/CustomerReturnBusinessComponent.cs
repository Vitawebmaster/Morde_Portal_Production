using CEMS.DataAccessResolver;
using CEMS.DTO;
using CEMS.IDataAccess;
using IBusinessComponent;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessComponent
{
    public class CustomerReturnBusinessComponent : ICustomerReturnBusinessComponent
    {
        ICustomerReturnDataAccess customerReturnBusinessComponent = (new Resolver()).ResolverCustomerReturnDataAccess();
        public DataSet GetCustomerbillDetails(CustomerReturnDTO customerReturnDTO)
        {
            return customerReturnBusinessComponent.GetCustomerbillDetails(customerReturnDTO);
        }

        public DataSet GetReasonName()
        {
            return customerReturnBusinessComponent.GetReasonName();
        }

        public DataSet GetWareHouseName(string DealerID)
        {
            return customerReturnBusinessComponent.GetWareHouseName(DealerID);
        }
        public DataSet InsertCustomerReturnHDR(CustomerReturnDTO customerReturnDTO)
        {
            return customerReturnBusinessComponent.InsertCustomerReturnHDR(customerReturnDTO);
        }

        public DataSet InsertCustomerReturnDTL(CustomerReturnDTO customerReturnDTO)
        {
            return customerReturnBusinessComponent.InsertCustomerReturnDTL(customerReturnDTO);
        }

        public bool UpdateStockItem(CustomerReturnDTO customerReturnDTO)
        {
            return customerReturnBusinessComponent.UpdateStockItem(customerReturnDTO);
        }

        public DataSet getBalanceQtyDetails(CustomerReturnDTO customerReturnDTO)
        {
            return customerReturnBusinessComponent.getBalanceQtyDetails(customerReturnDTO);
        }
        public DataSet GETMAP(CustomerReturnDTO customerReturnDTO)
        {
            return customerReturnBusinessComponent.GETMAP(customerReturnDTO);
        }

    }
}

using CEMS.BusinessComponent.Resolver;
using CEMS.DTO;
using CEMS.IPresenter;
using IBusinessComponent;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.Presenter
{
    public class CustomerReturnPresenter : ICustomerReturnPresenter
    {

        ICustomerReturnBusinessComponent customerreturnBusinessComponent = (new Resolver()).ResolverCustomerReturnBusinessComponent();

        public DataSet GetCustomerbillDetails(CustomerReturnDTO customerReturnDTO)
        {
            return customerreturnBusinessComponent.GetCustomerbillDetails(customerReturnDTO);
        }
        public DataSet GetReasonName()
        {
            return customerreturnBusinessComponent.GetReasonName();
        }
        public DataSet GetWareHouseName(string DealerID)
        {
            return customerreturnBusinessComponent.GetWareHouseName(DealerID);
        }

        public DataSet InsertCustomerReturnHDR(CustomerReturnDTO customerReturnDTO)
        {
            return customerreturnBusinessComponent.InsertCustomerReturnHDR(customerReturnDTO);
        }

        public DataSet InsertCustomerReturnDTL(CustomerReturnDTO customerReturnDTO)
        {
            return customerreturnBusinessComponent.InsertCustomerReturnDTL(customerReturnDTO);
        }

        public bool UpdateStockItem(CustomerReturnDTO customerReturnDTO)
        {
            return customerreturnBusinessComponent.UpdateStockItem(customerReturnDTO);
        }

        public DataSet getBalanceQtyDetails(CustomerReturnDTO customerReturnDTO)
        {
            return customerreturnBusinessComponent.getBalanceQtyDetails(customerReturnDTO);
        }
        public DataSet GETMAP(CustomerReturnDTO customerReturnDTO)
        {
            return customerreturnBusinessComponent.GETMAP(customerReturnDTO);
        }
    }
}

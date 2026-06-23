using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
   public class CustomerGroupBusinessComponent:ICustomerGroupBusinessComponent
    {
       ICustomerGroupDataAccess customerGroupDataAccess = (new Resolver()).ResolverCustomerGroupDataAccess();

        public DataSet CustomerGroupDetails()
        {
            return customerGroupDataAccess.CustomerGroupDetails();
        }

        public bool InsertCustomerGroup(CustomerGroupDTO customerGroupDTO)
        {
            return customerGroupDataAccess.InsertCustomerGroup(customerGroupDTO);
        }

        public bool UpdateCustomerGroup(CustomerGroupDTO customerGroupDTO)
        {
            return customerGroupDataAccess.UpdateCustomerGroup(customerGroupDTO);
        }

        public bool ActivateDeactivate(CustomerGroupDTO customerGroupDTO)
        {
            return customerGroupDataAccess.ActivateDeactivate(customerGroupDTO);
        }
    }
}

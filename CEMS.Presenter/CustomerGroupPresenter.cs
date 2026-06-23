using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
   public class CustomerGroupPresenter:ICustomerGroupPresenter
    {
        ICustomerGroupBusinessComponent customerGroupBusinessComponent = (new Resolver()).ResolverCustomerGroupBusinessComponent();

        public DataSet CustomerGroupDetails()
        {
            return customerGroupBusinessComponent.CustomerGroupDetails();
        }

        public bool InsertCustomerGroup(CustomerGroupDTO customerGroupDTO)
        {
            return customerGroupBusinessComponent.InsertCustomerGroup(customerGroupDTO);
        }

        public bool UpdateCustomerGroup(CustomerGroupDTO customerGroupDTO)
        {
            return customerGroupBusinessComponent.UpdateCustomerGroup(customerGroupDTO);
        }

        public bool ActivateDeactivate(CustomerGroupDTO customerGroupDTO)
        {
            return customerGroupBusinessComponent.ActivateDeactivate(customerGroupDTO);
        }
    }
}

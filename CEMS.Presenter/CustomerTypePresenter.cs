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
   public class CustomerTypePresenter:ICustomerTypePresenter
    {
        ICustomerTypeBusinessComponent customerTypeBusinessComponent = (new Resolver()).ResolverCustomerTypeBusinessComponent();

        public DataSet CustomerTypeDetails()
        {
            return customerTypeBusinessComponent.CustomerTypeDetails();
        }

        public bool InsertCustomerType(CustomerTypeDTO customerTypeDTO)
        {
            return customerTypeBusinessComponent.InsertCustomerType(customerTypeDTO);
        }

        public bool UpdateCustomerType(CustomerTypeDTO customerTypeDTO)
        {
            return customerTypeBusinessComponent.UpdateCustomerType(customerTypeDTO);
        }

        public bool ActivateDeactivate(CustomerTypeDTO customerTypeDTO)
        {
            return customerTypeBusinessComponent.ActivateDeactivate(customerTypeDTO);
        }
    }
}

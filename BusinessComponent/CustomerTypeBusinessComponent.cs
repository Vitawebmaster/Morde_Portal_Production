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
   public class CustomerTypeBusinessComponent:ICustomerTypeBusinessComponent
    {
        ICustomerTypeDataAccess customerTypeDataAccess = (new Resolver()).ResolverCustomerTypeDataAccess();

        public DataSet CustomerTypeDetails()
        {
            return customerTypeDataAccess.CustomerTypeDetails();
        }

        public bool InsertCustomerType(CustomerTypeDTO customerTypeDTO)
        {
            return customerTypeDataAccess.InsertCustomerType(customerTypeDTO);
        }

        public bool UpdateCustomerType(CustomerTypeDTO customerTypeDTO)
        {
            return customerTypeDataAccess.UpdateCustomerType(customerTypeDTO);
        }

        public bool ActivateDeactivate(CustomerTypeDTO customerTypeDTO)
        {
            return customerTypeDataAccess.ActivateDeactivate(customerTypeDTO);
        }
    }
}

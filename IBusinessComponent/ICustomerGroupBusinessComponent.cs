using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface ICustomerGroupBusinessComponent
    {
        DataSet CustomerGroupDetails();
        bool InsertCustomerGroup(CustomerGroupDTO customerGroupDTO);
        bool UpdateCustomerGroup(CustomerGroupDTO customerGroupDTO);
        bool ActivateDeactivate(CustomerGroupDTO customerGroupDTO);
    }
}

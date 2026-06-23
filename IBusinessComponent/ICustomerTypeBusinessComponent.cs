using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface ICustomerTypeBusinessComponent
    {
        DataSet CustomerTypeDetails();
        bool InsertCustomerType(CustomerTypeDTO customerTypeDTO);
        bool UpdateCustomerType(CustomerTypeDTO customerTypeDTO);
        bool ActivateDeactivate(CustomerTypeDTO customerTypeDTO);
    }
}

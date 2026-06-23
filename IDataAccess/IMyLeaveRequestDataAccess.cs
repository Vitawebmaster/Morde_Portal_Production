using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface IMyLeaveRequestDataAccess
    {
        System.Data.DataSet ShowMyLeaveRequestStaus(MyLeaveRequestDTO myLeaveRequestDTO);
    }
}

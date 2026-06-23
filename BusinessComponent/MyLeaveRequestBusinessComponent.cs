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
   public class MyLeaveRequestBusinessComponent : IMyLeaveRequestBusinessComponent
    {
       IMyLeaveRequestDataAccess myLeaveRequestDataAccess = (new Resolver()).resolveMyLeaveRequestDataAccess();
       public DataSet ShowMyLeaveRequestStaus(MyLeaveRequestDTO myLeaveRequestDTO)
       {
           return myLeaveRequestDataAccess.ShowMyLeaveRequestStaus(myLeaveRequestDTO); 
       }
    }
}

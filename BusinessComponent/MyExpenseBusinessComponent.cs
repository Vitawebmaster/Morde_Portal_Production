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
   public class MyExpenseBusinessComponent : IMyExpenseBusinessComponent
    {
       IMyExpenseDataAccess myExpenseDataAccess = (new Resolver()).ResolveMyExpenseDataAccess();
       public DataSet FillDataInGrid(MyExpenseDTO myExpenseDTO)
       {
           return myExpenseDataAccess.FillDataInGrid(myExpenseDTO);
       }
    }
}

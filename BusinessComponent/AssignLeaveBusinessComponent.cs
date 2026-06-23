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
   public class AssignLeaveBusinessComponent : IAssignLeaveBusinessComponent
    {
       IAssignLeaveDataAccess assignLeaveDataAccess = (new Resolver()).ResolveAssignLeaveDataAccess();

      public DataSet FillDataInDropDown()
       {
           return assignLeaveDataAccess.FillDataInDropDown();
       }

      public bool InsertAssignLeave(AssignLeaveDTO assignLeaveDTO)
       {
           return assignLeaveDataAccess.InsertAssignLeave(assignLeaveDTO);
       }

      public DataSet SearchData(AssignLeaveDTO assignLeaveDTO)
       {
           return assignLeaveDataAccess.SearchData(assignLeaveDTO);
       }

      public DataSet FillDataInGrid()
      {
          return assignLeaveDataAccess.FillDataInGrid();
      }

      public bool ActivateDeactivate(AssignLeaveDTO assignLeaveDTO)
      {
          return assignLeaveDataAccess.ActivateDeactivate(assignLeaveDTO);
      }

    }
}

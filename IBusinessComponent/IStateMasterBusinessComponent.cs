using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface IStateMasterBusinessComponent
    {
        DataSet GetStateDetails();

        DataSet GetSearchState(StateMasterDTO stateMasterDTO);

        bool ActivateDeactivate(StateMasterDTO stateMasterDTO);

        bool InsertStateDetails(StateMasterDTO stateMasterDTO);

        bool UpdateStateDetails(StateMasterDTO stateMasterDTO);
    }
}

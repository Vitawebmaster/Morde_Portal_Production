using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IDataAccess
{
    public interface IStateMasterDataAccess
    {
        DataSet GetStateDetails();

        DataSet GetSearchState(StateMasterDTO stateMasterDTO);

        bool ActivateDeactivate(StateMasterDTO stateMasterDTO);

        bool InsertStateDetails(StateMasterDTO stateMasterDTO);

        bool UpdateStateDetails(StateMasterDTO stateMasterDTO);
    }
}

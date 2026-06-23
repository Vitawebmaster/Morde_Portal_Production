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
    public class StateMasterBusinessComponent : IStateMasterBusinessComponent
    {
        IStateMasterDataAccess stateMasterDataAccess = (new Resolver()).ResolverStateMasterDataAccess();

        public DataSet GetStateDetails()
        {
            return stateMasterDataAccess.GetStateDetails();
        }

        public DataSet GetSearchState(StateMasterDTO stateMasterDTO)
        {
            return stateMasterDataAccess.GetSearchState(stateMasterDTO);
        }

        public bool ActivateDeactivate(StateMasterDTO stateMasterDTO)
        {
            return stateMasterDataAccess.ActivateDeactivate(stateMasterDTO);
        }

        public bool InsertStateDetails(StateMasterDTO stateMasterDTO)
        {
            return stateMasterDataAccess.InsertStateDetails(stateMasterDTO);
        }

        public bool UpdateStateDetails(StateMasterDTO stateMasterDTO)
        {
            return stateMasterDataAccess.UpdateStateDetails(stateMasterDTO);
        }
    }
}

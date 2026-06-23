using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
    public class StateMasterPresenter : IStateMasterPresenter
    {
        IStateMasterBusinessComponent stateMasterBusinessComponent = (new Resolver()).ResolverStateMasterBusinessComponent();

        public DataSet GetStateDetails()
        {
            return stateMasterBusinessComponent.GetStateDetails();
        }
        public DataSet GetSearchState(StateMasterDTO stateMasterDTO)
        {
            return stateMasterBusinessComponent.GetSearchState(stateMasterDTO);
        }

        public bool ActivateDeactivate(StateMasterDTO stateMasterDTO)
        {
            return stateMasterBusinessComponent.ActivateDeactivate(stateMasterDTO);
        }

        public bool InsertStateDetails(StateMasterDTO stateMasterDTO)
        {
            return stateMasterBusinessComponent.InsertStateDetails(stateMasterDTO);
        }

        public bool UpdateStateDetails(StateMasterDTO stateMasterDTO)
        {
            return stateMasterBusinessComponent.UpdateStateDetails(stateMasterDTO);
        }




    }
}

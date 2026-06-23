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
   public class FunctionalTeamPresenter:IFunctionalTeamPresenter
    {
        IFunctionalTeamBusinessComponent functionalTeamBusinessComponent = (new Resolver()).ResolverFunctionalTeamBusinessComponent();

        public DataSet FunctionalTeamDetails()
        {
            return functionalTeamBusinessComponent.FunctionalTeamDetails();
        }

        public bool InsertFunctionalTeam(FunctionalTeamDTO functionalTeamDTO)
        {
            return functionalTeamBusinessComponent.InsertFunctionalTeam(functionalTeamDTO);
        }

        public bool UpdateFunctionalTeam(FunctionalTeamDTO functionalTeamDTO)
        {
            return functionalTeamBusinessComponent.UpdateFunctionalTeam(functionalTeamDTO);
        }

        public bool ActivateDeactivate(FunctionalTeamDTO functionalTeamDTO)
        {
            return functionalTeamBusinessComponent.ActivateDeactivate(functionalTeamDTO);
        }

    }
}

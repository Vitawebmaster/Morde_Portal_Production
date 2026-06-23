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
    public class FunctionalTeamBusinessComponent : IFunctionalTeamBusinessComponent
    {
        IFunctionalTeamDataAccess functionalTeamDataAccess = (new Resolver()).ResolverFunctionalTeamDataAccess();

        public DataSet FunctionalTeamDetails()
        {
            return functionalTeamDataAccess.FunctionalTeamDetails();
        }

        public bool InsertFunctionalTeam(FunctionalTeamDTO functionalTeamDTO)
        {
            return functionalTeamDataAccess.InsertFunctionalTeam(functionalTeamDTO);
        }

        public bool UpdateFunctionalTeam(FunctionalTeamDTO functionalTeamDTO)
        {
            return functionalTeamDataAccess.UpdateFunctionalTeam(functionalTeamDTO);
        }

        public bool ActivateDeactivate(FunctionalTeamDTO functionalTeamDTO)
        {
            return functionalTeamDataAccess.ActivateDeactivate(functionalTeamDTO);
        }
    }
}

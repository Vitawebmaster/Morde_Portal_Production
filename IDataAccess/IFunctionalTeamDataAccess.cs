using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface IFunctionalTeamDataAccess
    {
        DataSet FunctionalTeamDetails();
        bool InsertFunctionalTeam(FunctionalTeamDTO functionalTeamDTO);
        bool UpdateFunctionalTeam(FunctionalTeamDTO functionalTeamDTO);
        bool ActivateDeactivate(FunctionalTeamDTO functionalTeamDTO);
    }
}

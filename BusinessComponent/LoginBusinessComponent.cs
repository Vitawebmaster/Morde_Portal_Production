using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using CEMS.DataAccessResolver;
using System.Data;

namespace CEMS.BusinessComponent
{
    public class LoginBusinessComponent:ILoginBusinessComponent
    {
        ILoginDataAccess loginDataAccess = (new Resolver()).ResolveLoginDataAccess();
        public DataSet CheckAdmin(CEMS.DTO.LoginDTO loginDTO)
        {
            return loginDataAccess.CheckAdmin(loginDTO);
        }

      

        public DataSet GetAccessIds(CEMS.DTO.LoginDTO loginDTO)
        {
            return loginDataAccess.GetAccessIds(loginDTO);
        }

        public DataSet GetUserAccessDetails(CEMS.DTO.LoginDTO loginDTO)
        {
            return loginDataAccess.GetUserAccessDetails(loginDTO);
        }

        public DataSet GetUserLogin(CEMS.DTO.LoginDTO loginDTO)
        {
            return loginDataAccess.GetUserLogin(loginDTO);
        }
    }
}

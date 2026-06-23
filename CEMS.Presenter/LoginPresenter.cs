using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.Presenter
{
    public class LoginPresenter:ILoginPresenter
    {
        ILoginBusinessComponent loginDataAccess = (new Resolver()).ResolveLogInBusinessComponent();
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

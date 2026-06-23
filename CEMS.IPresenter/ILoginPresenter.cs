using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IPresenter
{
    public interface ILoginPresenter
    {
        DataSet CheckAdmin(LoginDTO loginDTO);
       
        DataSet GetAccessIds(LoginDTO loginDTO);
        DataSet GetUserAccessDetails(LoginDTO loginDTO);
        DataSet GetUserLogin(LoginDTO loginDTO);
    }
}

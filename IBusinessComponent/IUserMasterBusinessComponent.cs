using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IBusinessComponent
{
    public interface IUserMasterBusinessComponent
    {
        DataSet FillddlDealer();
        DataSet FillddlPosition();
        DataSet FillddlRole();
        bool InsertUser(UserMasterDTO usermasterDTO);
        bool UpdateUser(UserMasterDTO usermasterDTO);
        bool ActiDeacti(UserMasterDTO usermasterDTO);
        DataSet GetUserDetails();
        DataSet UpdateUserRecord(UserMasterDTO usermasterDTO);
        DataSet GetDealers();
        DataSet GetRoleID();
        DataSet GetPosition();
        DataSet GetSearchUserDetails(UserMasterDTO userMasterDTO);
        bool ResetDevice(UserMasterDTO userMasterDTO);
        bool InsertUserDetails(UserMasterDTO userMasterDTO);
        bool UpdateUserDetails(UserMasterDTO userMasterDTO);

        bool ActivateDeactivate(UserMasterDTO userMasterDTO);
        DataSet GetFunctionalTeamDetails();

        DataSet DesignationBind();
    }
}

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
    public class UserMasterBusinessComponent : IUserMasterBusinessComponent
    {
        IUserMasterDataAccess userMasterDataAccess = (new Resolver()).resolverUserMasterDataAccess();
        public DataSet FillddlDealer()
        {
            return userMasterDataAccess.FillddlDealer();
        }
        public DataSet FillddlPosition()
        {
            return userMasterDataAccess.FillddlPosition();
        }
        public DataSet FillddlRole()
        {
            return userMasterDataAccess.FillddlRole();
        }
        public bool InsertUser(UserMasterDTO usermasterDTO)
        {
            return userMasterDataAccess.InsertUser(usermasterDTO);
        }

        public DataSet DesignationBind()
        {
            return userMasterDataAccess.DesignationBind();
        }
        public bool UpdateUser(UserMasterDTO usermasterDTO)
        {
            return userMasterDataAccess.UpdateUser(usermasterDTO);
        }
        public bool ActiDeacti(UserMasterDTO usermasterDTO)
        {
            return userMasterDataAccess.ActiDeacti(usermasterDTO);
        }

        public DataSet GetUserDetails()
        {
            return userMasterDataAccess.GetUserDetails();
        }
        public DataSet UpdateUserRecord(UserMasterDTO usermasterDTO)
        {
            return userMasterDataAccess.UpdateUserRecord(usermasterDTO);
        }

        public DataSet GetDealers()
        {
            return userMasterDataAccess.GetDealers();
        }

        public DataSet GetRoleID()
        {
            return userMasterDataAccess.GetRoleID();
        }
        public DataSet GetPosition()
        {
            return userMasterDataAccess.GetPosition();
        }

        public DataSet GetSearchUserDetails(UserMasterDTO userMasterDTO)
        {
            return userMasterDataAccess.GetSearchUserDetails(userMasterDTO);
        }

        public bool ResetDevice(UserMasterDTO userMasterDTO)
        {
            return userMasterDataAccess.ResetDevice(userMasterDTO);
        }

        public bool InsertUserDetails(UserMasterDTO userMasterDTO)
        {
            return userMasterDataAccess.InsertUserDetails(userMasterDTO);
        }

        public bool UpdateUserDetails(UserMasterDTO userMasterDTO)
        {
            return userMasterDataAccess.UpdateUserDetails(userMasterDTO);
        }

        public bool ActivateDeactivate(UserMasterDTO userMasterDTO)
        {
            return userMasterDataAccess.ActivateDeactivate(userMasterDTO);
        }

        public DataSet GetFunctionalTeamDetails()
        {
            return userMasterDataAccess.GetFunctionalTeamDetails();
        }


    }
}

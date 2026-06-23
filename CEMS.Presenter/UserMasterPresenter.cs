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
   public class UserMasterPresenter : IUserMasterPresenter
    {
        IUserMasterBusinessComponent usermasterBusinessComponent = (new Resolver()).ResolveUserMasterBusinessComponent();

        public DataSet FillddlDealer()
        {
            return usermasterBusinessComponent.FillddlDealer();
        }

        public DataSet FillddlPosition()
        {
            return usermasterBusinessComponent.FillddlPosition();
        }

        public DataSet FillddlRole()
        {
            return usermasterBusinessComponent.FillddlRole();
        }

        public bool InsertUser(CEMS.DTO.UserMasterDTO usermasterDTO)
        {
            return usermasterBusinessComponent.InsertUser(usermasterDTO);
        }

        public bool UpdateUser(CEMS.DTO.UserMasterDTO usermasterDTO)
        {
            return usermasterBusinessComponent.UpdateUser(usermasterDTO);
        }

        public bool ActiDeacti(CEMS.DTO.UserMasterDTO usermasterDTO)
        {
            return usermasterBusinessComponent.ActiDeacti(usermasterDTO);
        }

        public DataSet GetUserDetails()
        {
            return usermasterBusinessComponent.GetUserDetails();
        }

       public DataSet UpdateUserRecord(CEMS.DTO.UserMasterDTO usermasterDTO)
        {
            return usermasterBusinessComponent.UpdateUserRecord(usermasterDTO);
        }

       public DataSet GetDealers()
       {
           return usermasterBusinessComponent.GetDealers();
       }

       public DataSet GetRoleID()
       {
           return usermasterBusinessComponent.GetRoleID();
       }
       public DataSet DesignationBind()
       {
           return usermasterBusinessComponent.DesignationBind();
       }

       public DataSet GetPosition()
       {
           return usermasterBusinessComponent.GetPosition();
       }

       public DataSet GetSearchUserDetails(UserMasterDTO userMasterDTO)
       {
           return usermasterBusinessComponent.GetSearchUserDetails(userMasterDTO);
       }

       public bool ResetDevice(UserMasterDTO userMasterDTO)
       {
           return usermasterBusinessComponent.ResetDevice(userMasterDTO);
       }

       public bool InsertUserDetails(UserMasterDTO userMasterDTO)
       {
           return usermasterBusinessComponent.InsertUserDetails(userMasterDTO);
       }

       public bool UpdateUserDetails(UserMasterDTO userMasterDTO)
       {
           return usermasterBusinessComponent.UpdateUserDetails(userMasterDTO);
       }

       public bool ActivateDeactivate(UserMasterDTO userMasterDTO)
       {
           return usermasterBusinessComponent.ActivateDeactivate(userMasterDTO);
       }

        public DataSet GetFunctionalTeamDetails()
        {
            return usermasterBusinessComponent.GetFunctionalTeamDetails();
        }

    }
}

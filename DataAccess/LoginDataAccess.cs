using CEMS.DTO;
using CEMS.IDataAccess;

using CEMS.Utility.BusinessComponentUtility;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;


namespace CEMS.DataAccess
{
    public class LoginDataAccess : ILoginDataAccess
    {
       public DataSet GetAdminMAC()
        {
            DataSet ds = new DataSet();
            string CommandString = " select UserMaster.UserID,UserMaster.Name,UserMaster.DealerID,DealerMaster.PriceGroup,DealerMaster.RegionStateID,DealerMaster.DealerCity, DesignationID, UserMaster.PasswordResetedOn as PasswordResetedOn ,UserMaster.UserMACAddress,UserMaster.AdminMACAddress ," +
                                   " DealerMaster.DealerName,DealerMaster.RegionStateID,UserMaster.RoleID,DealerMaster.IsManufacturer,ISnull(RoleMaster.RoleName,'') as RoleName " +
                                   " from UserMaster " +
                                  "  INNER JOIN RoleMaster on RoleMaster.RoleID = UserMaster.RoleID " +
                                  " INNER JOIN DealerMaster " +
                                   " on DealerMaster.DealerID = UserMaster.DealerID and DealerMaster.IsActive=1 and UserMaster.IsActive=1";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }

            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetUserLogin(LoginDTO loginDTO)
        {
            string userName = loginDTO.UserName;
            string password = loginDTO.Password;
            DataSet ds = new DataSet();
            
            string CommandString = " select UserMaster.UserID,UserMaster.Name,UserMaster.DealerID,DealerMaster.PriceGroup,DealerMaster.RegionStateID,DealerMaster.DealerCity, DesignationID, UserMaster.PasswordResetedOn as PasswordResetedOn ,UserMaster.UserMACAddress,UserMaster.AdminMACAddress ," +
                                   " DealerMaster.DealerName,DealerMaster.RegionStateID,UserMaster.RoleID,DealerMaster.IsManufacturer,ISnull(RoleMaster.RoleName,'') as RoleName " +
                                   " from UserMaster " +                                   
                                   " INNER JOIN RoleMaster on RoleMaster.RoleID = UserMaster.RoleID " +
                                   " INNER JOIN DealerMaster " +
                                   " on DealerMaster.DealerID = UserMaster.DealerID and DealerMaster.IsActive=1 and UserMaster.IsActive=1  where UserMaster.Email='" + userName + "' and UserMaster.Password='" + Crypts.Encrypt(password) + "'";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }

            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public bool ResetPassword(string EmailID, string SecurityCode, string NewPassword,DateTime PasswordResetedOn)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_MFPL_DML_ResetPassword";
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@EmailID", EmailID);
            param[1] = new SqlParameter("@SecurityCode", SecurityCode);
            param[2] = new SqlParameter("@NewPassword", Crypts.Encrypt(NewPassword));
            param[3] = new SqlParameter("@Operation", "ResetPassword");
            param[4] = new SqlParameter("@PasswordResetedOn", PasswordResetedOn);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }

        public DataSet CheckUser(LoginDTO loginDTO)
        {
            string email = loginDTO.UserName;
            string MobileNumber = loginDTO.MobileNumber;
            DataSet dsUserDetails = new DataSet();
            string CommandString = "select UserMaster.UserID,UserMaster.Name,UserMaster.DealerID,UserMaster.Email,DealerMaster.IsManufacturer " +
                                   "from UserMaster " +
                                   "INNER JOIN DealerMaster on DealerMaster.DealerID = UserMaster.DealerID and DealerMaster.IsActive=1 " +
                                   "where UserMaster.Email='" + email + "' and UserMaster.PhoneNo='" + MobileNumber + "' and UserMaster.IsActive=1";

            try
            {
                dsUserDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {


                throw;
            }
            return dsUserDetails;
        }

        public DataSet GetAccessIds(LoginDTO loginDTO)
        {
            string userID = loginDTO.UserID;
            DataSet dsUserDetails = new DataSet();
            string CommandString = "select AccessID from AdminUserMaster where UserID=" + userID;

            try
            {
                dsUserDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUserDetails;
        }

        public DataSet CheckAdmin(LoginDTO loginDTO)
        {
            string userName = loginDTO.UserName;
            string password = loginDTO.Password;
            DataSet dsUserDetails = new DataSet();
            string CommandString = "select AdminID,UserName from AdminMaster where UserName='" + userName + "' and Password='" + password + "'";

            try
            {
                dsUserDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUserDetails;
        }

        public DataSet insertMac(LoginDTO loginDTO)
        {
            //int result = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_InserMacaddress";
            SqlParameter[] param = new SqlParameter[2];
           
            param[0] = new SqlParameter("@Email", loginDTO.UserName);
            param[1] = new SqlParameter("@UserMACAddress", loginDTO.sMacAddress);
      

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
           
        }

       
        public int UpdateUserCode(LoginDTO loginDTO,String UserCode)
        {
            int result = 0;
            string sp_name = "proc_MFPL_DML_UserCode";

            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@Email", loginDTO.UserName);
            parameter[1] = new SqlParameter("@MobileNumber", loginDTO.MobileNumber);
            parameter[2] = new SqlParameter("@UserCode", UserCode);
            result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            return result;
        }

        public DataSet GetUserAccessDetails(LoginDTO loginDTO)
        {
            string roleID = loginDTO.RoleID;
            DataSet dsUserAccessDetails = new DataSet();
            string CommandString = "select AccessIDs,RegionIDs,SubRegion1IDs,SubRegion2IDs from RoleMaster where RoleID in(" + roleID + ")";

            try
            {
                dsUserAccessDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUserAccessDetails;
        }

        public DataSet insertMaclog(LoginDTO loginDTO)
        {
            DataSet ds = new DataSet();
            string sp_name = "proc_Userlogdetails";
            SqlParameter[] param = new SqlParameter[5];
            
            param[0] = new SqlParameter("@IPAddress", loginDTO.IPAddress);
            param[1] = new SqlParameter("@Country", loginDTO.Country);
            param[2] = new SqlParameter("@City", loginDTO.City);
            param[3] = new SqlParameter("@Logintime", loginDTO.logintime);
            param[4] = new SqlParameter("@UserID", loginDTO.id);


            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

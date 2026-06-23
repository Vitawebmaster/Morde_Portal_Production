using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DataAccess
{
   public class TestDataAccess
    {
        public DataSet FillddlPosition()
        {

            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillPositionDDL_Web";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet FillddlRole()
        {

            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_ddlRoleName_Web";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet FillddlDealer()
        {

            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_ddlDealer_Web";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet GetUserDetails()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_GetUserDetail_Web";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;


        }



        public DataSet UpdateUserRecord(UserMasterDTO usermasterDTO)
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_UpdateUserRecord_Web";
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@UserID", usermasterDTO.UpadateUserrecords);

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);

            return dsDetails;


        }

        public bool InsertUser(UserMasterDTO usermasterDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_UseerData_Web";

            SqlParameter[] parameter = new SqlParameter[16];

            parameter[0] = new SqlParameter("@RoleID", usermasterDTO.RoleID);
            parameter[1] = new SqlParameter("@Name", usermasterDTO.Name);
            parameter[2] = new SqlParameter("@Email", usermasterDTO.Email);
            parameter[3] = new SqlParameter("@PhoneNo", usermasterDTO.PhoneNo);
            parameter[4] = new SqlParameter("@Location", usermasterDTO.Location);
            parameter[5] = new SqlParameter("@DOB", usermasterDTO.DOB);
            parameter[6] = new SqlParameter("@Gender", usermasterDTO.Gender);
            parameter[7] = new SqlParameter("@Password", usermasterDTO.Password);
            parameter[8] = new SqlParameter("@EmployeeID", usermasterDTO.EmployeeID);
            parameter[9] = new SqlParameter("@ZoneID", usermasterDTO.ZoneID);
            parameter[10] = new SqlParameter("@NodeID", usermasterDTO.NodeID);
            parameter[11] = new SqlParameter("@RegionID", usermasterDTO.RegionID);
            parameter[12] = new SqlParameter("@DealerID", usermasterDTO.DealerID);
            parameter[13] = new SqlParameter("@Position", usermasterDTO.Designations);
            parameter[14] = new SqlParameter("@FunctionalTeamID", usermasterDTO.FunctionalTeamID);
            parameter[15] = new SqlParameter("@Mode", "Insert");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }



        public bool UpdateUser(UserMasterDTO usermasterDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_UseerData_Web";

            SqlParameter[] parameter = new SqlParameter[17];

            parameter[0] = new SqlParameter("@UserID", usermasterDTO.UserID);
            parameter[1] = new SqlParameter("@RoleID", usermasterDTO.RoleID);
            parameter[2] = new SqlParameter("@Name", usermasterDTO.Name);
            parameter[3] = new SqlParameter("@Email", usermasterDTO.Email);
            parameter[4] = new SqlParameter("@PhoneNo", usermasterDTO.PhoneNo);
            parameter[5] = new SqlParameter("@Location", usermasterDTO.Location);
            parameter[6] = new SqlParameter("@DOB", usermasterDTO.DOB);
            parameter[7] = new SqlParameter("@Gender", usermasterDTO.Gender);
            parameter[8] = new SqlParameter("@Password", usermasterDTO.Password);
            parameter[9] = new SqlParameter("@EmployeeID", usermasterDTO.EmployeeID);
            parameter[10] = new SqlParameter("@ZoneID", usermasterDTO.ZoneID);
            parameter[11] = new SqlParameter("@RegionID", usermasterDTO.RegionID);
            parameter[12] = new SqlParameter("@NodeID", usermasterDTO.NodeID);
            parameter[13] = new SqlParameter("@DealerID", usermasterDTO.DealerID);
            parameter[14] = new SqlParameter("@Designations", usermasterDTO.Designations);
            parameter[14] = new SqlParameter("@FunctionalTeamID", usermasterDTO.FunctionalTeamID);
            parameter[15] = new SqlParameter("@Mode", "Update");


            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }


        public bool ActiDeacti(UserMasterDTO usermasterDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_UseerData_Web";

            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@UserID", usermasterDTO.UserID);
            parameter[1] = new SqlParameter("@IsActive", usermasterDTO.Status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");

            try
            {
                RowsAffected = DBConnection.ExecuteNonQuery(sp_name, parameter);

                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public DataSet GetRoleID()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "proc_CEMSRevamp_ddlRoleName_Web";
            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }

        public DataSet GetDealers()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_ddlDealer_Web";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetPosition()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "Select 0 as PositionId,'Select' as Position from PositionMaster union select PositionID,Position from PositionMaster order by PositionID";
            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }

        public DataSet GetSearchUserDetails(UserMasterDTO userMasterDTO)
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_SearchUser_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@searchTearm", userMasterDTO.searchTerm);
            sp_para[1] = new SqlParameter("@searchType", userMasterDTO.searchType);
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return DatasetName;
        }

        public bool ResetDevice(UserMasterDTO userMasterDTO)//UserID
        {
            string sp_name = "proc_CEMSRevamp_ResetDevice_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@UserID", userMasterDTO.UserID);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public bool InsertUserDetails(UserMasterDTO userMasterDTO)//string RoleID, string Name, string Email, string PhoneNo, string Location, string DOB, int Gender, string Password, string EmployeeID, string ZoneID, string NodeID, string RegionID, string DealerID, string Position
        {
            string sp_name = "proc_CEMSRevamp_DML_UseerData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[16];
            parameter[0] = new SqlParameter("@RoleID", userMasterDTO.RoleID);
            parameter[1] = new SqlParameter("@Name", userMasterDTO.Name);
            parameter[2] = new SqlParameter("@Email", userMasterDTO.Email);
            parameter[3] = new SqlParameter("@PhoneNo", userMasterDTO.PhoneNo);
            parameter[4] = new SqlParameter("@Location", userMasterDTO.Location);
            parameter[5] = new SqlParameter("@DOB", userMasterDTO.DOB);
            parameter[6] = new SqlParameter("@Gender", userMasterDTO.Gender);
            parameter[7] = new SqlParameter("@Password", userMasterDTO.Password);
            parameter[8] = new SqlParameter("@EmployeeID", userMasterDTO.EmployeeID);
            parameter[9] = new SqlParameter("@ZoneID", userMasterDTO.ZoneID);
            parameter[10] = new SqlParameter("@NodeID", userMasterDTO.NodeID);
            parameter[11] = new SqlParameter("@RegionID", userMasterDTO.RegionID);
            parameter[12] = new SqlParameter("@DealerID", userMasterDTO.DealerID);
            parameter[13] = new SqlParameter("@Designations", userMasterDTO.Designations);
            parameter[14] = new SqlParameter("@FunctionalTeamID", userMasterDTO.FunctionalTeamID);
            parameter[15] = new SqlParameter("@Mode", "Insert");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }


        public bool UpdateUserDetails(UserMasterDTO userMasterDTO)
        //string UserID, string RoleID, string Name, string Email, string PhoneNo, string Location, string DOB, int Gender, string Password, string EmployeeID, string ZoneID, string RegionID, string NodeID, string DealerID, string Position
        {
            string sp_name = "proc_CEMSRevamp_DML_UseerData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[17];
            parameter[0] = new SqlParameter("@UserID", userMasterDTO.UserID);
            parameter[1] = new SqlParameter("@RoleID", userMasterDTO.RoleID);
            parameter[2] = new SqlParameter("@Name", userMasterDTO.Name);
            parameter[3] = new SqlParameter("@Email", userMasterDTO.Email);
            parameter[4] = new SqlParameter("@PhoneNo", userMasterDTO.PhoneNo);
            parameter[5] = new SqlParameter("@Location", userMasterDTO.Location);
            parameter[6] = new SqlParameter("@DOB", userMasterDTO.DOB);
            parameter[7] = new SqlParameter("@Gender", userMasterDTO.Gender);
            parameter[8] = new SqlParameter("@Password", userMasterDTO.Password);
            parameter[9] = new SqlParameter("@EmployeeID", userMasterDTO.EmployeeID);
            parameter[10] = new SqlParameter("@ZoneID", userMasterDTO.ZoneID);
            parameter[11] = new SqlParameter("@RegionID", userMasterDTO.RegionID);
            parameter[12] = new SqlParameter("@NodeID", userMasterDTO.NodeID);
            parameter[13] = new SqlParameter("@DealerID", userMasterDTO.DealerID);
            parameter[14] = new SqlParameter("@Designations", userMasterDTO.Designations);
            parameter[15] = new SqlParameter("@FunctionalTeamID", userMasterDTO.FunctionalTeamID);
            parameter[16] = new SqlParameter("@Mode", "Update");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public bool ActivateDeactivate(UserMasterDTO userMasterDTO)//string UserID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_UseerData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@UserID", userMasterDTO.UserID);
            parameter[1] = new SqlParameter("@IsActive", userMasterDTO.status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public DataSet GetFunctionalTeamDetails()

        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_FillFunctionalTeamDDL_Web";
            //SqlParameter[] sp_para = new SqlParameter[2];
            //sp_para[0] = new SqlParameter("@searchTearm",);
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return DatasetName;
        }
        public DataSet DesignationBind()
        {
            //DataSet ds = new DataSet();
            //string strQuery = "";
            //SqlParameter[] sp_para = new SqlParameter[1];
            //sp_para[0] = new SqlParameter("@Operation","FillDataInDesignation");
            //try
            //{
            //    ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            //}
            //catch (Exception)
            //{
            //    throw;
            //}
            //return ds;
            DataSet ds1 = new DataSet();
            string strQuery = "Select 0 as DesignationID,'Select' as Designations from DesignationsMaster union select DesignationID,Designations from DesignationsMaster order by DesignationID";
            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }

        public DataSet GetUserID(string userName)
        {
            DataSet ds = new DataSet();
            string strQuery = "SP_CEMS_MFPL_DeligationMatrix";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@userName", userName);
            param[1] = new SqlParameter("@Operation", "GetUserID");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


        public DataSet OldManagerName(UserMasterDTO userMasterDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "PROC_MFPL_GetOldManagerName";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@UserID", userMasterDTO.UserID);
         
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet OldDealerName(UserMasterDTO userMasterDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "PROC_MFPL_GetOldDealerName";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@UserID", userMasterDTO.UserID);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


        public bool InsertUserManager(UserMasterDTO userMasterDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_UpdateDeligationMatrix";
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@UserName", userMasterDTO.Name);
            parameter[1] = new SqlParameter("@UserID", userMasterDTO.UserID);
            parameter[2] = new SqlParameter("@ManagerName", userMasterDTO.ManagerName);
            parameter[3] = new SqlParameter("@ManagerID", userMasterDTO.ManagerID);
           

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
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

        public bool UpdateUserManager(UserMasterDTO userMasterDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_UpdateDeligationMatrix";
            SqlParameter[] parameter = new SqlParameter[4];
            
            parameter[0] = new SqlParameter("@UserName", userMasterDTO.Name);
            parameter[1] = new SqlParameter("@UserID", userMasterDTO.UserID);
            parameter[2] = new SqlParameter("@ManagerName", userMasterDTO.ManagerName);
            parameter[3] = new SqlParameter("@ManagerID", userMasterDTO.ManagerID);
            

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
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

    }
}


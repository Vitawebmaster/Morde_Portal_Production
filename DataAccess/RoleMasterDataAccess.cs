using CEMS.DTO;
using CEMS.IDataAccess;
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
    public class RoleMasterDataAccess : IRoleMasterDataAccess
    {
        public DataSet GetDealerID()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select DealerID,DealerName from DealerMaster where DealerMaster.IsActive=1 order by WhenEntered desc";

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

        public bool InsertRoleDetails(RoleMasterDTO roleMasterDTO)//string RoleName, string DealerID, string Description
        {
            string sp_name = "proc_CEMSRevamp_InsertRole_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@RoleName", roleMasterDTO.RoleName);
            parameter[1] = new SqlParameter("@DealerID", roleMasterDTO.DealerID);
            parameter[2] = new SqlParameter("@Description", roleMasterDTO.Description);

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
        public bool UpdateRoleDetails(RoleMasterDTO roleMasterDTO)//string RoleID, string RoleName, string DealerID, string Description
        {
            string sp_name = "proc_CEMSRevamp_UpdateRole_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@RoleID", roleMasterDTO.RoleID);
            parameter[1] = new SqlParameter("@RoleName", roleMasterDTO.RoleName);
            parameter[2] = new SqlParameter("@DealerID", roleMasterDTO.DealerID);
            parameter[3] = new SqlParameter("@Description", roleMasterDTO.Description);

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
        public bool ActivateDeactivate(RoleMasterDTO roleMasterDTO)//string RoleID, bool status
        {
            string sp_name = "proc_CEMSRevamp_ADRole_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@RoleID", roleMasterDTO.RoleID);
            parameter[1] = new SqlParameter("@IsActive", roleMasterDTO.status);
            try
            {
                // RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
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

        public DataSet GetRolesDetails()
        {
            DataSet DatasetName = new DataSet();
            //string strQuery = "select RoleMaster.Description,RoleMaster.RoleID,RoleMaster.RoleName,DealerMaster.DealerID,DealerMaster.DealerName,RoleMaster.IsActive from RoleMaster Inner join DealerMaster on DealerMaster.DealerID=RoleMaster.DealerID order by RoleMaster.WhenEntered desc";
            string strQuery = "select RoleMaster.Description,RoleMaster.RoleID,RoleMaster.RoleName,RoleMaster.IsActive from RoleMaster";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }
    }
}

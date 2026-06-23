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
    public class AccessModuleMasterDataAccess : IAccessModuleMasterDataAccess
    {
        public System.Data.DataSet GetRole()
        {
            DataSet ds = new DataSet();

            string CommandString = "select RoleID,RoleName as Title from RoleMaster where IsActive=1 ";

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

        public DataSet GetModuleGridData()
        {
            DataSet ds = new DataSet();
            string strQuery = "select AM.Title,AM.AccessModuleID,AM.IsWeb,IsModule,AM.ParentID " +
                              "from AccessModuleMaster AM " +
                                "order by AM.ParentID ";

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

        public DataSet GetModules(AccessModuleMasterDTO accessmodulemasterdto)//string RoleID
        {
            DataSet ds = new DataSet();
            string strQuery = "select RAR.AccessModuleID,RAR.IsWeb,RAR.IsMobile " +
                              "from RoleAccessRelation RAR " +
                              "where RAR.RoleID= " + accessmodulemasterdto.RoleID;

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

        public DataSet GetTotalModules()
        {
            DataSet ds = new DataSet();
            string strQuery = "select count(AccessModuleID) as Count from AccessModuleMaster";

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

        public bool InsertRoleAccessRelation(AccessModuleMasterDTO accessmodulemasterdto)//string AccessModuleID, string RoleID, bool IsWeb, bool IsMobile
        {
            string sp_name = "proc_CEMSRevamp_InsertRoleAccessRelation";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@AccessModuleID", accessmodulemasterdto.AccessModuleID);
            parameter[1] = new SqlParameter("@RoleID", accessmodulemasterdto.RoleID);
            parameter[2] = new SqlParameter("@IsWeb", accessmodulemasterdto.IsWeb);
            parameter[3] = new SqlParameter("@IsMobile", accessmodulemasterdto.IsMobile);
            parameter[4] = new SqlParameter("@ParentID", accessmodulemasterdto.ParentID);
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }

        public bool DeleteRoleAccessRelation(AccessModuleMasterDTO accessmodulemasterdto)//string RoleID
        {
            string sp_name = "proc_CEMSRevamp_DeleteRoleAccessRelation";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@RoleID", accessmodulemasterdto.RoleID);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }



        public bool Userrolemapping(AccessModuleMasterDTO accessmodulemasterdto)
        {
            string sp_name = "UserRoleMapping";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@RoleID", accessmodulemasterdto.RoleID);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }




    }
}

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
    public class StateMasterDataAccess : IStateMasterDataAccess
    {
        public DataSet GetStateDetails()//
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "select StateID, State,Region_Code,IsActive from StateMaster order by StateID desc";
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

        public DataSet GetSearchState(StateMasterDTO stateMasterDTO)//string searchTearm, string searchType
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "proc_CEMS_StateSearch";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@searchTearm", stateMasterDTO.searchTearm);
            parameter[1] = new SqlParameter("@searchType", stateMasterDTO.searchType);

            try
            {
                //  dsUsers = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                dsUsers = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return dsUsers;
        }

        public bool ActivateDeactivate(StateMasterDTO stateMasterDTO)//string RegionID, bool status
        {
            string sp_name = "proc_CEMSRevamp_ActivateDeactivateState_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@StateID", stateMasterDTO.StateID);
            parameter[1] = new SqlParameter("@IsActive", stateMasterDTO.status);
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

        public bool InsertStateDetails(StateMasterDTO stateMasterDTO)//string RegionName
        {
            string sp_name = "proc_CEMS_State";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@Operation", "InsertState");
            parameter[1] = new SqlParameter("@StateName", stateMasterDTO.StateName);
            parameter[2] = new SqlParameter("@Regioncode", stateMasterDTO.Regioncode);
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
        public bool UpdateStateDetails(StateMasterDTO stateMasterDTO)//string RegionID, string RegionName
        {
            string sp_name = "proc_CEMS_State";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@Operation", "UpdateState");
            parameter[1] = new SqlParameter("@StateID", stateMasterDTO.StateID);
            parameter[2] = new SqlParameter("@StateName", stateMasterDTO.StateName);
            parameter[3] = new SqlParameter("@Regioncode", stateMasterDTO.Regioncode);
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



    }
}
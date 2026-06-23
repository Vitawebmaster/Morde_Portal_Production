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
    public class RegionMasterDataAccess: IRegionMasterDataAccess
    {
        public bool InsertRegionDetails(RegionMasterDTO regionMasterDTO)//string RegionName
        {
            string sp_name = "proc_CEMS_Region";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@Operation", "InsertRegion");
            parameter[1] = new SqlParameter("@RegionName", regionMasterDTO.RegionName);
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
        public bool UpdateRegionDetails(RegionMasterDTO regionMasterDTO)//string RegionID, string RegionName
        {
            string sp_name = "proc_CEMS_Region";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@Operation", "UpdateRegion");
            parameter[1] = new SqlParameter("@RegionID", regionMasterDTO.RegionID);
            parameter[2] = new SqlParameter("@RegionName", regionMasterDTO.RegionName);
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
        public bool ActivateDeactivate(RegionMasterDTO regionMasterDTO)//string RegionID, bool status
        {
            string sp_name = "proc_CEMSRevamp_ActivateDeactivateRegion_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@RegionID", regionMasterDTO.RegionID);
            parameter[1] = new SqlParameter("@IsActive", regionMasterDTO.status);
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
        public DataSet GetRegionDetails()
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "select RegionID, RegionName,IsActive from RegionMaster order by WhenEntered Desc";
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

        public DataSet GetSearchRegion(RegionMasterDTO regionMasterDTO)//string searchTearm, string searchType
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "proc_CEMS_RegionSearch";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@searchTearm", regionMasterDTO.searchTearm);
            parameter[1] = new SqlParameter("@searchType", regionMasterDTO.searchType);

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

    }
}

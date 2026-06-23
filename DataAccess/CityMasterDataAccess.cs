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
   public class CityMasterDataAccess:ICityMasterDataAccess
    {
        public bool InsertCityDetails(CityMasterDTO cityMasterDTO)
        {
            string sp_name = "[proc_CEMS_City]";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@Operation", "InsertCity");
            parameter[1] = new SqlParameter("@CityName", cityMasterDTO.CityName);
            parameter[2] = new SqlParameter("@CityCode", cityMasterDTO.CityID);
            parameter[3] = new SqlParameter("@RegionCode", cityMasterDTO.StateID);
            parameter[4] = new SqlParameter("@StateName", cityMasterDTO.StateSAPID);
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

        public bool UpdateCityDetails(CityMasterDTO cityMasterDTO)
        {
            string sp_name = "[proc_CEMS_UpdateCityDetails]";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@Id", cityMasterDTO.Id);
            parameter[1] = new SqlParameter("@CityName", cityMasterDTO.CityName);
            parameter[2] = new SqlParameter("@CityCode", cityMasterDTO.CityID);
            parameter[3] = new SqlParameter("@RegionCode", cityMasterDTO.StateID);
            parameter[4] = new SqlParameter("@StateName", cityMasterDTO.StateSAPID);
            parameter[5] = new SqlParameter("@Operation", "UpdateCity");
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

        public DataSet CitySearchDetails()
        {
            //DataSet DatasetName = new DataSet();
            //string strQuery = "select CityCode,Name as [CityName],RegionCode,StateName,IsActive from CityMaster order by WhenEntered desc";
            //try
            //{
            //    DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            //}
            //catch (Exception)
            //{
            //    throw;
            //}
            //return DatasetName;
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_CitySearchDetails_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillGrid");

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

        public bool ActivateDeactivate(CityMasterDTO cityMasterDTO)
        {
            string sp_name = "[proc_CEMSRevamp_ActivateDeactivateCity_Web]";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@Id", cityMasterDTO.Id);
            parameter[1] = new SqlParameter("@IsActive", cityMasterDTO.status);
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

        public DataSet FillDropDownState()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_GetCityDetails";
            SqlParameter[] param = new SqlParameter[0];
            //param[0] = new SqlParameter("@Operation", "FillWarehouseDD");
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

        public DataSet CheckRegionCodeID(CityMasterDTO cityMasterDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_GetRegionCodeDetails";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@State", cityMasterDTO.StateID);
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
    }
}

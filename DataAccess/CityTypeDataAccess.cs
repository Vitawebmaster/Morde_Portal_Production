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
    public class CityTypeDataAccess : ICityTypeDataAccess
    {
        public bool InsertCityType(CityTypeDTO cityTypeDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_DML_CityType";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@CityType", cityTypeDTO.CityType);
            //parameter[1] = new SqlParameter("@Tier1", cityTypeDTO.Tier1);
            //parameter[2] = new SqlParameter("@Tier2", cityTypeDTO.Tier2);
            //parameter[3] = new SqlParameter("@Tier3", cityTypeDTO.Tier3);
            parameter[1] = new SqlParameter("@Operation", "Insert");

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
        public bool UpdateCityType(CityTypeDTO cityTypeDTO)
        {
            
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_DML_CityType";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@CityTypeID", cityTypeDTO.CityTypeID);
            parameter[1] = new SqlParameter("@CityType", cityTypeDTO.CityType);
            //parameter[2] = new SqlParameter("@Tier1", cityTypeDTO.Tier1);
            //parameter[3] = new SqlParameter("@Tier2", cityTypeDTO.Tier2);
            //parameter[4] = new SqlParameter("@Tier3", cityTypeDTO.Tier3);
            parameter[2] = new SqlParameter("@Operation", "Update");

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
        public DataSet CityTypeDetails()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_CityType";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ShowCityType");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public bool ActivateDeactivate(CityTypeDTO cityTypeDTO)
        {
            string sp_name = "Proc_DML_CityType";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@CityTypeID", cityTypeDTO.CityTypeID);
            parameter[1] = new SqlParameter("@IsActive", cityTypeDTO.status);
            parameter[2] = new SqlParameter("@Operation","Act_Deact");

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

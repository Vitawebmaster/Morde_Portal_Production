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
   public class TourTypeDataAccess: ITourTypeDataAccess
    {
        public bool INSERTTourType(TourTypeDTO TourTypeDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_TourType";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@TourType", TourTypeDTO.TourType);
            parameter[1] = new SqlParameter("@TourDescription", TourTypeDTO.TourDescription);
            parameter[2] = new SqlParameter("@Operation", "INSERTTourType");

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
        public DataSet gridlines()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_TourType";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ShowAllGrid11");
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

       public bool UpdateTourType(TourTypeDTO tourTypeDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_TourType";

            SqlParameter[] parameter = new SqlParameter[4];

            parameter[0] = new SqlParameter("@ID", tourTypeDTO.ID);
            parameter[1] = new SqlParameter("@TourType", tourTypeDTO.TourType);
            parameter[2] = new SqlParameter("@TourDescription", tourTypeDTO.TourDescription);
            parameter[3] = new SqlParameter("@Mode", "Update");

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

    
    public bool ActivateDeactivate(TourTypeDTO tourTypeDTO)
    {
        string sp_name = "Proc_DML_TourType";
        bool result = false;
        int RowsAffected = 0;
        SqlParameter[] parameter = new SqlParameter[3];
        parameter[0] = new SqlParameter("@ID", tourTypeDTO.ID);
        parameter[1] = new SqlParameter("@IsActive", tourTypeDTO.status);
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
    }
}


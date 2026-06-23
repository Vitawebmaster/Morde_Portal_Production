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
    public class LodingTypeDataAccess: ILodingTypeDataAccess
    {
       public bool InsertLodgingType(LodingTypeDTO lodingTypeDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_DML_LodgingType";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@LodgingType",lodingTypeDTO.LodgingType);
            //parameter[1] = new SqlParameter("@ownstay",lodingTypeDTO.ownstay);
          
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
        public bool UpdateLodgingType(LodingTypeDTO lodingTypeDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_DML_LodgingType";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@LodgingTypeID", lodingTypeDTO.LodgingTypeID);
            parameter[1] = new SqlParameter("@LodgingType", lodingTypeDTO.LodgingType);
            //parameter[2] = new SqlParameter("@ownstay", lodingTypeDTO.ownstay);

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
        public DataSet LodingTypes1()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_LodgingType";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ShowLodgingType");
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
      public  bool ActivateDeactivate(LodingTypeDTO lodingTypeDTO)
        {
            string sp_name = "Proc_DML_LodgingType";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@LodgingTypeID",lodingTypeDTO.LodgingTypeID);
            parameter[1] = new SqlParameter("@IsActive",lodingTypeDTO.status);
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

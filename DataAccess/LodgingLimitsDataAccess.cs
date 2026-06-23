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
     public class LodgingLimitsDataAccess : ILodgingLimitsDataAccess
     {
        public DataSet DesignationBind()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_LodgingLimits";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInDesignationDropdown");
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
        public DataSet LodgingTypeBind()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_LodgingLimits";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInLodgingDropdown");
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
        public DataSet CityTypeBind()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_LodgingLimits";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInCityTypeDropdown");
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
        public bool INSERTLodgingLimits(LodgingLimitsDTO lodgingLimitsDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_LodgingLimits";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@Designation", lodgingLimitsDTO.Designation);
            parameter[1] = new SqlParameter("@LodgingType", lodgingLimitsDTO.LodgingType);
            parameter[2] = new SqlParameter("@CityType", lodgingLimitsDTO.CityType);
            parameter[3] = new SqlParameter("@Limits", lodgingLimitsDTO.Limits);
           
            parameter[4] = new SqlParameter("@Operation", "INSERTLodgingLimits");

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

        public bool UpdateLodgingLimits(LodgingLimitsDTO lodgingLimitsDTO)
        {
             bool result = false;
        int RowsAffected = 0;
        string sp_name = "Proc_DML_LodgingLimits";
        SqlParameter[] parameter = new SqlParameter[6];
        parameter[0] = new SqlParameter("@LodgingLimitID", lodgingLimitsDTO.LodgingLimitID);
        parameter[1] = new SqlParameter("@Designation", lodgingLimitsDTO.Designation);
        parameter[2] = new SqlParameter("@LodgingType", lodgingLimitsDTO.LodgingType);
        parameter[3] = new SqlParameter("@CityType", lodgingLimitsDTO.CityType);
        parameter[4] = new SqlParameter("@Limits", lodgingLimitsDTO.Limits);

        parameter[5] = new SqlParameter("@Operation", "UpdateLodgingLimits");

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
       public DataSet LodgingLimitsBind()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_LodgingLimits";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ShowLodgingLimitsBindGrid");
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
        public int ActivateDeactivate(LodgingLimitsDTO lodgingLimitsDTO)
        {
            string sp_name = "Proc_DML_LodgingLimits";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@LodgingLimitID", lodgingLimitsDTO.LodgingLimitID);
            parameter[1] = new SqlParameter("@IsActive", lodgingLimitsDTO.status);
            parameter[2] = new SqlParameter("@Operation", "Act_Deact");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = 1;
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


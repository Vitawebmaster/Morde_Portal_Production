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
    public class FoodLimitsDataAccess : IFoodLimitsDataAccess
    {
        public DataSet DesignationBind()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_FoodLimits";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation","FillDataInDesignationDropdown");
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
        public DataSet FoodLimit()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_FoodLimits";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ShowFoodLimitsBindGrid");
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
        public bool INSERTFoodLimits(FoodLimitsDTO foodLimitsDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_FoodLimits";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@Designation", foodLimitsDTO.Designation);
            parameter[1] = new SqlParameter("@Limits", foodLimitsDTO.Limits);
            parameter[2] = new SqlParameter("@Operation", "INSERTFoodLimits");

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
    
        public bool UpdateFoodLimits(FoodLimitsDTO foodLimitsDTO)
        {
        bool result = false;
        int RowsAffected = 0;
        string sp_name = "Proc_DML_FoodLimits";
        SqlParameter[] parameter = new SqlParameter[4];

        parameter[0] = new SqlParameter("@Designation", foodLimitsDTO.Designation);
        parameter[1] = new SqlParameter("@Limits", foodLimitsDTO.Limits);
        parameter[2] = new SqlParameter("@FoodLimitID", foodLimitsDTO.FoodLimitID);
        parameter[3] = new SqlParameter("@Operation", "UpdateFoodLimits");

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
        public int ActivateDeactivate(FoodLimitsDTO foodLimitsDTO)
        {
            string sp_name = "Proc_DML_FoodLimits";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@FoodLimitID", foodLimitsDTO.FoodLimitID);
            parameter[1] = new SqlParameter("@IsActive", foodLimitsDTO.status);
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



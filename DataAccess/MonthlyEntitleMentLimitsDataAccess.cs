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
    public class MonthlyEntitleMentLimitsDataAccess : IMonthlyEntitleMentLimitsDataAccess
    {
        public DataSet FillGrid()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_MonthlyEnt";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation","ShowGrid");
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

        public bool InsertMEL(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_DML_MonthlyEnt";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@Designation", monthlyEntitleMentLimitsDTO.Designation);
            parameter[1] = new SqlParameter("@Description", monthlyEntitleMentLimitsDTO.Description);
            parameter[2] = new SqlParameter("@MonthlyEntitlements", monthlyEntitleMentLimitsDTO.MonthlyEntitlements);
            parameter[3] = new SqlParameter("@Limits ", monthlyEntitleMentLimitsDTO.Limits);
            parameter[4] = new SqlParameter("@Operation", "InsertMEL");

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

        public DataSet FillDesignationDropdown()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_MonthlyEnt";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInDropdown");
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
        public bool UpdateMEL(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_MonthlyEnt";

            SqlParameter[] parameter = new SqlParameter[6];

            parameter[0] = new SqlParameter("@Designation", monthlyEntitleMentLimitsDTO.Designation);
            parameter[1] = new SqlParameter("@Description", monthlyEntitleMentLimitsDTO.Description);
            parameter[2] = new SqlParameter("@MonthlyEntitlements ", monthlyEntitleMentLimitsDTO.MonthlyEntitlements);
            parameter[3] = new SqlParameter("@Limits ", monthlyEntitleMentLimitsDTO.Limits);
            parameter[4] = new SqlParameter("@ID", monthlyEntitleMentLimitsDTO.ID);
            parameter[5] = new SqlParameter("@Operation", "Update");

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

        public DataSet GetDescription(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_MonthlyEnt";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@Designations", monthlyEntitleMentLimitsDTO.Designation);
            sp_para[1] = new SqlParameter("@Operation", "FillDataInTextControl");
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
        public bool ActivateDeactivate(MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO)
        {
            string sp_name = "Proc_DML_MonthlyEnt";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ID",monthlyEntitleMentLimitsDTO.ID);
            parameter[1] = new SqlParameter("@IsActive",monthlyEntitleMentLimitsDTO.status);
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
        public DataSet FillMonthlyEntitlements()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_MonthlyEnt";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInDDLMonthlyEntitlement");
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
    }
}

    


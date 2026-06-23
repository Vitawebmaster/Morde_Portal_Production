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
   public class MonthlyEntitlementsDataAccess:IMonthlyEntitlementsDataAccess
    {
        public bool InsertMonthlyEntitlements(MonthlyEntitlementsDTO monthlyEntitlementsDTO)//string PublicTransport, string OwnVehicle
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_MonthlyEntitlementsMasterData_Web";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@MonthlyEntitlementsType", monthlyEntitlementsDTO.MonthlyEntitlementsType);
            parameter[1] = new SqlParameter("@MonthlyEntitlementsDes", monthlyEntitlementsDTO.MonthlyEntitlementsDes);
            parameter[2] = new SqlParameter("@Mode", "Insert");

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

        public bool UpdateMonthlyEntitlements(MonthlyEntitlementsDTO monthlyEntitlementsDTO)//string TransportTypeId, string PublicTransport, string OwnVehicle 
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_MonthlyEntitlementsMasterData_Web";

            SqlParameter[] parameter = new SqlParameter[4];

            parameter[0] = new SqlParameter("@MonthlyEntitlementsID", monthlyEntitlementsDTO.MonthlyEntitlementsID);
            parameter[1] = new SqlParameter("@MonthlyEntitlementsType", monthlyEntitlementsDTO.MonthlyEntitlementsType);
            parameter[2] = new SqlParameter("@MonthlyEntitlementsDes", monthlyEntitlementsDTO.MonthlyEntitlementsDes);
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

        public DataSet MonthlyEntitlementsDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_MonthlyEntitlementsDetails_Web";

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

        public bool ActivateDeactivate(MonthlyEntitlementsDTO monthlyEntitlementsDTO)//string TransportID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_MonthlyEntitlementsMasterData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@MonthlyEntitlementsID", monthlyEntitlementsDTO.MonthlyEntitlementsID);
            parameter[1] = new SqlParameter("@IsActive", monthlyEntitlementsDTO.status);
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

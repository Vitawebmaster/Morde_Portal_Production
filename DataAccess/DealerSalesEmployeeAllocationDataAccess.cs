using System;
using CEMS.DTO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.Utility.DataAccessUtility;
namespace DataAccess
{
    public class DealerSalesEmployeeAllocationDataAccess
    {
        public DataSet FillddlDealer()
        {
            DataSet dsDetails = new DataSet();

            string sp_name = "Proc_DealerSalesEmployeeAllocation";
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@Operation", "FillddlDealer");

            try
            {

                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
        }

        public DataSet FillddlUser()
        {
            DataSet dsDetails = new DataSet();

            string sp_name = "Proc_DealerSalesEmployeeAllocation";
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@Operation", "FillddlUser");

            try
            {

                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
        }

        public bool SubmitRecord(string dealerID, string userID, bool isapprove)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DealerSalesEmployeeAllocation";
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@dealerID", dealerID);
            parameter[1] = new SqlParameter("@userID", userID);
            parameter[2] = new SqlParameter("@Operation", "SubmitRecord");
            parameter[3] = new SqlParameter("@isapprove", isapprove);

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

        public DataSet GetAllocatedUsersDetails(string dealerID)
        {
            DataSet dsDetails = new DataSet();

            string sp_name = "Proc_DealerSalesEmployeeAllocation";
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@dealerID", dealerID);
            parameter[1] = new SqlParameter("@Operation", "GetAllocatedUsersDetails");


            try
            {

                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
        }

        public bool RemoveRecord(string dealerID, string userID)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DealerSalesEmployeeAllocation";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@dealerID", dealerID);
            parameter[1] = new SqlParameter("@userID", userID);
            parameter[2] = new SqlParameter("@Operation", "RemoveRecord");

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

        public DataSet CheckRecord(string dealerID, string userID)
        {
            DataSet dsDetails = new DataSet();

            string sp_name = "Proc_DealerSalesEmployeeAllocation";
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@dealerID", dealerID);
            parameter[1] = new SqlParameter("@userID", userID);
            parameter[2] = new SqlParameter("@Operation", "CheckRecord");


            try
            {

                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
        }

        public string CheckApprovedUser(string dealerID)
        {
            string getuserid;

            string sp_name = "Proc_DealerSalesEmployeeAllocation";
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@dealerID", dealerID);            
            parameter[1] = new SqlParameter("@Operation", "CheckApprovedUser");
            try
            {
                getuserid =(SqlHelper.ExecuteScalar(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter)).ToString();
            }
            catch (Exception)
            {
                throw;
            }

            return getuserid;
        }
    }
}

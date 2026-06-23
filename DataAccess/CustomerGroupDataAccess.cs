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
   public class CustomerGroupDataAccess:ICustomerGroupDataAccess
    {
        public DataSet CustomerGroupDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_CustomerGroupDetails_Web";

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

        public bool InsertCustomerGroup(CustomerGroupDTO customerGroupDTO)//string PublicTransport, string OwnVehicle
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_CustomerGroupMasterData_Web";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@CustomerGroupName", customerGroupDTO.CustomerGroupName);
            parameter[1] = new SqlParameter("@CustomerName", customerGroupDTO.CustomerName);
            parameter[2] = new SqlParameter("@MobileNumber", customerGroupDTO.MobileNumber);
            parameter[3] = new SqlParameter("@EmailID", customerGroupDTO.EmailID);
            parameter[4] = new SqlParameter("@Mode", "Insert");
            parameter[5] = new SqlParameter("@DealerID", customerGroupDTO.DealerID);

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

        public bool UpdateCustomerGroup(CustomerGroupDTO customerGroupDTO)//string TransportTypeId, string PublicTransport, string OwnVehicle 
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_CustomerGroupMasterData_Web";

            SqlParameter[] parameter = new SqlParameter[7];

            parameter[0] = new SqlParameter("@CustomerGroupID", customerGroupDTO.CustomerGroupID);
            parameter[1] = new SqlParameter("@CustomerGroupName", customerGroupDTO.CustomerGroupName);
            parameter[2] = new SqlParameter("@CustomerName", customerGroupDTO.CustomerName);
            parameter[3] = new SqlParameter("@MobileNumber", customerGroupDTO.MobileNumber);
            parameter[4] = new SqlParameter("@EmailID", customerGroupDTO.EmailID);
            parameter[5] = new SqlParameter("@Mode", "Update");
            parameter[6] = new SqlParameter("@DealerID", customerGroupDTO.DealerID);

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

        public bool ActivateDeactivate(CustomerGroupDTO customerGroupDTO)//string TransportID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_CustomerGroupMasterData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@CustomerGroupID", customerGroupDTO.CustomerGroupID);
            parameter[1] = new SqlParameter("@IsActive", customerGroupDTO.status);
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

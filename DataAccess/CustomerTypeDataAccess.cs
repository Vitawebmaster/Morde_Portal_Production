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
    public class CustomerTypeDataAccess : ICustomerTypeDataAccess
    {
        public DataSet CustomerTypeDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_CustomerTypeDetails_Web";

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

        public bool InsertCustomerType(CustomerTypeDTO customerTypeDTO)//string PublicTransport, string OwnVehicle
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_CustomerTypeMasterData_Web";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@SapKey", customerTypeDTO.SapKey);
            parameter[1] = new SqlParameter("@Description", customerTypeDTO.Description);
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

        public bool UpdateCustomerType(CustomerTypeDTO customerTypeDTO)//string TransportTypeId, string PublicTransport, string OwnVehicle 
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_CustomerTypeMasterData_Web";

            SqlParameter[] parameter = new SqlParameter[4];

            parameter[0] = new SqlParameter("@SapKeyID", customerTypeDTO.SapKeyID);
            parameter[1] = new SqlParameter("@SapKey", customerTypeDTO.SapKey);
            parameter[2] = new SqlParameter("@Description", customerTypeDTO.Description);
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

        public bool ActivateDeactivate(CustomerTypeDTO customerTypeDTO)//string TransportID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_CustomerTypeMasterData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("SapKeyID", customerTypeDTO.SapKeyID);
            parameter[1] = new SqlParameter("@IsActive", customerTypeDTO.status);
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

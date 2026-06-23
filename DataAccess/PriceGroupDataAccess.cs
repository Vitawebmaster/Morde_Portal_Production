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
   public class PriceGroupDataAccess:IPriceGroupDataAccess
    {
        public DataSet PriceGroupDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_PriceGroupDetails_Web";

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

        public bool InsertPriceGroup(PriceGroupDTO priceGroupDTO)//string PublicTransport, string OwnVehicle
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_PriceGroupMasterData_Web";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@PriceGroup", priceGroupDTO.PriceGroup);
            parameter[1] = new SqlParameter("@Description", priceGroupDTO.Description);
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

        public bool UpdatePriceGroup(PriceGroupDTO priceGroupDTO)//string TransportTypeId, string PublicTransport, string OwnVehicle 
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_PriceGroupMasterData_Web";

            SqlParameter[] parameter = new SqlParameter[4];

            parameter[0] = new SqlParameter("@PriceGroupID", priceGroupDTO.PriceGroupID);
            parameter[1] = new SqlParameter("@PriceGroup", priceGroupDTO.PriceGroup);
            parameter[2] = new SqlParameter("@Description", priceGroupDTO.Description);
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

        public bool ActivateDeactivate(PriceGroupDTO priceGroupDTO)//string TransportID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_PriceGroupMasterData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@PriceGroupID", priceGroupDTO.PriceGroupID);
            parameter[1] = new SqlParameter("@IsActive", priceGroupDTO.status);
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

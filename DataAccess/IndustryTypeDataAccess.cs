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
    public class IndustryTypeDataAccess : IIndustryTypeDataAccess
    {
        public bool InsertIndustryType(IndustryTypeDTO industryTypeDTO)//string PublicTransport, string OwnVehicle
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_IndustryTypeMasterData_Web";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@IndustryType", industryTypeDTO.IndustryType);
            parameter[1] = new SqlParameter("@Mode", "Insert");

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

        public bool UpdateIndustryType(IndustryTypeDTO industryTypeDTO)//string TransportTypeId, string PublicTransport, string OwnVehicle 
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_IndustryTypeMasterData_Web";

            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@IndustryTypeID", industryTypeDTO.IndustryTypeID);
            parameter[1] = new SqlParameter("@IndustryType", industryTypeDTO.IndustryType);
            parameter[2] = new SqlParameter("@Mode", "Update");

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

        public DataSet IndustryTypeDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_IndustryTypeDetails_Web";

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

        public bool ActivateDeactivate(IndustryTypeDTO industryTypeDTO)//string TransportID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_IndustryTypeMasterData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@IndustryTypeID", industryTypeDTO.IndustryTypeID);
            parameter[1] = new SqlParameter("@IsActive", industryTypeDTO.status);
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

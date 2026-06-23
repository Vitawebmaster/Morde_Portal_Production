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
    public class DesignationDataAccess : IDesingationDataAccess
    {

        public bool InsertDesignationData(DesignationDataDTO designationDataDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_DesignationData_Web";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@Designations", designationDataDTO.Designation);
            parameter[1] = new SqlParameter("@Descripiton", designationDataDTO.Description);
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


        public bool UpdateDesignationData(DesignationDataDTO designationDataDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_DesignationData_Web";

            SqlParameter[] parameter = new SqlParameter[4];

            parameter[0] = new SqlParameter("@DesignationID", designationDataDTO.DesignationDataID);
            parameter[1] = new SqlParameter("@Designations", designationDataDTO.Designation);
            parameter[2] = new SqlParameter("@Descripiton", designationDataDTO.Description);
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

        public DataSet DesignationData()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_DesignationData_Web";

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

        public bool ActivateDeactivate(DesignationDataDTO designationDataDTO)
        {
            string sp_name = "proc_CEMSRevamp_DML_DesignationData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@DesignationID", designationDataDTO.DesignationDataID);
            parameter[1] = new SqlParameter("@IsActive", designationDataDTO.status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");
            parameter[3] = new SqlParameter("@Designations", "");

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

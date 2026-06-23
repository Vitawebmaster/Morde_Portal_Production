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
    public class CRCCUSTGROUPDataAccess : ICRCCUSTGROUPDataAccess
    {

        public bool InsertCRCCustomerGroup(CRCCUSTGROUPDTO cRCCUSTGROUPDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_CRCCustomerGroup";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@GroupName", cRCCUSTGROUPDTO.GroupName);
            parameter[1] = new SqlParameter("@Description", cRCCUSTGROUPDTO.Description);
            parameter[2] = new SqlParameter("@Operation", "INSERTCRCCustomerGroup");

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
        public DataSet cpccus()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_CRCCustomerGroup";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ShowAllGrid");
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
        public bool ActivateDeactivate(CRCCUSTGROUPDTO cRCCUSTGROUPDTO)
        {
            string sp_name = "Proc_DML_CRCCustomerGroup";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ID", cRCCUSTGROUPDTO.ID);
            parameter[1] = new SqlParameter("@IsActive", cRCCUSTGROUPDTO.status);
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
        public bool Update(CRCCUSTGROUPDTO cRCCUSTGROUPDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_CRCCustomerGroup";

            SqlParameter[] parameter = new SqlParameter[4];

            parameter[0] = new SqlParameter("@ID", cRCCUSTGROUPDTO.ID);
            parameter[1] = new SqlParameter("@GroupName", cRCCUSTGROUPDTO.GroupName);
            parameter[2] = new SqlParameter("@Description", cRCCUSTGROUPDTO.Description);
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
    }
}

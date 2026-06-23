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
    public class TermsAndConditionsDataAccess
    {
        public DataSet InsertTermsnConditions(TermsAndConditionsDTO termsAndConditionsDTO)
        {
            //bool result = false;
            DataSet RowsAffected=new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_InsertTermsNConditions_Web";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@DealerId", termsAndConditionsDTO.DealerId);
            parameter[1] = new SqlParameter("@TermsAndConditions", termsAndConditionsDTO.TermsAndConditions);
            parameter[2] = new SqlParameter("@Mode", "Insert");

            try
            {
                RowsAffected = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            //if (RowsAffected > 0)
            //{
            //    result = true;
            //}
            return RowsAffected;
        }

        public DataSet TermsnConditionsDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_TermsnConditionsDetails_Web";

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

        public bool UpdateTermsnConditions(TermsAndConditionsDTO termsAndConditionsDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_InsertTermsNConditions_Web";

            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@ID", termsAndConditionsDTO.ID);
            parameter[1] = new SqlParameter("@TermsAndConditions", termsAndConditionsDTO.TermsAndConditions);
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

        public bool ActivateDeactivate(TermsAndConditionsDTO termsAndConditionsDTO)
        {
            string sp_name = "proc_CEMSRevamp_DML_InsertTermsNConditions_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ID", termsAndConditionsDTO.ID);
            parameter[1] = new SqlParameter("@IsActive", termsAndConditionsDTO.status);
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

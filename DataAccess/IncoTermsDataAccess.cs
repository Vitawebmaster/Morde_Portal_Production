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
    public class IncoTermsDataAccess : IIncoTermsDataAccess
    {

        public DataSet IncoTermsDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_IncoDetail_Web";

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

        public DataSet GetSearchInco(IncoTermsDTO incotermsDTO)//string searchTerm, string searchType
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_SearchIncoTerms_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@searchTearm", incotermsDTO.searchTerm);
            sp_para[1] = new SqlParameter("@searchType", incotermsDTO.searchType);
            try
            {
                DatasetName = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }


        public bool InsertInco(IncoTermsDTO incotermsDTO) //string IncoType, string IncoTerm, string Description
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_IncoData_Web";
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@IncoType", incotermsDTO.IncoType);
            parameter[1] = new SqlParameter("@IncoTerm", incotermsDTO.IncoTerm);
            parameter[2] = new SqlParameter("@Description", incotermsDTO.Description);
            parameter[3] = new SqlParameter("@Mode", "Insert");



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


        public bool UpdateInco(IncoTermsDTO incotermsDTO)//string IncoID, string IncoType, string IncoTerm, string Description
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_IncoData_Web";

            SqlParameter[] parameter = new SqlParameter[5];

            parameter[0] = new SqlParameter("@IncoID", incotermsDTO.IncoID);
            parameter[1] = new SqlParameter("@IncoType", incotermsDTO.IncoType);
            parameter[2] = new SqlParameter("@IncoTerm", incotermsDTO.IncoTerm);
            parameter[3] = new SqlParameter("@Description", incotermsDTO.Description);
            parameter[4] = new SqlParameter("@Mode", "Update");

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


        public bool Actideacti(IncoTermsDTO incotermsDTO)//string IncoID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_IncoData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@IncoID", incotermsDTO.IncoID);
            parameter[1] = new SqlParameter("@IsActive", incotermsDTO.status);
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

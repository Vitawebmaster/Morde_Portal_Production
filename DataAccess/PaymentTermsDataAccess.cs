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
    public class PaymentTermsDataAccess : IPaymentTermsDataAccess
    {
        public DataSet UOMDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_PTDetail_Web";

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


        public bool InsertPT(PaymentTermsDTO paymenttermsDTO)//string PTType, string PaymentTerm, string Description
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_PTData_Web";
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@PTType", paymenttermsDTO.PTType);
            parameter[1] = new SqlParameter("@PaymentTerm", paymenttermsDTO.PaymentTerm);
            parameter[2] = new SqlParameter("@Description", paymenttermsDTO.Description);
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


        public bool UpdatePT(PaymentTermsDTO paymenttermsDTO)//string PTID, string PTType, string PaymentTerm, string Description
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_PTData_Web";

            SqlParameter[] parameter = new SqlParameter[5];

            parameter[0] = new SqlParameter("@PTID", paymenttermsDTO.PTID);
            parameter[1] = new SqlParameter("@PTType", paymenttermsDTO.PTType);
            parameter[2] = new SqlParameter("@PaymentTerm", paymenttermsDTO.PaymentTerm);
            parameter[3] = new SqlParameter("@Description", paymenttermsDTO.Description);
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


        public bool ActivateDeactivate(PaymentTermsDTO paymenttermsDTO) //string PTID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_PTData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@PTID", paymenttermsDTO.PTID);
            parameter[1] = new SqlParameter("@IsActive", paymenttermsDTO.status);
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


        public DataSet GetSearchPT(PaymentTermsDTO paymenttermsDTO)//string searchTerm, string searchType
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_SearchPT_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@searchTearm", paymenttermsDTO.searchTerm);
            sp_para[1] = new SqlParameter("@searchType", paymenttermsDTO.searchType);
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
    }
}

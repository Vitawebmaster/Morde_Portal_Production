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
    public class AdavaceRequestPaymentStatusDataAccess : IAdavaceRequestPaymentStatusDataAccess
    {
        public DataSet FillDataGrid()
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillGridPaymentStaus");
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

        public DataSet FillDataInDropDown()
        {
            try
            {
                DataSet DatasetName = new DataSet();
                string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@Operation", "FillDropDownForAdvanceRequest");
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
            catch (Exception)
            {

                throw;
            }
        }

        public bool UpdateManagerPaymentStatus(AdavaceRequestPaymentStatusDTO adavaceRequestPaymentStatusDTO)//string AdvReqId, string FinanceStatus, string FinanceAmount, string FinanceComment, string FinanceStatusID
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@AdvReqId2", adavaceRequestPaymentStatusDTO.AdvReqId);
            parameter[1] = new SqlParameter("@FinanceStatus", adavaceRequestPaymentStatusDTO.FinanceStatus);
            parameter[2] = new SqlParameter("@FinanceAmount", adavaceRequestPaymentStatusDTO.FinanceAmount);
            parameter[3] = new SqlParameter("@FinanceComment", adavaceRequestPaymentStatusDTO.FinanceComment);
            parameter[4] = new SqlParameter("@FinanceStatusID", adavaceRequestPaymentStatusDTO.FinanceStatusID);
            parameter[5] = new SqlParameter("@Operation", "UpdateManagerPaymentStatus");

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

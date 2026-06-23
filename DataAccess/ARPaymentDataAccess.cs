using CEMS.DTO;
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
   public class ARPaymentDataAccess
    {

        public DataSet GetPaymentMode()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "proc_CEMSRevamp_ddlPaymentModeArPAyment_Web";

            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }

        public DataSet GetPOPaymentDetails(ARPaymentDTO ARDTO)
        {
            var list = new List<DealerPOPaymentDTO>();
            DataSet ds = new DataSet();
            string sp_name = "pro_CEMS_Revamp_FillSoPaymentGrid";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@DealerId", ARDTO.dealerID);
            param[1] = new SqlParameter("@CustomerID", ARDTO.cutomerid);
            //   param[1] = new SqlParameter("@InvoiceNo", dpDTO.InvoiceNo);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);

            }
            catch (Exception)
            {

                throw;
            }





            return ds;
        }
        public DataSet GetCustomerPaymentHistory(ARPaymentDTO ARDTO)
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@DealerID", ARDTO.dealerID);
            param[1] = new SqlParameter("@CustomerID", ARDTO.cutomerid);
            string CommandString = "pro_CEMS_Revamp_FillSoPaymentGrid";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, param);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }
        public DataSet GetDealerId(ARPaymentDTO ARDTO)
        {
            DataSet ds1 = new DataSet();
            SqlParameter[] parameter = new SqlParameter[1];
         
            parameter[0] = new SqlParameter("@DealerID", ARDTO.dealerID);

            string strQuery = "proc_mfpl_getdealerSapId";

            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }

        public DataSet GetInstrumentBalance(ARPaymentDTO ARDTO)
        {
            DataSet ds1 = new DataSet();
            SqlParameter[] parameter = new SqlParameter[7];
            parameter[0] = new SqlParameter("@BankName", ARDTO.BankName);
            parameter[1] = new SqlParameter("@BranchName", ARDTO.BranchName);
            parameter[2] = new SqlParameter("@InstrumentAmount", ARDTO.InstrumentAmount);
            parameter[3] = new SqlParameter("@InstrumentBalance", ARDTO.InstrumentBalanceAmount);
            parameter[4] = new SqlParameter("@InstrumentNo", ARDTO.InstrumentNo);
            parameter[5] = new SqlParameter("@PaymentModeID", ARDTO.PaymentMode);
            parameter[6] = new SqlParameter("@DealerID", ARDTO.dealerID);

            string strQuery = "[proc_CEMSMFPL_RemaningBalanceSO]";

            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }

        public DataSet CheckData(ARPaymentDTO ARDTO)
        {
            DataSet ds = new DataSet();

            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@BankName", ARDTO.BankName);
            parameter[1] = new SqlParameter("@BranchName", ARDTO.BranchName);
            parameter[2] = new SqlParameter("@InstrumentAmount", ARDTO.InstrumentAmount);
            parameter[3] = new SqlParameter("@InstrumentBalance", ARDTO.InstrumentBalanceAmount);
            parameter[4] = new SqlParameter("@InstrumentNo", ARDTO.InstrumentNo);
            parameter[5] = new SqlParameter("@PaymentModeID", ARDTO.PaymentMode);

            string strQuery = "proc_CEMSMFPL_CheckSOInstrumentRecord";

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public int InsertPOPayment(ARPaymentDTO ARDTO)
        {
            int result = 0;
            DataSet ds = new DataSet();
            int RowsAffected = 0;
            SqlParameter[] parameterParts = new SqlParameter[11];

            parameterParts[0] = new SqlParameter("@BillId", ARDTO.BillNO);
            parameterParts[1] = new SqlParameter("@InstrumentNo", ARDTO.InstrumentNo);
            parameterParts[2] = new SqlParameter("@BankName", ARDTO.BankName);
            parameterParts[3] = new SqlParameter("@BranchName", ARDTO.BranchName);
            parameterParts[4] = new SqlParameter("@PaymentMode", ARDTO.PaymentMode);
            parameterParts[5] = new SqlParameter("@InstrumentAmount", ARDTO.InstrumentAmount);
            parameterParts[6] = new SqlParameter("@ReceiveAmount", ARDTO.SettlementAmount);
            parameterParts[7] = new SqlParameter("@TotalAmount", ARDTO.TotalAmount);
            parameterParts[8] = new SqlParameter("@InstrumentBalance", ARDTO.InstrumentBalanceAmount);

            parameterParts[9] = new SqlParameter("@DealerID", ARDTO.dealerID);
            parameterParts[10] = new SqlParameter("@customerID", ARDTO.cutomerid);

            string strQuery = "proc_CEMSRevamp_DMLSOPayment";

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameterParts);


            }
            catch (Exception)
            {
                throw;
            }


            return RowsAffected;
        }
    }
}

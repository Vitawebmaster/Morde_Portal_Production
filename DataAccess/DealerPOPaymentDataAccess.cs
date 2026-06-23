using CEMS.IDataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.DataAccess
{
    public class DealerPOPaymentDataAccess : IDealerPOPaymentDataAccess
    {
        public DataSet POPaymentDetails(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            DataSet ds = new DataSet();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerId", dealerpopaymentDTO.dealerID);
            string CommandString = "Proc_CEMS_PaymentDetails";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString,param);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }



        public DataSet GetPaymentMode()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "proc_CEMSRevamp_ddlPaymentMode_Web";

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

        public DataSet GetStatusddl()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "proc_CEMSRevamp_ddlpostatus";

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
        public DataSet GetBalanceAmount(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            DataSet dsBalQty = new DataSet();
            string SP_Text = "PROC_CEMSRevamp_getGOODReceiptDetails";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@BalanceAmount", dealerpopaymentDTO.BalanceAmount);
            param[1] = new SqlParameter("@PaidAmount", dealerpopaymentDTO.PaidAmount);
            param[2] = new SqlParameter("@POItemPrice", dealerpopaymentDTO.POAmount);

            dsBalQty = DBConnection.ExecuteDataSetSPDB(SP_Text, param);

            return dsBalQty;
        }

        public bool InsertPOPayment(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            SqlParameter[] parameter = new SqlParameter[14];
            parameter[0] = new SqlParameter("@PONO", dealerpopaymentDTO.PONo);
            parameter[1] = new SqlParameter("@PO_Date", dealerpopaymentDTO.PODate);
            parameter[2] = new SqlParameter("@invoiceID", dealerpopaymentDTO.InvoiceNo);
            parameter[3] = new SqlParameter("@Invoice_Date", dealerpopaymentDTO.InvoiceDate);
            parameter[4] = new SqlParameter("@Invoice_Amnt", dealerpopaymentDTO.InvoiceAmount);
            parameter[5] = new SqlParameter("@POItemPrice", dealerpopaymentDTO.POAmount);
            parameter[6] = new SqlParameter("@PaymentStatus", dealerpopaymentDTO.Status);
            parameter[7] = new SqlParameter("@PaidAmount", dealerpopaymentDTO.PaidAmount);
            parameter[8] = new SqlParameter("@PaymentModeID", dealerpopaymentDTO.PaymentMode);
            parameter[9] = new SqlParameter("@InstrumentNo", dealerpopaymentDTO.InstrumentNo);
            parameter[10] = new SqlParameter("@SettlementAmount", dealerpopaymentDTO.SettlementAmount);
            parameter[11] = new SqlParameter("@BalanceAmount", dealerpopaymentDTO.BalanceAmount);
            parameter[12] = new SqlParameter("@PaymentDate", dealerpopaymentDTO.Date);
            parameter[13] = new SqlParameter("@DealerID", dealerpopaymentDTO.dealerID);


            bool resultso = Convert.ToBoolean(DBConnection.ExecuteNonQuery("proc_CEMSRevamp_InsertPOPayment", parameter));
            return resultso;
        }
        public DataSet InsertIntoPOPayment(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            DataSet resultPPR = new DataSet();
            SqlParameter[] parameterParts = new SqlParameter[7];

            parameterParts[0] = new SqlParameter("@BankName", dealerpopaymentDTO.BankName);
            parameterParts[1] = new SqlParameter("@BranchName", dealerpopaymentDTO.BranchName);
            parameterParts[2] = new SqlParameter("@InstrumentAmount", dealerpopaymentDTO.InstrumentAmount);
            parameterParts[3] = new SqlParameter("@AssignedAmount", dealerpopaymentDTO.AssignedAmount);
            parameterParts[4] = new SqlParameter("@InstrumentBalanceAmount", dealerpopaymentDTO.InstrumentBalanceAmount);

            parameterParts[5] = new SqlParameter("@InvoiceAmount", dealerpopaymentDTO.InvoiceAmount);
            parameterParts[6] = new SqlParameter("@InstrumentNo", dealerpopaymentDTO.InstrumentNo);
            parameterParts[7] = new SqlParameter("@InvoiceNo", dealerpopaymentDTO.InvoiceNo);
            parameterParts[8] = new SqlParameter("@Date", dealerpopaymentDTO.Date);



            string CommandString = "proc_CEMSMFPL_DML_InsertPOPayment_Web";

            resultPPR = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, parameterParts);
            //     resultPPR = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DML_ExpenseManagement_Web", parameterParts);
            return resultPPR;




        }

    }
}

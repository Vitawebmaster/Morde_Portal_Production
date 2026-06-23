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
    public class PaymentNotificationsDataAccess
    {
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

        public DataSet GetPOPaymentDetails(DealerPOPaymentDTO dpDTO)
        {
            var list = new List<DealerPOPaymentDTO>();
            DataSet ds = new DataSet();
            string sp_name = "Proc_CEMS_PaymentDetails";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerId", dpDTO.dealerID);
            //   param[1] = new SqlParameter("@InvoiceNo", dpDTO.InvoiceNo);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);
                //fill item details
                //for (int k = 0; k < ds.Tables[2].Rows.Count; k++)
                //{
                //    DealerPOPaymentDTO obj = new DealerPOPaymentDTO();
                //    //fill header
                // //   obj.AddedFromUI = false;
                //  //  obj.index = k;
                //    obj.PONo = ds.Tables[0].Rows[0]["PONo"].ToString();
                //    obj.InvoiceNo = ds.Tables[0].Rows[0]["InvoiceNo"].ToString();
                //    obj.InvoiceDate = ds.Tables[0].Rows[0]["InvoiceDate"].ToString();
                //    obj.InvoiceAmount = ds.Tables[0].Rows[0]["InvoiceAmount"].ToString();
                //    obj.POAmount = ds.Tables[0].Rows[0]["TotalPrice"].ToString();
                //    list.Add(obj);


                //}
            }
            catch (Exception)
            {

                throw;
            }





            return ds;
        }



        public DataSet GetInstrumentBalance(DealerPOPaymentDTO dpDTO)
        {
            DataSet ds1 = new DataSet();
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@BankName", dpDTO.BankName);
            parameter[1] = new SqlParameter("@BranchName", dpDTO.BranchName);
            parameter[2] = new SqlParameter("@InstrumentAmount", dpDTO.InstrumentAmount);
            parameter[3] = new SqlParameter("@InstrumentBalance", dpDTO.InstrumentBalanceAmount);
            parameter[4] = new SqlParameter("@InstrumentNo", dpDTO.InstrumentNo);
            parameter[5] = new SqlParameter("@PaymentModeID", dpDTO.PaymentMode);
            parameter[5] = new SqlParameter("@Dealerid", dpDTO.dealerID);
            string strQuery = "proc_CEMSMFPL_RemaningBalance";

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

        public DataSet CheckData(DealerPOPaymentDTO dpDTO)
        {
            DataSet ds = new DataSet();

            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@BankName", dpDTO.BankName);
            parameter[1] = new SqlParameter("@BranchName", dpDTO.BranchName);
            parameter[2] = new SqlParameter("@InstrumentAmount", dpDTO.InstrumentAmount);
            parameter[3] = new SqlParameter("@InstrumentBalance", dpDTO.InstrumentBalanceAmount);
            parameter[4] = new SqlParameter("@InstrumentNo", dpDTO.InstrumentNo);
            parameter[5] = new SqlParameter("@PaymentModeID", dpDTO.PaymentMode);

            string strQuery = "proc_CEMSMFPL_CheckInstrumentRecord";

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

        public int InsertPOPayment(DealerPOPaymentDTO dealerpopaymentDTO)
        {
            int result = 0;
            DataSet ds = new DataSet();
            int RowsAffected = 0;
            SqlParameter[] parameterParts = new SqlParameter[12];

            parameterParts[0] = new SqlParameter("@InvoiceNo", dealerpopaymentDTO.InvoiceNo);
            parameterParts[1] = new SqlParameter("@BankName", dealerpopaymentDTO.BankName);
            parameterParts[2] = new SqlParameter("@BranchName", dealerpopaymentDTO.BranchName);
            parameterParts[3] = new SqlParameter("@InstrumentAmount", dealerpopaymentDTO.InstrumentAmount);
            parameterParts[4] = new SqlParameter("@AssignedAmount", dealerpopaymentDTO.SettlementAmount);
            parameterParts[5] = new SqlParameter("@InstrumentBalanceAmount", dealerpopaymentDTO.InstrumentBalanceAmount);
            parameterParts[6] = new SqlParameter("@InvoiceAmount", dealerpopaymentDTO.InvoiceAmount);
            parameterParts[7] = new SqlParameter("@Date", dealerpopaymentDTO.Date);
            parameterParts[8] = new SqlParameter("@InstrumentNo", dealerpopaymentDTO.InstrumentNo);

            parameterParts[9] = new SqlParameter("@DealerID", dealerpopaymentDTO.dealerID);
            parameterParts[10] = new SqlParameter("@PaymentMode", dealerpopaymentDTO.PaymentMode);
            parameterParts[11] = new SqlParameter("@BalanceAmount", dealerpopaymentDTO.BalanceAmount);

            string strQuery = "proc_CEMSMFPL_DML_InsertPOPayment_Web";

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

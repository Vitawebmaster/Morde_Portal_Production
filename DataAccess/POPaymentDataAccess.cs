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
    public class POPaymentDataAccess : IPOPaymentDataAccess
    {
        public DataSet GetPOPaymentDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_CEMS_PaymentDetails";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetSearchPayment(POPaymentDTO pOPaymentDTO)//string searchTearm, string searchType
        {
            DataSet ds = new DataSet();
            //string CommandString = "proc_CEMSRevamp_SearchPayment";//proc_CEMSRevamp_SearchPO
            string CommandString = "proc_CEMSRevamp_SearchPO";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@searchTearm", pOPaymentDTO.searchTearm);
            param[1] = new SqlParameter("@searchType", pOPaymentDTO.searchType);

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

        public DataSet GetVendors_POPayment(POPaymentDTO pOPaymentDTO)
        {
            DataSet ds = new DataSet();
            //string CommandString = "Proc_CEMSRevamp_GetVendors_POPayment";
            string CommandString = "Proc_CEMSRevamp_Get_PODetails";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@Operation", "GetPONo");
            parameter[1] = new SqlParameter("@POID", pOPaymentDTO.POID);
            //dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetVendors_POPayment", parameter);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


        public int InsertPOPayment(POPaymentDTO pOPaymentDTO)
        {
            //SqlParameter[] parameter = new SqlParameter[9];
            //parameter[0] = new SqlParameter("@VendorID", pOPaymentDTO.VendorID);
            //parameter[1] = new SqlParameter("@POID", pOPaymentDTO.POID);
            //parameter[2] = new SqlParameter("@PaymentStatus", "Paid");
            //parameter[3] = new SqlParameter("@invoiceID", pOPaymentDTO.InvoiceID);
            //parameter[4] = new SqlParameter("@POItemPrice", pOPaymentDTO.InvoiceAmount);
            //parameter[5] = new SqlParameter("@PaymentMode", pOPaymentDTO.paymentmode);
            //parameter[6] = new SqlParameter("@InstrumentNo", pOPaymentDTO.Instrumentno);
            //parameter[7] = new SqlParameter("@PaymentDate ", pOPaymentDTO.paydate);
            //parameter[8] = new SqlParameter("@PaidAmount", pOPaymentDTO.paidAmount);
            //int resultso = DBConnection.ExecuteNonQuery("Proc_CEMS_Revamp_POPaymentInsert", parameter);
            //return resultso;

            SqlParameter[] parameter = new SqlParameter[10];
            parameter[0] = new SqlParameter("@PONo", pOPaymentDTO.lblPONo);//
            parameter[1] = new SqlParameter("@POStatus", pOPaymentDTO.lblPOStatus);//
            parameter[2] = new SqlParameter("@PODate", pOPaymentDTO.lblDate);//
            parameter[3] = new SqlParameter("@InvoiceNo", pOPaymentDTO.lblInvoiceNo);//
            parameter[4] = new SqlParameter("@InvoiceDate", pOPaymentDTO.lblInvoiceDate);
            parameter[5] = new SqlParameter("@PaidAmount", pOPaymentDTO.txtPaidAmount);//
            parameter[6] = new SqlParameter("@Paymentmode", pOPaymentDTO.ddlPaymentmode1);
            parameter[7] = new SqlParameter("@InstrumentNO ", pOPaymentDTO.txtInstrumentNO);
            parameter[8] = new SqlParameter("@Date", pOPaymentDTO.txtDate);
            parameter[9] = new SqlParameter("@InvoiceAmount", pOPaymentDTO.txtInvoiceAmount);//
            int resultso = DBConnection.ExecuteNonQuery("Proc_CEMS_Revamp_POPaymentInsert", parameter);
            return resultso;
        }

        public DataSet FillDataInGrid()
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_CEMSRevamp_Get_PODetails";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillGrid");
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




    }
}

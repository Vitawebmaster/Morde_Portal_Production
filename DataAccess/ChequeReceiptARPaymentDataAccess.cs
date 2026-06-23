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
   public class ChequeReceiptARPaymentDataAccess
    {
        public int InsertInstrument(ChequeReceiptARPaymentDTO chequeReceiptARPaymentDTO)//ChequeReceiptARPayment.aspx
        {
            SqlParameter[] sparam = new SqlParameter[7];
         
            sparam[0] = new SqlParameter("@BankName", chequeReceiptARPaymentDTO.bankname);
            sparam[1] = new SqlParameter("@BranchName", chequeReceiptARPaymentDTO.branchname);
            sparam[2] = new SqlParameter("@InstrumentAmount", chequeReceiptARPaymentDTO.instrumentamount);
            sparam[3] = new SqlParameter("@InstrumentNo", chequeReceiptARPaymentDTO.instrumentNo);
            sparam[4] = new SqlParameter("@DealerID", chequeReceiptARPaymentDTO.dealerid);
            sparam[5] = new SqlParameter("@paymentmodeid", chequeReceiptARPaymentDTO.PaymentMode);
            sparam[6] = new SqlParameter("@Balance", chequeReceiptARPaymentDTO.Balance);

            int resultDebit = DBConnection.ExecuteNonQuery("Proc_MFPL_Chequedetails", sparam);
            return resultDebit;
        }

        public int InsertInstrumentAP(ChequeReceiptARPaymentDTO chequeReceiptARPaymentDTO)//ChequeReceiptAPPayment.aspx
        {
            SqlParameter[] sparam = new SqlParameter[7];

            sparam[0] = new SqlParameter("@BankName", chequeReceiptARPaymentDTO.bankname);
            sparam[1] = new SqlParameter("@BranchName", chequeReceiptARPaymentDTO.branchname);
            sparam[2] = new SqlParameter("@InstrumentAmount", chequeReceiptARPaymentDTO.instrumentamount);
            sparam[3] = new SqlParameter("@InstrumentNo", chequeReceiptARPaymentDTO.instrumentNo);
            sparam[4] = new SqlParameter("@DealerID", chequeReceiptARPaymentDTO.dealerid);
            sparam[5] = new SqlParameter("@paymentmodeid", chequeReceiptARPaymentDTO.PaymentMode);
            sparam[6] = new SqlParameter("@Balance", chequeReceiptARPaymentDTO.Balance);
            int resultDebit = DBConnection.ExecuteNonQuery("Proc_MFPL_ChequedetailsAP", sparam);
            return resultDebit;
        }

        public DataSet GetGrid(ChequeReceiptARPaymentDTO chequeReceiptARPaymentDTO)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@dealerid", chequeReceiptARPaymentDTO.dealerid);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("proc_mfpl_grid_socheque", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetGrid1(ChequeReceiptARPaymentDTO chequeReceiptARPaymentDTO)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@dealerid", chequeReceiptARPaymentDTO.dealerid);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("proc_mfpl_grid_pocheque", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        
    }
}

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
    public class DebitNoteMasterDataAccess : IDebitNoteMasterDataAccess
    {
        public DataSet FillDDInvoiceNo()
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSMFPL_DML_DebitNoteMaster_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDDInvoiceNo");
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

       public DataSet FillTransaction()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_DropBoxTransactionType";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet FillDDCustomerName()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_DropBoxCustomer";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet FillDDPoNo()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_DropBoxPO";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }
        public DataSet InsertDebit(DebitNoteMasterDTO debitnotemasterDTO)
        {//301
            SqlParameter[] sparam = new SqlParameter[12];
            //  sparam[0] = new SqlParameter("@SONo", creditnotedto.SoNo);

            sparam[0] = new SqlParameter("@Comments", debitnotemasterDTO.Comments);
            sparam[1] = new SqlParameter("@Date", debitnotemasterDTO.DebitDate);
            sparam[2] = new SqlParameter("@Amount", debitnotemasterDTO.DebitAmount);
            sparam[3] = new SqlParameter("@BillNo", debitnotemasterDTO.billno);
            sparam[4] = new SqlParameter("@CustomerID", debitnotemasterDTO.CustomerID);
            sparam[5] = new SqlParameter("@TransactionType", debitnotemasterDTO.TransactionType);
            sparam[6] = new SqlParameter("@dealerID", debitnotemasterDTO.DealerID);
            sparam[7] = new SqlParameter("@ObjectTypeNo", "301");
            sparam[8] = new SqlParameter("@CustomerName", debitnotemasterDTO.CustomerName);
            sparam[9] = new SqlParameter("@CGSTValueQty", debitnotemasterDTO.CGSTValueQty);
            sparam[10] = new SqlParameter("@SGSTValueQty", debitnotemasterDTO.SGSTValueQty);
            sparam[11] = new SqlParameter("@IGSTValueQty", debitnotemasterDTO.IGSTValueQty);

            DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_InsertDebitNote", sparam);//Proc_CEMSRevamp_UpdateCreditNote
            return ds;
        }

        public DataSet GetDebitGrid(DebitNoteMasterDTO dbn)
        {
            
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@DealerID", dbn.DealerID);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_FillDebitgrid", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetDebitViewTransaction(int ID)
        {

            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@ID", ID);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("Proc_ViewDebitNote", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet DebitNoteItems(DebitNoteMasterDTO debitNoteMasterDTO)
        {
            SqlParameter[] sparam = new SqlParameter[16];
            //  sparam[0] = new SqlParameter("@SONo", creditnotedto.SoNo);

            sparam[0] = new SqlParameter("@itemid", debitNoteMasterDTO.itemid);
            sparam[1] = new SqlParameter("@CreditNoteQty", debitNoteMasterDTO.CreditNoteQty);
            sparam[2] = new SqlParameter("@UOMID", debitNoteMasterDTO.UOMID);
            sparam[3] = new SqlParameter("@ItemNetPrice", debitNoteMasterDTO.ItemNetPrice);
            sparam[4] = new SqlParameter("@ItemNetAmount", debitNoteMasterDTO.ItemNetAmount);
            sparam[5] = new SqlParameter("@ManufacturersTotalDiscount", debitNoteMasterDTO.ManufacturersTotalDiscount);
            sparam[6] = new SqlParameter("@DealerDiscountAmount", debitNoteMasterDTO.DealerDiscountAmount);
            sparam[7] = new SqlParameter("@CGST", debitNoteMasterDTO.CGST);
            sparam[8] = new SqlParameter("@SGST", debitNoteMasterDTO.SGST);
            sparam[9] = new SqlParameter("@IGST", debitNoteMasterDTO.IGST);

            sparam[10] = new SqlParameter("@CGSTValueQty", debitNoteMasterDTO.CGSTValueQty);
            sparam[11] = new SqlParameter("@SGSTValueQty", debitNoteMasterDTO.SGSTValueQty);
            sparam[12] = new SqlParameter("@IGSTValueQty", debitNoteMasterDTO.IGSTValueQty);
            sparam[13] = new SqlParameter("@CreditNoteID", debitNoteMasterDTO.DebitNoteID);
            sparam[14] = new SqlParameter("@BilledQty", debitNoteMasterDTO.BilledQty);
            sparam[15] = new SqlParameter("@TotalDiscount", debitNoteMasterDTO.TotalDiscount);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_InsertDebitNoteItems", sparam);//Proc_CEMSRevamp_UpdateCreditNote
            return ds;
        }
    }
}

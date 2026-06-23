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
    public class CreditNoteDataAccess : ICreditNoteDataAccess
    {

        public DataSet InsertCreditNote(CreditNoteDTO creditnotedto)//string CustomerName, string hfUserID , string Date,string Reference,string Number,string CreditAmt
        {
            SqlParameter[] sparam = new SqlParameter[12];
          //  sparam[0] = new SqlParameter("@SONo", creditnotedto.SoNo);

            sparam[0] = new SqlParameter("@Comments", creditnotedto.Comments);
            sparam[1] = new SqlParameter("@Date", creditnotedto.CreditDate);
            sparam[2] = new SqlParameter("@Amount", creditnotedto.CreditAmount);
            sparam[3] = new SqlParameter("@BillNo", creditnotedto.billno);
            sparam[4] = new SqlParameter("@CustomerID", creditnotedto.CustomerID);
            sparam[5] = new SqlParameter("@TransactionType", creditnotedto.TransactionType);
            sparam[6] = new SqlParameter("@dealerID", creditnotedto.DealerID);
            sparam[7] = new SqlParameter("@ObjectTypeNo", "300");
            sparam[8] = new SqlParameter("@CustomerName", creditnotedto.CustomerName);
            sparam[9] = new SqlParameter("@CGSTValueQty", creditnotedto.CGSTValueQty);
            sparam[10] = new SqlParameter("@SGSTValueQty", creditnotedto.SGSTValueQty);
            sparam[11] = new SqlParameter("@IGSTValueQty", creditnotedto.IGSTValueQty);

            DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_InsertCreditNote", sparam);//Proc_CEMSRevamp_UpdateCreditNote
            return ds;
        }
        public DataSet GetCreditGrid(CreditNoteDTO creditnotedto)
        {
            DataSet ds = new DataSet();
            SqlParameter[]sp=new SqlParameter[1];
            sp[0] = new SqlParameter("@DealerID", creditnotedto.DealerID);
         
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_FillCreditgrid", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetDeliveryNo(CreditNoteDTO creditnotedto)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_CEMSRevamp_GetCustomerBillNo";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CustomerName", creditnotedto.CustomerName);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch
            {
            }
            return ds;
        }
        public DataSet GetCustomerID(CreditNoteDTO creditnotedto)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_CEMSRevamp_GetCustomerID";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@CustomerName", creditnotedto.CustomerName);
            param[1] = new SqlParameter("@dealerid", creditnotedto.DealerID);
            param[2] = new SqlParameter("@CustomerID", creditnotedto.CustomerID);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch
            {
                throw;
            }
            return ds;
        }
        public DataSet Getsalesorderno(CreditNoteDTO creditnotedto)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_CEMSRevamp_GetSoNo";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@BillID", creditnotedto.billno);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);

            }
            catch
            {
            }
            return ds;
        }
        public DataSet GetTranstionType(CreditNoteDTO creditnotedto)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_CEMSRevamp_GetTranstionType";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@TranstionType", creditnotedto.TransactionType);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, sp_name);
            }
            catch
            {
            }
            return ds;
        }
        public DataSet GetSearchCrDr(CreditNoteDTO creditnotedto)
        {
            DataSet ds = new DataSet();
            string sp_name = "proc_MFPL_GetDrCrven_CustName";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@searchType", creditnotedto.SearchType);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }


        public DataSet GetCreditViewTransaction(int ID)
        {

            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@ID", ID);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("Proc_ViewCreateNote", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet CrediteNoteItems(CreditNoteDTO creditnotedto)
        {
            SqlParameter[] sparam = new SqlParameter[16];
            //  sparam[0] = new SqlParameter("@SONo", creditnotedto.SoNo);

            sparam[0] = new SqlParameter("@itemid", creditnotedto.itemid);
            sparam[1] = new SqlParameter("@CreditNoteQty", creditnotedto.CreditNoteQty);
            sparam[2] = new SqlParameter("@UOMID", creditnotedto.UOMID);
            sparam[3] = new SqlParameter("@ItemNetPrice", creditnotedto.ItemNetPrice);
            sparam[4] = new SqlParameter("@ItemNetAmount", creditnotedto.ItemNetAmount);
            sparam[5] = new SqlParameter("@ManufacturersTotalDiscount", creditnotedto.ManufacturersTotalDiscount);
            sparam[6] = new SqlParameter("@DealerDiscountAmount", creditnotedto.DealerDiscountAmount);
            sparam[7] = new SqlParameter("@CGST", creditnotedto.CGST);
            sparam[8] = new SqlParameter("@SGST", creditnotedto.SGST);
            sparam[9] = new SqlParameter("@IGST", creditnotedto.IGST);

            sparam[10] = new SqlParameter("@CGSTValueQty", creditnotedto.CGSTValueQty);
            sparam[11] = new SqlParameter("@SGSTValueQty", creditnotedto.SGSTValueQty);
            sparam[12] = new SqlParameter("@IGSTValueQty", creditnotedto.IGSTValueQty);
            sparam[13] = new SqlParameter("@CreditNoteID", creditnotedto.CreditNoteID);
            sparam[14] = new SqlParameter("@BilledQty", creditnotedto.BilledQty);
            sparam[15] = new SqlParameter("@TotalDiscount", creditnotedto.TotalDiscount);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_InsertCreditNoteItems", sparam);//Proc_CEMSRevamp_UpdateCreditNote
            return ds;
        }
    }
}

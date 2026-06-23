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
    public class DebitNoteDataAccess : IDebitNoteDataAccess
    {
        public DataSet GetVendorsInvoice(DebitNoteDTO debitnotedto)
        {
            DataSet ds = new DataSet();
            string sp_name = ("Proc_CEMSRevamp_GetVendorsDebitNote"); //Proc_CEMSRevamp_GetVendorsInvoice
             SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@selectDetails", debitnotedto.VendorName);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet GetInvoicePO(DebitNoteDTO debitnotedto)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_CEMSRevamp_GetInvoicePO";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@InvoiceID", debitnotedto.Invoice);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch
            { }
            return ds;
            
        }
        public int UpdateDebit(DebitNoteDTO debitnotedto)
        {
            SqlParameter[] sparam = new SqlParameter[4];
            sparam[0] = new SqlParameter("@POID", debitnotedto.POID);
            sparam[1] = new SqlParameter("@DebitDate", debitnotedto.DebitDate);
            sparam[2] = new SqlParameter("@DebitAmount", debitnotedto.DebitAmount);
            sparam[3] = new SqlParameter("@InvoiceID", debitnotedto.InvoiceID);
            int ds = DBConnection.ExecuteNonQuery("Proc_CEMSRevamp_UpdateDebit", sparam);

            return ds;
        }
    }
}
        
    

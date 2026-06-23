using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using CEMS.DTO;
using System.Data.SqlClient;

namespace CEMS.DataAccess
{
    public class InvoiceListDataAccess : IInvoiceListDataAccess
    {
        public DataSet FillGV(InvoiceListDTO invoiceListDTO)
        {
            DataSet ds = new DataSet();
            //string CommandString = "";//[dbo].[Proc_CEMS_FillGridGRList]
            SqlParameter[] sp = new SqlParameter[6];
            sp[0] = new SqlParameter("@Searchval", invoiceListDTO.searchval);
            sp[1] = new SqlParameter("@Searchtearm", invoiceListDTO.searchtearm);
            sp[2] = new SqlParameter("@Searchtearm1", invoiceListDTO.searchtearm1);
            
            sp[3] = new SqlParameter("@Fromdate", invoiceListDTO.Fromdate);
            sp[4] = new SqlParameter("@Todate", invoiceListDTO.Todate);
            sp[5] = new SqlParameter("@DealerID", invoiceListDTO.DealerID);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMS_InvoiceListSearch", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetGRDetailForInvoices(string InvoiceNo)
        {
            DataSet ds = new DataSet();
            //string CommandString = "";//[dbo].[Proc_CEMS_FillGridGRList]
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@InvoiceNo", InvoiceNo);
           

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("proc_MFPL_GRDetailForInvoices", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
    }
}

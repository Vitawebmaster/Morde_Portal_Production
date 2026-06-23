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
    public class DisplayPrimaryInvoiceDataAccess
    {
        public DataSet FillDealerName(string Userid)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_GetDealerName_DisplayCustomerReturns";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@userid", Userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }

        public DataSet FillPOType()
        {

            DataSet ds = new DataSet();
            string strQuery = "select '0' as POTypeID,'Select' as POType  union select POTypeID,POType from POTypeMaster ";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }
    }
}

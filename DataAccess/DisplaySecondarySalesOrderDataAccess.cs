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
    public class DisplaySecondarySalesOrderDataAccess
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

        public DataSet FillSoStatus()
        {
            DataSet ds = new DataSet();
            string strQuery = "select '0' as  SalesOrderStatusID,'Select' as Status union select SalesOrderStatusID,Status from SalesOrderStatus";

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
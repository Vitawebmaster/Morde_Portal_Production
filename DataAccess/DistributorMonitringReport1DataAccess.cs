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
    public class DistributorMonitringReport1DataAccess
    {
        public DataSet BindDealers()
        {
            DataSet ds = new DataSet();
            string CommandString = @"SELECT DealerId,DealerName from DealerMaster where IsActive=1 and dealerid!=1";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet BindMonths()
        {
            DataSet ds = new DataSet();
            string CommandString = @"select MonthID,Month from  MonthTable";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetMonthsName(string Fdate,string Tdate)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMS_GetMonthName";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Fdate", Fdate);
            param[1] = new SqlParameter("@Tdate", Tdate);
            param[2] = new SqlParameter("@Operation", "GetMonthName");            
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
    }
}

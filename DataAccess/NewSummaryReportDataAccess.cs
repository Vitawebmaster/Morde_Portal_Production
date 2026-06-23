using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
namespace CEMS.DataAccess
{
   public  class NewSummaryReportDataAccess
    {
        public DataSet FillMonth()
        {
            DataSet ds = new DataSet();
            string strQuery = "select ID,MonthName from MonthNumber";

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

        public DataSet FillToMonth()
        {
            DataSet ds = new DataSet();
            string strQuery = "select ID,MonthName from MonthNumber";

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

        public DataSet FillTargetName()
        {
            DataSet ds = new DataSet();
            string strQuery = "select ID,TargetName from NationalTargetHeader";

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

        public DataSet FillFromYear()
        {
            DataSet ds = new DataSet();
            string strQuery = "select YearId,Year from YearMaster";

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

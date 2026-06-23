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
   public class PaymentNotificationReportDataAccess
    {
        public DataSet FillAccountStatement(PaymentNotificationReportDTO asDTO)
        {

            DataSet ds = new DataSet();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerID", asDTO.DealerID);

            string CommandString = "proc_CEMS_PaymentNotificationReport";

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

        public DataSet FillAccountStatement1(PaymentNotificationReportDTO asDTO)
        {

            DataSet ds = new DataSet();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerID", asDTO.DealerID);

            string CommandString = "proc_CEMS_PaymentNotificationReportF2";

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

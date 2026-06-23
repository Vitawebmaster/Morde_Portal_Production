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
    public class AccountStatementUploadReportDataAccess
    {
        public DataSet AccountStatementUploadReport(AccountStatementUploadReportDTO accountStatementUploadReportDTO)
        {
            DataSet ds = new DataSet();

            SqlParameter[] sp = new SqlParameter[6];
            sp[0] = new SqlParameter("@Name", accountStatementUploadReportDTO.UserName);
            sp[1] = new SqlParameter("@FromDate", accountStatementUploadReportDTO.FromDate);
            sp[2] = new SqlParameter("@ToDate", accountStatementUploadReportDTO.ToDate);
            sp[3] = new SqlParameter("@DealerID", accountStatementUploadReportDTO.DealerID);
            sp[4] = new SqlParameter("@Searchterm1", accountStatementUploadReportDTO.Searchterm1);
            sp[5] = new SqlParameter("@Searchterm2", accountStatementUploadReportDTO.Searchterm2);


            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_AccountStatementDetails_Web", sp);//proc_CEMSRevamp_CFTrackingAllDetails_Web
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetUserID(AccountStatementUploadReportDTO accountStatementUploadReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_GetUserID_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UserName", accountStatementUploadReportDTO.UserName);
            param[1] = new SqlParameter("@Operation", "GetUserID");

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

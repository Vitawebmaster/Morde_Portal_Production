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
    public class PODownloadDataAccess
    {
        public DataSet PODownloadDetails(PODownloadReportDTO pODownloadReportDTO)
        {
            DataSet ds = new DataSet();
           
            SqlParameter[] sp = new SqlParameter[4];
            sp[0] = new SqlParameter("@UserID", pODownloadReportDTO.UserID);
            sp[1] = new SqlParameter("@PONumber", pODownloadReportDTO.PONumber);
            sp[2] = new SqlParameter("@FromDate", pODownloadReportDTO.FromDate);
            sp[3] = new SqlParameter("@ToDate", pODownloadReportDTO.ToDate);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_PODownloadDetails_Web", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetUserID(PODownloadReportDTO pODownloadReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_GetUserID_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UserName", pODownloadReportDTO.UserName);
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

        public DataSet PODownloadDetailsDateFilter(PODownloadReportDTO pODownloadReportDTO)
        {
            DataSet ds = new DataSet();

            SqlParameter[] sp = new SqlParameter[4];
            sp[0] = new SqlParameter("@UserID", pODownloadReportDTO.UserID);
            sp[1] = new SqlParameter("@FromDate", pODownloadReportDTO.FromDate);
            sp[2] = new SqlParameter("@ToDate", pODownloadReportDTO.ToDate);
            sp[3] = new SqlParameter("@Operation", "DateFilter");

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_PODownloadDetailsDateFilter_Web", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
    }
}

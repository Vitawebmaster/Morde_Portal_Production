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
    public class InvoiceUploadReportDataAccess
    {
        public DataSet InvoiceUploadReportDetails(InvoiceUploadReportDTO invoiceUploadReportDTO)
        {
            DataSet ds = new DataSet();

            SqlParameter[] sp = new SqlParameter[4];
            sp[0] = new SqlParameter("@InvoiceNo", invoiceUploadReportDTO.InvoiceNumber);
            sp[1] = new SqlParameter("@UserID", invoiceUploadReportDTO.UserID);
            sp[2] = new SqlParameter("@FromDate", invoiceUploadReportDTO.FromDate);
            sp[3] = new SqlParameter("@ToDate", invoiceUploadReportDTO.ToDate);
            //sp[4] = new SqlParameter("@DealerID", invoiceUploadReportDTO.DealerID);


            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_InvoiceUploadReportDetails_Web", sp);//proc_CEMSRevamp_CFTrackingAllDetails_Web
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetUserID(InvoiceUploadReportDTO invoiceUploadReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_GetUserIDForInvoiceUploadReport_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UserName", invoiceUploadReportDTO.UserName);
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

     

        public DataSet InvoiceUploadReportDateFilter(InvoiceUploadReportDTO invoiceUploadReportDTO)
        {

            DataSet ds = new DataSet();

            SqlParameter[] sp = new SqlParameter[4];
            sp[0] = new SqlParameter("@UserID", invoiceUploadReportDTO.UserID);
            sp[1] = new SqlParameter("@FromDate", invoiceUploadReportDTO.FromDate);
            sp[2] = new SqlParameter("@ToDate", invoiceUploadReportDTO.ToDate);
            sp[3] = new SqlParameter("@Operation", "DateFilter");

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_InvoiceUploadReportDetailsDateFilter_Web", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
    }
}

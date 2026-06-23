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
    public class SampleApprovalDataAccess : ISampleApprovalDataAccess
    {
        public DataSet GetSampleGrid(SampleApprovalDTO sampleapprovalDataAccess)
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_CEMS_FillGridSampleApproval";
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@UserID", sampleapprovalDataAccess.UserId);
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sp);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }


        public DataSet SampleApproveReject(SampleApprovalDTO sampleapprovalDataAccess)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@StatusID", sampleapprovalDataAccess.status);
                param[1] = new SqlParameter("@ApproveComment", sampleapprovalDataAccess.ApproveComment);
                param[2] = new SqlParameter("@SampleRequestID", sampleapprovalDataAccess.SampleRequestID);
                param[3] = new SqlParameter("@ItemID", sampleapprovalDataAccess.ItemID);
                param[4] = new SqlParameter("@Qty", sampleapprovalDataAccess.NoOfSample);
                param[5] = new SqlParameter("@Samplesize", sampleapprovalDataAccess.sampleSize);
                param[6] = new SqlParameter("@sampleQty", sampleapprovalDataAccess.SampleQty);

                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPLApproveSamplerequest", param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }


        public DataSet GetSampleDetailsById(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "Pro_CEMS_samplerequestsetdata";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@SampleRequestID", id);

            try
            {
              
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;

        }

    }
}

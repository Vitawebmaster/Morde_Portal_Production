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
   public class TourPlanApprovalDataAccess
    {
        public DataSet FillGridList(TourPlanApprovalDTO tpadto)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_FillTourPlanApprovalList";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@userid", tpadto.userid);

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
            catch (Exception)
            {

                throw;
            }
        }

        
        public DataSet GetDetailsById(TourPlanApprovalDTO tpdto)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_GetDetailsForApproval_ToupPlanApproval";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@id", tpdto.HeaderId);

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
            catch (Exception)
            {

                throw;
            }
        }
        public int ApproveTour(TourPlanApprovalDTO tpdto)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_Approve_TourPlan";
            SqlParameter[] parameter = new SqlParameter[4];


            parameter[0] = new SqlParameter("@ApprovedBy", tpdto.userid);
            parameter[1] = new SqlParameter("@ApprovalComment", tpdto.comment);
            parameter[2] = new SqlParameter("@Status", tpdto.status);
            parameter[3] = new SqlParameter("@id", tpdto.HeaderId);
            

            try
            {
                ds = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public int DeleteLine(TourPlanApprovalDTO tpdto)
        {
            int ds = 0;

            string sp_name = "Proc_mfpl_DeactivateApprovedLine_TourPlanApproval";
            SqlParameter[] parameter = new SqlParameter[1];
            
            parameter[0] = new SqlParameter("@id", tpdto.HeaderId);
            
            try
            {
                ds = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }
    }
}

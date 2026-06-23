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
    public class CaseManagementDataAccess
    {
        public DataSet FillDropDownCaseType()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_GetCaseTypeDetails";
            SqlParameter[] param = new SqlParameter[0];
            //param[0] = new SqlParameter("@Operation", "FillWarehouseDD");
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

        public DataSet FillDealerDropDown(CaseManagementDTO caseManagementDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_GetDealarName";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@userid", caseManagementDTO.userid);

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

        public bool InsertCaseManagementDetails(CaseManagementDTO caseManagementDTO)
        {
            string sp_name = "proc_CEMS_InsertCaseManagementDetails";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[10];

            // parameter[0] = new SqlParameter("@ID", caseManagementDTO.ID);
            parameter[0] = new SqlParameter("@CreatedBy", caseManagementDTO.CreatedBy);
            parameter[1] = new SqlParameter("@CustomerID", caseManagementDTO.customerid);
            parameter[2] = new SqlParameter("@DistributorName", caseManagementDTO.DistributorName);
            parameter[3] = new SqlParameter("@CaseType", caseManagementDTO.CaseType);
            parameter[4] = new SqlParameter("@CaseDetails", caseManagementDTO.Details);
            parameter[5] = new SqlParameter("@Attchment", caseManagementDTO.Attachement);
            parameter[6] = new SqlParameter("@AssignedTo", caseManagementDTO.AssignedTo);
            parameter[7] = new SqlParameter("@Operation", "InsertCaseManagement");
            parameter[8] = new SqlParameter("@ContactId", caseManagementDTO.Contactid);
            parameter[9] = new SqlParameter("@CRName", caseManagementDTO.CRName);
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public DataSet GetCaseDetailsById(CaseManagementDTO caseManagementDTO)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "proc_MFPL_GetGridDetailsForCaseManagement";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@CaseID", caseManagementDTO.CaseId);
            parameter[1] = new SqlParameter("@UID", caseManagementDTO.userid);

            try
            {
                //dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return dsDetails;
        }

        public DataSet FillDropDownAssignedTo(string Fnid)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_GetAssignedToDetails";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@FunctionalTeamID", Fnid);
            //param[0] = new SqlParameter("@Operation", "FillWarehouseDD");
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

        public DataSet FillDropDownCaseStatus()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_GetCaseStatusDetails";
            SqlParameter[] param = new SqlParameter[0];
            //param[0] = new SqlParameter("@Operation", "FillWarehouseDD");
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

        public DataSet GetFunctionalTeam(string userID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_GetFunctionalTeam";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@userid", userID);
            //param[0] = new SqlParameter("@Operation", "FillWarehouseDD");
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

        public DataSet GetCaseManagementDetails(string UserId)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "proc_MFPL_CaseManagementGrid";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UserID", UserId);
            param[1] = new SqlParameter("@Operation", "GetCaseManagementDetails");
            try
            {
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;

        }

        public DataSet getUsername(string UserId)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "proc_MFPL_CaseManagementGrid";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UserID", UserId);
            param[1] = new SqlParameter("@Operation", "getUsername");
            try
            {
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
        }

        public DataSet GetCaseManagementDetailsAdmin(string UserId)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "proc_MFPL_CaseManagementGrid";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UserID", UserId);
            param[1]=new SqlParameter("@Operation", "GetCaseManagementDetailsAdmin");
            try
            {
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;

        }

        public DataSet GetSe_SSE(CaseManagementDTO caseManagementDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_GetSalersEmployee_CaseManagment";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@dealerid", caseManagementDTO.DistributorName);
            //param[0] = new SqlParameter("@Operation", "FillWarehouseDD");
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

        public DataSet GetCaseHistoryById(int id)
        {

            DataSet dsDetails = new DataSet();
            string sp_name = "proc_MFPL_Gethistory";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@CaseID", id);

            try
            {
                //dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
            // throw new NotImplementedException();
        }

        public bool InsertUpdateCase(CaseManagementDTO caseManagementDTO)
        {
            string sp_name = "proc_CEMS_InsertUpdateCaseDetails";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[7];
            // parameter[0] = new SqlParameter("@ID", caseManagementDTO.ID);
            parameter[0] = new SqlParameter("@Status", caseManagementDTO.Status);
            parameter[1] = new SqlParameter("@AssignedTo", caseManagementDTO.AssignedTo);
            parameter[2] = new SqlParameter("@ActionTaken", caseManagementDTO.ActionTaken);
            parameter[3] = new SqlParameter("@Comment", caseManagementDTO.Comment);
            parameter[4] = new SqlParameter("@History", caseManagementDTO.History);
            parameter[5] = new SqlParameter("@CaseId", caseManagementDTO.CaseId);
            parameter[6] = new SqlParameter("@UpdatedBy", caseManagementDTO.UpdatedBy);
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public bool InsertCaseHistory(CaseManagementDTO caseManagementDTO)
        {
            string sp_name = "proc_CEMS_InsertCaseHistoryDetails";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@CaseId", caseManagementDTO.CaseId);
            parameter[1] = new SqlParameter("@UserID", caseManagementDTO.AssignedTo);
            parameter[2] = new SqlParameter("@UserName", caseManagementDTO.UserName);
            parameter[3] = new SqlParameter("@History", caseManagementDTO.History);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public DataSet GetCaseManagementId()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_GetCaseManagementID";
            SqlParameter[] param = new SqlParameter[0];
            //param[0] = new SqlParameter("@Operation", "FillWarehouseDD");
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

        public bool UpdateCaseManagement(CaseManagementDTO caseManagementDTO)
        {
            string sp_name = "Proc_MFPL_CaseManagement_UpdateCaseManagement";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@CaseId", caseManagementDTO.CaseId);
            parameter[1] = new SqlParameter("@Status", caseManagementDTO.Status);
            parameter[2] = new SqlParameter("@AssignedTo", caseManagementDTO.AssignedTo);
            parameter[3] = new SqlParameter("@Comment", caseManagementDTO.Comment);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public bool UpdateCaseManagementActionTaken(CaseManagementDTO caseManagementDTO)
        {
            string sp_name = "Proc_MFPL_CaseManagement_UpdateCaseManagementActionTaken";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@CaseId", caseManagementDTO.CaseId);
            parameter[1] = new SqlParameter("@ActionTaken", caseManagementDTO.ActionTaken);           

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public DataSet BindCaseImage(string ComplaintID)
        {
            DataSet ds = new DataSet();
            string strQuery = "select Attchment from CaseManagement where ID=" + Convert.ToInt32(ComplaintID);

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

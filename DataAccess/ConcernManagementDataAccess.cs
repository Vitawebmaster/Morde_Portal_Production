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
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace CEMS.DataAccess
{
    public class ConcernManagementDataAccess
    {

        public DataSet GetSe_SSE(ConcernManagementDTO cmdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_GetSalersEmployee_ConsernManagment";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@dealerid", cmdto.DistributorName);
            //sp_para[0] = new SqlParameter("@userid", cmdto.userid);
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


        public DataSet FillddlCRName(int DealerID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@DealerID", DealerID);
            sp_para[1] = new SqlParameter("@Operation","FillddlCRName");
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

        public DataSet FillddlDistribution(ConcernManagementDTO concernManagementDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_GetDealarName_concernmanagement12";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@userid", concernManagementDTO.userid);
           // sp_para[0] = new SqlParameter("@Operation", "FillddlDistributorName");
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

        public DataSet FillGridBind(string userid)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@USERID", userid);
            sp_para[1] = new SqlParameter("@Operation", "ShowGrid");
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
        public DataSet FillAdminGridBind(string userid)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@USERID", userid);
            sp_para[1] = new SqlParameter("@Operation", "ShowAdminGrid");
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

        public DataSet getUsername(string userid)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@USERID", userid);
            sp_para[1] = new SqlParameter("@Operation", "GetUserName");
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

        public DataSet SetconcernById(ConcernManagementDTO concernManagementDTO)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ID", concernManagementDTO.ID);
            parameter[1] = new SqlParameter("@USERID", concernManagementDTO.UserId);
            parameter[2] = new SqlParameter("@Operation","ShowData");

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

        public bool INSERTConcernManagement(ConcernManagementDTO concernManagementDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] parameter = new SqlParameter[25];
            parameter[0] = new SqlParameter("@CustomerID", concernManagementDTO.CustomerName);
            parameter[1] = new SqlParameter("@CreationDate", concernManagementDTO.CreationDate);
            parameter[2] = new SqlParameter("@DescriptionOfComplaint", concernManagementDTO.DescriptionOfComplaint);
            parameter[3] = new SqlParameter("@Attchment", concernManagementDTO.Attchment);
            parameter[4] = new SqlParameter("@CRName", concernManagementDTO.CRName);
            parameter[5] = new SqlParameter("@ContactNo", concernManagementDTO.ContactNo);
            parameter[6] = new SqlParameter("@Email", concernManagementDTO.Email);
            parameter[7] = new SqlParameter("@ProductName", concernManagementDTO.ProductName);
            parameter[8] = new SqlParameter("@DistributorName", concernManagementDTO.DistributorName);
            parameter[9] = new SqlParameter("@LotNo", concernManagementDTO.LotNo);
            parameter[10] = new SqlParameter("@Shift", concernManagementDTO.Shift);
            parameter[11] = new SqlParameter("@ProductionDate",concernManagementDTO.ProductionDate);
            parameter[12] = new SqlParameter("@BBDate", concernManagementDTO.BBDate);
            parameter[13] = new SqlParameter("@InvoiceNo", concernManagementDTO.InvoiceNo);
            parameter[14] = new SqlParameter("@InvoiceDate", concernManagementDTO.InvoiceDate);
            parameter[15] = new SqlParameter("@ReceiptDate", concernManagementDTO.ReceiptDate);
            parameter[16] = new SqlParameter("@TotProdQty", concernManagementDTO.TotProdQty);
            parameter[17] = new SqlParameter("@AffProdQty", concernManagementDTO.AffProdQty);
            parameter[18] = new SqlParameter("@StAreaTemp", concernManagementDTO.StAreaTemp);
            parameter[19] = new SqlParameter("@RelHumdity", concernManagementDTO.RelHumdity);
            parameter[20] = new SqlParameter("@Hygiene", concernManagementDTO.Hygiene);
            parameter[21] = new SqlParameter("@AssignedTo", concernManagementDTO.AssignedTo);
            parameter[22] = new SqlParameter("@Createdby", concernManagementDTO.Createdby);
            parameter[23] = new SqlParameter("@Operation", "INSERTConcernManagement");
            parameter[24] = new SqlParameter("@Contactid", concernManagementDTO.Contactid);
           // parameter[25] = new SqlParameter("@VideoName", concernManagementDTO.VideoName);
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }

        public DataSet GetFunctionalTeam(string userid)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@userid", userid);
            sp_para[1] = new SqlParameter("@Operation", "GetFunctionalTeam");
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

        public DataSet FillStatus()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "Status");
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

        //public DataSet FillAssignedTo(string Fnid)
        //{
        //    DataSet ds = new DataSet();
        //    string strQuery = "proc_CEMSRevamp_DML_ConcernManagement_Web";
        //    SqlParameter[] sp_para = new SqlParameter[2];
        //    sp_para[0] = new SqlParameter("@FunctionalTeamID", Fnid);
        //    sp_para[1] = new SqlParameter("@Operation", "FillddlAssignTo");
        //    try
        //    {
        //        ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return ds;
        //}
        public DataSet FillAssignedTo(string Fnid)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@FunctionalTeamID", Fnid);
            sp_para[1] = new SqlParameter("@Operation", "FillddlAssignTo");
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

        public DataSet FillContact(string CustomerID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@CustomerID", CustomerID);
            sp_para[1] = new SqlParameter("@Operation", "GetContactName");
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

        public DataSet SetCloseConcern(int id)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@id", id);
            sp_para[1] = new SqlParameter("@Operation", "SetCloseConcern");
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

        //public DataSet UpdateConcernManagement(ConcernManagementDTO concernManagementDTO)
        //{
        //    bool result = false;
        //    int RowsAffected = 0;
        //    DataSet ds = new DataSet();
        //    string sp_name = "proc_CEMSRevamp_DML_ConcernManagement_Web";

        //    SqlParameter[] parameter = new SqlParameter[8];

        //    parameter[0] = new SqlParameter("@ID", concernManagementDTO.ID);
        //    parameter[1] = new SqlParameter("@History", concernManagementDTO.Histroy);
        //    parameter[2] = new SqlParameter("@Comment", concernManagementDTO.Comment);
        //    parameter[3] = new SqlParameter("@Status", concernManagementDTO.Status);
        //    parameter[4] = new SqlParameter("@AssignedTo", concernManagementDTO.AssignedTo);
        //    parameter[5] = new SqlParameter("@UserID", concernManagementDTO.UserId);
        //    parameter[6] = new SqlParameter("@Name", concernManagementDTO.UserName);

        //    parameter[7] = new SqlParameter("@Operation", "ConcernManagementHistoryInsert");

        //    try
        //    {
        //        ds = DBConnection.ExecuteProcedure(sp_name, parameter);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    if (RowsAffected > 0)
        //    {
        //        //ds = true;
        //    }
        //    return ds;
        //}

        public DataSet INSERTConcernManagementHistory(ConcernManagementDTO concernManagementDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_ConcernManagement_Web";

            SqlParameter[] parameter = new SqlParameter[8];

            parameter[0] = new SqlParameter("@ID", concernManagementDTO.ID);
            parameter[1] = new SqlParameter("@History", concernManagementDTO.Histroy);
            parameter[2] = new SqlParameter("@Comment", concernManagementDTO.Comment);
            parameter[3] = new SqlParameter("@Status", concernManagementDTO.Status);
            parameter[4] = new SqlParameter("@AssignedTo", concernManagementDTO.AssignedTo);
            parameter[5] = new SqlParameter("@UserID", concernManagementDTO.UserId);
            parameter[6] = new SqlParameter("@Name", concernManagementDTO.UserName);

            parameter[7] = new SqlParameter("@Operation", "ConcernManagementHistoryInsert");

            try
            {
                ds = DBConnection.ExecuteProcedure(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                //ds = true;
            }
            return ds;
        }        

        

        public DataSet GetConcernManagementID()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "GetConcernManagement");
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

        public bool UpdateConcernManagement(ConcernManagementDTO concernManagementDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@ID", concernManagementDTO.ID);
            parameter[1] = new SqlParameter("@Comment", concernManagementDTO.Comment);
            parameter[2] = new SqlParameter("@Status", concernManagementDTO.ddlStatus);
            parameter[3] = new SqlParameter("@AssignedTo", concernManagementDTO.AssignedTo);
            parameter[4] = new SqlParameter("@Operation", "UpdateConcernManagement");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }
        public bool UpdateConcernManagement1(ConcernManagementDTO concernManagementDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@ID", concernManagementDTO.ID);
            parameter[1] = new SqlParameter("@Comment", concernManagementDTO.Comment);
            parameter[2] = new SqlParameter("@Status", concernManagementDTO.ddlStatus);
            parameter[3] = new SqlParameter("@AssignedTo", concernManagementDTO.AssignedTo);
            parameter[4] = new SqlParameter("@Operation", "UpdateConcernManagement");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }

        public bool InsertConcernhistory(ConcernManagementDTO concernManagementDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@ConcernID", concernManagementDTO.ID);
            parameter[1] = new SqlParameter("@Comment", concernManagementDTO.Comment);
            parameter[2] = new SqlParameter("@Status", concernManagementDTO.ddlStatus);
            parameter[3] = new SqlParameter("@AssignedTo", concernManagementDTO.AssignedTo);
            parameter[4] = new SqlParameter("@UpdatedBy", concernManagementDTO.Createdby);
            parameter[5] = new SqlParameter("@Operation", "InsertConcernhistory");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }

        public bool UpdateConcernManagementRCC_CA_PA(ConcernManagementDTO concernManagementDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_ConcernManagement_Web";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@ID", concernManagementDTO.ID);
            parameter[1] = new SqlParameter("@RootCauseConcern", concernManagementDTO.RootCauseOfComplaint);
            parameter[2] = new SqlParameter("@PreventiveAction", concernManagementDTO.PreventiveAction);
            parameter[3] = new SqlParameter("@CorrectiveAction", concernManagementDTO.CorrectiveAction);
            parameter[4] = new SqlParameter("@Operation", "UpdateConcernManagementRCC_CA_PA");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }

        public DataSet BindImage(string ComplaintID)
        {
            DataSet ds = new DataSet();
            string strQuery = "select Attchment,VideoName from ConcernManagement where ID="+ Convert.ToInt32(ComplaintID);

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

        public DataSet BindVideo(string complaintID)
        {
            DataSet ds = new DataSet();
            string strQuery = "select Attchment,VideoName from ConcernManagement where ID=" + Convert.ToInt32(complaintID);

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

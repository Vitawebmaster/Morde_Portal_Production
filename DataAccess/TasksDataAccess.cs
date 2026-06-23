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

namespace DataAccess
{
   public class TasksDataAccess
    {
        public DataSet InsertTask(TasksDTO tasksDTO)
        {
            DataSet result = new DataSet();
            int RowsAffected = 0;
            string sp_name = "proc_CEMS_Insert_Tasks";
            SqlParameter[] parameter = new SqlParameter[10];

            parameter[0] = new SqlParameter("@Operation", "InsertTask");
            parameter[1] = new SqlParameter("@TasksName", tasksDTO.TaskName);
            parameter[2] = new SqlParameter("@TargetDate", tasksDTO.TargetDate);
            parameter[3] = new SqlParameter("@Details", tasksDTO.TasksDetails);
            parameter[4] = new SqlParameter("@Priority", tasksDTO.Priority);
            parameter[5] = new SqlParameter("@Status", tasksDTO.Status);
            parameter[6] = new SqlParameter("@StartDate", tasksDTO.StartDate);
            parameter[7] = new SqlParameter("@Timebound", tasksDTO.Timebound);
            parameter[8] = new SqlParameter("@UserID", tasksDTO.UserID);
            parameter[9] = new SqlParameter("@ModifiedBy", tasksDTO.ModifyBY);
            try
            {
                result = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            //if (RowsAffected > 0)
            //{
            //    result = true;
            //}
            return result;
        }

        public DataSet GetAssigntoUser(string UID,int TaskId)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "Pro_MFPL_Task_ShowDataOnControls";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ID", UID);
            parameter[1] = new SqlParameter("@Operation", "GetAssigntoUser");
            parameter[2] = new SqlParameter("@TaskID", TaskId);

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
            //  throw new NotImplementedException();
        }

        public DataSet SetTaskOnControls(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "Pro_MFPL_Task_ShowDataOnControls";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ID", id);
            parameter[1] = new SqlParameter("@Operation", "ShowDataOnControls");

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

        public bool UpdateTasks(TasksDTO tasksDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMS_Insert_Tasks";
            SqlParameter[] parameter = new SqlParameter[10];
            parameter[0] = new SqlParameter("@Operation", "UpdateTask");
            parameter[1] = new SqlParameter("@TasksName", tasksDTO.TaskName);
            parameter[2] = new SqlParameter("@TargetDate", tasksDTO.TargetDate);
            parameter[3] = new SqlParameter("@Details", tasksDTO.TasksDetails);
            parameter[4] = new SqlParameter("@Priority", tasksDTO.Priority);
            parameter[5] = new SqlParameter("@Status", tasksDTO.Status);
            parameter[6] = new SqlParameter("@StartDate", tasksDTO.StartDate);
            parameter[7] = new SqlParameter("@Timebound", tasksDTO.Timebound);

              parameter[8] = new SqlParameter("@UserID", tasksDTO.UserID);

            parameter[9] = new SqlParameter("@ModifiedBy", tasksDTO.ModifyBY);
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

        public DataSet FillGrid(string Uid)
        {
            DataSet ds = new DataSet();
            string strQuery = "FillTaskgrid";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UID", Uid);
            param[1] = new SqlParameter("@Operation", "FillGrid");
            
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

        public DataSet BindAssign(string UID)
        {
            DataSet dsAssignUser = new DataSet();
            string sp_name = "Proc_CEMS_TaskAssign";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ManagerUserId", UID);
            try
            {
                dsAssignUser = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return dsAssignUser;
        }

        public DataSet GetStatus()
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "[Proc_CEMS_TaskStatus]";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);

            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet AssignTaskToUser(TasksDTO tasksDTO)
        {
            DataSet result = new DataSet();
           // int RowsAffected = 0;
            string sp_name = "proc_CEMS_AssignTasksToUser";
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@TaskTitle", tasksDTO.TaskName);
            parameter[1] = new SqlParameter("@UserID", tasksDTO.AssignTaskUserID);
            parameter[2] = new SqlParameter("@AssignedBy", tasksDTO.AssignedBy);            
            parameter[3] = new SqlParameter("@Operation", "AssignTaskToUser");
            try
            {
                result = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            //if (RowsAffected > 0)
            //{
            //    result = true;
            //}
            return result;
        }

        public static DataSet BindDetails_PreviousMeetings(int id)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "PROC_MFPL_Task_GetID";
                SqlParameter[] sp_para = new SqlParameter[1];
                //   sp_para[0] = new SqlParameter("@customerid", customerid);
                sp_para[0] = new SqlParameter("@id", id);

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

        public bool InsertHistory(TasksDTO tasksDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_EditTask_InsertHistory";
            SqlParameter[] parameter = new SqlParameter[13];
            parameter[0] = new SqlParameter("@TaskID", tasksDTO.ID);
            parameter[1] = new SqlParameter("@TaskName", tasksDTO.TaskName);
            parameter[2] = new SqlParameter("@Details", tasksDTO.TasksDetails);
            parameter[3] = new SqlParameter("@TaskStatus", tasksDTO.Status);
            parameter[4] = new SqlParameter("@StatusID", tasksDTO.StatusID);
            parameter[5] = new SqlParameter("@Priority", tasksDTO.Priority);
            parameter[6] = new SqlParameter("@PriorityID", tasksDTO.PriorityID);
            parameter[7] = new SqlParameter("@Timebound", tasksDTO.Timebound);
            parameter[8] = new SqlParameter("@TimeboundID", tasksDTO.TimeboundID);
            parameter[9] = new SqlParameter("@Comment", tasksDTO.Comment);
            parameter[10] = new SqlParameter("@UserID", tasksDTO.UserID);
            parameter[11] = new SqlParameter("@Operation", "InsertHistory");
            parameter[12] = new SqlParameter("@FileUpload", tasksDTO.FileUpload);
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

        public DataSet AssignByMe(string uID)
        {
            DataSet ds = new DataSet();
            string strQuery = "FillTaskgridAboutMe";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UID", uID);
            param[1] = new SqlParameter("@Operation", "AssignedByMe");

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

        public DataSet AssignToMe(string uID)
        {
            DataSet ds = new DataSet();
            string strQuery = "FillTaskgridAboutMe";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UID", uID);
            param[1] = new SqlParameter("@Operation", "AssignedToMe");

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

        public DataSet CreatedByme(string uID)
        {
            DataSet ds = new DataSet();
            string strQuery = "FillTaskgridAboutMe";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UID", uID);
            param[1] = new SqlParameter("@Operation", "CreatedByme");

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

        public bool DeleteTask(TasksDTO tasksDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_EditTask_DeleteTask";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@TaskID", tasksDTO.ID);
            parameter[1] = new SqlParameter("@Operation", "DeleteTask");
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

        public bool InsertAssignTaskToUser(TasksDTO tasksDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMS_InsertAssignTasksToUser";
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@TaskID", tasksDTO.ID);
            parameter[1] = new SqlParameter("@TaskTitle", tasksDTO.TaskName);
            parameter[2] = new SqlParameter("@UserID", tasksDTO.AssignTaskUserID);
            parameter[3] = new SqlParameter("@AssignedBy", tasksDTO.AssignedBy);
            //parameter[4] = new SqlParameter("@Operation", "InsertAssignTaskToUser");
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
    }
}

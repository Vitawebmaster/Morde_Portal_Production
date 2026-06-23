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
using System.Web;

namespace CEMS.DataAccess
{
    public class MFPLNewsDataAccess
    {


        public DataSet FillGrid()
        {
            DataSet ds = new DataSet();
            string CommandString = "CEMS_FillMFPLNewsGrid";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }
        public DataSet FillDD()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_MFPL_DML_FillDropDown_News";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text,CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public bool InsertMfplNews(MFPLNewsDto mfplnewsdto)
        {
            bool result = false;
            int RowsAffected = 0;
            string strQuery = "Proc_DML_MFPLNews";
            SqlParameter[] parameter = new SqlParameter[7];
            parameter[0] = new SqlParameter("@Title", mfplnewsdto.Title);
            parameter[1] = new SqlParameter("@Description", mfplnewsdto.Description);
            parameter[2] = new SqlParameter("@YoutubeLink", mfplnewsdto.YoutubeLink);
            parameter[3] = new SqlParameter("@AssignedTo", mfplnewsdto.AssignedTo);
            parameter[4] = new SqlParameter("@Photo",mfplnewsdto.Photo);
            parameter[5] = new SqlParameter("@Video", mfplnewsdto.Video);
            parameter[6] = new SqlParameter("@Mode", "insert");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);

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

        public bool UpdateMfplNews(MFPLNewsDto mfplnewsdto)
        {
            bool result = false;
            int RowsAffected = 0;
            // string strQuery = "Proc_DML_MFPLNews";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@MFPLNewsID", mfplnewsdto.MFPLNewsID);
            parameter[1] = new SqlParameter("@Title", mfplnewsdto.Title);
            parameter[2] = new SqlParameter("@Description", mfplnewsdto.Description);
            parameter[3] = new SqlParameter("@YoutubeLink", mfplnewsdto.YoutubeLink);
            parameter[4] = new SqlParameter("@AssignedTo", mfplnewsdto.AssignedTo);
            parameter[5] = new SqlParameter("@Video", mfplnewsdto.Video);
            parameter[6] = new SqlParameter("@Photo", mfplnewsdto.Photo);
            parameter[7] = new SqlParameter("@Mode", "Update");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "Proc_DML_MFPLNews", parameter);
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

        public DataSet GETdatatoedit(string mID)
        {
            DataSet ds = new DataSet();
            string CommandString = "[CEMS_FillMFPLNewsGrid_edit]";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@id", mID);

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString,parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }

        public DataSet GETNewsRead(int mID)
        {
            DataSet ds = new DataSet();
            string CommandString = "[CEMS_FillMFPLNewsGrid_edit]";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@id", mID);

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }
         

        public int DeleteNews(string mID)
        {
            int ds = 0;
            string CommandString = "Proc_DML_MFPLNews";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@id", mID);
            parameter[1] = new SqlParameter("@Mode", "Delete");

            try
            {
                ds = DBConnection.ExecuteNonQuery(CommandString, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }
       
    }
}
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
    public class DeligationMatrixDataAccess : IDeligationMatrixDataAccess
    {
        public bool InsertData(DeligationMatrixDTO deligationMatrixDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "SP_CEMS_MFPL_DeligationMatrix";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@UserName", deligationMatrixDTO.UserName);
            parameter[1] = new SqlParameter("@UserID", deligationMatrixDTO.UserID);
            parameter[2] = new SqlParameter("@ManagerName", deligationMatrixDTO.ManagerName);
            parameter[3] = new SqlParameter("@ManagerID", deligationMatrixDTO.ManagerID);
            parameter[4] = new SqlParameter("@Operation", "Insert");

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

        public DataSet FillDataInGrid()
        {
            DataSet ds = new DataSet();
            string strQuery = "SP_CEMS_MFPL_DeligationMatrix";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillDataInGrid");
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

        public DataSet GetUserID(string userName)
        {
            DataSet ds = new DataSet();
            string strQuery = "SP_CEMS_MFPL_DeligationMatrix";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@userName", userName);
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

        public DataSet GetDeligationDetailsById(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "SP_CEMS_MFPL_DeligationMatrix";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@DeligationID", id);
            parameter[1] = new SqlParameter("@Operation", "EditNew");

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

        public DataSet CheckData(DeligationMatrixDTO deligationMatrixDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "SP_CEMS_MFPL_DeligationMatrix";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@UserID", deligationMatrixDTO.UserID);
            param[1] = new SqlParameter("@ManagerID", deligationMatrixDTO.ManagerID);
            param[2] = new SqlParameter("@Operation", "CheckRecord");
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

        public bool ActivateDeactivate(DeligationMatrixDTO deligationMatrixDTO)//string VendorID, bool status
        {
            string sp_name = "SP_MFPL_DML_deligationActDiact_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@DeligationID", deligationMatrixDTO.DeligationID);
            parameter[1] = new SqlParameter("@IsActive", deligationMatrixDTO.status);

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

        public int Update(DeligationMatrixDTO deligationMatrixDTO)
        {
            throw new NotImplementedException();
        }

        public bool UpdateData(DeligationMatrixDTO deligationMatrixDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "SP_CEMS_MFPL_DeligationMatrix";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@DeligationID", deligationMatrixDTO.DeligationID);
            parameter[1] = new SqlParameter("@UserName", deligationMatrixDTO.UserName);
            parameter[2] = new SqlParameter("@UserID", deligationMatrixDTO.UserID);
            parameter[3] = new SqlParameter("@ManagerName", deligationMatrixDTO.ManagerName);
            parameter[4] = new SqlParameter("@ManagerID", deligationMatrixDTO.ManagerID);
            parameter[5] = new SqlParameter("@Operation", "Update");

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
    
  


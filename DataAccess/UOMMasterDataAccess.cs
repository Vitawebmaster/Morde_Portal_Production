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
   public class UOMMasterDataAccess : IUOMMasterDataAccess
    {
        public DataSet UOMDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_UOMDetail_Web";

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


        public bool InsertUOM(UOMMasterDTO uOMMasterDTO)//string UOMName, string UOMDescription
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_UOMData_Web";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@UOMName", uOMMasterDTO.UOMName);
            parameter[1] = new SqlParameter("@UOMDescription", uOMMasterDTO.UOMDescription);
            parameter[2] = new SqlParameter("@Mode", "Insert");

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


        public bool UpdateUOM(UOMMasterDTO uOMMasterDTO)//string UOMID, string UOMName, string UOMDescription 
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_UOMData_Web";

            SqlParameter[] parameter = new SqlParameter[4];

            parameter[0] = new SqlParameter("@UOMID", uOMMasterDTO.UOMID);
            parameter[1] = new SqlParameter("@UOMName", uOMMasterDTO.UOMName);
            parameter[2] = new SqlParameter("@UOMDescription", uOMMasterDTO.UOMDescription);
            parameter[3] = new SqlParameter("@Mode", "Update");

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


        public bool ActivateDeactivate(UOMMasterDTO uOMMasterDTO)//string UOMID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_UOMData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@UOMID", uOMMasterDTO.UOMID);
            parameter[1] = new SqlParameter("@IsActive", uOMMasterDTO.status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");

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

        public DataSet GetSearchUOMDetails(UOMMasterDTO uOMMasterDTO)//string searchTerm, string searchType
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_SearchUOM_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@searchTearm", uOMMasterDTO.searchTerm);
            sp_para[1] = new SqlParameter("@searchType", uOMMasterDTO.searchType);
            try
            {
                DatasetName = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return DatasetName;
        }
    }
}

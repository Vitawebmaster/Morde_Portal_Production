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
   public class TaxTypeMasterDataAccess: ITaxTypeMasterDataAccess
    {
        public DataSet TaxTypeDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_TaxTypeDetail_Web";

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

        public bool InsertTaxType(TaxTypeMasterDTO taxTypeMasterDTO)//string TaxType
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_TaxTypeData_Web";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@TaxType", taxTypeMasterDTO.@TaxType);
            parameter[1] = new SqlParameter("@Mode", "Insert");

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

        public bool UpdateTaxType(TaxTypeMasterDTO taxTypeMasterDTO)//string TaxTypeID, string @TaxType
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_TaxTypeData_Web";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@TaxTypeID", taxTypeMasterDTO.TaxTypeID);
            parameter[1] = new SqlParameter("@TaxType", taxTypeMasterDTO.TaxType);
            parameter[2] = new SqlParameter("@Mode", "Update");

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

        public bool ActivateDeactivate(TaxTypeMasterDTO taxTypeMasterDTO)//string TaxTypeID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_TaxTypeData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@TaxTypeID", taxTypeMasterDTO.TaxTypeID);
            parameter[1] = new SqlParameter("@IsActive", taxTypeMasterDTO.status);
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

        public DataSet GetSearchTaxTypeDetails(TaxTypeMasterDTO taxTypeMasterDTO)//string searchTerm, string searchType
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_SearchTaxType_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@searchTearm", taxTypeMasterDTO.searchTerm);
            sp_para[1] = new SqlParameter("@searchType", taxTypeMasterDTO.searchType);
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

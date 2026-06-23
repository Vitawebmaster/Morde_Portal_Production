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
   public class LocalVatDataAccess:ILocalVatDataAccess
    {
        public DataSet FillDD()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_InsertLocalVatMaster";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInDropdown");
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

        public bool InsertLocalVat(LocalVatDTO localVatDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertLocalVatMaster";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@StateID", localVatDTO.StateID);
            parameter[1] = new SqlParameter("@LocalVat", localVatDTO.LocalVat);
            parameter[2] = new SqlParameter("@StartDate", localVatDTO.StartDate);
            parameter[3] = new SqlParameter("@EndDate", localVatDTO.EndDate);
            parameter[4] = new SqlParameter("@DealerID", localVatDTO.DealerID);
            parameter[5] = new SqlParameter("@Operation", "InsertLocalVat");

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

        public DataSet FillGV()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_InsertLocalVatMaster";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInGridView");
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

        public DataSet CheckData(LocalVatDTO localVatDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckLocalVatMasterData";
            SqlParameter[] param = new SqlParameter[2];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@StateID", localVatDTO.StateID);
            param[1] = new SqlParameter("@Operation", "CheckRecord");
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
    }
}

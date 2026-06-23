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
    public class OtherTaxesDataAccess : IOtherTaxesDataAccess
    {
        public DataSet FillDD()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_InsertOtherTaxesMaster";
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

        public bool InsertStatewiseTax(OtherTaxesDTO otherTaxesDTO)
        {
            //DataSet result = new DataSet();
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertOtherTaxesMaster";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@StateID", otherTaxesDTO.StateID);
            parameter[1] = new SqlParameter("@Tax", otherTaxesDTO.TaxInPercentage);
            parameter[2] = new SqlParameter("@StartDate", otherTaxesDTO.StartDate);
            parameter[3] = new SqlParameter("@EndDate", otherTaxesDTO.EndDate);
            parameter[4] = new SqlParameter("@DealerID", otherTaxesDTO.DealerID);
            parameter[5] = new SqlParameter("@Operation", "InsertStatewiseTax");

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
            string strQuery = "Proc_MFPL_InsertOtherTaxesMaster";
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

        public bool ActivateDeactivate(OtherTaxesDTO otherTaxesDTO)
        {
            string sp_name = "proc_CEMSRevamp_OtherTaxes_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ID", otherTaxesDTO.ID);
            parameter[1] = new SqlParameter("@IsActive", otherTaxesDTO.Status);
            try
            {
                // RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                RowsAffected = DBConnection.ExecuteNonQuery(sp_name, parameter);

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

        public DataSet CheckData(OtherTaxesDTO otherTaxesDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckOtherTaxesData";
            SqlParameter[] param = new SqlParameter[2];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@StateID", otherTaxesDTO.StateID);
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

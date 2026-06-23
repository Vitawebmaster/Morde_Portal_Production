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

namespace  CEMS.DataAccess
{
   public class UOMConversionDataAccess:IUOMConversionDataAccess
    {
        public DataSet FillDD()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_UOMConversion";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ShowGridAUOM");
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

        public int ActivateDeactivate(UOMConversionDTO uOMConversionDTO)
        {
            string sp_name = "proc_CEMSMFPL_ActivateDeactivateUOMConversion";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ID", uOMConversionDTO.ID);
            parameter[1] = new SqlParameter("@IsActive", uOMConversionDTO.status);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public DataSet FillDDBUOMdropdown()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_UOMConversion";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ShowGriBAUOM");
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

        public bool InsertUOM(UOMConversionDTO uOMConversionDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_UOMConversion";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@BaseUOMqty", uOMConversionDTO.ddlBuom);
            parameter[1] = new SqlParameter("@BaseUOM", uOMConversionDTO.BaseUOMQty);
            parameter[2] = new SqlParameter("@AltUOMqty", uOMConversionDTO.ddlAUOM);
            parameter[3] = new SqlParameter("@AltUOM", uOMConversionDTO.AltUOMqty);
            parameter[4] = new SqlParameter("@Operation", "INSERTUOMConversion");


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
            string CommandString = "UOMConversionFillGrid";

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
    }
}

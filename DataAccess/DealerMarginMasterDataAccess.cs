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
   public class DealerMarginMasterDataAccess : IDealerMarginMasterDataAccess
    {
        public DataSet FillDataInDealerDD()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_InsertDealer_Margin_Master";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInDealerDD");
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

        public DataSet FillDataInMaterialDD(String DealerID)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_InsertDealer_Margin_Master";
            SqlParameter[] sp_para = new SqlParameter[2];
           
            sp_para[0] = new SqlParameter("@Operation", "FillDataInMaterialDD");
            sp_para[1] = new SqlParameter("@DealerID", DealerID);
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

        public bool InsertDealerMargine(DealerMarginMasterDTO dealerMarginMasterDTO)
        {
            //DataSet result = new DataSet();
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertDealer_Margin_Master";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@DealerID", dealerMarginMasterDTO.DealerID);
            parameter[1] = new SqlParameter("@ItemID", dealerMarginMasterDTO.ItemNo);
            parameter[2] = new SqlParameter("@Margin", dealerMarginMasterDTO.Margine);
            parameter[3] = new SqlParameter("@StartDate", dealerMarginMasterDTO.StartDate);
            parameter[4] = new SqlParameter("@EndDate", dealerMarginMasterDTO.EndDate);
            parameter[5] = new SqlParameter("@Operation", "InsertDealerMargineMaster");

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

        public DataSet FillGVDealerMarginMaster()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_InsertDealer_Margin_Master";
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

        public bool ActivateDeactivate(DealerMarginMasterDTO dealerMarginMasterDTO)//string RoleID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DealerMargineMaster_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@DealerMargineMaster", dealerMarginMasterDTO.DealerMarginMasterID);
            parameter[1] = new SqlParameter("@IsActive", dealerMarginMasterDTO.Status);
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


        public DataSet CheckData(DealerMarginMasterDTO dealerMarginMasterDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckDealerMarginMasterData";
            SqlParameter[] param = new SqlParameter[3];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@ItemNo", dealerMarginMasterDTO.ItemNo);
            param[1] = new SqlParameter("@DealerID", dealerMarginMasterDTO.DealerID);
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



    }
}

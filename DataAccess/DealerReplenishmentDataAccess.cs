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
   public class DealerReplenishmentDataAccess:IDealerReplenishmentDataAccess
    {
        public DataSet FillDropDownWarehouse(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_WarehouseDetails_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DalerID", dealerReplenishmentDTO.Dealereid);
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

        public DataSet GetDealerName(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_DealerReplenishment_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@DealerID", dealerReplenishmentDTO.DealerID);
            param[1] = new SqlParameter("@Operation", "GetDealerName");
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

        public bool InsertDealerReplenishment(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_DealerReplenishmentMasterData_Web";
            SqlParameter[] parameter = new SqlParameter[11];
            parameter[0] = new SqlParameter("@DealerID", dealerReplenishmentDTO.DealerID);
            parameter[1] = new SqlParameter("@DealerName", dealerReplenishmentDTO.DealerName);
            parameter[2] = new SqlParameter("@ItemCode", dealerReplenishmentDTO.ItemCode);
            parameter[3] = new SqlParameter("@Description", dealerReplenishmentDTO.Description);
            parameter[4] = new SqlParameter("@WarehouseName", dealerReplenishmentDTO.WarehouseName);
            parameter[5] = new SqlParameter("@BaseUOM", dealerReplenishmentDTO.BaseUOM);
            parameter[6] = new SqlParameter("@MinStock", dealerReplenishmentDTO.MinStock);
            parameter[7] = new SqlParameter("@MaxStock", dealerReplenishmentDTO.MaxStock);
            parameter[8] = new SqlParameter("@ReOrderPoint", dealerReplenishmentDTO.ReOrderPoint);
            parameter[9] = new SqlParameter("@Mode", "Insert");
            parameter[10] = new SqlParameter("@ItemId", dealerReplenishmentDTO.ItemID);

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

        public bool UpdateDealerReplenishment(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_DealerReplenishmentMasterData_Web";
            SqlParameter[] parameter = new SqlParameter[11];
            parameter[0] = new SqlParameter("@DealerReplenishmentID", dealerReplenishmentDTO.DealerReplenishmentID);
            parameter[1] = new SqlParameter("@DealerID", dealerReplenishmentDTO.DealerID);
            parameter[2] = new SqlParameter("@DealerName", dealerReplenishmentDTO.DealerName);
            parameter[3] = new SqlParameter("@ItemCode", dealerReplenishmentDTO.ItemCode);
            parameter[4] = new SqlParameter("@Description", dealerReplenishmentDTO.Description);
            parameter[5] = new SqlParameter("@WarehouseName", dealerReplenishmentDTO.WarehouseName);
            parameter[6] = new SqlParameter("@BaseUOM", dealerReplenishmentDTO.BaseUOM);
            parameter[7] = new SqlParameter("@MinStock", dealerReplenishmentDTO.MinStock);
            parameter[8] = new SqlParameter("@MaxStock", dealerReplenishmentDTO.MaxStock);
            parameter[9] = new SqlParameter("@ReOrderPoint", dealerReplenishmentDTO.ReOrderPoint);
            parameter[10] = new SqlParameter("@Mode", "Update");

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

        public bool ActivateDeactivate(DealerReplenishmentDTO dealerReplenishmentDTO)
        {
            string sp_name = "proc_CEMSRevamp_DML_DealerReplenishmentMasterData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@DealerReplenishmentID", dealerReplenishmentDTO.DealerReplenishmentID);
            parameter[1] = new SqlParameter("@IsActive", dealerReplenishmentDTO.status);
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

        public DataSet DealerReplenishmentDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_DealerReplenishmentDetails_Web";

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

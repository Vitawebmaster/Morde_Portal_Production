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
    public class SOPackingDataAccess
    {
        public static DataSet Packagingmaterial()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_PakegingMaterial_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Mode", "fillMaterial");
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

        public static DataSet PackagingType(string packingMaterialID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_PakegingMaterial_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@packingMaterialID", packingMaterialID);
            param[1] = new SqlParameter("@Mode", "materialtype");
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

        public static DataSet FillGrid(string dealerID, string BillNo)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_PakegingMaterial_Web";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@DealerID", dealerID);
            param[1] = new SqlParameter("@BillNo", BillNo);
            param[2] = new SqlParameter("@Mode", "FillGrid");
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

        public bool UpdatePackingStatus(string BillItemId)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_PakegingMaterial_Web";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@BillItemId", BillItemId);
            parameter[1] = new SqlParameter("@Mode", "UpdatePackingStatus");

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

        public bool UpdateUnPackingStatus(string ids)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_UnPakegingMaterial_Web";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ids", ids);
            //parameter[1] = new SqlParameter("@Operation", "UpdateUnPackingStatus");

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

        public DataSet InsertHeaderRecord(string BillNo, string PackingMaterial, string MaterialType)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_PakegingMaterial_Web";
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@BillNoHDR", BillNo);
            param[1] = new SqlParameter("@PackingMaterialHDR", PackingMaterial);
            param[2] = new SqlParameter("@MaterialTypeHDR", MaterialType);
            param[3] = new SqlParameter("@Mode", "InsertHeaderData");
            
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

        public bool InsertSOPackingDetails(SoPackingDTO soPackingDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string strQuery = "CEMS_Proc_SoPackingDetails";
            SqlParameter[] param = new SqlParameter[7];
            param[0] = new SqlParameter("@SoPackingHeaderID", soPackingDTO.SoPackingHeaderID);
            param[1] = new SqlParameter("@BillItemId", soPackingDTO.BillItemId);
            param[2] = new SqlParameter("@BillNumber", soPackingDTO.BillNumber);
            param[3] = new SqlParameter("@ItemID", soPackingDTO.ItemID);
            param[4] = new SqlParameter("@BilledQty", soPackingDTO.BilledQty);
            param[5] = new SqlParameter("@packingMaterial", soPackingDTO.packingMaterial);
            param[6] = new SqlParameter("@materialType", soPackingDTO.materialType);
            //param[3] = new SqlParameter("@Mode", "InsertSoPackingDetails");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, param);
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

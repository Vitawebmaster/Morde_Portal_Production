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
    public class ShipmentTrackingDataAccess
    {
        public static DataSet FillGrid(string dealerID, string CustomerID, string FromDate, string ToDate)
        {
            DataSet ds = new DataSet();
            //string strQuery = "proc_CEMSRevamp_DML_ShipmentTracking_Web";
            string strQuery = "proc_DML_ShipmentTracking";
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@DealerID", dealerID);
            param[1] = new SqlParameter("@CustomerID", CustomerID);
            param[2] = new SqlParameter("@FromDate", FromDate);
            param[3] = new SqlParameter("@ToDate", ToDate);
            param[4] = new SqlParameter("@Mode", "FillGrid");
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
            string sp_name = "proc_DML_ShipmentTracking";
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
            string sp_name = "proc_DML_UnPakegingMaterial_ShipmentTracking";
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

        public DataSet InsertHeaderRecord(string CustomerID, string FromDate, string ToDate)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_DML_ShipmentTracking";
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@CustomerID", CustomerID);
            param[1] = new SqlParameter("@FromDate", FromDate);
            param[2] = new SqlParameter("@ToDate", ToDate);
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

        public bool InsertSOPackingDetails(ShipmentTrackingDTO shipmentTrackingDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string strQuery = "CEMS_Proc_ShipmentTrackingDetails";
            SqlParameter[] param = new SqlParameter[10];
            param[0] = new SqlParameter("@ShipmentTrackingHeaderID", shipmentTrackingDTO.ShipmentTrackingHeaderID);
            param[1] = new SqlParameter("@BillItemId", shipmentTrackingDTO.BillItemId);
            param[2] = new SqlParameter("@SONumber", shipmentTrackingDTO.SONumber);
            param[3] = new SqlParameter("@BillNumber", shipmentTrackingDTO.BillNumber);
            param[4] = new SqlParameter("@ItemID", shipmentTrackingDTO.ItemID);
            param[5] = new SqlParameter("@BilledQty", shipmentTrackingDTO.BilledQty);
            param[6] = new SqlParameter("@CustomerID", shipmentTrackingDTO.CustomerID);
            param[7] = new SqlParameter("@FromDate", shipmentTrackingDTO.FromDate);
            param[8] = new SqlParameter("@Todate", shipmentTrackingDTO.Todate);
            param[9] = new SqlParameter("@Mode", "InsertShipmentTrackingDetails");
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

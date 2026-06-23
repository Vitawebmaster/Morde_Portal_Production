using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using CEMS.DTO;


namespace CEMS.DataAccess
{
    public class StockDispositionApproveDataAccess : IStockDispositionApproveDataAccess
    {
        public DataSet GetUOM()
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_CEMSRevamp_UOMDetails";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);

            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }
        public DataSet GetReasonCode()
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[0];

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetReasonCode", param);
            }
            catch (Exception ex)
            {

            }
            return ds;
        }
        //public DataSet StockDisposeSearch(PurchaseOrderDTO purchaseOrderDTO )
        //{
        //    DataSet ds = new DataSet();
        //    SqlParameter[] sp = new SqlParameter[2];
        //    sp[0] = new SqlParameter("@searchType", purchaseOrderDTO.searchType);
        //    sp[1] = new SqlParameter("@searchTearm", purchaseOrderDTO.searchTearm);
        //    try
        //    {
        //        ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_StockDisposeSearch", sp);
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return ds;
        //}

        public DataSet StockDisposeDispay1(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@UserId", stockDispositionApprovalDTO.UID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "CEMS_Revamp_StockDisposeDispay1", sp);

            }
            catch (Exception ex)
            {

            }
            return ds;
        }
        public DataSet getWareHouse()
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[0];
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "Proc_CEMSRevamp_getWareHouseForTempGrid", sp);

            }
            catch (Exception ex)
            {

            }
            return ds;
        }
        public DataSet GETMAP(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            DataSet ds = new DataSet();

            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@PartNumber", stockDispositionApprovalDTO.ItemID);
            parameter[1] = new SqlParameter("@WarehouseNo", stockDispositionApprovalDTO.WarehouseNo);
            // parameter[2] = new SqlParameter("@DealerID", stockDispositionApprovalDTO.DealerID);
            //   parameter[3] = new SqlParameter("@StockAppID", stockDispositionApprovalDTO.StockAppID);
            //   parameter[4] = new SqlParameter("@PortalPOItemNo", stockDispositionApprovalDTO.lblPortalPOItemID);
            // parameter[5] = new SqlParameter("@InvoiceDetailID", listOfGoodsReceiptDTO.invoiceid);

            //  string sp_name = "proc_CEMSMFPL_MAPSDR";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSMFPL_MAPSDR", parameter);


            }



            catch (Exception)
            {

                throw;
            }
            return ds;



        }




        public DataSet StockDispositionRequestReject(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@Status", stockDispositionApprovalDTO.status);
                param[1] = new SqlParameter("@ApproveComment", stockDispositionApprovalDTO.ApproveComment);
                param[2] = new SqlParameter("@StockDisposeID", stockDispositionApprovalDTO.StockAppID);
                param[3] = new SqlParameter("@ItemID", stockDispositionApprovalDTO.ItemID);
                param[4] = new SqlParameter("@WareHouseID", stockDispositionApprovalDTO.WarehouseNo);
                param[5] = new SqlParameter("@Mode", "Reject");
                param[6] = new SqlParameter("@ReasonCodeID", stockDispositionApprovalDTO.ReasonCode);
                ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_InsertStockDispose", param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet StockDispositionRequestAprrove(StockDispositionApprovalDTO stockDispositionApprovalDTO)
        {
            DataSet resultppr = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[7];

                param[0] = new SqlParameter("@Status", stockDispositionApprovalDTO.status);
                param[1] = new SqlParameter("@ApproveComment", stockDispositionApprovalDTO.ApproveComment);
                param[2] = new SqlParameter("@StockDisposeID", stockDispositionApprovalDTO.StockAppID);
                param[3] = new SqlParameter("@ItemID", stockDispositionApprovalDTO.ItemID);
                param[4] = new SqlParameter("@WareHouseID", stockDispositionApprovalDTO.WarehouseNo);
                param[5] = new SqlParameter("@Mode", "Approve");
                param[6] = new SqlParameter("@ReasonCodeID", stockDispositionApprovalDTO.ReasonCode);
                resultppr = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_InsertStockDispose", param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return resultppr;
        }
    }
}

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
    public class StockDispositionRequestDataAccess : IStockDispositionRequestDataAccess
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

        public DataSet GetStatus()
        {
            DataSet ds = new DataSet();
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "Proc_MFPL_GetStatus");
            }
            catch { }
            return ds;
        }

        public DataSet StockDisposeDispay(StockDispositionRequestDTO stockdispositionrequestdto)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@dealerId", stockdispositionrequestdto.DealerID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "CEMS_Revamp_StockDisposeDispay", sp);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet GetStockDispositionIDDetails(int stockDispositionID)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@StockDisposeID", stockDispositionID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "CEMS_Revamp_GetStockDispositionIDDetails", sp);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }


        public DataSet GetStockDispositionView(int stockDispositionID)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@StockDispositionID", stockDispositionID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "Proc_ViewStockDisposition", sp);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public DataSet GetReasonCode()
        {
            DataSet ds = new DataSet();
           SqlParameter[] param = new SqlParameter[0];
            
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetReasonCode", param);
            }
            catch { }
            return ds;
        }

        public DataSet DisplyApprovalStockDisposition(int UserID)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@UserId", UserID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "CEMS_Revamp_DisplyApprovalStockDisposition", sp);

            }
            catch (Exception ex)
            {
                throw (ex);
            }
            return ds;
        }

        public DataSet InsertStockDispose(StockDispositionRequestDTO stockdispositionrequestdto)
        {
            SqlParameter[] param = new SqlParameter[14];

            param[0] = new SqlParameter("@WareHouseID", stockdispositionrequestdto.WHID);
            param[1] = new SqlParameter("@Status", stockdispositionrequestdto.Status);
            param[2] = new SqlParameter("@ItemID", stockdispositionrequestdto.PartNumber);
            param[3] = new SqlParameter("@currentStock", stockdispositionrequestdto.CurrentStock);
            param[4] = new SqlParameter("@StockUOMID", stockdispositionrequestdto.StockUOMID);
            param[5] = new SqlParameter("@QtyDispose", stockdispositionrequestdto.DisposeQty);
            param[6] = new SqlParameter("@DisposeUOMID", stockdispositionrequestdto.DisposeUOM1);
            param[7] = new SqlParameter("@ReasonCodeID", stockdispositionrequestdto.ReasonCode1);
            param[8] = new SqlParameter("@RequestDate", stockdispositionrequestdto.RequestDate);
            param[9] = new SqlParameter("@Image", null);
            param[10] = new SqlParameter("@DistributoreComment", stockdispositionrequestdto.DistributoreComment);
            param[11] = new SqlParameter("@ObjectTypeNo", "105");
            param[12] = new SqlParameter("@dealerID", stockdispositionrequestdto.DealerID);
            param[13] = new SqlParameter("@Mode", "Created");


            DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_InsertStockDispose", param);
            return ds;
        }

        public DataSet StockDisposeSearch(StockDispositionRequestDTO stockdispositionrequestdto)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@searchType", stockdispositionrequestdto.searchType);
            sp[1] = new SqlParameter("@searchTearm", stockdispositionrequestdto.searchTearm);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_StockDisposeSearch", sp);
            }
            catch { }
            return ds;
        }


        public DataSet getWareHouse(StockDispositionRequestDTO stockdispositionrequestdto)
        {
            //    // throw new NotImplementedException();
            //    DataSet DatasetName = new DataSet();
            //    string sp_name = "Proc_CEMSRevamp_getWareHouseForTempGrid";
            //    try
            //    {
            //        DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);


            //    }
            //    catch (Exception)
            //    {

            //        throw;
            //    }
            //    return DatasetName;
            //}
            DataSet ds = new DataSet();

            //string CommandString = "select WHID,WHName from WarehouseMaster where IsActive=1";
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@DealerID", stockdispositionrequestdto.DealerID);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("StockDispositionWarehouse", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }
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



        /////////////////////////////// Back Office ////////////////////////////////////////////

        public DataSet StockDisposeDispay1_BackOffice()
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@Operation", "BackOfficeApproval");
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "CEMS_Revamp_StockDisposeDispay1_BackOffice", sp);

            }
            catch (Exception ex)
            {

            }
            return ds;
        }


        public DataSet StockDisposeApprovedDispay1_BackOffice()
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@Operation", "Approved");
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "CEMS_Revamp_StockDisposeDispay1_BackOffice", sp);

            }
            catch (Exception ex)
            {

            }
            return ds;
        }
    }
}

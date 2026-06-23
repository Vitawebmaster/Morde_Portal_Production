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
    public class GoodsReceiptDataAccess : IGoodsReceiptDataAccess
    {
        public System.Data.DataSet GetGoodReceipt()
        {
            DataSet DatasetName = new DataSet();
            string strQyery = "Proc_CEMSRevamp_GoodsReceipt_Web";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQyery);
            }
            catch (Exception)
            {
                throw;
            }
            return DatasetName;

        }

        public DataSet GetPODetails(GoodsReceiptDTO goodsreceiptdto)//string searchTearm
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "proc_CEMSRevamp_POInvoiceItemDetails"; //proc_CEMSRevamp_PODetailSearch
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@searchTearm", goodsreceiptdto.searchTearm);
            parameter[1] = new SqlParameter("@DealerID", goodsreceiptdto.DealerID);

            try
            {
                //dsUsers = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                dsUsers = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUsers;
        }


        public DataSet GetInvoicedetails(GoodsReceiptDTO goodsreceiptdto)//string searchTearm
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "proc_CEMSRevamp_InvoiceItemDetails"; //proc_CEMSRevamp_PODetailSearch
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@searchTearm", goodsreceiptdto.searchTearm);
            parameter[1] = new SqlParameter("@DealerID", goodsreceiptdto.DealerID);


            try
            {
                //dsUsers = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                dsUsers = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUsers;
        }

        public DataSet GetPOMaster()
        {
            DataSet dsDetails = new DataSet();

            SqlParameter[] parameter = new SqlParameter[2];

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSRevamp_POMaster");

            return dsDetails;
        }



        public DataSet GetGRPOMaster()
        {
            DataSet dsDetails = new DataSet();

            //SqlParameter[] parameter = new SqlParameter[2];
            string SQLQuery = "select POStatusMaster.POStatus,POStatusMaster.POStatusID from POStatusMaster where POStatusMaster.POStatus='Partialy Received'";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, SQLQuery);

            return dsDetails;
        }
        //public int InsertGoodReceipt(string PONumber, string GoodReceiptNo, string PartNumber, string TotOrderQty, string ReceiptQty, string Description, string UOM)
        //{
        //}
        public DataSet GetStateName()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select StateID,State from StateMaster where  IsActive=1 order by WhenEntered desc";

            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }

        public DataSet GetDistrictName(GoodsReceiptDTO goodsreceiptdto)
        {
            string strQuery;
            DataSet ds1 = new DataSet();
            if (goodsreceiptdto.p == "")
            {
                strQuery = "select DistrictID,DistrictName from DistrictMaster where  IsActive=1 order by WhenEntered desc";
            }
            else
            {
                strQuery = "select DistrictID,DistrictName from DistrictMaster where StateID='" + goodsreceiptdto.p + "' and IsActive=1 order by WhenEntered desc";
            }
            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }

        public DataSet GetGoodReceipt(GoodsReceiptDTO goodsreceiptdto)
        {
            SqlParameter[] param = new SqlParameter[9];
            param[0] = new SqlParameter("@PONumber", goodsreceiptdto.PoNumber);
            param[1] = new SqlParameter("@InvoiceNo", goodsreceiptdto.InvoiceNo);
            param[2] = new SqlParameter("@InvoiceDate", goodsreceiptdto.InvDate);
            param[3] = new SqlParameter("@GoodReceiptDate", goodsreceiptdto.GReceiptDate);
            param[4] = new SqlParameter("@HeaderComment", null);
            param[5] = new SqlParameter("@wh", goodsreceiptdto.WHID);
            param[6] = new SqlParameter("@dealerID", goodsreceiptdto.DealerID);
            param[7] = new SqlParameter("@ObjectTypeNo", "101");
            // param[8] = new SqlParameter("@Status", goodsreceiptdto.StatusID);
            param[8] = new SqlParameter("@FLAG", "G");
            DataSet ds2 = new DataSet();
            ds2 = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_InsertGoodReceipt", param);
            return ds2;

        }
        public DataSet InsertGoodReceipt(GoodsReceiptDTO goodsreceiptdto)
        {
            //SqlParameter[] parameter = new SqlParameter[17];
            //parameter[0] = new SqlParameter("@PONumber", goodsreceiptdto.PoNumber);
            //parameter[1] = new SqlParameter("@ItemID", goodsreceiptdto.PartNumber);
            //parameter[2] = new SqlParameter("@TotOrderQty", goodsreceiptdto.TotOrderQty);
            //parameter[3] = new SqlParameter("@ReceiptQty", goodsreceiptdto.ReceiptQty);
            //parameter[4] = new SqlParameter("@DamagedQty", goodsreceiptdto.DamangedQty);
            //parameter[5] = new SqlParameter("@Description", goodsreceiptdto.Description);
            //parameter[6] = new SqlParameter("@UOMID", goodsreceiptdto.UOM);
            //parameter[7] = new SqlParameter("@Status", "2");
            //parameter[8] = new SqlParameter("@POReceiptID", goodsreceiptdto.POReceiptIDs);
            //parameter[9] = new SqlParameter("@CreatedBy", goodsreceiptdto.CreatedBy);
            //parameter[10] = new SqlParameter("@InvoiceNo", goodsreceiptdto.InvoiceNo);
            //parameter[11] = new SqlParameter("@InvoiceDate", goodsreceiptdto.InvoiceDate);
            //parameter[12] = new SqlParameter("@GoodReceiptDate", goodsreceiptdto.GoodsReceiptDate);
            //parameter[13] = new SqlParameter("@WHID", goodsreceiptdto.WHID);
            //parameter[14] = new SqlParameter("@InvoiceQty", goodsreceiptdto.InvoiceQty);
            //parameter[15] = new SqlParameter("@ReasonID", goodsreceiptdto.ReasonID);


            SqlParameter[] parameter1 = new SqlParameter[15];
            parameter1[0] = new SqlParameter("@InvoiceNo", goodsreceiptdto.InvoiceNo);
            parameter1[1] = new SqlParameter("@ItemNo", goodsreceiptdto.ItemNo);
            parameter1[2] = new SqlParameter("@PortalPOItemNo", goodsreceiptdto.lblPortalPOItemID);
            parameter1[3] = new SqlParameter("@Description", goodsreceiptdto.ItemDesc);
            parameter1[4] = new SqlParameter("@UOMID", goodsreceiptdto.UOMID);
            // parameter1[5] = new SqlParameter("@AltUOMqty", goodsreceiptdto.AltUOMqty);
            parameter1[5] = new SqlParameter("@POQty", goodsreceiptdto.POQty);
            parameter1[6] = new SqlParameter("@InvoiceQty", goodsreceiptdto.InvoiceQty);
            parameter1[7] = new SqlParameter("@DamagedQty", goodsreceiptdto.DamagedQty);
            parameter1[8] = new SqlParameter("@ReasonID", goodsreceiptdto.ReasonID);
            parameter1[9] = new SqlParameter("@ReceiptQty", goodsreceiptdto.ReceiptQty);
            parameter1[10] = new SqlParameter("@POrtalPOID", goodsreceiptdto.PoNumber);
            parameter1[11] = new SqlParameter("@POReceiptID", goodsreceiptdto.POReceiptID);
            parameter1[12] = new SqlParameter("@GoodReceiptNo", goodsreceiptdto.GoodReceiptNo);
            parameter1[13] = new SqlParameter("@ShortQty", goodsreceiptdto.ShortQty);
            parameter1[14] = new SqlParameter("@FLAG", "I");
            DataSet ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_InsertGoodReceipt", parameter1);
            return ds;
        }

        public DataSet getGOODReceiptDetails(GoodsReceiptDTO goodsreceiptdto)
        {
            DataSet dsBalQty = new DataSet();
            string SP_Text = "PROC_CEMSRevamp_getGOODReceiptDetails";
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@InvoiceNo", goodsreceiptdto.InvoiceNo);
            param[1] = new SqlParameter("@ItemID", goodsreceiptdto.ItemID);
            param[2] = new SqlParameter("@PartDesc", goodsreceiptdto.ItemDesc);
            param[3] = new SqlParameter("@POID", goodsreceiptdto.POPoratlID);
            param[4] = new SqlParameter("@POItemID", goodsreceiptdto.lblPortalPOItemID);
            param[5] = new SqlParameter("@InvoiceDetailId",goodsreceiptdto.InvoiceDetailID);
            dsBalQty = DBConnection.ExecuteDataSetSPDB(SP_Text, param);
            return dsBalQty;
        }


        public bool InsertStockItem(GoodsReceiptDTO goodsreceiptdto)//string ReceiptQty, string UOM, string PartNumber, string Description, string WHID
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_InsertItemMaster";

            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@ReceiptQty", goodsreceiptdto.ReceiptQty);
            parameter[1] = new SqlParameter("@UOM", goodsreceiptdto.UOM);
            parameter[2] = new SqlParameter("@PartNumber", goodsreceiptdto.PartNumber);
            parameter[3] = new SqlParameter("@Description", goodsreceiptdto.Description);
            parameter[4] = new SqlParameter("@WarehouseNo", goodsreceiptdto.WHID);
            parameter[5] = new SqlParameter("@DealerID", goodsreceiptdto.DealerID);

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

        public DataSet GetReceiptReversalSearch(GoodsReceiptDTO goodsreceiptdto)//string searchTearm, string searchType
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "proc_CEMSRevamp_ReceiptSearchReversal";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@searchTearm", goodsreceiptdto.searchTearm);
            parameter[1] = new SqlParameter("@searchType", goodsreceiptdto.searchType);

            try
            {
                dsUsers = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUsers;
        }


        public DataSet GetWareHouseName(GoodsReceiptDTO goodsreceiptdto)
        {
            DataSet ds1 = new DataSet();
            string sp_Name = "Proc_MFPL_WarehouseDealerGoodRecept";
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@DealerID", goodsreceiptdto.DealerID);
            try
            {
                ds1 = DBConnection.ExecuteDataSetSPDB(sp_Name, sp);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds1;
        }

        public DataSet GetReasonName()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select ReasonID,ReasonName from ReasonMaster";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds1;
        }

        public DataSet ViewGRDetails(int GRID)
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "Proc_ViewGRdetails"; 
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@GRID", GRID);
            
            try
            {
                dsUsers = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUsers;
        }

    }
}

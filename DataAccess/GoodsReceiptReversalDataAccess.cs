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
    public class GoodsReceiptReversalDataAccess : IGoodsReceiptReversalDataAccess
    {
        public DataSet GetGoodReceipt()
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

        public DataSet GetPODetails(GoodsReceiptReversalDTO goodsreceiptreversaldto)//string searchTearm
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "proc_CEMSRevamp_PODetailSearch";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@searchTearm", goodsreceiptreversaldto.searchTearm);


            try
            {
                //  dsUsers = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                dsUsers = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUsers;
        }

        public DataSet GETMAP(GoodsReceiptReversalDTO goodsreceiptreversaldto)
        {
            DataSet ds = new DataSet();

            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@PartNumber", goodsreceiptreversaldto.ItemID);
            parameter[1] = new SqlParameter("@WarehouseNo", goodsreceiptreversaldto.WHID);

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

        //public int InsertGoodReceipt(string PONumber, string GoodReceiptNo, string PartNumber, string TotOrderQty, string ReceiptQty, string Description, string UOM)
        //{
        //}



        public bool InsertStockItem(GoodsReceiptReversalDTO goodsreceiptreversaldto)//string ReceiptQty, string UOM, string PartNumber, string Description, string WHID
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_InsertItemMaster";

            SqlParameter[] parameter = new SqlParameter[5];


            parameter[0] = new SqlParameter("@ReceiptQty", goodsreceiptreversaldto.ReceiptQty);
            parameter[1] = new SqlParameter("@UOM", goodsreceiptreversaldto.UOM);
            parameter[2] = new SqlParameter("@PartNumber", goodsreceiptreversaldto.PartNumber);
            parameter[3] = new SqlParameter("@Description", goodsreceiptreversaldto.Description);
            parameter[4] = new SqlParameter("@WarehouseNo", goodsreceiptreversaldto.WHID);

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

        public DataSet GetReceiptReversalSearch(GoodsReceiptReversalDTO goodsreceiptreversaldto)//string searchTearm, string searchType
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "proc_CEMSRevamp_ReceiptSearchReversal";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@searchTearm", goodsreceiptreversaldto.searchTearm);
            parameter[1] = new SqlParameter("@searchType", goodsreceiptreversaldto.searchType);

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
        public DataSet getWareHouse()
        {
            // throw new NotImplementedException();
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_CEMSRevamp_getWareHouseForTempGrid";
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
        public DataSet GoodReciptReversal(GoodsReceiptReversalDTO goodsreceiptreversaldto)
        {
            SqlParameter[] param = new SqlParameter[12];

            param[0] = new SqlParameter("@PONumber", goodsreceiptreversaldto.PONumber);
            param[1] = new SqlParameter("@PartNumber", goodsreceiptreversaldto.ItemID);
            param[2] = new SqlParameter("@Description", goodsreceiptreversaldto.Description);
            param[3] = new SqlParameter("@WareHouseNo", goodsreceiptreversaldto.WHID);
            param[4] = new SqlParameter("@UOM", goodsreceiptreversaldto.UOM);
            param[5] = new SqlParameter("@ReversalQty", goodsreceiptreversaldto.reverse);
            param[6] = new SqlParameter("@InvoiceNo", goodsreceiptreversaldto.InvoiceNo);
            param[7] = new SqlParameter("@InvoiceDate", goodsreceiptreversaldto.InvoiceDate);
            param[8] = new SqlParameter("@GResvDate", goodsreceiptreversaldto.GResvDate);
            param[9] = new SqlParameter("@ObjectTypeNo", "102");
            param[10] = new SqlParameter("@dealerID", goodsreceiptreversaldto.DealerID);
            param[11] = new SqlParameter("@POReceiptID", goodsreceiptreversaldto.POReceiptID);

            // param[6] = new SqlParameter("@POReceiptID", POReceiptID);

            DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GoodReciptReversal", param);
            return ds;
        }
    }
}

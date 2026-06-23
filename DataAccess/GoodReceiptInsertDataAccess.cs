using CEMS.DTO;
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
    public class GoodReceiptInsertDataAccess
    {
        public DataSet GetGoodReceipt(GoodsReceiptDTO listOfGoodsReceiptDTO)
        {
            //foreach (var GRHeader in listOfGoodsReceiptDTO)
            //{
            //var POReceiptID = 0;
            // var GoodReceiptNo = 0;
            //bool result = false;
            //int RowsAffected = 0;
            //string Proc_Name = "proc_CEMSRevamp_InsertGoodReceipt";
            //foreach (var item in listOfGoodsReceiptDTO)
            //{
            SqlParameter[] param = new SqlParameter[9];
            param[0] = new SqlParameter("@PONumber", listOfGoodsReceiptDTO.POPoratlID);
            param[1] = new SqlParameter("@InvoiceNo", listOfGoodsReceiptDTO.InvoiceNo);
            param[2] = new SqlParameter("@InvoiceDate", listOfGoodsReceiptDTO.InvDate);
            param[3] = new SqlParameter("@GoodReceiptDate", listOfGoodsReceiptDTO.GReceiptDate);
            param[4] = new SqlParameter("@HeaderComment", null);
            param[5] = new SqlParameter("@wh", listOfGoodsReceiptDTO.WHID);
            param[6] = new SqlParameter("@dealerID", listOfGoodsReceiptDTO.DealerID);
            param[7] = new SqlParameter("@ObjectTypeNo", "101");
            param[8] = new SqlParameter("@FLAG", "G");
            DataSet ds2 = new DataSet();
            ds2 = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_InsertGoodReceipt", param);
            // POReceiptID = Convert.ToInt32(ds2.Tables[0].Rows[0]["POReceiptID"].ToString());
            // GoodReceiptNo = Convert.ToInt32(ds2.Tables[0].Rows[0]["GoodReceiptNo"].ToString());
            return ds2;
            //}


        }

        public void GetGRItemDetails(GoodsReceiptDTO goodsreceiptdto)
        {
            SqlParameter[] parameter1 = new SqlParameter[17];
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
            parameter1[10] = new SqlParameter("@POrtalPOID", goodsreceiptdto.POPoratlID);
            parameter1[11] = new SqlParameter("@POReceiptID", goodsreceiptdto.POReceiptID);
            parameter1[12] = new SqlParameter("@GoodReceiptNo", goodsreceiptdto.GoodReceiptNo);
            parameter1[13] = new SqlParameter("@ShortQty", goodsreceiptdto.ShortQty);
            parameter1[14] = new SqlParameter("@FLAG", "I");
            parameter1[15] = new SqlParameter("@ItemID", goodsreceiptdto.PartNumber);
            parameter1[16] = new SqlParameter("@InvoiceDetailID", goodsreceiptdto.InvoiceDetailID);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_InsertGoodReceipt", parameter1);

        }

        public void InsertStockItem(GoodsReceiptDTO listOfGoodsReceiptDTO)
        {
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@ReceiptQty", listOfGoodsReceiptDTO.ReceiptQty);
            parameter[1] = new SqlParameter("@UOM", listOfGoodsReceiptDTO.UOM);
            parameter[2] = new SqlParameter("@PartNumber", listOfGoodsReceiptDTO.PartNumber);
            parameter[3] = new SqlParameter("@Description", listOfGoodsReceiptDTO.Description);
            parameter[4] = new SqlParameter("@WarehouseNo", listOfGoodsReceiptDTO.WHID);
            parameter[5] = new SqlParameter("@DealerID", listOfGoodsReceiptDTO.DealerID);

            try
            {
                DataSet ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_InsertItemMaster", parameter);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void GetMAP(GoodsReceiptDTO listOfGoodsReceiptDTO)
        {
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@PartNumber", listOfGoodsReceiptDTO.PartNumber);
            parameter[1] = new SqlParameter("@WarehouseNo", listOfGoodsReceiptDTO.WHID);
            parameter[2] = new SqlParameter("@DealerID", listOfGoodsReceiptDTO.DealerID);
            parameter[3] = new SqlParameter("@InvoiceNo", listOfGoodsReceiptDTO.InvoiceNo);
            parameter[4] = new SqlParameter("@PortalPOItemNo", listOfGoodsReceiptDTO.lblPortalPOItemID);
            parameter[5] = new SqlParameter("@InvoiceDetailID", listOfGoodsReceiptDTO.InvoiceDetailID);


            string sp_name = "proc_CEMSMFPL_MAP";

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);

            }



            catch (Exception)
            {

                throw;
            }
        }


    }
    }


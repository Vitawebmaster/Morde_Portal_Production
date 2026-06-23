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
    public class StockListingDataAccess : IStockListingDataAccess
    {

        public DataSet GetStockFill(StockListingDTO stocklistingdto)
        {
            DataSet DatasetName = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@DealerID", stocklistingdto.DealerID);


            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "pro_CEMS_Revamp_SearchStockListing_Web", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return DatasetName;

        }

        public DataSet SearchPartNo(StockListingDTO stocklistingdto)
        {
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_SearchPartNo_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@PartNumber", stocklistingdto.partnumber);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }
        public DataSet Warehousename(StockListingDTO stocklistingdto)
        {
            DataSet dsDetails = new DataSet();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DealerID", stocklistingdto.DealerID);
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_Warehousename", parameter);
            //dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSRevamp_Warehousename");
            return dsDetails;
        }

        public DataSet SearchDes(StockListingDTO stocklistingdto)
        {
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_SearchDes_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Description", stocklistingdto.Description);


            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);

            }
            catch { }
            return ds;
        }
        public DataSet SearchStockList(StockListingDTO stocklistingdto)//string firstname, string partnumber, string Description
        {

            StringBuilder sbStr = new StringBuilder();
            DataSet ds = new DataSet();

            //sbStr.Append(" select StockItem.StockID,(case when StockItem.Stock ='' then 0 when StockItem.Stock is null then 0 else StockItem.Stock end)as [Stock],Convert (varchar,StockItem.PartNumber) as PartNumber,StockItem.Description,StockItem.WareHouseNo,ItemMaster.ItemNo,ItemMaster.ItemPrice,WarehouseMaster.WHName,StockItem.ReceiptQty,UOMMaster.UOMName,StockItem.MAP,StockItem.StockValue from StockItem " +
            //             " inner join ItemMaster on StockItem.PartNumber=ItemMaster.ItemID " +
            //             " inner join WarehouseMaster on WarehouseMaster.WHID=StockItem.WareHouseNo " +
            //             " inner join UOMMaster on UOMMaster.UOMID=StockItem.UOM " +
            //             " where");



            sbStr.Append(" select StockItem.StockID, (case when StockItem.Stock = '' then 0 when StockItem.Stock is null then 0 else cast(StockItem.Stock as decimal(18,2)) end) as [Stock], StockItem.PartNumber as PartNumber,ItemMaster.Description,StockItem.WareHouseNo, WarehouseMaster.WHName,StockItem.ReceiptQty,ItemMaster.ItemNo,ItemMaster.ItemPrice,UOMMaster.UOMName,StockItem.MAP,StockItem.StockValue from StockItem " +
                        " inner join WarehouseMaster on WarehouseMaster.WHID = StockItem.WareHouseNo " +
                        " inner join UOMMaster on UOMMaster.UOMID = StockItem.UOM " +
                         " inner join ItemMaster on StockItem.PartNumber=ItemMaster.ItemID " +
                        " Where ");
            //" where  StockItem.DealerID='" + stocklistingdto.DealerID + "'");
            if (stocklistingdto.firstname != "0")
            {
                sbStr.Append(" WarehouseMaster.WHID= '" + stocklistingdto.firstname + "' and");
            }

            //if (stocklistingdto.partnumber != null && stocklistingdto.partnumber.Trim() != "")
            //{
            //    sbStr.Append(" ItemMaster.ItemNo= '" + stocklistingdto.partnumber + "' and");
            //}

            if (stocklistingdto.Description != null && stocklistingdto.Description.Trim() != "")
            {
                sbStr.Append(" ItemMaster.Description= '" + stocklistingdto.Description + "' and");
            }

            if (stocklistingdto.DealerID != null)
            {
                sbStr.Append(" StockItem.DealerID= '" + stocklistingdto.DealerID + "' and");
            }

            if (sbStr.ToString().EndsWith("where"))
            {
                sbStr = sbStr.Replace("where", "");
            }
            string finalStr;
            if (sbStr.ToString().EndsWith("and"))
            {
                finalStr = RemoveFromEnd(sbStr.ToString(), "and");
            }
            else
            {
                finalStr = sbStr.ToString();
            }
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, finalStr);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public static string RemoveFromEnd(string s, string suffix)
        {
            if (s.EndsWith(suffix))
            {
                return s.Substring(0, s.Length - suffix.Length);
            }
            else
            {
                return s;
            }
        }
    }
}

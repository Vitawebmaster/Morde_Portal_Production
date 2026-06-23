using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
    public class GoodsReceiptBusinessComponent : IGoodsReceiptBusinessComponent
    {
        IGoodsReceiptDataAccess goodreceiptDataAccess = (new Resolver()).ResolverGoodsReceiptDataAccess();
       

        public DataSet GetGoodReceipt()
        {
            return goodreceiptDataAccess.GetGoodReceipt();
        }
        public DataSet GetPODetails(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodreceiptDataAccess.GetPODetails(goodsreceiptdto);
        }
        public DataSet GetReceiptReversalSearch(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodreceiptDataAccess.GetReceiptReversalSearch(goodsreceiptdto);
        }
        public bool InsertStockItem(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodreceiptDataAccess.InsertStockItem(goodsreceiptdto);
        }
        public DataSet GetPOMaster()
        {
            return goodreceiptDataAccess.GetPOMaster();
        }
        public DataSet GetStateName()
        {
            return goodreceiptDataAccess.GetStateName();
        }
        public DataSet GetDistrictName(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodreceiptDataAccess.GetDistrictName(goodsreceiptdto);
        }
        public DataSet GetGoodReceipt(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodreceiptDataAccess.GetGoodReceipt(goodsreceiptdto);
        }
        public DataSet InsertGoodReceipt(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodreceiptDataAccess.InsertGoodReceipt(goodsreceiptdto);
        }
        public DataSet getGOODReceiptDetails(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodreceiptDataAccess.getGOODReceiptDetails(goodsreceiptdto);
        }

        public DataSet GetWareHouseName(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodreceiptDataAccess.GetWareHouseName(goodsreceiptdto);
        }


        public DataSet GetReasonName()
        {
            return goodreceiptDataAccess.GetReasonName();
        }


        public DataSet GetGRPOMaster()
        {
            return goodreceiptDataAccess.GetGRPOMaster();
        }
        public DataSet GetInvoicedetails(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodreceiptDataAccess.GetInvoicedetails(goodsreceiptdto);
        }
    }
}

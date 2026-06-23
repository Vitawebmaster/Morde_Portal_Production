using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IBusinessComponent
{
   public interface IGoodsReceiptBusinessComponent
    {
        DataSet GetGoodReceipt();
        DataSet GetPODetails(GoodsReceiptDTO goodsreceiptdto);
        DataSet GetReceiptReversalSearch(GoodsReceiptDTO goodsreceiptdto);
        bool InsertStockItem(GoodsReceiptDTO goodsreceiptdto);
        DataSet GetPOMaster();
        DataSet GetStateName();
        DataSet GetDistrictName(GoodsReceiptDTO goodsreceiptdto);
        DataSet GetGoodReceipt(GoodsReceiptDTO goodsreceiptdto);
        DataSet InsertGoodReceipt(GoodsReceiptDTO goodsreceiptdto);
        DataSet getGOODReceiptDetails(GoodsReceiptDTO goodsreceiptdto);
        DataSet GetWareHouseName(GoodsReceiptDTO goodsreceiptdto);
        DataSet GetReasonName();

        DataSet GetGRPOMaster();

        DataSet GetInvoicedetails(GoodsReceiptDTO goodsreceiptdto);
    }
}

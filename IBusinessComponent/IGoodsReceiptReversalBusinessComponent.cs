using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface IGoodsReceiptReversalBusinessComponent
    {
        DataSet GetGoodReceipt();

        DataSet GetPODetails(GoodsReceiptReversalDTO goodsreceiptreversaldto);

        DataSet GetReceiptReversalSearch(GoodsReceiptReversalDTO goodsreceiptreversaldto);

        bool InsertStockItem(GoodsReceiptReversalDTO goodsreceiptreversaldto);

        DataSet getWareHouse();

        DataSet GoodReciptReversal(GoodsReceiptReversalDTO goodsreceiptreversaldto);
        DataSet GETMAP(GoodsReceiptReversalDTO goodsreceiptreversaldto);
    }
}

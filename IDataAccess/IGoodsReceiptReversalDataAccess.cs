using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface IGoodsReceiptReversalDataAccess
    {
        DataSet GetGoodReceipt();

        DataSet GetPODetails(DTO.GoodsReceiptReversalDTO goodsreceiptreversaldto);

        DataSet GetReceiptReversalSearch(DTO.GoodsReceiptReversalDTO goodsreceiptreversaldto);

        bool InsertStockItem(DTO.GoodsReceiptReversalDTO goodsreceiptreversaldto);

        DataSet getWareHouse();

        DataSet GoodReciptReversal(GoodsReceiptReversalDTO goodsreceiptreversaldto);
        DataSet GETMAP(GoodsReceiptReversalDTO goodsreceiptreversaldto);
    }
}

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
    public class GoodsReceiptReversalBusinessComponent : IGoodsReceiptReversalBusinessComponent
    {
        IGoodsReceiptReversalDataAccess goodsreceiptreversalDataAcces = (new Resolver()).ResolverGoodsReceiptReversalDataAccess();
        public DataSet GetGoodReceipt()
        {
            return goodsreceiptreversalDataAcces.GetGoodReceipt();
        }

        public DataSet GetPODetails(GoodsReceiptReversalDTO goodsreceiptreversaldto)
        {
            return goodsreceiptreversalDataAcces.GetPODetails(goodsreceiptreversaldto);
        }

        public DataSet GetReceiptReversalSearch(GoodsReceiptReversalDTO goodsreceiptreversaldto)
        {
            return goodsreceiptreversalDataAcces.GetReceiptReversalSearch(goodsreceiptreversaldto);
        }

        public bool InsertStockItem(GoodsReceiptReversalDTO goodsreceiptreversaldto)
        {
            return goodsreceiptreversalDataAcces.InsertStockItem(goodsreceiptreversaldto);
        }
        public DataSet getWareHouse()
        {
            return goodsreceiptreversalDataAcces.getWareHouse();
        }
       public DataSet GoodReciptReversal(GoodsReceiptReversalDTO goodsreceiptreversaldto)
       {
           return goodsreceiptreversalDataAcces.GoodReciptReversal(goodsreceiptreversaldto);
       }
        public DataSet GETMAP(GoodsReceiptReversalDTO goodsreceiptreversaldto)
        {
            return goodsreceiptreversalDataAcces.GETMAP(goodsreceiptreversaldto);
        }
    }
}

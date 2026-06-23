using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
    public class GoodsReceiptReversalPresenter : IGoodsReceiptReversalPresenter
    {
        IGoodsReceiptReversalBusinessComponent goodsreceiptreversalBusinessComponent = (new Resolver()).ResolverGoodsReceiptReversalBusinessComponent();
       public DataSet GetGoodReceipt()
        {
            return goodsreceiptreversalBusinessComponent.GetGoodReceipt();
        }
       public DataSet GetPODetails(GoodsReceiptReversalDTO goodsreceiptreversaldto)
        {
            return goodsreceiptreversalBusinessComponent.GetPODetails(goodsreceiptreversaldto);
        }
       public DataSet GetReceiptReversalSearch(GoodsReceiptReversalDTO goodsreceiptreversaldto)
        {
            return goodsreceiptreversalBusinessComponent.GetReceiptReversalSearch(goodsreceiptreversaldto);
        }
       public bool InsertStockItem(GoodsReceiptReversalDTO goodsreceiptreversaldto)
        {
            return goodsreceiptreversalBusinessComponent.InsertStockItem(goodsreceiptreversaldto);
        }
       public DataSet getWareHouse()
       {
           return goodsreceiptreversalBusinessComponent.getWareHouse();
       }
       public DataSet GoodReciptReversal(GoodsReceiptReversalDTO goodsreceiptreversaldto)
       {
           return goodsreceiptreversalBusinessComponent.GoodReciptReversal(goodsreceiptreversaldto);
       }
        public DataSet GETMAP(GoodsReceiptReversalDTO goodsreceiptreversaldto)
        {
            return goodsreceiptreversalBusinessComponent.GETMAP(goodsreceiptreversaldto);
        }
    }
}

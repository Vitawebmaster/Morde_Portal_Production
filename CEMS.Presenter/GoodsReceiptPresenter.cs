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
    public class GoodsReceiptPresenter : IGoodsReceiptPresenter
    {
        IGoodsReceiptBusinessComponent goodsReceiptBusinessComponent = (new Resolver()).ResolverGoodsReceiptBusinessComponent();
        public DataSet GetGoodReceipt()
        {
            return goodsReceiptBusinessComponent.GetGoodReceipt();
        }
        public DataSet GetPODetails(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodsReceiptBusinessComponent.GetPODetails(goodsreceiptdto);
        }
        public DataSet GetReceiptReversalSearch(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodsReceiptBusinessComponent.GetReceiptReversalSearch(goodsreceiptdto);
        }
        public bool InsertStockItem(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodsReceiptBusinessComponent.InsertStockItem(goodsreceiptdto);
        }
        public DataSet GetPOMaster()
        {
            return goodsReceiptBusinessComponent.GetPOMaster();
        }
        public DataSet GetStateName()
        {
            return goodsReceiptBusinessComponent.GetStateName();
        }
        public DataSet GetDistrictName(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodsReceiptBusinessComponent.GetDistrictName(goodsreceiptdto);
        }
        public DataSet GetGoodReceipt(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodsReceiptBusinessComponent.GetGoodReceipt(goodsreceiptdto);
        }
        public DataSet InsertGoodReceipt(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodsReceiptBusinessComponent.InsertGoodReceipt(goodsreceiptdto);
        }
        public DataSet getGOODReceiptDetails(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodsReceiptBusinessComponent.getGOODReceiptDetails(goodsreceiptdto);
        }

        public DataSet GetWareHouseName(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodsReceiptBusinessComponent.GetWareHouseName(goodsreceiptdto);
        }

        public DataSet GetReasonName()
        {
            return goodsReceiptBusinessComponent.GetReasonName();
        }
        public DataSet GetGRPOMaster()
        {
            return goodsReceiptBusinessComponent.GetGRPOMaster();
        }
        public DataSet GetInvoicedetails(GoodsReceiptDTO goodsreceiptdto)
        {
            return goodsReceiptBusinessComponent.GetInvoicedetails(goodsreceiptdto);
        }
    }
}

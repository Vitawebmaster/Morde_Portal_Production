using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface IPurchaseOrder
    {
        DataSet filldropdownRevisionNumber(PurchaseOrderDTO purchaseorderDTO);
        DataSet GetDistrictName(PurchaseOrderDTO purchaseorderDTO);
        DataSet GetDivision();
        PurchaseOrderDTONew GetPODetails(int PONumber);
        DataSet GetPODetails1();
        DataSet GetPONumber();
        DataSet GetPOReport();
        DataSet GetPOReportSearch(PurchaseOrderDTO purchaseorderDTO);
        DataSet GetSearchPO(PurchaseOrderDTO purchaseorderDTO);
        DataSet GetStateName();
        DataSet GetUOM();
        DataSet GetVendorState();
        DataSet getWareHouse();
        DataSet getWareHouseforGrdRow(PurchaseOrderDTO purchaseorderDTO);
        DataSet GetWarehouseState();
        DataSet GetWHNo();
        DataSet FillDropdown();
        DataSet GetItemPriceDetails(PurchaseOrderDTO purchaseorderDTO);
        DataSet InsertPurchaseOrderPriceDTL(PurchaseOrderDTO purchaseorderDTO);
        DataSet InsertPurchaseOrderHDR(PurchaseOrderDTO purchaseorderDTO);
        DataSet InsertPurchaseOrderDTL(PurchaseOrderDTO purchaseorderDTO);

        DataSet FillGrid(PurchaseOrderDTO purchaseorderDTO);

        DataSet GetItemDataForEdit(PurchaseOrderDTO purchaseorderDTO);

        DataSet GetPurchaseOrderDetails(PurchaseOrderDTO purchaseorderDTO);

        DataSet FillPurchaseOrder(PurchaseOrderDTO purchaseorderDTO);

        DataSet GetDealerStateID(PurchaseOrderDTO purchaseorderDTO);

        ItemPriceDTO FindItemPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType,int FactoryStateID, TransactionType transactionType,int customerId, int DealerID, string IsCForm);

        DataSet fillCustomer(PurchaseOrderDTO purchaseorderDTO,String POType);
        
    }
}

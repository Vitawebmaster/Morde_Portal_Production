using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DataAccess;

using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
  public interface IPurchaseOrderBusinessComponent
    {
        DataSet filldropdownRevisionNumber(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet GetDistrictName(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet GetDivision();

        PurchaseOrderDTONew GetPODetails(int PONumber);

        DataSet GetPODetails1();

        DataSet GetPONumber();

        DataSet GetPOReport();

        DataSet GetPOReportSearch(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet GetSearchPO(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet GetStateName();

        DataSet GetUOM();

        DataSet GetVendorState();

        DataSet getWareHouse();

        DataSet getWareHouseforGrdRow(DTO.PurchaseOrderDTO purchaseorderDT);

        DataSet GetWarehouseState();

        DataSet GetWHNo();

        DataSet FillDropdown();

        

        DataSet GetItemPriceDetails(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet InsertPurchaseOrderPriceDTL(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet InsertPurchaseOrderHDR(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet InsertPurchaseOrderDTL(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet FillGrid(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet GetItemDataForEdit(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet GetPurchaseOrderDetails(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet FillPurchaseOrder(DTO.PurchaseOrderDTO purchaseorderDTO);

        DataSet GetDealerStateID(DTO.PurchaseOrderDTO purchaseorderDTO);

        DTO.ItemPriceDTO FindItemPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType,int FactoryStateID, TransactionType transactionType, int customerId,int DealerID, string IsCForm);

        DataSet fillCustomer(PurchaseOrderDTO purchaseorderDTO, String POType);
    }
}

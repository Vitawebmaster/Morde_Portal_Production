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
    public class PurchaseOrder : IPurchaseOrder
    {
        IPurchaseOrderBusinessComponent IpurchaseOrderBusinessComponent = (new Resolver()).ResolvePurchaseOrderBusinessComponent();
       public DataSet filldropdownRevisionNumber(PurchaseOrderDTO purchaseorderDTO)
        {
            return IpurchaseOrderBusinessComponent.filldropdownRevisionNumber(purchaseorderDTO);
        }
       public DataSet GetDistrictName(PurchaseOrderDTO purchaseorderDTO)
        {
            return IpurchaseOrderBusinessComponent.GetDistrictName(purchaseorderDTO);
        }
       public DataSet GetDivision()
        {
            return IpurchaseOrderBusinessComponent.GetDivision();
        }
        public PurchaseOrderDTONew GetPODetails(int PONumber)
        {
            return IpurchaseOrderBusinessComponent.GetPODetails(PONumber);
        }
       public DataSet GetPODetails1()
        {
            return IpurchaseOrderBusinessComponent.GetPODetails1();
        }
       public DataSet GetPONumber()
        {
            return IpurchaseOrderBusinessComponent.GetPONumber();
        }
       public DataSet GetPOReport()
        {
            return IpurchaseOrderBusinessComponent.GetPOReport();
        }
       public DataSet GetPOReportSearch(PurchaseOrderDTO purchaseorderDTO)
        {
            return IpurchaseOrderBusinessComponent.GetPOReportSearch(purchaseorderDTO);
        }
       public DataSet GetSearchPO(PurchaseOrderDTO purchaseorderDTO)
        {
            return IpurchaseOrderBusinessComponent.GetSearchPO(purchaseorderDTO);
        }
       public DataSet GetStateName()
        {
            return IpurchaseOrderBusinessComponent.GetStateName();
        }
       public DataSet GetUOM()
        {
            return IpurchaseOrderBusinessComponent.GetUOM();
        }
       public DataSet GetVendorState()
        {
            return IpurchaseOrderBusinessComponent.GetVendorState();
        }
       public DataSet getWareHouse()
        {
            return IpurchaseOrderBusinessComponent.getWareHouse();
        }
       public DataSet getWareHouseforGrdRow(PurchaseOrderDTO purchaseorderDTO)
        {
            return IpurchaseOrderBusinessComponent.getWareHouseforGrdRow(purchaseorderDTO);
        }
       public DataSet GetWarehouseState()
        {
            return IpurchaseOrderBusinessComponent.GetWarehouseState();
        }
       public DataSet GetWHNo()
        {
            return IpurchaseOrderBusinessComponent.GetWHNo();
        }

       public DataSet FillDropdown()
       {
           return IpurchaseOrderBusinessComponent.FillDropdown();
       }

       public DataSet GetItemPriceDetails(PurchaseOrderDTO purchaseorderDTO)
       {
           return IpurchaseOrderBusinessComponent.GetItemPriceDetails(purchaseorderDTO);
       }

       public DataSet InsertPurchaseOrderPriceDTL(PurchaseOrderDTO purchaseorderDTO)
       {
           return IpurchaseOrderBusinessComponent.InsertPurchaseOrderPriceDTL(purchaseorderDTO);
       }
       public DataSet InsertPurchaseOrderHDR(PurchaseOrderDTO purchaseorderDTO)
       {
           return IpurchaseOrderBusinessComponent.InsertPurchaseOrderHDR(purchaseorderDTO);
       }

       public DataSet InsertPurchaseOrderDTL(PurchaseOrderDTO purchaseorderDTO)
       {
           return IpurchaseOrderBusinessComponent.InsertPurchaseOrderDTL(purchaseorderDTO);
       }
       public DataSet FillGrid(PurchaseOrderDTO purchaseorderDTO)
       {
           return IpurchaseOrderBusinessComponent.FillGrid(purchaseorderDTO);
       }
       public DataSet GetItemDataForEdit(PurchaseOrderDTO purchaseorderDTO)
       {
           return IpurchaseOrderBusinessComponent.GetItemDataForEdit(purchaseorderDTO);
       }

       public DataSet GetPurchaseOrderDetails(PurchaseOrderDTO purchaseorderDTO)
       {
           return IpurchaseOrderBusinessComponent.GetPurchaseOrderDetails(purchaseorderDTO);
       }
       public DataSet FillPurchaseOrder(PurchaseOrderDTO purchaseorderDTO)
       {
           return IpurchaseOrderBusinessComponent.FillPurchaseOrder(purchaseorderDTO);
       }

       public DataSet GetDealerStateID(PurchaseOrderDTO purchaseorderDTO)
       {
           return IpurchaseOrderBusinessComponent.GetDealerStateID(purchaseorderDTO);
       }

       public ItemPriceDTO FindItemPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType,int FactoryStateID,TransactionType transactionType, int customerId, int DealerID, string IsCForm)
       {
           return IpurchaseOrderBusinessComponent.FindItemPrice(modelId, dealerStateId, cityId, priceGroup, purchaseOrderType,FactoryStateID, transactionType, customerId, DealerID,IsCForm);
       }

        public DataSet fillCustomer(PurchaseOrderDTO purchaseorderDTO, String POType)
        {
            return IpurchaseOrderBusinessComponent.fillCustomer(purchaseorderDTO,POType);
        }
    }
}

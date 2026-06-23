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
    public class PurchaseOrderBusinessComponent : IPurchaseOrderBusinessComponent
    {
        IpurchaseOrderDataAccess purchaseorderDataAccesst = (new Resolver()).ResolverPurchaseOrderDataAccess();
        public DataSet filldropdownRevisionNumber(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.filldropdownRevisionNumber(purchaseorderDTO);
        }

        public DataSet GetDistrictName(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.GetDistrictName(purchaseorderDTO);
        }
        public DataSet GetDivision()
        {
            return purchaseorderDataAccesst.GetDivision();
        }
        public PurchaseOrderDTONew GetPODetails(int PONumber)
        {
            return purchaseorderDataAccesst.GetPODetails(PONumber);
        }
        public DataSet GetPODetails1()
        {
            return purchaseorderDataAccesst.GetPODetails1();
        }
        public DataSet GetPONumber()
        {
            return purchaseorderDataAccesst.GetPONumber();
        }
        public DataSet GetPOReport()
        {
            return purchaseorderDataAccesst.GetPOReport();
        }
        public DataSet GetPOReportSearch(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.GetPOReportSearch(purchaseorderDTO);
        }
        public DataSet GetSearchPO(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.GetSearchPO(purchaseorderDTO);
        }
        public DataSet GetStateName()
        {
            return purchaseorderDataAccesst.GetStateName();
        }
        public DataSet GetUOM()
        {
            return purchaseorderDataAccesst.GetUOM();
        }
        public DataSet GetVendorState()
        {
            return purchaseorderDataAccesst.GetVendorState();
        }
        public DataSet getWareHouse()
        {
            return purchaseorderDataAccesst.getWareHouse();
        }
        public DataSet getWareHouseforGrdRow(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.getWareHouseforGrdRow(purchaseorderDTO);
        }
        public DataSet GetWarehouseState()
        {
            return purchaseorderDataAccesst.GetWarehouseState();
        }
        public DataSet GetWHNo()
        {
            return purchaseorderDataAccesst.GetWHNo();
        }
        public DataSet FillDropdown()
        {
            return purchaseorderDataAccesst.FillDropdown();
        }

       
        public DataSet GetItemPriceDetails(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.GetItemPriceDetails(purchaseorderDTO);
        }

        public DataSet InsertPurchaseOrderPriceDTL(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.InsertPurchaseOrderPriceDTL(purchaseorderDTO);
        }


        public DataSet InsertPurchaseOrderHDR(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.InsertPurchaseOrderHDR(purchaseorderDTO);
        }


        public DataSet InsertPurchaseOrderDTL(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.InsertPurchaseOrderDTL(purchaseorderDTO);
        }

        public DataSet FillGrid(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.FillGrid(purchaseorderDTO);
        }
        public DataSet GetItemDataForEdit(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.GetItemDataForEdit(purchaseorderDTO);
        }

        public DataSet GetPurchaseOrderDetails(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.GetPurchaseOrderDetails(purchaseorderDTO);
        }
        public DataSet FillPurchaseOrder(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.FillPurchaseOrder(purchaseorderDTO);
        }
        public DataSet GetDealerStateID(DTO.PurchaseOrderDTO purchaseorderDTO)
        {
            return purchaseorderDataAccesst.GetDealerStateID(purchaseorderDTO);
        }

        public DTO.ItemPriceDTO FindItemPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType,int FactoryStateID, TransactionType transactionType, int customerId, int DealerID, string IsCForm)
        {
            return purchaseorderDataAccesst.FindItemPrice( modelId,  dealerStateId,  cityId,  priceGroup, purchaseOrderType, FactoryStateID, transactionType,customerId,DealerID,IsCForm);
        }
        public DataSet fillCustomer(PurchaseOrderDTO purchaseorderDTO, String POType)
        {
            return purchaseorderDataAccesst.fillCustomer(purchaseorderDTO,POType);

        }
    }
}

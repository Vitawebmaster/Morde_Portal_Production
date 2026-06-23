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
    public class SalesOrderCreationBusinessComponent : ISalesOrderCreationBusinessComponent
    {
        ISalesOrderCreationDataAccess salesOrderCreationDataAccessComponent = (new Resolver()).ResolveSalesOrderCreationDataAccess();
        public DataSet FillDropdown()
        {
            return salesOrderCreationDataAccessComponent.FillDropdown();
        }

        public DataSet GetSalesOrderNumber()
        {
            return salesOrderCreationDataAccessComponent.GetSalesOrderNumber();
        }

        public DataSet GetTaxAllDetails(DTO.SalesOrderDTO salesOrderDTO)
        {
            return salesOrderCreationDataAccessComponent.GetTaxAllDetails(salesOrderDTO);
        }

        public DataSet GetTaxDetails(DTO.SalesOrderDTO salesOrderDTO)
        {
            return salesOrderCreationDataAccessComponent.GetTaxDetails(salesOrderDTO);
        }

        public DataSet GetTaxType()
        {
            return salesOrderCreationDataAccessComponent.GetTaxType();
        }

        public DataSet GetUnitOfMeasure()
        {
            return salesOrderCreationDataAccessComponent.GetUnitOfMeasure();
        }

        public DataSet InsertSalesOrder(DTO.SalesOrderDTO salesOrderDTO)
        {
            return salesOrderCreationDataAccessComponent.InsertSalesOrder(salesOrderDTO);
        }

        public DataSet InsertSalesOrderItems(DTO.SalesOrderDTO salesOrderDTO)
        {
            return salesOrderCreationDataAccessComponent.InsertSalesOrderItems(salesOrderDTO);
        }
        public int InsertSalesOderPrice(DTO.SalesOrderDTO salesOrderDTO)
        {
            return salesOrderCreationDataAccessComponent.InsertSalesOderPrice(salesOrderDTO);
        }

        public DataSet GetDealersLocalVat(DTO.SalesOrderDTO soDTO)
        {
            return salesOrderCreationDataAccessComponent.GetDealersLocalVat(soDTO);
        }

        public ItemPriceDTO FindItemPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, TransactionType transactionType,string DealerID,string CustomerId)
        {
            return salesOrderCreationDataAccessComponent.FindItemPrice(modelId, dealerStateId, cityId, priceGroup, purchaseOrderType, transactionType, DealerID, CustomerId);
        }
        public DataSet GetDealerMarginAndDiscount(string dealerID, int ItemId, int DStateId, string CustomerId)
        {
            return salesOrderCreationDataAccessComponent.GetDealerMarginAndDiscount(dealerID, ItemId,DStateId, CustomerId);
        }
    }
}

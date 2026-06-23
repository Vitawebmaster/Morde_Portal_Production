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
    public class SalesOrderCreationPresenter:ISalesOrderCreationPresenter
    {
        ISalesOrderCreationBusinessComponent salesOrderCreationBusinessComponent = (new Resolver()).ResolveSalesOrderCreationBusinessComponent();
        public DataSet FillDropdown()
        {
            return salesOrderCreationBusinessComponent.FillDropdown();
        }

        public DataSet GetSalesOrderNumber()
        {
            return salesOrderCreationBusinessComponent.GetSalesOrderNumber();
        }

        public DataSet GetTaxAllDetails(DTO.SalesOrderDTO salesOrderDTO)
        {
            return salesOrderCreationBusinessComponent.GetTaxAllDetails(salesOrderDTO);
        }

        public DataSet GetTaxDetails(DTO.SalesOrderDTO salesOrderDTO)
        {
            return salesOrderCreationBusinessComponent.GetTaxDetails(salesOrderDTO);
        }

        public DataSet GetTaxType()
        {
            return salesOrderCreationBusinessComponent.GetTaxType();
        }

        public DataSet GetUnitOfMeasure()
        {
            return salesOrderCreationBusinessComponent.GetUnitOfMeasure();
        }

        public DataSet InsertSalesOrder(DTO.SalesOrderDTO salesOrderDTO)
        {
            return salesOrderCreationBusinessComponent.InsertSalesOrder(salesOrderDTO);
        }
        public DataSet InsertSalesOrderItems(DTO.SalesOrderDTO salesOrderDTO)
        {
            return salesOrderCreationBusinessComponent.InsertSalesOrderItems(salesOrderDTO);
        }
        public int InsertSalesOderPrice(DTO.SalesOrderDTO salesOrderDTO)
        {
            return salesOrderCreationBusinessComponent.InsertSalesOderPrice(salesOrderDTO);
        }

        public DataSet GetDealersLocalVat(DTO.SalesOrderDTO soDTO)
        {
            return salesOrderCreationBusinessComponent.GetDealersLocalVat(soDTO);
        }
        public ItemPriceDTO FindItemPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, TransactionType transactionType, string DealerID, string CustomerId)
        {
            return salesOrderCreationBusinessComponent.FindItemPrice( modelId,  dealerStateId,  cityId,  priceGroup,  purchaseOrderType,  transactionType, DealerID, CustomerId);
        }

        public DataSet GetDealerMarginAndDiscount(string dealerID, int ItemId, int DStateId,string CustomerId)
        {
            return salesOrderCreationBusinessComponent.GetDealerMarginAndDiscount(dealerID, ItemId,DStateId, CustomerId);
        }
    }
}

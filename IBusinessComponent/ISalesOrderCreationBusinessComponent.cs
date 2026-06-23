using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IBusinessComponent
{
    public interface ISalesOrderCreationBusinessComponent
    {
        DataSet FillDropdown();
        DataSet GetSalesOrderNumber();
        DataSet GetTaxAllDetails(SalesOrderDTO salesOrderDTO);
        DataSet GetTaxDetails(SalesOrderDTO salesOrderDTO);
        DataSet GetTaxType();
        DataSet GetUnitOfMeasure();
        DataSet InsertSalesOrder(SalesOrderDTO salesOrderDTO);
        DataSet InsertSalesOrderItems(SalesOrderDTO salesOrderDTO);
        int InsertSalesOderPrice(SalesOrderDTO salesOrderDTO);
        DataSet GetDealersLocalVat(SalesOrderDTO soDTO);
        ItemPriceDTO FindItemPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, TransactionType transactionType,string DealerID, string CustomerId);
        DataSet GetDealerMarginAndDiscount(string dealerID, int ItemId, int DStateId,string CustomerId);
    }
}

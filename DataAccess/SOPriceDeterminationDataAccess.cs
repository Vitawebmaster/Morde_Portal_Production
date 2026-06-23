using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.DataAccess
{
    public class SOPriceDeterminationDataAccess
    {

        //public DataSet getitemdescription(string cid)
        //{
        //    DataSet ds = new DataSet();
        //    string strQuery = "Proc_MFPL_GetProducts_samplerequest";
        //    SqlParameter[] sp_para = new SqlParameter[1];

        //    sp_para[0] = new SqlParameter("@itemno", cid);

        //    try
        //    {
        //        ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, sp_para);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return ds;


        //}

        public DataSet getitemdescription(string cid)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "Proc_MFPL_GetProducts_SO";
                SqlParameter[] sp_para = new SqlParameter[1];

                sp_para[0] = new SqlParameter("@Product", cid);

                try
                {
                    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, sp_para);
                }
                catch (Exception)
                {
                    throw;
                }
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DataSet GetSalesOrderStatus()
        {
            DataSet ds = new DataSet();
            string Query = @"select 0 as [SalesOrderStatusID], 'Select' as [Status] from SalesOrderStatus
                            union
                            select SalesOrderStatusID,Status from SalesOrderStatus where SalesOrderStatusID in(1,2)";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, Query);
            }
            catch
            {

            }

            return ds;

        }

        public DataSet GetSOItemDetails(string SOItemID)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "Proc_MFPL_getSODetails";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@SOItemId", SOItemID);

                try
                {
                    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, sp_para);
                }
                catch (Exception)
                {
                    throw;
                }
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ItemPriceDTO FindItemPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, TransactionType transactionType, string DealerID, string CustomerId)
        {
            return GetItemInformation(modelId, dealerStateId, cityId, priceGroup, purchaseOrderType, transactionType, DealerID, CustomerId);
        }
        private ItemPriceDTO GetItemInformation(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, TransactionType transactionType, string DealerID, string CustomerId)
        {
            ItemPriceCalculation priceCalculation = new ItemPriceCalculation();

            try
            {
                DataSet dsCalculation = new DataSet();
                SqlParameter[] parameter = new SqlParameter[7];
                parameter[0] = new SqlParameter("@ItemID", modelId);
                parameter[1] = new SqlParameter("@StateID", dealerStateId);
                parameter[2] = new SqlParameter("@Pricegroup", priceGroup);

                if (dealerStateId == 13)
                {
                    parameter[3] = new SqlParameter("@City", cityId);
                }
                else
                {
                    parameter[3] = new SqlParameter("@City", null);
                }
                parameter[4] = new SqlParameter("@SODate", DateTime.Now);
                parameter[5] = new SqlParameter("@DealerID", DealerID);
                parameter[6] = new SqlParameter("@CustomerID", CustomerId);
                dsCalculation = DBConnection.ExecuteDataSetSPDB("CEMS_Revamp_SOItemPriceCalculation", parameter);
                //fill dto
                ItemPriceDTO itemPricedto = new ItemPriceDTO(dsCalculation, "SalesOrder");
                //calculate other prices
                priceCalculation.CalculateItemPrice(purchaseOrderType, itemPricedto, 0, transactionType);
                return itemPricedto;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public DataSet InsertSalesOrderItems(SalesOrderDTO salesOrderDTO, bool IsNewItem)
        {
            DataSet resultPPR = new DataSet();
            try
            {
                SqlParameter[] parameterParts = new SqlParameter[27];


                parameterParts[0] = new SqlParameter("@SalesOrderNo", salesOrderDTO.SalesOrdrNo);
                parameterParts[1] = new SqlParameter("@SalesPriceID", salesOrderDTO.SalesPriceID);
                parameterParts[2] = new SqlParameter("@ModelID", salesOrderDTO.ModelID);
                parameterParts[3] = new SqlParameter("@SparePartID", salesOrderDTO.SparePartID);
                parameterParts[4] = new SqlParameter("@Item", salesOrderDTO.ItemCode);
                parameterParts[5] = new SqlParameter("@WHID", salesOrderDTO.WHID);
                parameterParts[6] = new SqlParameter("@ItemQuantity", salesOrderDTO.ItemQuantity);
                parameterParts[7] = new SqlParameter("@UOMID", salesOrderDTO.UOMID);
                parameterParts[8] = new SqlParameter("@CurrencyID", salesOrderDTO.CurrencyID);
                parameterParts[9] = new SqlParameter("@TaxIDs", salesOrderDTO.TaxIDs);
                parameterParts[10] = new SqlParameter("@DiscountAmount", salesOrderDTO.TotalDiscount);
                parameterParts[11] = new SqlParameter("@SubTotal", salesOrderDTO.SubTotal);
                parameterParts[12] = new SqlParameter("@DeliveryDate", salesOrderDTO.DeliveryDate);
                parameterParts[13] = new SqlParameter("@Mode", salesOrderDTO.Mode);
                parameterParts[14] = new SqlParameter("@TaxPerUnit", salesOrderDTO.TaxPerUnit);
                parameterParts[15] = new SqlParameter("@MFPLDiscType", salesOrderDTO.DiscountType);
                parameterParts[16] = new SqlParameter("@MFPLDiscValue", salesOrderDTO.DiscountValue);
                parameterParts[17] = new SqlParameter("@DealerDiscType", salesOrderDTO.Dealerdisctype);
                parameterParts[18] = new SqlParameter("@DealerDiscValue", salesOrderDTO.DealerDiscValue);
                parameterParts[19] = new SqlParameter("@MFPLDiscountAmount", salesOrderDTO.DiscountAmount);
                parameterParts[20] = new SqlParameter("@DealerDiscountAmount", salesOrderDTO.DealerDiscountAmount);
                parameterParts[21] = new SqlParameter("@MFPLDiscId", salesOrderDTO.MFPLDiscId);
                parameterParts[22] = new SqlParameter("@NetAmountPerUnit", salesOrderDTO.BPAD);
                parameterParts[23] = new SqlParameter("@SalesOrderItemId", salesOrderDTO.SalesOrderItemID);
                parameterParts[24] = new SqlParameter("@IsActive", salesOrderDTO.IsActive);
                parameterParts[25] = new SqlParameter("@taxvalue", salesOrderDTO.taxvalue);
                parameterParts[26] = new SqlParameter("@IsNewItem", IsNewItem);



                resultPPR = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_MFPL_ReDeterMineSalesOrderPrice", parameterParts);
            }
            catch
            {
                throw;
            }
            return resultPPR;
        }

        public DataSet InsertSalesOderPrice(SalesOrderDTO salesOrderDTO, bool IsNewItem)
        {
            DataSet resultPPR = new DataSet();
            SqlParameter[] parameterParts = new SqlParameter[32];
            parameterParts[0] = new SqlParameter("@SalesOrderNo", salesOrderDTO.SalesOrdrNo);
            parameterParts[1] = new SqlParameter("@BasicPrice", salesOrderDTO.BasicPrice);
            parameterParts[2] = new SqlParameter("@Mode", "inserSOIPrice");
            parameterParts[3] = new SqlParameter("@DealerMargin", salesOrderDTO.DealerMargin);
            parameterParts[4] = new SqlParameter("@LocalVat", salesOrderDTO.LocalVat);
            parameterParts[5] = new SqlParameter("@LocalVatValue", salesOrderDTO.LocalVatValue);
            parameterParts[6] = new SqlParameter("@MRP", salesOrderDTO.MRP);
            parameterParts[7] = new SqlParameter("@ModelId", salesOrderDTO.ModelID);
            parameterParts[8] = new SqlParameter("@SalesPriceID", salesOrderDTO.SalesPriceID);
            parameterParts[9] = new SqlParameter("@AbatementValue", salesOrderDTO.Abatement);
            //parameterParts[10] = new SqlParameter("@EXMRPWithAbatement", salesOrderDTO.AbatementMRP);
            parameterParts[10] = new SqlParameter("@Abatement", salesOrderDTO.AbatementPercent);
            parameterParts[11] = new SqlParameter("@Freight", salesOrderDTO.Freight);
            parameterParts[12] = new SqlParameter("@ExiceDuity", salesOrderDTO.ExciseDuty);
            parameterParts[13] = new SqlParameter("@SalesOrderItemId", salesOrderDTO.SalesOrderItemID);
            parameterParts[14] = new SqlParameter("@IsNewItem", IsNewItem);

            parameterParts[15] = new SqlParameter("@CGST", salesOrderDTO.CGST);
            parameterParts[16] = new SqlParameter("@SGST", salesOrderDTO.SGST);
            parameterParts[17] = new SqlParameter("@IGST", salesOrderDTO.IGST);
            parameterParts[18] = new SqlParameter("@UGST", salesOrderDTO.UGST);

            parameterParts[19] = new SqlParameter("@CGSTValue", salesOrderDTO.CGSTValue);
            parameterParts[20] = new SqlParameter("@SGSTValue", salesOrderDTO.SGSTValue);
            parameterParts[21] = new SqlParameter("@IGSTValue", salesOrderDTO.IGSTValue);
            parameterParts[22] = new SqlParameter("@UGSTValue", salesOrderDTO.UGSTValue);

            parameterParts[23] = new SqlParameter("@CGSTQty", salesOrderDTO.CGSTQty);
            parameterParts[24] = new SqlParameter("@SGSTQty", salesOrderDTO.SGSTQty);
            parameterParts[25] = new SqlParameter("@IGSTQty", salesOrderDTO.IGSTQty);
            parameterParts[26] = new SqlParameter("@UGSTQty", salesOrderDTO.UGSTQty);

            parameterParts[27] = new SqlParameter("@CGSTQtyValue", salesOrderDTO.CGSTValueQty);
            parameterParts[28] = new SqlParameter("@SGSTQtyValue", salesOrderDTO.SGSTValueQty);
            parameterParts[29] = new SqlParameter("@IGSTQtyValue", salesOrderDTO.IGSTValueQty);
            parameterParts[30] = new SqlParameter("@UGSTQtyValue", salesOrderDTO.UGSTValueQty);
            parameterParts[31]= new SqlParameter("@MRPVAlue", salesOrderDTO.MRPVAlue);

            resultPPR = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_MFPL_ReDeterMineSalesOrderPrice", parameterParts);
            return resultPPR;
        }
    }
}


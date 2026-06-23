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
    public class POPriceDeterminationDataAccess
    {
        public DataSet GetPoStatus()
        {

            DataSet ds = new DataSet();
            string CommandString = "proc_CEMS_getPOStatus_PoList";


            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetDealers()
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "Proc_CEMSRevamp_FillDealerGrid_Web";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet getitemdescription(string cid)
        {

            try
            {
                DataSet ds = new DataSet();
                string strQuery = "Proc_MFPL_GetProducts_samplerequest";
                SqlParameter[] sp_para = new SqlParameter[1];

                sp_para[0] = new SqlParameter("@itemno", cid);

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

        public DataSet ActivateProvisionForOldPrice(string DealerID,string FromDate,string ToDate,string IsPOActivate,String IsSOActivate)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "Proc_MFPL_ActivateProvisionForOldPrice";
                SqlParameter[] sp_para = new SqlParameter[5];
                sp_para[0] = new SqlParameter("@Dealerid", DealerID);
                sp_para[1] = new SqlParameter("@FromDate", FromDate);
                sp_para[2] = new SqlParameter("@ToDate", ToDate);
                sp_para[3] = new SqlParameter("@IsPOatOldPrice", IsPOActivate);
                sp_para[4] = new SqlParameter("@IsSOatOldPrice", IsSOActivate);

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

        public DataSet GetExistingProvision(string DealerID)
        {
            DataSet Ds = new DataSet();
            string Query = "select IsPOatOldPrice,IsSOatOldPrice,Convert(varchar,FromDate,106) as FromDate ,Convert(varchar,ToDate,106) as ToDate from ProvisionforOldPrice where DealerID =" + DealerID;
            try
            {
                Ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, Query);
            }
            catch (Exception)
            {
                throw;
            }

            return Ds;
        }

        public DataSet GetPOItemDetails(string POItemId)
        {
            //throw new NotImplementedException();
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "Proc_MFPL_getPODetails";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@POItemId", POItemId);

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



        public ItemPriceDTO FindItemPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, int FactoryStateID, TransactionType transactionType, int customerId, int DealerID, string IsCFrom)//, PurchaseOrderType poType, BasePurchaseOrderType basePOType//int itemId, int dealerStateId, string priceGroup, int city, PurchaseOrderType poType, BasePurchaseOrderType basePOType
        {
            return GetItemInformation(modelId, dealerStateId, cityId, priceGroup, purchaseOrderType, FactoryStateID, transactionType, customerId, DealerID, IsCFrom);
        }
        private ItemPriceDTO GetItemInformation(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, int FactoryStateID, TransactionType transactionType, int customerId, int DealerID, string IsCForm)
        {
            ItemPriceCalculation priceCalculation = new ItemPriceCalculation();
            try
            {

                DataSet dsCalculation = new DataSet();
                SqlParameter[] parameter = new SqlParameter[8];
                parameter[0] = new SqlParameter("@ItemID", modelId);
                parameter[1] = new SqlParameter("@DStateID", dealerStateId);
                parameter[2] = new SqlParameter("@Pricegroup", priceGroup);
                if (dealerStateId == 13)
                {
                    parameter[3] = new SqlParameter("@City", cityId);
                }
                else
                {
                    parameter[3] = new SqlParameter("@City", null);
                }
                parameter[4] = new SqlParameter("@PODate", DateTime.Now);
                parameter[5] = new SqlParameter("@DealerID", DealerID);
                parameter[6] = new SqlParameter("@CustomerID", customerId);
                if (IsCForm == "False" || IsCForm == "false")
                    parameter[7] = new SqlParameter("@IsCForm", 0);
                else
                    parameter[7] = new SqlParameter("@IsCForm", 1);
                dsCalculation = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_POPriceReDetermination", parameter);

                //fill dto
                ItemPriceDTO itemPricedto = new ItemPriceDTO(dsCalculation);
                //calculate other prices
                priceCalculation.CalculateItemPrice(purchaseOrderType, itemPricedto, FactoryStateID, transactionType);
                return itemPricedto;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public int UpdatePurchaseOrderPrice(PurchaseOrderDTO purchaseorderDTO)
        {
            int result = 0;
            string sp_name = "Proc_MFPL_UpdatePOItemPriceDetails";

            SqlParameter[] parameter = new SqlParameter[61];
            parameter[0] = new SqlParameter("@POID", purchaseorderDTO.PONumber);
            parameter[1] = new SqlParameter("@ModelID", purchaseorderDTO.ModelID);
            parameter[2] = new SqlParameter("@MRP", purchaseorderDTO.MRP);
            parameter[3] = new SqlParameter("@MRPQty", purchaseorderDTO.MRPQty);
            parameter[4] = new SqlParameter("@AbatementPercent", purchaseorderDTO.AbatementPercent);
            parameter[5] = new SqlParameter("@AbateValue", purchaseorderDTO.AbateValue);
            parameter[6] = new SqlParameter("@AbateValueQty", purchaseorderDTO.AbateValueQty);
            parameter[7] = new SqlParameter("@AbatementMRP", purchaseorderDTO.AbatementMRP);
            parameter[8] = new SqlParameter("@AbatementMRPQty", purchaseorderDTO.AbatementMRPQty);
            parameter[9] = new SqlParameter("@Basicprice", purchaseorderDTO.Basicprice);
            parameter[10] = new SqlParameter("@BasicpriceQty", purchaseorderDTO.BasicpriceQty);
            parameter[11] = new SqlParameter("@DiscountValuePercent", purchaseorderDTO.DiscountValuePercent);
            parameter[12] = new SqlParameter("@BPAD1", purchaseorderDTO.BPAD1);
            parameter[13] = new SqlParameter("@BPAD1Qty", purchaseorderDTO.BPAD1Qty);
            parameter[14] = new SqlParameter("@DiscountvalueINR", purchaseorderDTO.DiscountvalueINR);
            parameter[15] = new SqlParameter("@DiscountvalueINRQty", purchaseorderDTO.DiscountvalueINRQty);
            parameter[16] = new SqlParameter("@ExciseDuty", purchaseorderDTO.ExciseDuty);
            parameter[17] = new SqlParameter("@ExciseDuty1", purchaseorderDTO.ExciseDuty1);
            parameter[18] = new SqlParameter("@ExciseDuty1Qty", purchaseorderDTO.ExciseDuty1Qty);
            parameter[19] = new SqlParameter("@BPAD", purchaseorderDTO.BPAD);
            parameter[20] = new SqlParameter("@BPADQty", purchaseorderDTO.BPADQty);
            parameter[21] = new SqlParameter("@Freight", purchaseorderDTO.Freight);
            parameter[22] = new SqlParameter("@FreightQty", purchaseorderDTO.FreightQty);
            parameter[23] = new SqlParameter("@BPADEDF", purchaseorderDTO.BPADEDF);
            parameter[24] = new SqlParameter("@BPADEDFQty", purchaseorderDTO.BPADEDFQty);
            parameter[25] = new SqlParameter("@LocalVat", purchaseorderDTO.LocalVat);
            parameter[26] = new SqlParameter("@vat", purchaseorderDTO.vat);
            parameter[27] = new SqlParameter("@vatQty", purchaseorderDTO.vatQty);
            parameter[28] = new SqlParameter("@Subtotal", purchaseorderDTO.Subtotal);
            parameter[29] = new SqlParameter("@SubtotalQty", purchaseorderDTO.SubtotalQty);
            parameter[30] = new SqlParameter("@OtherTax", purchaseorderDTO.OtherTax);
            parameter[31] = new SqlParameter("@OtherTax1", purchaseorderDTO.OtherTax1);
            parameter[32] = new SqlParameter("@OtherTax1Qty", purchaseorderDTO.OtherTax1Qty);
            parameter[33] = new SqlParameter("@E1Commission", purchaseorderDTO.E1Commission);
            parameter[34] = new SqlParameter("@E1CommissionPer", purchaseorderDTO.E1CommissionPer);
            parameter[35] = new SqlParameter("@E1CommissionPerQty", purchaseorderDTO.E1CommissionPerQty);
            parameter[36] = new SqlParameter("@Subtot2", purchaseorderDTO.Subtot2);
            parameter[37] = new SqlParameter("@Subtot2Qty", purchaseorderDTO.Subtot2Qty);
            parameter[38] = new SqlParameter("@CSTPerc", purchaseorderDTO.CSTPerc);
            parameter[39] = new SqlParameter("@CST", purchaseorderDTO.CST);
            parameter[40] = new SqlParameter("@CSTPercQty", purchaseorderDTO.CSTPercQty);
            parameter[41] = new SqlParameter("@DLP", purchaseorderDTO.DLP);
            parameter[42] = new SqlParameter("@POItemID", purchaseorderDTO.POItemID);
            parameter[43] = new SqlParameter("@POItemPriceId", purchaseorderDTO.POItemPriceID);
            parameter[44] = new SqlParameter("@ExcelDownLoadStatus", null);

            parameter[45] = new SqlParameter("@CGST", purchaseorderDTO.CGST);
            parameter[46] = new SqlParameter("@SGST", purchaseorderDTO.SGST);
            parameter[47] = new SqlParameter("@IGST", purchaseorderDTO.IGST);
            parameter[48] = new SqlParameter("@UGST", purchaseorderDTO.UGST);

            parameter[49] = new SqlParameter("@CGSTValue", purchaseorderDTO.CGSTValue);
            parameter[50] = new SqlParameter("@SGSTValue", purchaseorderDTO.SGSTValue);
            parameter[51] = new SqlParameter("@IGSTValue", purchaseorderDTO.IGSTValue);
            parameter[52] = new SqlParameter("@UGSTValue", purchaseorderDTO.UGSTValue);

            parameter[53] = new SqlParameter("@CGSTQty", purchaseorderDTO.CGSTQty);
            parameter[54] = new SqlParameter("@SGSTQty", purchaseorderDTO.SGSTQty);
            parameter[55] = new SqlParameter("@IGSTQty", purchaseorderDTO.IGSTQty);
            parameter[56] = new SqlParameter("@UGSTQty", purchaseorderDTO.UGSTQty);

            parameter[57] = new SqlParameter("@CGSTQtyValue", purchaseorderDTO.CGSTValueQty);
            parameter[58] = new SqlParameter("@SGSTQtyValue", purchaseorderDTO.SGSTValueQty);
            parameter[59] = new SqlParameter("@IGSTQtyValue", purchaseorderDTO.IGSTValueQty);
            parameter[60] = new SqlParameter("@UGSTQtyValue", purchaseorderDTO.UGSTValueQty);

            try
            {
                result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(),CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }
    }
}


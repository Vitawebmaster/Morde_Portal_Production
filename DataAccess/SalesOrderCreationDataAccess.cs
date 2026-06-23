using CEMS.DTO;
using CEMS.IDataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DataAccess
{
    public class SalesOrderCreationDataAccess : ISalesOrderCreationDataAccess
    {

        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());

        public int GetObjectType(String ObjectType)
        {
            int ObjectTypeID = 0;

            string CommandString = "PROC_CEMSRevamp_getObjectType";
            SqlCommand cmd = new SqlCommand(CommandString, Con);
            cmd.CommandType = CommandType.StoredProcedure;
            Con.Open();
            cmd.Parameters.AddWithValue("@ObjectType", ObjectType);
            ObjectTypeID = Convert.ToInt32(cmd.ExecuteScalar());
            Con.Close();
            return ObjectTypeID;
        }

        public DataSet FillDropdown()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_getSODropDown";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet GetSalesOrderNumber()
        {
            DataSet DatasetName = new DataSet();

            string strQuery = "getSalesOrderNumber";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return DatasetName;
        }

        public DataSet GetTaxAllDetails(SalesOrderDTO salesOrderDTO)
        {
            //throw new NotImplementedException();
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getTaxtype";
            SqlParameter[] parm = new SqlParameter[2];
            parm[0] = new SqlParameter("@taxCodeId", salesOrderDTO.TaxCodeID);
            parm[1] = new SqlParameter("@Mode", "getAllDetails");

            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetTaxDetails(SalesOrderDTO salesOrderDTO)
        {
            //  throw new NotImplementedException();
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getTaxDetails";
            SqlParameter[] parm = new SqlParameter[1];
            parm[0] = new SqlParameter("@ItemID", salesOrderDTO.ModelID);
            //parm[1] = new SqlParameter("@Mode", "getDetails");

            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public List<SalesOrderDTONew> GetSODetailsForEdit(int sONumber)
        {
            var list = new List<SalesOrderDTONew>();
            DataSet ds = new DataSet();
            string sp_name = "Proc_CEMSRevamp_SODetails";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@SOID", sONumber);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);
                //fill item details
                for (int k = 0; k < ds.Tables[1].Rows.Count; k++)
                {
                    SalesOrderDTONew obj = new SalesOrderDTONew();
                    //fill header
                    obj.AddedFromUI = false;
                    obj.IsAddedToCart = true;
                    obj.index = k + 1;
                    obj.ItemNo = obj.index * 10;
                    obj.CustomerId = ds.Tables[0].Rows[0]["CustomerID"].ToString();

                    obj.CustomerName = ds.Tables[0].Rows[0]["CustomerName"].ToString();
                    obj.tncIDs = ds.Tables[0].Rows[0]["Terms&ConditionsIDs"].ToString();
                    obj.TotalPrice = ds.Tables[0].Rows[0]["TotalPrice"].ToString();
                    obj.QuotationID = ds.Tables[0].Rows[0]["QuotationID"].ToString();
                    obj.UserID = ds.Tables[0].Rows[0]["UserID"].ToString();
                    obj.HeaderComment = ds.Tables[0].Rows[0]["HeaderComment"].ToString();
                    obj.ShipToID = ds.Tables[0].Rows[0]["ShipToID"].ToString();
                    obj.DeliveryDate = ds.Tables[0].Rows[0]["deliverydate"].ToString();
                    obj.ShipToaddress = ds.Tables[0].Rows[0]["ShipToAddress"].ToString();
                    obj.ShipToCustomerId = ds.Tables[0].Rows[0]["shiptocustomer"].ToString();
                    obj.ShipToCustomer = ds.Tables[0].Rows[0]["ShiptoName"].ToString();

                    #region get A R Balance
                    DataSet dsARBalance = new DataSet();
                    SqlParameter[] parameter = new SqlParameter[1];
                    parameter[0] = new SqlParameter("@selectDetails", obj.CustomerId);
                    dsARBalance = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);
                    if (dsARBalance.Tables[1] != null && dsARBalance.Tables[1].Rows.Count > 0 && dsARBalance.Tables[1].Rows[0]["Balance"].ToString() != "")
                    {
                        obj.ARBalance = Convert.ToDecimal(dsARBalance.Tables[1].Rows[0]["Balance"].ToString());
                    }
                    else
                    {
                        obj.ARBalance = 0;
                    }
                    #endregion

                    obj.SalesOrderStatusID = ds.Tables[0].Rows[0]["SalesOrderStatusID"].ToString();
                    obj.incotermid = ds.Tables[0].Rows[0]["IncoTermId"].ToString();
                    obj.paymenttermid = ds.Tables[0].Rows[0]["PaymentTermId"].ToString();
                    obj.DealerID = Convert.ToInt32(ds.Tables[0].Rows[0]["DealerID"].ToString());
                    obj.TaxType = ds.Tables[0].Rows[0]["TaxType"].ToString();
                    obj.taxvalue = Convert.ToDecimal(ds.Tables[0].Rows[0]["TaxValue"].ToString());
                    obj.Taxamt = ds.Tables[0].Rows[0]["TotalTax"].ToString();
                    obj.TotNetAmt = Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalNetAmt"].ToString());
                    obj.SalesType = Convert.ToInt32(ds.Tables[0].Rows[0]["SalesTypeId"].ToString());
                    obj.CreationDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["WhenEntered"].ToString());
                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[k]["IsActive"].ToString()))
                    {
                        obj.IsActive = Convert.ToBoolean(ds.Tables[1].Rows[k]["IsActive"].ToString());
                    }
                    else
                    {
                        obj.IsActive = true;
                    }
                    /////Items////////


                    obj.SalesOrdrNo = ds.Tables[1].Rows[k]["SalesOrderID"].ToString();
                    obj.SalesOrderItemID = Convert.ToInt32(ds.Tables[1].Rows[k]["SalesOrderItemID"].ToString());
                    obj.ModelID = ds.Tables[1].Rows[k]["ModelID"].ToString();
                    obj.SparePartID = ds.Tables[1].Rows[k]["ModelID"].ToString();
                    obj.ItemCode = ds.Tables[1].Rows[k]["ItemNo"].ToString();
                    obj.Description = ds.Tables[1].Rows[k]["Description"].ToString();
                    obj.WHID = ds.Tables[1].Rows[k]["WHID"].ToString();
                    obj.Quantity = ds.Tables[1].Rows[k]["Quantity"].ToString();
                    obj.UOMID = ds.Tables[1].Rows[k]["UOMID"].ToString();
                    obj.UOM = ds.Tables[1].Rows[k]["UOMName"].ToString();

                    //  obj.DiscountAmount = ds.Tables[1].Rows[k]["DiscountAmount"].ToString();
                    obj.SubTotal = ds.Tables[1].Rows[k]["SubTotal"].ToString();
                    //obj.DeliveryDate = ds.Tables[1].Rows[k]["DeliveryDate"].ToString();

                    obj.TaxPerUnit = ds.Tables[1].Rows[k]["TaxPerUnit"].ToString();
                    if (ds.Tables[1].Rows[k]["MFPLDiscType"].ToString() != "")
                        obj.DiscountType = Convert.ToInt32(ds.Tables[1].Rows[k]["MFPLDiscType"].ToString());
                    else
                        obj.DiscountType = 0;
                    if (ds.Tables[1].Rows[k]["MFPLDiscValue"].ToString() != "")
                        obj.DiscountValue = Convert.ToDecimal(ds.Tables[1].Rows[k]["MFPLDiscValue"].ToString());
                    else
                        obj.DealerDiscValue = 0;
                    if (ds.Tables[1].Rows[k]["DealerDiscType"].ToString() != "")
                        obj.Dealerdisctype = Convert.ToInt32(ds.Tables[1].Rows[k]["DealerDiscType"].ToString());
                    else
                        obj.Dealerdisctype = 0;
                    if (ds.Tables[1].Rows[k]["DealerDiscValue"].ToString() != "")
                        obj.DealerDiscValue = Convert.ToDecimal(ds.Tables[1].Rows[k]["DealerDiscValue"].ToString());
                    else
                        obj.DealerDiscValue = 0;
                    if (ds.Tables[1].Rows[k]["DealerDiscAmt"].ToString() != "")
                        obj.DealerDiscountAmount = Convert.ToDecimal(ds.Tables[1].Rows[k]["DealerDiscAmt"].ToString());
                    else
                        obj.DealerDiscountAmount = 0;

                    if (ds.Tables[1].Rows[k]["MFPLDiscAmt"].ToString() != "")
                        obj.DiscountAmount = ds.Tables[1].Rows[k]["MFPLDiscAmt"].ToString();
                    else
                        obj.DiscountAmount = "0";
                    if (ds.Tables[1].Rows[k]["MFPLDiscID"].ToString() != "")
                        obj.MFPLDiscId = Convert.ToInt32(ds.Tables[1].Rows[k]["MFPLDiscID"].ToString());
                    else
                        obj.MFPLDiscId = 0;
                    if (ds.Tables[1].Rows[k]["NetAmountPerUnit"].ToString() != "")
                        obj.BPAD = Convert.ToDecimal(ds.Tables[1].Rows[k]["NetAmountPerUnit"].ToString());
                    else
                        obj.BPAD = 0;

                    obj.TotalDiscount = obj.DealerDiscountAmount + Convert.ToDecimal(obj.DiscountAmount);
                    obj.ItemPrice = Convert.ToString(Convert.ToDecimal(obj.Quantity) * Convert.ToDecimal(obj.BPAD));
                    //////////////////Item Price////////////////////

                    //obj.SalesOrdrNo
                    if (ds.Tables[1].Rows[k]["Basicprice"].ToString() != "")
                        obj.Basicprice = Convert.ToDecimal(ds.Tables[1].Rows[k]["Basicprice"].ToString());
                    else
                        obj.Basicprice = 0;
                    obj.SalesPriceID = ds.Tables[1].Rows[k]["SOPLID"].ToString();
                    obj.LocalVatValue = ds.Tables[1].Rows[k]["LocalVatValue"].ToString();
                    if (ds.Tables[1].Rows[k]["MRP"].ToString() != "")
                        obj.MRP = Convert.ToDecimal(ds.Tables[1].Rows[k]["MRP"].ToString());
                    else
                        obj.MRP = 0;
                    //  obj.MRP = ds.Tables[2].Rows[k]["MRP"].ToString();
                    obj.CGST = Convert.ToDecimal(ds.Tables[1].Rows[k]["CGST"].ToString());
                    obj.SGST = Convert.ToDecimal(ds.Tables[1].Rows[k]["SGST"].ToString());
                    obj.IGST = Convert.ToDecimal(ds.Tables[1].Rows[k]["IGST"].ToString());
                    obj.UGST = Convert.ToDecimal(ds.Tables[1].Rows[k]["UGST"].ToString());

                    obj.CGSTQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["CGSTQty"].ToString());
                    obj.SGSTQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["SGSTQty"].ToString());
                    obj.IGSTQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["IGSTQty"].ToString());
                    obj.UGSTQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["UGSTQty"].ToString());

                    obj.CGSTValue = Convert.ToDecimal(ds.Tables[1].Rows[k]["CGSTValue"].ToString());
                    obj.SGSTValue = Convert.ToDecimal(ds.Tables[1].Rows[k]["SGSTValue"].ToString());
                    obj.IGSTValue = Convert.ToDecimal(ds.Tables[1].Rows[k]["IGSTValue"].ToString());
                    obj.UGSTValue = Convert.ToDecimal(ds.Tables[1].Rows[k]["UGSTValue"].ToString());

                    obj.CGSTValueQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["CGSTQtyValue"].ToString());
                    obj.SGSTValueQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["SGSTQtyValue"].ToString());
                    obj.IGSTValueQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["IGSTQtyValue"].ToString());
                    obj.UGSTValueQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["UGSTQtyValue"].ToString());

                    list.Add(obj);


                }
            }
            catch (Exception)
            {
                throw;
            }
            return list;

            // throw new NotImplementedException();

        }

        public DataSet GetTaxType()
        {
            // throw new NotImplementedException();
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getTaxtype";
            SqlParameter[] parm = new SqlParameter[3];
            parm[0] = new SqlParameter("@Mode", "getType");
            parm[1] = new SqlParameter("@TaxType", string.Empty);
            parm[2] = new SqlParameter("@taxCodeId", string.Empty);

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetUnitOfMeasure()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getDetails";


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

        public DataSet InsertSalesOrder(SalesOrderDTO salesOrderDTO)
        {
            DataSet result = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_SalesOrder";

            SqlParameter[] parameter = new SqlParameter[33];

            parameter[0] = new SqlParameter("@Mode", "inserSO");
            parameter[1] = new SqlParameter("@CustomerId", salesOrderDTO.CustomerId);
            parameter[2] = new SqlParameter("@termsConditionsIDs", salesOrderDTO.tncIDs);
            parameter[3] = new SqlParameter("@TotalPrice", salesOrderDTO.TotalPrice);
            parameter[4] = new SqlParameter("@QuotationID", salesOrderDTO.QuotationID);
            parameter[5] = new SqlParameter("@UserID", salesOrderDTO.UserID);
            parameter[6] = new SqlParameter("@HeaderComment", salesOrderDTO.HeaderComment);
            parameter[7] = new SqlParameter("@Description", salesOrderDTO.Description);

            parameter[8] = new SqlParameter("@Quantity", salesOrderDTO.Quantity);

            parameter[9] = new SqlParameter("@ShipToID", salesOrderDTO.ShipToID);

            parameter[10] = new SqlParameter("@RegionID", salesOrderDTO.RegionID);
            parameter[11] = new SqlParameter("@SubRegion1ID", salesOrderDTO.SubRegion1ID);
            parameter[12] = new SqlParameter("@SubRegion2ID", salesOrderDTO.SubRegion2ID);
            parameter[13] = new SqlParameter("@SalesOrderStatusID", salesOrderDTO.SalesOrderStatusID);
            parameter[14] = new SqlParameter("@Incoterms", salesOrderDTO.incotermid);
            parameter[15] = new SqlParameter("@Paymentterms", salesOrderDTO.paymenttermid);
            parameter[16] = new SqlParameter("@DealerID", salesOrderDTO.DealerID);

            parameter[17] = new SqlParameter("@taxtpye", salesOrderDTO.TaxType);
            parameter[18] = new SqlParameter("@taxvalue", salesOrderDTO.taxvalue);
            parameter[19] = new SqlParameter("@TaxAmt", salesOrderDTO.Taxamt);

            parameter[20] = new SqlParameter("@TotalNetAmt", salesOrderDTO.TotNetAmt);
            parameter[21] = new SqlParameter("@SalesTypeId", salesOrderDTO.SalesType);

            parameter[22] = new SqlParameter("@SalesOrderNo", salesOrderDTO.SalesOrdrNo);
            parameter[23] = new SqlParameter("@SODate", salesOrderDTO.CreationDate);
            parameter[24] = new SqlParameter("@DeliveryDate", salesOrderDTO.DeliveryDate);
            parameter[25] = new SqlParameter("@DueDate", salesOrderDTO.DueDate);
            parameter[26] = new SqlParameter("@PONO", salesOrderDTO.PONO);
            if (salesOrderDTO.PODate.HasValue)
            {
                parameter[27] = new SqlParameter("@PODate", salesOrderDTO.PODate.Value);
            }
            else
            {
                parameter[27] = new SqlParameter("@PODate", salesOrderDTO.PODate);
            }
            if (salesOrderDTO.SalesType == 4)
            {
                parameter[28] = new SqlParameter("@DocumentType", "204");
            }
            else
            {
                parameter[28] = new SqlParameter("@DocumentType", "200");
            }
            //parameter[28] = new SqlParameter("@DocumentType", "200");
            parameter[29] = new SqlParameter("@ObjectTypeID", salesOrderDTO.ObjectType);
            parameter[30] = new SqlParameter("@ShipToCustomer", salesOrderDTO.ShipToCustomerId);
            parameter[31] = new SqlParameter("@BillToAddress", salesOrderDTO.BillToAddress);
            parameter[32] = new SqlParameter("@ShipToAddress", salesOrderDTO.ShipToaddress);


            try
            {
                result = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }

        public DataSet InsertSalesOrderItems(SalesOrderDTO salesOrderDTO)
        {
            DataSet resultPPR = new DataSet();
            try
            {
                SqlParameter[] parameterParts = new SqlParameter[25];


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
                parameterParts[13] = new SqlParameter("@Mode", salesOrderDTO.Mode);/////////////////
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
                //parameterParts[25] = new SqlParameter("@ItemStatusID", salesOrderDTO.ItemStatusID);

                resultPPR = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_SalesOrder", parameterParts);
            }
            catch
            {
                throw;
            }
            return resultPPR;
        }

        public int InsertSalesOderPrice(SalesOrderDTO salesOrderDTO)
        {
            int resultPPR = 0;
            SqlParameter[] parameterParts = new SqlParameter[30];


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
            parameterParts[13] = new SqlParameter("@SalesOrderItemId", salesOrderDTO.SOItemID);

            parameterParts[14] = new SqlParameter("@CGST", salesOrderDTO.CGST);
            parameterParts[15] = new SqlParameter("@SGST", salesOrderDTO.SGST);
            parameterParts[16] = new SqlParameter("@IGST", salesOrderDTO.IGST);
            parameterParts[17] = new SqlParameter("@UGST", salesOrderDTO.UGST);

            parameterParts[18] = new SqlParameter("@CGSTValue", salesOrderDTO.CGSTValue);
            parameterParts[19] = new SqlParameter("@SGSTValue", salesOrderDTO.SGSTValue);
            parameterParts[20] = new SqlParameter("@IGSTValue", salesOrderDTO.IGSTValue);
            parameterParts[21] = new SqlParameter("@UGSTValue", salesOrderDTO.UGSTValue);

            parameterParts[22] = new SqlParameter("@CGSTQty", salesOrderDTO.CGSTQty);
            parameterParts[23] = new SqlParameter("@SGSTQty", salesOrderDTO.SGSTQty);
            parameterParts[24] = new SqlParameter("@IGSTQty", salesOrderDTO.IGSTQty);
            parameterParts[25] = new SqlParameter("@UGSTQty", salesOrderDTO.UGSTQty);

            parameterParts[26] = new SqlParameter("@CGSTQtyValue", salesOrderDTO.CGSTValueQty);
            parameterParts[27] = new SqlParameter("@SGSTQtyValue", salesOrderDTO.SGSTValueQty);
            parameterParts[28] = new SqlParameter("@IGSTQtyValue", salesOrderDTO.IGSTValueQty);
            parameterParts[29] = new SqlParameter("@UGSTQtyValue", salesOrderDTO.UGSTValueQty);


            resultPPR = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DML_SalesOrder", parameterParts);
            return resultPPR;
        }

        public DataSet GetDealersLocalVat(SalesOrderDTO soDTO)
        {
            DataSet ds = new DataSet();

            string CommandString = "proc_CEMSRevamp_getDealersVat";
            SqlParameter[] parm = new SqlParameter[1];
            parm[0] = new SqlParameter("@ModelId", soDTO.ModelID);
            //           create procedure proc_CEMSRevamp_getDealersVat
            //@ModelId varchar(25) = null
            //as

            //select LocalVatValue from PriceListMaster where ModelID = @ModelId

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;

        }

        public ItemPriceDTO FindItemPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, TransactionType transactionType, string DealerID, string CustomerId)//, PurchaseOrderType poType, BasePurchaseOrderType basePOType//int itemId, int dealerStateId, string priceGroup, int city, PurchaseOrderType poType, BasePurchaseOrderType basePOType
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

        public DataSet GetDealerMarginAndDiscount(string dealerID, int ItemId, int DStateId, String CustomerID)
        {
            //throw new NotImplementedException();
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getDealerMarginAndDiscount";
            SqlParameter[] parm = new SqlParameter[4];
            parm[0] = new SqlParameter("@DealerId", Convert.ToInt32(dealerID));
            parm[1] = new SqlParameter("@ItemId", ItemId);
            parm[2] = new SqlParameter("@DStateId", DStateId);
            parm[3] = new SqlParameter("@CustomerId", CustomerID);

            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetConvertedUnitOfMeasure(string SalesUnitOfMeasure)
        {
            DataSet ds = new DataSet();

            string CommandString = "proc_CEMSRevamp_GetConvertedUnitOfMeasure";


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

        public DataSet GetSalesQuantityForConversion(string SalesUOM, string ItemId, int DealerStateId)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_GetConvertedUnitOfMeasure";
            SqlParameter[] parm = new SqlParameter[3];
            parm[0] = new SqlParameter("@SalesUOM", Convert.ToInt32(SalesUOM));
            parm[1] = new SqlParameter("@ItemId", Convert.ToInt32(ItemId));
            parm[2] = new SqlParameter("@DealerStateId", DealerStateId);

            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;

            // throw new NotImplementedException();
        }

        public DataSet GetTaxType(string TaxType)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_GetTaxTypeForSales";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@TaxType", TaxType);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, param);
            }
            catch
            {
                throw;
            }

            return ds;
        }

        public DataSet GetTaxValue(string TaxType, string CustStateId)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_GetTaxValuesForSales";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@TaxType", TaxType);
            param[1] = new SqlParameter("@StatId", CustStateId);
            param[2] = new SqlParameter("@SDate", DateTime.Now);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, param);
            }
            catch
            {
                throw;
            }
            //throw new NotImplementedException();
            return ds;
        }

        public DataSet GetMFPLDiscount(int ItemId, string customerId)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getMFPLDiscount";
            SqlParameter[] parm = new SqlParameter[2];

            parm[0] = new SqlParameter("@ItemId", ItemId);
            parm[1] = new SqlParameter("@CustomerId", customerId);

            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetShipToData(string customerId)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_MFPL_GetShipToDetailsForSO";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CustomerId", customerId);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, param);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public ItemPriceDTO FindItemOldPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, TransactionType transactionType, string DealerID, string CustomerId)
        {
            return GetItemOldPriceInformationInformation(modelId, dealerStateId, cityId, priceGroup, purchaseOrderType, transactionType, DealerID, CustomerId);
        }

        private ItemPriceDTO GetItemOldPriceInformationInformation(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, TransactionType transactionType, string DealerID, string CustomerId)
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
                dsCalculation = DBConnection.ExecuteDataSetSPDB("CEMS_Revamp_SOItemOldPriceCalculation", parameter);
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

        public DataSet CheckCheckItemIsUnderScheme(string ItemId)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getMFPLScheme";
            SqlParameter[] parm = new SqlParameter[1];

            parm[0] = new SqlParameter("@ItemId", ItemId);

            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet getSchemeHeader(string ItemId)
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_MFPL_GetSchemeHeader";
            SqlParameter[] parm = new SqlParameter[1];

            parm[0] = new SqlParameter("@ItemId", ItemId);

            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetSchemDetails(int discountId)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getMFPLSchemeDetails";
            SqlParameter[] parm = new SqlParameter[1];

            parm[0] = new SqlParameter("@DiscountID", discountId);

            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetBasicPrice(string ItemId, string city, string priceGroup, string dStateID,string DealerID, string CustomerId)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_MFPL_getBasicPrice";
            SqlParameter[] parm = new SqlParameter[4];

            parm[0] = new SqlParameter("@ItemID", ItemId);
            parm[1] = new SqlParameter("@City", city);
            parm[2] = new SqlParameter("@Pricegroup", priceGroup);
            parm[3] = new SqlParameter("@StateID", dStateID);

            ///////////////////////
            //if (dStateID == "13")
            //  {
            //      parameter[3] = new SqlParameter("@City", city);
            //  }
            //  else
            //  {
            //      parameter[3] = new SqlParameter("@City", null);
            //  }
            //parm[4] = new SqlParameter("@SODate", DateTime.Now);
            //parm[5] = new SqlParameter("@DealerID", DealerID);
            //parm[6] = new SqlParameter("@CustomerID", CustomerId);

            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
            //throw new NotImplementedException();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO.QuickSaleUpload;
using CEMS.DTO;
using CEMS.IDataAccess;
using CEMS.Utility.DataAccessUtility;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


namespace CEMS.DataAccess
{
    public class QuickSaleUploadDataAccess
    {

        public void SaveUploadedData(Quickdto quicksaledto, int dealerId, int userId, string FileName, string WarehouseId)
        {

            var SalesOrderID = "";
            try
            {
                //call sp
                //get all header values
                //call sp for header
                //check for inoice no is duplicate or not
                //return Invoice Id in both the cases
                foreach (var item in quicksaledto.QuickSaleinformation)
                {
                    int SalesOrderId = 0;
                    int SalesOrderNo = 0;
                    int SalesType = 0;
                    int TaxType = 0;
                    int customerID = 0, BillId = 0, BillNumber = 0;
                    bool returnID = false;
                    try
                    {
                        SqlParameter[] parameter = new SqlParameter[20];
                        parameter[0] = new SqlParameter("@Billto", item.BillTo);
                        parameter[1] = new SqlParameter("@ShiptoCustomer", item.ShipToCustomer);
                        parameter[2] = new SqlParameter("@ShiptoAddress", item.ShipToAddress);
                        parameter[3] = new SqlParameter("@SoType", item.SoType);
                        parameter[4] = new SqlParameter("@DeliveryDate", item.DeliveryDate);
                        parameter[5] = new SqlParameter("@PaymentTermDays", item.PaymentTerm);
                        parameter[6] = new SqlParameter("@CaseSale", item.CashSale);

                        parameter[7] = new SqlParameter("@PONO", item.PONo);
                        parameter[8] = new SqlParameter("@PODate", item.PODate);
                        parameter[9] = new SqlParameter("@TaxType", item.TaxType);
                        if (item.CashSale == "0")
                            parameter[10] = new SqlParameter("@DocumentType", "200");
                        else
                            parameter[10] = new SqlParameter("@DocumentType", "205");
                        parameter[11] = new SqlParameter("@dealerID", dealerId);

                        parameter[12] = new SqlParameter("@TotalPrice", item.TotalPrice);
                        parameter[13] = new SqlParameter("@taxvalue", item.TaxValue);
                        parameter[14] = new SqlParameter("@TaxAmt", item.TotalTax);
                        parameter[15] = new SqlParameter("@TotalNetAmt", item.TotalNetAmt);
                        parameter[16] = new SqlParameter("@SODate", item.SODate);
                        parameter[17] = new SqlParameter("@Mode", "inserSO");
                        parameter[18] = new SqlParameter("@InvoiceNo", item.InvoiceNo);
                        parameter[19] = new SqlParameter("@UserID", userId);
                        DataSet ds = DBConnection.ExecuteDataSetSPDB("InsertQuickSaleUpload", parameter);
                        if (ds != null && ds.Tables[0].Rows.Count > 0)
                        {
                            SalesOrderId = Convert.ToInt32(ds.Tables[0].Rows[0]["SalesOrderID"].ToString());
                            SalesOrderNo = Convert.ToInt32(ds.Tables[0].Rows[0]["SalesOrderNo"].ToString());
                            SalesType = Convert.ToInt32(ds.Tables[0].Rows[0]["SalesTypeId"].ToString());
                            //TaxType = Convert.ToInt32(ds.Tables[0].Rows[0]["TaxType"].ToString());
                            //TaxType = Convert.ToInt32(ds.Tables[0].Rows[0]["TaxType"].ToString());
                            customerID = Convert.ToInt32(ds.Tables[0].Rows[0]["CustomerID"].ToString());
                            returnID = false;
                        }
                        else
                        {
                            returnID = true;
                        }
                        DataSet ds1 = new DataSet();
                        try
                        {
                            SqlParameter[] parameter1 = new SqlParameter[15];

                            parameter1[0] = new SqlParameter("@SalesOrderNo", SalesOrderId);

                            parameter1[1] = new SqlParameter("@SOTypeId", SalesType);

                            parameter1[2] = new SqlParameter("@InvoiceTypeId", TaxType);

                            parameter1[3] = new SqlParameter("@TotalTax", item.TotalTax);

                            parameter1[4] = new SqlParameter("@operation", "CreateBill");

                         

                            parameter1[5] = new SqlParameter("@CashSale", item.CashSale);

                            parameter1[6] = new SqlParameter("@NetAmount", item.TotalNetAmt);

                            parameter1[7] = new SqlParameter("@TotalInvoiceAmount", item.TotalPrice);

                            parameter1[8] = new SqlParameter("@CustomerID", customerID);

                            parameter1[9] = new SqlParameter("@DealerID", dealerId);//item.DealerID

                            //parameter1[11] = new SqlParameter("@RoundoffDiscount", item.RoundoffDiscount);

                            if (item.CashSale == "0")
                                parameter1[10] = new SqlParameter("@DocumentType", "201");
                            else
                                parameter1[10] = new SqlParameter("@DocumentType", "205");

                            parameter1[11] = new SqlParameter("@BillingDate", item.SODate);
                            parameter1[12] = new SqlParameter("@DueDate", item.SODate);////----- Paresh Code
                            parameter1[13] = new SqlParameter("@CreatedBy", userId);
                            parameter1[14] = new SqlParameter("@InvoiceNo", item.InvoiceNo);
                            ds1 = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_SOBill_Web_Upload", parameter1);
                            if (ds1 != null && ds1.Tables[0].Rows.Count > 0)
                            {
                                BillId = Convert.ToInt32(ds1.Tables[0].Rows[0]["BillNo"].ToString());
                                BillNumber = Convert.ToInt32(ds1.Tables[0].Rows[0]["BillNumber"].ToString());
                                //SalesOrderNo = Convert.ToInt32(ds1.Tables[0].Rows[0]["SalesOrderNo"].ToString());
                            }

                        }
                        catch (Exception ex)
                        {
                            throw;

                        }

                    }

                    catch (Exception ex)
                    {
                        //  SaveErrorLog(userId, ex.Message, ExcelUploadType.Invoice, FileName, Convert.ToInt32(invoiceNumber));
                    }


                    //delete existing invoice details for the Invoice Numbuer
                    //

                    //insert details 
                    if (returnID == false)
                    {
                        foreach (var itemDetails in FindInvoiceDetailsByInvoiceNumber(quicksaledto.QuickSaleinformation, item.InvoiceNo))
                        {
                            int itemid = 0;
                            try
                            {
                                int SalesOrderItemId = 0, priceresult = 0, billItems = 0;
                               
                                int index = quicksaledto.QuickSaleinformation.Count;
                                DataSet resultPPR = new DataSet();
                                SqlParameter[] parameterParts = new SqlParameter[16];
                                parameterParts[0] = new SqlParameter("@SalesOrderNo", SalesOrderId);
                                parameterParts[1] = new SqlParameter("@ItemNo", itemDetails.ItemNo);

                                parameterParts[2] = new SqlParameter("@Item", itemDetails.ItemNo);

                                parameterParts[3] = new SqlParameter("@Quantity", itemDetails.Quantity);
                                parameterParts[4] = new SqlParameter("@UOM", itemDetails.UOM);


                                //parameterParts[10] = new SqlParameter("@DiscountAmount", salesOrderDTO.DiscountAmount);
                                parameterParts[5] = new SqlParameter("@SubTotal", itemDetails.SubTotal);
                                parameterParts[6] = new SqlParameter("@DeliveryDate", itemDetails.DeliveryDate);

                                parameterParts[7] = new SqlParameter("@TaxPerUnit", itemDetails.TaxPerUnit);
                               
                                parameterParts[8] = new SqlParameter("@NetAmountPerUnit", itemDetails.BPAD);
                                parameterParts[9] = new SqlParameter("@Mode", "inserSOItems");
                                parameterParts[10] = new SqlParameter("@DealerDiscType", itemDetails.DealerDiscountType);
                                parameterParts[11] = new SqlParameter("@DealerDiscValue", itemDetails.DealerDiscountValue);
                                parameterParts[12] = new SqlParameter("@DealerDiscountAmount", itemDetails.DealerDiscountAmount);
                                parameterParts[13] = new SqlParameter("@WHID", WarehouseId);
                                parameterParts[14] = new SqlParameter("@MFPlDiscountAmount", itemDetails.MFPLDiscountAmount);
                                parameterParts[15] = new SqlParameter("@DiscountAmount", itemDetails.TotalDiscountAmt);
                                resultPPR = DBConnection.ExecuteDataSetSPDB("InsertQuickSaleUpload", parameterParts);
                                if (resultPPR != null && resultPPR.Tables[0].Rows.Count > 0)
                                {
                                    SalesOrderItemId = Convert.ToInt32(resultPPR.Tables[0].Rows[0]["SalesOrderItemID"].ToString());
                                    itemid = Convert.ToInt32(resultPPR.Tables[0].Rows[0]["ModelID"].ToString());
                                }
                                
                                SqlParameter[] parameter3 = new SqlParameter[19];
                                parameter3[0] = new SqlParameter("@SalesOrderNo", SalesOrderId);
                                parameter3[1] = new SqlParameter("@BasicPrice", itemDetails.BasicSalesPrice);
                                parameter3[2] = new SqlParameter("@Mode", "inserSOIPrice");
                                //parameter[3] = new SqlParameter("@DealerMargin", itemDetails.DealerMargin);
                                //parameter[3] = new SqlParameter("@LocalVat", itemDetails.TaxValue);
                                parameter3[3] = new SqlParameter("@TaxPerUnit", itemDetails.TaxPerUnit);
                                parameter3[4] = new SqlParameter("@ItemNo", itemDetails.ItemNo);
                                parameter3[5] = new SqlParameter("@SalesOrderItemId", SalesOrderItemId);

                                parameter3[6] = new SqlParameter("@CGST", itemDetails.CGST);
                                parameter3[7] = new SqlParameter("@SGST", itemDetails.SGST);
                                parameter3[8] = new SqlParameter("@IGST", itemDetails.IGST);
                                parameter3[9] = new SqlParameter("@UGST", itemDetails.UGST);

                                parameter3[10] = new SqlParameter("@CGSTValue", itemDetails.CGSTValue);
                                parameter3[11] = new SqlParameter("@SGSTValue", itemDetails.SGSTValue);
                                parameter3[12] = new SqlParameter("@IGSTValue", itemDetails.IGSTValue);
                                parameter3[13] = new SqlParameter("@UGSTValue", itemDetails.UGSTValue);
                                
                                parameter3[14] = new SqlParameter("@CGSTQtyValue", itemDetails.CGSTValueQty);
                                parameter3[15] = new SqlParameter("@SGSTQtyValue", itemDetails.SGSTValueQty);
                                parameter3[16] = new SqlParameter("@IGSTQtyValue", itemDetails.IGSTValueQty);
                                parameter3[17] = new SqlParameter("@UGSTQtyValue", itemDetails.UGSTValueQty);
                                parameter3[18] = new SqlParameter("@ItemTotalPrice", itemDetails.ItemTotalPrice);
                                priceresult = DBConnection.ExecuteNonQuery("InsertQuickSaleUpload", parameter3);

                                SqlParameter[] parameter4 = new SqlParameter[24];

                                parameter4[0] = new SqlParameter("@itemid", itemid);
                                parameter4[1] = new SqlParameter("@BilledQty", itemDetails.Quantity);

                                parameter4[2] = new SqlParameter("@SalesOrderItemId", SalesOrderItemId);
                                parameter4[3] = new SqlParameter("@UOMID", "1");
                                parameter4[4] = new SqlParameter("@UnitPrice", itemDetails.BPAD);
                                parameter4[5] = new SqlParameter("@BillId", BillId);
                                //  parameter4[6] = new SqlParameter("@TotalDiscountAmt", siDTO.TotalDiscount);

                                parameter4[6] = new SqlParameter("@Operation", "insertBillItems");

                               
                               
                                parameter4[7] = new SqlParameter("@DueDate", itemDetails.SODate);
                                // parameter4[12] = new SqlParameter("@ItemIndexNo", "");
                                parameter4[8] = new SqlParameter("@WarehouseId", WarehouseId);
                                parameter4[9] = new SqlParameter("@DealersDiscount", itemDetails.DealerDiscountAmount);
                                parameter4[10] = new SqlParameter("@TotalDiscountAmt", itemDetails.TotalDiscountAmt);

                                parameter4[11] = new SqlParameter("@CGST", itemDetails.CGST);
                                parameter4[12] = new SqlParameter("@SGST", itemDetails.SGST);
                                parameter4[13] = new SqlParameter("@IGST", itemDetails.IGST);
                                parameter4[14] = new SqlParameter("@UGST", itemDetails.UGST);

                                parameter4[15] = new SqlParameter("@CGSTValue", itemDetails.CGSTValue);
                                parameter4[16] = new SqlParameter("@SGSTValue", itemDetails.SGSTValue);
                                parameter4[17] = new SqlParameter("@IGSTValue", itemDetails.IGSTValue);
                                parameter4[18] = new SqlParameter("@UGSTValue", itemDetails.UGSTValue);

                                parameter4[19] = new SqlParameter("@CGSTQtyValue", itemDetails.CGSTValueQty);
                                parameter4[20] = new SqlParameter("@SGSTQtyValue", itemDetails.SGSTValueQty);
                                parameter4[21] = new SqlParameter("@IGSTQtyValue", itemDetails.IGSTValueQty);
                                parameter4[22] = new SqlParameter("@UGSTQtyValue", itemDetails.UGSTValueQty);
                                parameter4[23] = new SqlParameter("@ManufacuteresDiscount", itemDetails.MFPLDiscountAmount);
                                //parameter4[24] = new SqlParameter("@ManufacuteresDiscount", itemDetails.TotalTax);
                                //parameter[8] = new SqlParameter("");
                                billItems = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSRevamp_DML_SOBill_Web_Upload", parameter4);


                                //return priceresult;
                                //}

                            }
                            catch (Exception ex)
                            {
                               
                               //  SaveErrorLog(userId, ex.Message, ExcelUploadType.Invoice, FileName, Convert.ToInt32(invoiceNumber));
                            }
                            if (Convert.ToDecimal(itemDetails.MFPLDiscountAmount) > 0)
                            {
                                try
                                {
                                    int result1 = 0;

                                    SqlParameter[] parameter5 = new SqlParameter[12];


                                    parameter5[0] = new SqlParameter("@SalesOrderNo", SalesOrderID);
                                    parameter5[1] = new SqlParameter("@InvoiceAmount", "0");

                                    parameter5[2] = new SqlParameter("@CustomerId", customerID);
                                    parameter5[3] = new SqlParameter("@BillId1", BillNumber);
                                    parameter5[4] = new SqlParameter("@itemid", itemid);
                                    parameter5[5] = new SqlParameter("@Operation", "InsertClaims");
                                    parameter5[6] = new SqlParameter("@ManufacturersTotalDiscount", itemDetails.MFPLDiscountAmount);

                                    parameter5[7] = new SqlParameter("@MFPLDiscId", "0");
                                    parameter5[8] = new SqlParameter("@WarehouseId", WarehouseId);
                                    parameter5[9] = new SqlParameter("@ClaimsType", "2");
                                    parameter5[10] = new SqlParameter("@DealerId", dealerId);
                                    parameter5[11] = new SqlParameter("@DocumentType", "400");




                                    //parameter[8] = new SqlParameter("");
                                    result1 = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSRevamp_DML_SOBill_Web", parameter5);


                                }
                                catch
                                {
                                    throw;
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // SaveErrorLog(userId, "Main Catch Exception - " + ex.Message, ExcelUploadType.Invoice, FileName, Convert.ToInt32(invoiceNumber));
                throw;
            }
        }

        public DataSet GetWareHouseForDealer(int DealerId)
        {
            DataSet ds = new DataSet();
            {
                try
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
                    SqlCommand cmdSalesOrderID = new SqlCommand("Proc_Revamp_GetWareHouseForDealer", Con);
                    cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
                    cmdSalesOrderID.Parameters.AddWithValue("@DealerId", DealerId);
                    ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
                    da.Fill(ds);
                }
                catch
                {
                }
                return ds;
            }
            //throw new NotImplementedException();
        }

        private List<QuickSaleDto> FindInvoiceDetailsByInvoiceNumber(List<QuickSalesHeader> combineInvoiceList, string invoiceNo)
        {
            var list = new List<QuickSaleDto>();
            try
            {
                //get invoice list by invoice no
                var invoice = combineInvoiceList.Where(hdr => hdr.InvoiceNo == invoiceNo).ToList();

                foreach (var itemHeader in invoice)
                {
                    foreach (var itemDetails in itemHeader.SODetails)
                    {
                        list.Add(itemDetails);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return list;
        }

        public DataSet FillDropdown()
        {

            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_MFPL_GetDealers";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;

            // throw new NotImplementedException();
        }
    }
}

using CEMS.DTO;
using CEMS.IDataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO.Invoice;



namespace CEMS.DataAccess
{
    public class InvoiceUploadDataAccess
    {
        //pass userid, fileName
        //add column - Invoice Number
        public void SaveInvoice(InvoiceDto invoice, int userId, String FileName)
        {
            var invoiceNumber = "";
            try
            {
                //call sp
                //get all header values
                //call sp for header
                //check for inoice no is duplicate or not
                //return Invoice Id in both the cases
                foreach (var itemHeader in invoice.InvoiceInformation)
                {
                    var invoiceHeaderId = 0;
                    bool returnID = false;
                    int InvoiceId = 0;
                    try
                    {
                        SqlParameter[] parameter = new SqlParameter[19];
                        invoiceNumber = itemHeader.InvoiceNo;
                        parameter[0] = new SqlParameter("@InvoiceNo", itemHeader.InvoiceNo);
                        parameter[1] = new SqlParameter("@InvoiceType", itemHeader.InvoiceType);
                        if (itemHeader.InvoiceType == "F6")
                        {
                            parameter[2] = new SqlParameter("@StatusID", "3");
                        }
                        else
                        {
                            parameter[2] = new SqlParameter("@StatusID", "4");
                        }

                        parameter[3] = new SqlParameter("@InvoiceDate", itemHeader.InvoiceDate);
                        parameter[4] = new SqlParameter("@SalesOrg", itemHeader.SOrgn);
                        parameter[5] = new SqlParameter("@DistributionChannel", itemHeader.Dchannel.ToString());
                        parameter[6] = new SqlParameter("@Payer", itemHeader.Payer);
                        parameter[7] = new SqlParameter("@PONO", itemHeader.PONumber);
                        parameter[8] = new SqlParameter("@PODate", itemHeader.PODate);
                        parameter[9] = new SqlParameter("@CustTaxClass1", itemHeader.CustTaxClass);

                        parameter[10] = new SqlParameter("@Cancle", itemHeader.Cancle);
                        parameter[11] = new SqlParameter("@PostingString", itemHeader.PostingString);
                        parameter[12] = new SqlParameter("@POPortalID", itemHeader.PortalId);
                        parameter[13] = new SqlParameter("@UserID", userId);
                        parameter[14] = new SqlParameter("@division", itemHeader.Division);
                        parameter[15] = new SqlParameter("@InvoiceAmount", itemHeader.InvoiceAmount);

                        //mange cancel invoices
                        if (itemHeader.Cancle.Trim().ToLower() == "x")
                        {
                            parameter[16] = new SqlParameter("@IsActive", false);
                        }
                        else
                        {
                            parameter[16] = new SqlParameter("@IsActive", true);
                        }

                        parameter[17] = new SqlParameter("@IsExists", returnID);
                        parameter[17].Direction = ParameterDirection.Output;

                        parameter[18] = new SqlParameter("@InvoiceId", InvoiceId);
                        parameter[18].Direction = ParameterDirection.Output;
                        DataSet ds = DBConnection.ExecuteDataSetSPDB("InsertInvoiceHDR", parameter);

                        invoiceHeaderId = Convert.ToInt32(ds.Tables[0].Rows[0]["InvoiceID"].ToString());
                        if (ds.Tables[0].Rows[0]["IsExists"].ToString() == "True")
                        {
                            returnID = true;
                        }
                        else
                        {
                            returnID = false;
                        }
                    }

                    catch (Exception ex)
                    {
                        SaveErrorLog(userId, ex.Message, ExcelUploadType.Invoice, FileName, Convert.ToInt32(invoiceNumber));
                    }


                    //delete existing invoice details for the Invoice Numbuer
                    //

                    //insert details 
                    if (returnID == false)
                    {
                        foreach (var itemDetails in FindInvoiceDetailsByInvoiceNumber(invoice.InvoiceInformation, itemHeader.InvoiceNo))
                        {
                            try
                            {
                                SqlParameter[] parameter1 = new SqlParameter[29];
                                parameter1[0] = new SqlParameter("@InvoiceID", invoiceHeaderId);
                                if (invoiceHeaderId == 0)
                                {

                                }
                                else
                                {
                                    parameter1[1] = new SqlParameter("@InvoiceNo", itemHeader.InvoiceNo);
                                    parameter1[2] = new SqlParameter("@SAPItemNo", itemDetails.SAPItemNo);
                                    parameter1[3] = new SqlParameter("@PortalPOItemNo", itemDetails.PortalPOItemNo);
                                    parameter1[4] = new SqlParameter("@Division", itemDetails.Division);
                                    parameter1[5] = new SqlParameter("@ItemID", itemDetails.MaterialCode);

                                    parameter1[6] = new SqlParameter("@InvoiceQty", itemDetails.InvoiceQty);
                                    parameter1[7] = new SqlParameter("@UOMID", "1");
                                    parameter1[8] = new SqlParameter("@TargetQty", itemDetails.TargetQunatity);
                                    parameter1[9] = new SqlParameter("@PriceLessDisc", itemDetails.PriceLessDiscount);
                                    parameter1[10] = new SqlParameter("@MRP", itemDetails.MRP);
                                    parameter1[11] = new SqlParameter("@CST", itemDetails.CST.ToString());
                                    parameter1[12] = new SqlParameter("@VAT", itemDetails.VAT.ToString());
                                    parameter1[13] = new SqlParameter("@NetValRs", itemDetails.NetValue.ToString());
                                    parameter1[14] = new SqlParameter("@TaxRs", itemDetails.Tax.ToString());
                                    parameter1[15] = new SqlParameter("@Currency", itemDetails.Currency);
                                    parameter1[16] = new SqlParameter("@MultipleTaxClass", itemDetails.MultipleTaxClass);
                                    parameter1[17] = new SqlParameter("@DeliveryID", itemDetails.Delivery);
                                    parameter1[18] = new SqlParameter("@SAPSalesOrder", itemDetails.SAPSalesOrder);
                                    parameter1[19] = new SqlParameter("@SAPItem", itemDetails.SAPItemNo);
                                    parameter1[20] = new SqlParameter("@ItemCategory", itemDetails.ItemCategory);
                                    parameter1[21] = new SqlParameter("@Batch", itemDetails.Batch);
                                    parameter1[22] = new SqlParameter("@POPortalID", itemDetails.PortalId);

                                    parameter1[23] = new SqlParameter("@Baseprice", itemDetails.BasePrice);

                                    parameter1[24] = new SqlParameter("@Discount", itemDetails.Discount);

                                    parameter1[25] = new SqlParameter("@E1Comission", itemDetails.E1Comission);

                                    parameter1[26] = new SqlParameter("@ManufacturerDate", itemDetails.ManufactureDate);
                                    parameter1[27] = new SqlParameter("@QtyForReport", itemDetails.QtyForReport);
                                    parameter1[28] = new SqlParameter("@ValueForReport", itemDetails.ValueForReport);

                                    DBConnection.ExecuteDataSetSPDB("InsertInvoiceDetail", parameter1);
                                }

                            }
                            catch (Exception ex)
                            {
                                SaveErrorLog(userId, ex.Message, ExcelUploadType.Invoice, FileName, Convert.ToInt32(invoiceNumber));
                            }


                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SaveErrorLog(userId, "Main Catch Exception - " + ex.Message, ExcelUploadType.Invoice, FileName, Convert.ToInt32(invoiceNumber));
                throw;
            }
        }


        private List<InvoiceDetailsDto> FindInvoiceDetailsByInvoiceNumber(List<InvoiceHeaderDto> combineInvoiceList, string invoiceNo)
        {
            var list = new List<InvoiceDetailsDto>();
            try
            {
                //get invoice list by invoice no
                var invoice = combineInvoiceList.Where(hdr => hdr.InvoiceNo == invoiceNo).ToList();

                foreach (var itemHeader in invoice)
                {
                    foreach (var itemDetails in itemHeader.InvoiceDetails)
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


        public void SaveErrorLog(int userId, string errormessage, string type, string filename, int invoiceno)
        {


            string sp_name = "InsertError";

            try
            {
                SqlParameter[] parameter = new SqlParameter[5];

                parameter[0] = new SqlParameter("@userid", userId);
                parameter[1] = new SqlParameter("@errormsg", errormessage);
                parameter[2] = new SqlParameter("@type", type);
                parameter[3] = new SqlParameter("@InvoiceNo", invoiceno);
                parameter[4] = new SqlParameter("@filename", filename);
                SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception ex)
            {
                throw ex;
            }



        }

    }
}


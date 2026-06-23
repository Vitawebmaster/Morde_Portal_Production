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
    public class CustomerMasterDataAccess : ICustomerMasterDataAccess
    {
        public DataSet FillRegion()
        {

            DataSet dsDetails = new DataSet();

            //string strQuery = "proc_CEMSRevamp_FillRegion_Web";

            string strQuery = "proc_CEMSRevamp_FillState_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }


            return dsDetails;
        }


        public DataSet FillSegment1()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillSegment1_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }
          

            return dsDetails;
        }


        public DataSet FillSegment2()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillSegment2_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }

            catch
            {

            }
           

            return dsDetails;
        }


        public DataSet FillCountry()
        {

            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillCountry_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }
           

            return dsDetails;
        }


        public DataSet FillCPC()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillCPC_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }

            catch
            {

            }
            return dsDetails;
        }

        public DataSet FillCustomerType()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillCustomerType_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }

            return dsDetails;
        }


        public DataSet FillCustomerGroup()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillCustomerGroup_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }

            catch
            {

            }
           

            return dsDetails;
        }

        public DataSet FillDesignation()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillDesignation_Web";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }


        public DataSet FillIndustry()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillddlIndusty_Web";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }



        //public DataSet FillDistrict(CEMS.DTO.CustomerMasterDTO customermasterDTO)
        //{
        //    DataSet dsDetails = new DataSet();
        //    string sp_name = "proc_CEMSRevamp_FillDistrictddl_Web";
        //    SqlParameter[] parameter = new SqlParameter[1];
        //    parameter[0] = new SqlParameter("@p", customermasterDTO.p);

        //    try
        //    {
        //        dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //    return dsDetails;
        //}

        public DataSet FillDistrict(CustomerMasterDTO customermasterDTO)
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "select DistrictID ,DistrictName from DistrictMaster where StateID='" + customermasterDTO.p + "' and IsActive=1 ";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            return dsDetails;
        }


        public DataSet GetCustomerDetails(CustomerMasterDTO customermasterDTO)
        {
            //DataSet dsDetails = new DataSet();

            //string strQuery = "CEMS_FillCustomerGrid_WEB";

            //dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            //return dsDetails;

            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_FillCustomerGrid_WEB";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DealerID", customermasterDTO.DealerID);

            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name,parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;


        }
        public DataSet GetCustomerDetails2(CustomerMasterDTO customermasterDTO)
        {


            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_FillCustomerGrid_WEB2";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@userid", customermasterDTO.UserID);

            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name,parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;


        }
        public DataSet GetCustomerDetails1()
        {
            

            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_FillCustomerGrid_WEB1";
           
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;


        }
        public DataSet GetContact()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillddlContactPerson_Web";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet GetCustomerDetailsById(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_FillCustomerDetailsById_WEB";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@CustomerId", id);

            try
            {
                //dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;

        }


        public DataSet InsertCustomer(CustomerMasterDTO customermasterDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "proc_CEMSRevamp_DML_CustomerMaster_Web";

            SqlParameter[] parameter = new SqlParameter[59];

            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@DealerID", customermasterDTO.DealerID);
            parameter[2] = new SqlParameter("@CustomerName", customermasterDTO.CustomerName);
            parameter[3] = new SqlParameter("@Alias", customermasterDTO.Alias);
            parameter[4] = new SqlParameter("@Segment1", customermasterDTO.Segment1);
            parameter[5] = new SqlParameter("@Segment2", customermasterDTO.Segment2);
            parameter[6] = new SqlParameter("@CPCDetails", customermasterDTO.CPCDetails);
            parameter[7] = new SqlParameter("@CustomerType", customermasterDTO.CustomerType);
            parameter[8] = new SqlParameter("@IndustryType1", customermasterDTO.IndustryType1);
            parameter[9] = new SqlParameter("@IndustryType2", customermasterDTO.IndustryType2);
            parameter[10] = new SqlParameter("@IndustryType3", customermasterDTO.IndustryType3);
            parameter[11] = new SqlParameter("@IndustryType4", customermasterDTO.IndustryType4);
            parameter[12] = new SqlParameter("@IndustryType5", customermasterDTO.IndustryType5);
            parameter[13] = new SqlParameter("@PriceCondition", customermasterDTO.PriceCondition);
            parameter[14] = new SqlParameter("@Address1", customermasterDTO.Address1);
            parameter[15] = new SqlParameter("@Address2", customermasterDTO.Address2);
            parameter[16] = new SqlParameter("@Location", customermasterDTO.Location);
            parameter[17] = new SqlParameter("@Region", customermasterDTO.RegionID);
            parameter[18] = new SqlParameter("@Distributor", customermasterDTO.Distributor);
            parameter[19] = new SqlParameter("@SalesEmployee", customermasterDTO.SalesEmployee);
            parameter[20] = new SqlParameter("@ContactPerson", customermasterDTO.ContactPerson);
            parameter[21] = new SqlParameter("@Email", customermasterDTO.Email);
            parameter[22] = new SqlParameter("@PhoneNo", customermasterDTO.PhoneNo);
            parameter[23] = new SqlParameter("@MobileNo", customermasterDTO.MobileNo);
            parameter[24] = new SqlParameter("@LandLineNo", customermasterDTO.LandLineNo);
            parameter[25] = new SqlParameter("@KeyDecisionInfluenceLevel", customermasterDTO.KeyDecisionInfluenceLevel);
            parameter[26] = new SqlParameter("@MobileNo2", customermasterDTO.MobileNo2);
            parameter[27] = new SqlParameter("@LandLineNo2", customermasterDTO.LandLineNo2);
            parameter[28] = new SqlParameter("@KeyDecisionInflulevel", customermasterDTO.KeyDecisionInflulevel);
            parameter[29] = new SqlParameter("@EccNo", customermasterDTO.EccNo);
            parameter[30] = new SqlParameter("@ExciseRegNo", customermasterDTO.ExciseRegNo);
            parameter[31] = new SqlParameter("@Exciserange", customermasterDTO.Exciserange);
            parameter[32] = new SqlParameter("@ExciseDivision", customermasterDTO.ExciseDivision);
            parameter[33] = new SqlParameter("@ExciseCommissionrate", customermasterDTO.ExciseCommissionrate);
            parameter[34] = new SqlParameter("@ExciseIndicator", customermasterDTO.ExciseIndicator);
            parameter[35] = new SqlParameter("@CSTNumber", customermasterDTO.CSTNumber);
            parameter[36] = new SqlParameter("@VATNumberorLST", customermasterDTO.VATNumberorLST);
            parameter[37] = new SqlParameter("@PermanentAccNo", customermasterDTO.PermanentAccNo);
            parameter[38] = new SqlParameter("@PANReferenceNo", customermasterDTO.PANReferenceNo);
            parameter[39] = new SqlParameter("@Country", customermasterDTO.CountryID);
            parameter[40] = new SqlParameter("@BankKey", customermasterDTO.BankKey);
            parameter[41] = new SqlParameter("@BankAccNo", customermasterDTO.BankAccNo);
            parameter[42] = new SqlParameter("@StreetName", customermasterDTO.StreetName);
            parameter[43] = new SqlParameter("@City", customermasterDTO.City);

            parameter[44] = new SqlParameter("@BankBranch", customermasterDTO.BankBranch);
            parameter[45] = new SqlParameter("@MICR", customermasterDTO.MICR);
            parameter[46] = new SqlParameter("@IFSC", customermasterDTO.IFSC);
            parameter[47] = new SqlParameter("@BatchAndExpiryPrint", customermasterDTO.BatchAndExpiryPrint);
            parameter[48] = new SqlParameter("@ReceivingPoint", customermasterDTO.ReceivingPoint);
            parameter[49] = new SqlParameter("@UnloadingPoint", customermasterDTO.UnloadingPoint);
            parameter[50] = new SqlParameter("@DepartmentNo", customermasterDTO.DepartmentNo);
            parameter[51] = new SqlParameter("@FSSAILicense", customermasterDTO.FSSAILicense);
            parameter[52] = new SqlParameter("@ValidFrom", customermasterDTO.ValidFrom);
            parameter[53] = new SqlParameter("@ValidTo", customermasterDTO.ValidTo);
            parameter[54] = new SqlParameter("@AccountGroup", customermasterDTO.AccountGroup);
            parameter[55] = new SqlParameter("@DistrictID", customermasterDTO.DistrictID);
            parameter[56] = new SqlParameter("@DesignationID", customermasterDTO.designationID);
            parameter[57] = new SqlParameter("@DistributorName", customermasterDTO.DistributorName);
            parameter[58] = new SqlParameter("@CustomerSAPNo", customermasterDTO.CustomerSAPNo);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet SetCustomerLatLong()
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_CustomerMaster_SetLatLong";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
            }
            catch (Exception)
            {
                throw;
            }
            return dsDetails;
        }

        public int UpdateCustomer(CustomerMasterDTO customermasterDTO)
        {
            int result = 0;
            string sp_name = "proc_CEMSRevamp_DML_CustomerMaster_Web";

            SqlParameter[] parameter = new SqlParameter[60];
            parameter[0] = new SqlParameter("@Mode", "UPDATE");
            parameter[1] = new SqlParameter("@DealerID", customermasterDTO.DealerID);
            parameter[2] = new SqlParameter("@CustomerName", customermasterDTO.CustomerName);
            parameter[3] = new SqlParameter("@Alias", customermasterDTO.Alias);
            parameter[4] = new SqlParameter("@Segment1", customermasterDTO.Segment1);
            parameter[5] = new SqlParameter("@Segment2", customermasterDTO.Segment2);
            parameter[6] = new SqlParameter("@CPCDetails", customermasterDTO.CPCDetails);
            parameter[7] = new SqlParameter("@CustomerType", customermasterDTO.CustomerType);
            parameter[8] = new SqlParameter("@IndustryType1", customermasterDTO.IndustryType1);
            parameter[9] = new SqlParameter("@IndustryType2", customermasterDTO.IndustryType2);
            parameter[10] = new SqlParameter("@IndustryType3", customermasterDTO.IndustryType3);
            parameter[11] = new SqlParameter("@IndustryType4", customermasterDTO.IndustryType4);
            parameter[12] = new SqlParameter("@IndustryType5", customermasterDTO.IndustryType5);
            parameter[13] = new SqlParameter("@PriceCondition", customermasterDTO.PriceCondition);
            parameter[14] = new SqlParameter("@Address1", customermasterDTO.Address1);
            parameter[15] = new SqlParameter("@Address2", customermasterDTO.Address2);
            parameter[16] = new SqlParameter("@Location", customermasterDTO.Location);
            parameter[17] = new SqlParameter("@Region", customermasterDTO.RegionID);
            parameter[18] = new SqlParameter("@Distributor", customermasterDTO.Distributor);
            parameter[19] = new SqlParameter("@SalesEmployee", customermasterDTO.SalesEmployee);
            parameter[20] = new SqlParameter("@ContactPerson", customermasterDTO.ContactPerson);
            parameter[21] = new SqlParameter("@Email", customermasterDTO.Email);
            parameter[22] = new SqlParameter("@PhoneNo", customermasterDTO.PhoneNo);
            parameter[23] = new SqlParameter("@MobileNo", customermasterDTO.MobileNo);
            parameter[24] = new SqlParameter("@LandLineNo", customermasterDTO.LandLineNo);
            parameter[25] = new SqlParameter("@KeyDecisionInfluenceLevel", customermasterDTO.KeyDecisionInfluenceLevel);
            parameter[26] = new SqlParameter("@MobileNo2", customermasterDTO.MobileNo2);
            parameter[27] = new SqlParameter("@LandLineNo2", customermasterDTO.LandLineNo2);
            parameter[28] = new SqlParameter("@KeyDecisionInflulevel", customermasterDTO.KeyDecisionInflulevel);
            parameter[29] = new SqlParameter("@EccNo", customermasterDTO.EccNo);
            parameter[30] = new SqlParameter("@ExciseRegNo", customermasterDTO.ExciseRegNo);
            parameter[31] = new SqlParameter("@Exciserange", customermasterDTO.Exciserange);
            parameter[32] = new SqlParameter("@ExciseDivision", customermasterDTO.ExciseDivision);
            parameter[33] = new SqlParameter("@ExciseCommissionrate", customermasterDTO.ExciseCommissionrate);
            parameter[34] = new SqlParameter("@ExciseIndicator", customermasterDTO.ExciseIndicator);
            parameter[35] = new SqlParameter("@CSTNumber", customermasterDTO.CSTNumber);
            parameter[36] = new SqlParameter("@VATNumberorLST", customermasterDTO.VATNumberorLST);
            parameter[37] = new SqlParameter("@PermanentAccNo", customermasterDTO.PermanentAccNo);
            parameter[38] = new SqlParameter("@PANReferenceNo", customermasterDTO.PANReferenceNo);
            parameter[39] = new SqlParameter("@Country", customermasterDTO.CountryID);
            parameter[40] = new SqlParameter("@BankKey", customermasterDTO.BankKey);
            parameter[41] = new SqlParameter("@BankAccNo", customermasterDTO.BankAccNo);
            parameter[42] = new SqlParameter("@StreetName", customermasterDTO.StreetName);
            parameter[43] = new SqlParameter("@City", customermasterDTO.City);

            parameter[44] = new SqlParameter("@BankBranch", customermasterDTO.BankBranch);
            parameter[45] = new SqlParameter("@MICR", customermasterDTO.MICR);
            parameter[46] = new SqlParameter("@IFSC", customermasterDTO.IFSC);
            parameter[47] = new SqlParameter("@BatchAndExpiryPrint", customermasterDTO.BatchAndExpiryPrint);
            parameter[48] = new SqlParameter("@ReceivingPoint", customermasterDTO.ReceivingPoint);
            parameter[49] = new SqlParameter("@UnloadingPoint", customermasterDTO.UnloadingPoint);

            parameter[50] = new SqlParameter("@DepartmentNo", customermasterDTO.DepartmentNo);
            parameter[51] = new SqlParameter("@FSSAILicense", customermasterDTO.FSSAILicense);
            parameter[52] = new SqlParameter("@ValidFrom", customermasterDTO.ValidFrom);
            parameter[53] = new SqlParameter("@ValidTo", customermasterDTO.ValidTo);
            parameter[54] = new SqlParameter("@AccountGroup", customermasterDTO.AccountGroup);
            parameter[55] = new SqlParameter("@customerId", Convert.ToInt32(customermasterDTO.CustomerID));
            parameter[56] = new SqlParameter("@DistrictID", customermasterDTO.DistrictID);
            parameter[57] = new SqlParameter("@DesignationID", customermasterDTO.designationID);
            parameter[58] = new SqlParameter("@DistributorName", customermasterDTO.DistributorName);
            parameter[59] = new SqlParameter("@CustomerSAPNo", customermasterDTO.CustomerSAPNo);

            try
            {
                result = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }

        public int ActiDeacti(CustomerMasterDTO customermasterDTO)
        {
            int result = 0;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_CustomerMaster_Web";

            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("customerId", customermasterDTO.CustomerID);
            parameter[1] = new SqlParameter("@IsActive", customermasterDTO.Status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");

            try
            {
                RowsAffected = DBConnection.ExecuteNonQuery(sp_name, parameter);

                if (RowsAffected > 0)
                {
                    result = 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }


        public DataSet GetDealerStateID(CustomerMasterDTO customermasterDTO)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPL_DealerStateID";
            SqlParameter[] sparam = new SqlParameter[1];
            sparam[0] = new SqlParameter("@UserID", customermasterDTO.UserID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        //public void SaveInvoice(InvoiceDto invoice)
        //{
        //    try
        //    {
        //        //call sp
        //        //get all header values
        //        //call sp for header
        //        //check for inoice no is duplicate or not
        //        //return Invoice Id in both the cases
        //        foreach (var itemHeader in invoice.InvoiceInformation)
        //        {
        //            // int result = 0;
        //            // string sp_name = "InsertInvoiceHDR";

        //            SqlParameter[] parameter = new SqlParameter[12];
        //            parameter[0] = new SqlParameter("@InvoiceNo", itemHeader.InvoiceNo);
        //            parameter[1] = new SqlParameter("@InvoiceType", itemHeader.InvoiceType);
        //            parameter[2] = new SqlParameter("@InvoiceDate", itemHeader.InvoiceDate);
        //            parameter[3] = new SqlParameter("@SalesOrg", itemHeader.SOrgn);
        //            parameter[4] = new SqlParameter("@DistributionChannel", itemHeader.Dchannel.ToString());
        //            parameter[5] = new SqlParameter("@Payer", itemHeader.Payer);
        //            parameter[6] = new SqlParameter("@PONO", itemHeader.PONumber);
        //            parameter[7] = new SqlParameter("@PODate", itemHeader.PODate);
        //            parameter[8] = new SqlParameter("@CustTaxClass1", itemHeader.CustTaxClass);
        //            parameter[9] = new SqlParameter("@Cancle", itemHeader.Cancle);
        //            parameter[10] = new SqlParameter("@PostingString", itemHeader.PostingString);
        //            parameter[11] = new SqlParameter("@POPortalID", itemHeader.PortalId);
        //            DataSet ds = DBConnection.ExecuteDataSetSPDB("InsertInvoiceHDR", parameter);
        //            var invoiceHeaderId = 0;
        //            invoiceHeaderId = Convert.ToInt32(ds.Tables[0].Rows[0]["InvoiceID"].ToString());

        //            //delete existing invoice details for the Invoice Numbuer
        //            //

        //            //insert details                 
        //            foreach (var itemDetails in FindInvoiceDetailsByInvoiceNumber(invoice.InvoiceInformation, itemHeader.InvoiceNo))
        //            {
        //                SqlParameter[] parameter1 = new SqlParameter[23];
        //                parameter1[0] = new SqlParameter("@InvoiceID", invoiceHeaderId);
        //                parameter1[1] = new SqlParameter("@InvoiceNo", itemHeader.InvoiceNo);
        //                parameter1[2] = new SqlParameter("@SAPItemNo", itemDetails.SAPItemNo);
        //                parameter1[3] = new SqlParameter("@PortalPOItemNo", itemDetails.PortalItemNo);
        //                parameter1[4] = new SqlParameter("@Division", itemDetails.Division);
        //                parameter1[5] = new SqlParameter("@ItemID", "123456");
        //                parameter1[6] = new SqlParameter("@ItemDes", itemDetails.MaterialDescription);
        //                parameter1[7] = new SqlParameter("@InvoiceQty", itemDetails.InvoiceQty);
        //                parameter1[8] = new SqlParameter("@UOMID", 123);
        //                parameter1[9] = new SqlParameter("@TargetQty", itemDetails.TargetQunatity);
        //                parameter1[10] = new SqlParameter("@PriceLessDisc", itemDetails.PriceLessDiscount);
        //                parameter1[11] = new SqlParameter("@MRP", itemDetails.MRP);

        //                parameter1[12] = new SqlParameter("@CST", itemDetails.CST.ToString());
        //                parameter1[13] = new SqlParameter("@VAT", itemDetails.VAT.ToString());
        //                parameter1[14] = new SqlParameter("@NetValRs", itemDetails.NetValue.ToString());
        //                parameter1[15] = new SqlParameter("@TaxRs", itemDetails.Tax.ToString());
        //                parameter1[16] = new SqlParameter("@Currency", itemDetails.Currency);
        //                parameter1[17] = new SqlParameter("@MultipleTaxClass", itemDetails.MultipleTaxClass);
        //                parameter1[18] = new SqlParameter("@DeliveryID", itemDetails.Delivery);
        //                parameter1[19] = new SqlParameter("@SAPSalesOrder", itemDetails.SAPSalesOrder);
        //                parameter1[20] = new SqlParameter("@SAPItem", itemDetails.SAPItem);
        //                parameter1[21] = new SqlParameter("@ItemCategory", itemDetails.ItemCategory);
        //                parameter1[22] = new SqlParameter("@Batch", itemDetails.Batch);

        //                DBConnection.ExecuteDataSetSPDB("InsertInvoiceDetail", parameter1);

        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}


        //private List<InvoiceDetailsDto> FindInvoiceDetailsByInvoiceNumber(List<InvoiceHeaderDto> combineInvoiceList, string invoiceNo)
        //{
        //    var list = new List<InvoiceDetailsDto>();
        //    try
        //    {
        //        //get invoice list by invoice no
        //        var invoice = combineInvoiceList.Where(hdr => hdr.InvoiceNo == invoiceNo).ToList();

        //        foreach (var itemHeader in invoice)
        //        {
        //            foreach (var itemDetails in itemHeader.InvoiceDetails)
        //            {
        //                list.Add(itemDetails);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return list;
        //}

        public DataSet GetDistributrName(CustomerMasterDTO customermasterDTO)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPL_GetDistributorName";
            SqlParameter[] sparam = new SqlParameter[2];
            sparam[0] = new SqlParameter("@UserID", customermasterDTO.UserID);
            sparam[1] = new SqlParameter("@Operation", "GetDistributorName");
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }




    }
}

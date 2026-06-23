using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.DTO;
using CEMS.IDataAccess;
using CEMS.Utility.BusinessComponentUtility;
using CEMS.Utility.DataAccessUtility;


namespace CEMS.DataAccess
{
    public class SalesOrderBillingDataAccess : ISalesOrderBillingDataAccess
    {
        SalesOrderDTO siDTO = new SalesOrderDTO();
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());

        public int insertBillingItems(SalesOrderDTO siDTO)
        {
            int ds = 0;
            try
            {

                SqlParameter[] parameter = new SqlParameter[19];

             
                parameter[0] = new SqlParameter("@itemid", siDTO.itemid);
                parameter[1] = new SqlParameter("@BilledQty", siDTO.delQty);

                parameter[2] = new SqlParameter("@SalesOrderItemId", siDTO.SOItemID);
                parameter[3] = new SqlParameter("@UOMID", siDTO.UOMID);
                parameter[4] = new SqlParameter("@UnitPrice", siDTO.ItemNetPrice);
                parameter[5] = new SqlParameter("@BillId", siDTO.billNo);
                parameter[6] = new SqlParameter("@TotalDiscountAmt", siDTO.TotalDiscount);
               
                parameter[7] = new SqlParameter("@Operation", "insertBillItems");
                parameter[8] = new SqlParameter("@WarehouseId", siDTO.WHID);
                parameter[9] = new SqlParameter("@ManufacuteresDiscount", siDTO.ManufacturersTotalDiscount);
                parameter[10] = new SqlParameter("@DealersDiscount", siDTO.DealerDiscountAmount);
                parameter[11] = new SqlParameter("@DueDate", siDTO.DueDate);
                parameter[12] = new SqlParameter("@ItemIndexNo",siDTO.Index);

                parameter[13] = new SqlParameter("@CGST", siDTO.CGST);
                parameter[14] = new SqlParameter("@SGST", siDTO.SGST);
                parameter[15] = new SqlParameter("@IGST", siDTO.IGST);

                parameter[16] = new SqlParameter("@CGSTQtyValue", siDTO.CGSTValueQty);
                parameter[17] = new SqlParameter("@SGSTQtyValue", siDTO.SGSTValueQty);
                parameter[18] = new SqlParameter("@IGSTQtyValue", siDTO.IGSTValueQty);

                //parameter[8] = new SqlParameter("");
                ds = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(),CommandType.StoredProcedure, "proc_CEMSRevamp_DML_SOBill_Web", parameter);


            }
            catch
            {
                throw;
            }
            //throw new NotImplementedException();
            //return BillNo;
            return ds;
        }

        public DataSet GetDealerName(string uID)
        {
            DataSet ds = new DataSet();
            {
                try
                {
                    SqlCommand cmdSalesOrderID = new SqlCommand("Proc_GetDealerName", Con);
                    cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
                    cmdSalesOrderID.Parameters.AddWithValue("@UID", uID);
                    SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
                    da.Fill(ds);
                }
                catch
                {
                }
                return ds;
            }
        }

        //public DataSet getbillid(SalesOrderDTO siDTO)
        //{


        //    DataSet dsDetails = new DataSet();

        //    string strQuery = "proc_mfpl_pdf_getbillid";
        //    SqlParameter[] parameter = new SqlParameter[1];
        //    parameter[0] = new SqlParameter("@dealerid", siDTO.DealerID);
        //    dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);


        //    return dsDetails;




        //}
        public DataSet InsertSOBiilingData(SalesOrderDTO siDTO)
        {
            
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] parameter = new SqlParameter[18];

                parameter[0] = new SqlParameter("@SalesOrderNo", siDTO.soNo);
                
                parameter[1] = new SqlParameter("@SOTypeId", siDTO.SalesType);
                
                parameter[2] = new SqlParameter("@InvoiceTypeId", siDTO.taxtpye);

                parameter[3] = new SqlParameter("@TotalTax", siDTO.Taxamt);

                parameter[4] = new SqlParameter("@operation", "CreateBill");

                parameter[5] = new SqlParameter("@CreatedBy", siDTO.uID);
                
                parameter[6] = new SqlParameter("@CashSale", siDTO.CashSale);

                parameter[7] = new SqlParameter("@NetAmount", siDTO.NetPrice);

                parameter[8] = new SqlParameter("@TotalInvoiceAmount", siDTO.TotalAmt);

                parameter[9] = new SqlParameter("@CustomerID", siDTO.CustomerId);

                parameter[10] = new SqlParameter("@DealerID", siDTO.DealerID);

                parameter[11] = new SqlParameter("@RoundoffDiscount", siDTO.RoundoffDiscount);

                if(siDTO.CashSale== false)
                { 
                parameter[12] = new SqlParameter("@DocumentType", "201");
                }

                else
                { 
                    parameter[12] = new SqlParameter("@DocumentType", "205");
                }
                parameter[13] = new SqlParameter("@BillingDate", siDTO.BillingDate);
                parameter[14] = new SqlParameter("@DueDate", siDTO.DueDate);////----- Paresh Code
                parameter[15] = new SqlParameter("@TotalCGSTValue", siDTO.TotalCGSTValue);
                parameter[16] = new SqlParameter("@TotalSGSTValue", siDTO.TotalSGSTValue);
                parameter[17] = new SqlParameter("@TotalIGSTValue", siDTO.TotalIGSTValue);

                ds = DBConnection.ExecuteDataSetSPDB("proc_cemsrevamp_dml_sobill_web", parameter);
                

            }
            catch
            {
                throw;
            } //throw new NotImplementedException();
            return ds;
        }

        public DataSet GetData(SalesOrderDTO siDTO)
        {
            DataSet ds = new DataSet();
            //{
            //    try
            //    {
            //        SqlCommand cmdSalesOrderID = new SqlCommand("Proc_CEMSRevamp_getTaxgDetails", Con);
            //        cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
            //        cmdSalesOrderID.Parameters.AddWithValue("@salesOrderNo", siDTO.SOBilling);
            //        cmdSalesOrderID.Parameters.AddWithValue("@ItemId", siDTO.itemid);
            //        //cmdSalesOrderID.Parameters.AddWithValue("@Operation", "Show_SalesOrderNo");
            //        ds = new DataSet();
            //        SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
            //        da.Fill(ds);
            //    }
            //    catch
            //    {
            //    }
                return ds;
           // }

        }


        public DataSet getSOBillingDetails(SalesOrderDTO siDTO)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlCommand cmdSalesOrderID = new SqlCommand("Proc_CEMSRevamp_SOBillCreation_Web", Con);
                cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
                cmdSalesOrderID.Parameters.AddWithValue("@SalesOrderId", siDTO.SOBilling);
                cmdSalesOrderID.Parameters.AddWithValue("@DealerId", siDTO.DealerID);

                //cmdSalesOrderID.Parameters.AddWithValue("@Operation", "Show_SalesOrderNo");

                SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
                da.Fill(ds);

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                Con.Close();
            }
            return ds;
           
        }

        public DataSet GetWareHouseForBilling(String DealerId)
        {
            DataSet ds = new DataSet();
            {
                try
                {
                    SqlCommand cmdSalesOrderID = new SqlCommand("Proc_Revamp_GetWareHouseForDealer", Con);
                    cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
                    cmdSalesOrderID.Parameters.AddWithValue("@DealerId", DealerId);
                    
                    //cmdSalesOrderID.Parameters.AddWithValue("@Operation", "Show_SalesOrderNo");
                    ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
                    da.Fill(ds);
                }
                catch
                {
                }
                return ds;
            }

        }

        public int InsertClaimsData(SalesOrderDTO siDTO)//siDTO.soNo,siDTO.TotalAmt, siDTO.CustomerId,siDTO.billNo,siDTO.itemid,siDTO.SOItemID, siDTO.ManufacturersTotalDiscount,siDTO.MFPLDiscId
        {
            int result = 0;
            try
            {

                SqlParameter[] parameter = new SqlParameter[12];


                parameter[0] = new SqlParameter("@SalesOrderNo", siDTO.SalesOrdrNo);
                parameter[1] = new SqlParameter("@InvoiceAmount", siDTO.TotalAmt);

                parameter[2] = new SqlParameter("@CustomerId", siDTO.CustomerId);
                parameter[3] = new SqlParameter("@BillId1", siDTO.BillNumber);
                parameter[4] = new SqlParameter("@itemid", siDTO.itemid);
                parameter[5] = new SqlParameter("@Operation", "InsertClaims");
                parameter[6] = new SqlParameter("@ManufacturersTotalDiscount", siDTO.ManufacturersTotalDiscount);

                parameter[7] = new SqlParameter("@MFPLDiscId", siDTO.MFPLDiscId);
                parameter[8] = new SqlParameter("@WarehouseId", siDTO.WHID);
                parameter[9] = new SqlParameter("@ClaimsType", "2");
                parameter[10] = new SqlParameter("@DealerId", siDTO.DealerID);
                parameter[11] = new SqlParameter("@DocumentType", "400");




                //parameter[8] = new SqlParameter("");
                result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSRevamp_DML_SOBill_Web", parameter);


            }
            catch
            {
                throw;
            }
            //throw new NotImplementedException();
            //return BillNo;
            return result;
        }

        public decimal GetItemStockForWareHouse(string ItemID, string WarehouseId, string dealerId)
        {
            decimal StockQty = 0;
            DataSet ds = new DataSet();
            String CommandString = "PROC_MFPL_GetStockItemesForBilling";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@ItemId", ItemID);
            param[1] = new SqlParameter("@WarehouseId", WarehouseId);
            param[2] = new SqlParameter("@dealerId", dealerId);
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, param);
            if (Common.IsValidDataSet(ds))
            {
                if (ds.Tables[0].Rows[0]["Stock"].ToString() != "")
                {
                    StockQty = Convert.ToDecimal(ds.Tables[0].Rows[0]["Stock"].ToString());
                }
                else
                {
                    StockQty = 0;
                }
            }
            return StockQty;
         //   throw new NotImplementedException();
        }

        public bool GetClaimEligibility(SalesOrderDTO salesOrderDTO)
        {
            bool chkResult = false;
            DataSet ds = new DataSet();
            string CommandString = "Proc_MFPL_CheckClaimEligibility";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@MFPLDiscId", salesOrderDTO.MFPLDiscId);
            param[1] = new SqlParameter("@BillDate", DateTime.Now);
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString,param);
            if (ds.Tables[0].Rows.Count>0)
            {
                chkResult = true;
            }
            return chkResult;
        }

        public decimal GetBillingLimt(string dealerId)
        {
            decimal BillingLimit = 0;
            DataSet ds = new DataSet();
            String CommandString = "PROC_MFPL_GetBillingLimitForDealer";
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@dealerId", dealerId);
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, param);
            if (Common.IsValidDataSet(ds))
            {
                if (ds.Tables[0].Rows[0]["CashLimit"].ToString() != "")
                {
                    BillingLimit = Convert.ToDecimal(ds.Tables[0].Rows[0]["CashLimit"].ToString());
                }
                else
                {
                    BillingLimit = 0;
                }
            }
            return BillingLimit;
        }

        public bool InsFilePath(string fileNamePath)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "PROC_MFPL_InsertFileNamePath";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@FileNamePath", fileNamePath);
            parameter[1] = new SqlParameter("@Operation", "InsertFileNamePath");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }
    }
}

using CEMS.DTO;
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
    public class DiscountRequestDataAccess
    {
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        public DataSet FillDiscountType()
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@operation", "DropDown");
            string strQuery = "proc_mfpl_DiscountRequest";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);
            }
            catch
            {

            }

            return dsDetails;
        }

        public DataSet PutDiscountRequest(DiscountRequestDTO DRDTO)
        {
            DataSet ds = new DataSet();

            string sp_name = "proc_mfpl_DiscountRequest";
            SqlParameter[] parameter = new SqlParameter[11];


            parameter[0] = new SqlParameter("@CustomerId", DRDTO.CustomerId);
            parameter[1] = new SqlParameter("@DiscountName", DRDTO.DiscountName);
            parameter[2] = new SqlParameter("@DiscountType", DRDTO.DiscountType);
            parameter[3] = new SqlParameter("@DiscountValue", DRDTO.DiscountValue);
            parameter[4] = new SqlParameter("@FromDate", DRDTO.FromDate);
            parameter[5] = new SqlParameter("@ToDate", DRDTO.ToDate);
            parameter[6] = new SqlParameter("@CreatedBy", DRDTO.CreatedBy);
            parameter[7] = new SqlParameter("@ItemId", DRDTO.ItemId);
            parameter[8] = new SqlParameter("@Comment", DRDTO.Comment);
            parameter[9] = new SqlParameter("@operation", "Insert");
            parameter[10] = new SqlParameter("@dealerid", DRDTO.Dealerid);


            //parameter[11] = new SqlParameter("@DealerName", DRDTO.DealerName);
            //parameter[12] = new SqlParameter("@Price", DRDTO.Price);
            //parameter[13] = new SqlParameter("@Vat", DRDTO.Vat);
            //parameter[14] = new SqlParameter("@Volume", DRDTO.Volume);
            //parameter[15] = new SqlParameter("@EstimateQuantity", DRDTO.EstimateQuantity);
            //parameter[16] = new SqlParameter("@UserID", DRDTO.UserID);
            //parameter[17] = new SqlParameter("@CustomerID", DRDTO.customerid);
            //parameter[18] = new SqlParameter("@DistributorID", DRDTO.DealerID);
            //parameter[19] = new SqlParameter("@ProductName", DRDTO.ProductName);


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

        public DataSet CompleteDiscountRequest_secondary(int dRID)
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_mfpl_discountRequest_MFPLDiscount";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@id", dRID);
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);
            }

            catch
            {

            }
            return dsDetails;
        }

        public DataSet FillDropdown()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_DropBoxDiscount";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet FillDealersCustomerDropdown(DiscountRequestDTO dRDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_GetDealersCustomer";
            SqlParameter[] param = new SqlParameter[1];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@DealersID", dRDTO.DealersID);
            //param[1] = new SqlParameter("@Operation", "CheckRecord");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetGridCompa(string CustomerID,string ItemID)
        {
            DataSet ds = new DataSet();
            string strQuery = "CEMS_FillGetGridConsumption_WEB";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@CustomerID", CustomerID);
            param[1] = new SqlParameter("@ProductName", ItemID);
            param[2] = new SqlParameter("@operation", "Grid");

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

      

        public int RejectRequest(DiscountRequestDTO dRDTO , string id)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_DiscountRequest_approval";
            SqlParameter[] parameter = new SqlParameter[4];


            parameter[0] = new SqlParameter("@Status", dRDTO.Status);
            parameter[1] = new SqlParameter("@ApprovedBy", dRDTO.ApprovedBy);
            parameter[2] = new SqlParameter("@operation", "Reject");
            parameter[3] = new SqlParameter("@id", id);

            try
            {
                ds = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet FillGrid(DiscountRequestDTO DRDTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_DiscountRequest";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@dealerid", DRDTO.Dealerid);
                sp_para[1] = new SqlParameter("@operation", "FillGrid");

                try
                {
                    ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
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

         ///////////// approval //////////////////////////////////
   
        public DataSet FillApprovalGrid()
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_DiscountRequest_approval";
                SqlParameter[] sp_para = new SqlParameter[1];
               
                sp_para[0] = new SqlParameter("@operation", "approvalGrid");

                try
                {
                    ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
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

        public DataSet GetWareHouseForBilling(string DealerId)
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

        public DataSet GetViewGrid(string ddlDealersCustomer, string ItemID, string FromDate,string ToDate,string SDate,string EDate)
        {
            DataSet dsDetails = new DataSet();
            string strQuery = "CEMS_FillGetViewDealerDiscount_WEB";
            SqlParameter[] sp = new SqlParameter[6];
            sp[0] = new SqlParameter("@CustomerID ", ddlDealersCustomer);
            sp[1] = new SqlParameter("@ModelID", ItemID);
            sp[2] = new SqlParameter("@fromDate", FromDate);
            sp[3] = new SqlParameter("@ToDate", ToDate);
            sp[4] = new SqlParameter("@SDate", SDate);
            sp[5] = new SqlParameter("@EDate", EDate);
            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery,sp);

            return dsDetails;
        }

        public DataSet FillMonthlyConsumption(DiscountRequestDTO dRDTO)
        {
            DataSet ds = new DataSet();

            string sp_name = "competetors data";
            SqlParameter[] parameter = new SqlParameter[9];


            parameter[0] = new SqlParameter("@DealerName", dRDTO.DealerName);
            parameter[1] = new SqlParameter("@Price", dRDTO.Price);
            parameter[2] = new SqlParameter("@Vat", dRDTO.Vat);
            parameter[3] = new SqlParameter("@Volume", dRDTO.Volume);
            parameter[4] = new SqlParameter("@EstimateQuantity", dRDTO.EstimateQuantity);
            parameter[5] = new SqlParameter("@UserID", dRDTO.UserID);
            parameter[6] = new SqlParameter("@CustomerID", dRDTO.customerid);
            parameter[7] = new SqlParameter("@DistributorID", dRDTO.DealerID);
            parameter[8] = new SqlParameter("@ProductName", dRDTO.ProductName);

           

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

        public DataSet GetDealerid(DiscountRequestDTO dRDTO)
        {

            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_GetDealerid_CRM";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@customerid", dRDTO.customerid);

                try
                {
                    ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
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

        public DataSet GetFillGrid()
        {
            DataSet ds = new DataSet();
            string CommandString = "competetors data";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet CheckData(DiscountRequestDTO dRDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckDiscountMatrixMasterData";
            SqlParameter[] param = new SqlParameter[11];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@ItemID", dRDTO.ItemID);
            param[1] = new SqlParameter("@ProperStartDate", dRDTO.ProperStartDate);
            param[2] = new SqlParameter("@ProperEndDate", dRDTO.ProperEndDate);
            param[3] = new SqlParameter("@DiscountBy", dRDTO.DiscountBy);
            param[4] = new SqlParameter("@DiscountCategory", dRDTO.DiscountCategory);//discountmatrixmasterdto.DiscountCategory
            param[5] = new SqlParameter("@Operation", "CheckRecord");
            param[6] = new SqlParameter("@DealerID", dRDTO.DealersID);
            param[7] = new SqlParameter("@CustomerID", dRDTO.CustomerName);
            param[8] = new SqlParameter("@Segment1", dRDTO.Segment1);
            param[9] = new SqlParameter("@Segment2", dRDTO.Segment2);
            param[10] = new SqlParameter("@CPCCustomerGroup", dRDTO.CPCGroup);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet CheckExistingEndDate(DiscountRequestDTO dRDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckCheckExistingEndDateData";
            SqlParameter[] param = new SqlParameter[9];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@ItemID", dRDTO.ItemID);
            param[1] = new SqlParameter("@DiscountCategory", dRDTO.DiscountCategory);
            param[2] = new SqlParameter("@Operation", "CheckRecord");
            param[3] = new SqlParameter("@DealerID", dRDTO.DealersID);
            param[4] = new SqlParameter("@CustomerID", dRDTO.CustomerName);
            param[5] = new SqlParameter("@Segment1", dRDTO.Segment1);
            param[6] = new SqlParameter("@Segment2", dRDTO.Segment2);
            param[7] = new SqlParameter("@CPCCustomerGroup", dRDTO.CPCGroup);
            param[8] = new SqlParameter("@DiscountBy", dRDTO.DiscountBy);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet InsertDiscount(DiscountRequestDTO dRDTO)
        {
            DataSet ds1 = new DataSet();
            int result = 0;
            //int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertDiscountMatrixMaster";
            SqlParameter[] parameter = new SqlParameter[18];

            parameter[0] = new SqlParameter("@DiscountBy", dRDTO.DiscountBy);
            parameter[1] = new SqlParameter("@DiscountCategory", dRDTO.DiscountCategory);
            parameter[2] = new SqlParameter("@ItemID", dRDTO.ItemID);
            parameter[3] = new SqlParameter("@ProductDescription", dRDTO.ProductDescription);
            parameter[4] = new SqlParameter("@DiscountType", dRDTO.DiscountType);
            parameter[5] = new SqlParameter("@DiscountValue", dRDTO.DiscountValue);
            parameter[6] = new SqlParameter("@AssignTo", dRDTO.AssignTo);
            parameter[7] = new SqlParameter("@CustomerName", dRDTO.CustomerName);
            parameter[8] = new SqlParameter("@Segment1", dRDTO.Segment1);
            parameter[9] = new SqlParameter("@Segment2", dRDTO.Segment2);
            parameter[10] = new SqlParameter("@CPCCustomerGroup", dRDTO.CPCGroup);
            parameter[11] = new SqlParameter("@ClaimGeneration", dRDTO.ClaimGeneration);
            parameter[12] = new SqlParameter("@Startdate", dRDTO.Startdate);
            parameter[13] = new SqlParameter("@EndDate", dRDTO.EndDate);
            parameter[14] = new SqlParameter("@DiscountName", dRDTO.DiscountName);
            parameter[15] = new SqlParameter("@DealersCustomerID", dRDTO.DealersCustomerID);
            parameter[16] = new SqlParameter("@Mode", "Insert");
            parameter[17] = new SqlParameter("@DealerID", dRDTO.DealersID);


            try
            {
                ds1 = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return ds1;
            //try
            //{
            //    RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            //}
            //catch (Exception)
            //{
            //    throw;
            //}
            //if (RowsAffected > 0)
            //{
            //    result = true;
            //}
            //return result;
        }

        public int UpdateDetails(DiscountRequestDTO dRDTO)
        {
            int result = 0;

            DataSet ds = new DataSet();
            //int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertDiscountMatrixMaster";

            SqlParameter[] parameter = new SqlParameter[17];
            parameter[0] = new SqlParameter("@DiscountID", dRDTO.DiscountID);
            parameter[1] = new SqlParameter("@DiscountBy", dRDTO.DiscountBy);
            parameter[2] = new SqlParameter("@DiscountCategory", dRDTO.DiscountCategory);
            parameter[3] = new SqlParameter("@ItemID", dRDTO.ProductCode);
            parameter[4] = new SqlParameter("@ProductDescription", dRDTO.ProductDescription);
            parameter[5] = new SqlParameter("@DiscountType", dRDTO.DiscountType);
            parameter[6] = new SqlParameter("@DiscountValue", dRDTO.DiscountValue);
            parameter[7] = new SqlParameter("@AssignTo", dRDTO.AssignTo);
            parameter[8] = new SqlParameter("@CustomerName", dRDTO.CustomerName);
            parameter[9] = new SqlParameter("@Segment1", dRDTO.Segment1);
            parameter[10] = new SqlParameter("@Segment2", dRDTO.Segment2);
            parameter[11] = new SqlParameter("@CPCCustomerGroup", dRDTO.CPCGroup);
            parameter[12] = new SqlParameter("@ClaimGeneration", dRDTO.ClaimGeneration);
            parameter[13] = new SqlParameter("@Startdate", dRDTO.Startdate);
            parameter[14] = new SqlParameter("@EndDate", dRDTO.EndDate);
            parameter[15] = new SqlParameter("@DiscountName", dRDTO.DiscountName);
            //parameter[16] = new SqlParameter("@DiscountID", discountmatrixmasterdto.DiscountID);
            parameter[16] = new SqlParameter("@Mode", "Update");
            try
            {
                result = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
            //try
            //{
            //    RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            //}
            //catch (Exception)
            //{
            //    throw;
            //}
            //if (RowsAffected > 0)
            //{
            //    result = true;
            //}
            //return result;
        }
    }
}



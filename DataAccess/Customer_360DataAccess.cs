using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DataAccess
{
   public class Customer_360DataAccess
    {
        public DataSet FillCustomerPurchaseGrid(Customer_360DTO c360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "PROC_MFPL_Top5PurchaseBycustomer_Customer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@customerId", c360DTO.customerid);
                sp_para[1] = new SqlParameter("@userid", c360DTO.userid);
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

        public DataSet FillOutstanding(Customer_360DTO c360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "PROC_MFPL_GetTop5Outstandings_Customer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@customerId", c360DTO.customerid);
                sp_para[1] = new SqlParameter("@userid", c360DTO.userid);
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

        public DataSet FillCurrentBalance(Customer_360DTO c360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_getCurrentBalance_Customer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@customerId", c360DTO.customerid);
                sp_para[1] = new SqlParameter("@userid", c360DTO.userid);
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

        public DataSet FillAvgPaymentDate(Customer_360DTO c360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "pROC_MFPL_GetAvgDays_Customer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@customerId", c360DTO.customerid);
                sp_para[1] = new SqlParameter("@userid", c360DTO.userid);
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

        public DataSet FillHistoricalPOTrends(Customer_360DTO c360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "PROC_MFPL_HistoricalPurchaseTrends_customer360";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@customerId", c360DTO.customerid);
            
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

        public DataSet FillProductspo(Customer_360DTO c360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_GetProductsPurchase_ForCustomer360";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@customerId", c360DTO.customerid);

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

        public DataSet FillProductspo1(Customer_360DTO c360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_GetProductsPurchase1_ForCustomer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@customerId", c360DTO.customerid);
                sp_para[1] = new SqlParameter("@userid", c360DTO.userid);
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


        public DataSet FillHistoricalPOTrends1(Customer_360DTO c360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "PROC_MFPL_HistoricalPurchaseTrends1_customer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@customerId", c360DTO.customerid);
                sp_para[1] = new SqlParameter("@userid", c360DTO.userid);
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

        public DataSet FillConsumptionGrid(Customer_360DTO c360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_GetMonthlyConsumption_customer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@customerId", c360DTO.customerid);
                sp_para[1] = new SqlParameter("@userid", c360DTO.userid);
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

        public DataSet FillConsumptionRatioGrid(Customer_360DTO c360DTO)

        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_ConsumptionRatio_Customer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@customerId", c360DTO.customerid);
                sp_para[1] = new SqlParameter("@userid", c360DTO.userid);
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

        public DataSet FillOpenConcernsGrid(Customer_360DTO c360DTO)

        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_OpenConcerns_customer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@customerId", c360DTO.customerid);
                sp_para[1] = new SqlParameter("@userid", c360DTO.userid);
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

        public DataSet FillCustomerDetails(Customer_360DTO c360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_GetCustomerDetails_Customer360";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@customerid", c360DTO.customerid);
               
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
    }
}

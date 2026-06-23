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
   public class Dealer_360DataAccess
    {
        public DataSet FillDealerName(Dealer_360DTO D360DTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_GetDealerName_Dealer360";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@userid", D360DTO.UserId);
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

        public DataSet FillDealerPurchaseGrid(Dealer_360DTO d360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_Top5PurchaseByDealer_Dealer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@dealerid", d360DTO.DealerId);
                sp_para[1] = new SqlParameter("@userid", d360DTO.UserId);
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

        public DataSet FillpoPruductGrid(Dealer_360DTO d360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_GetProductsPurchase1_ForDealer360";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@dealerid", d360DTO.DealerId);
          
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


        public DataSet FillOutstandingsGrid(Dealer_360DTO d360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_GetTop5Outstandings_Dealer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@dealerid", d360DTO.DealerId);
                sp_para[1] = new SqlParameter("@userid", d360DTO.UserId);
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


        public DataSet FillConsumptionGrid(Dealer_360DTO d360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_MonthlyConsumption_dealer360";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@dealerid", d360DTO.DealerId);
             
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

        public DataSet FillConcernGrid(Dealer_360DTO d360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_OpenConcern_Dealer360";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@dealerid", d360DTO.DealerId);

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

        public DataSet FillRatioGrid(Dealer_360DTO d360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_ConsumptionRatio_dealer360";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@dealerid", d360DTO.DealerId);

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

        public DataSet FillCurrentBalance(Dealer_360DTO d360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_getCurrentBalance_Dealer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@dealerid", d360DTO.DealerId);
                sp_para[1] = new SqlParameter("@userid", d360DTO.UserId);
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

        public DataSet FillAvgPaymentDate(Dealer_360DTO d360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "pROC_MFPL_GetAvgDays_dealer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@dealerid", d360DTO.DealerId);
                sp_para[1] = new SqlParameter("@userid", d360DTO.UserId);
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

        public DataSet FillHistoricalPOTrends(Dealer_360DTO d360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "PROC_MFPL_HistoricalPurchaseTrends_Dealer360";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@dealerid", d360DTO.DealerId);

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

        public DataSet FillHistoricalPOTrends1(Dealer_360DTO d360DTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "PROC_MFPL_HistoricalPurchaseTrends1_Dealer360";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@dealerid", d360DTO.DealerId);
                sp_para[1] = new SqlParameter("@userid", d360DTO.UserId);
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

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
using System.Web.UI.WebControls;

namespace CEMS.DataAccess
{
    public class LandingPageDataAccess
    {
        public DataSet FillTrendinGrid(int DealerID)
        {
            if (DealerID == 1 )
            {
                DataSet ds = new DataSet();
                string CommandString = "proc_MFPL_DML_MFPLDashboard_Web";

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
            else
            {

                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_DML_Dashboard_Web";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@DealerID", DealerID);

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
        }

        public DataSet FillSaleinGrid(int DealerID)
        {
            if (DealerID == 1)
            {
                DataSet ds = new DataSet();
                string CommandString = "proc_MFPL_DML_MFPLSale_Web";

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
            else
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_DML_Sale_Web";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@DealerID", DealerID);
                sp_para[1] = new SqlParameter("@Operation", "Sale");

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
        }

        public static DataSet GetMonthLineChartDesignation(int UID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_DashBoardGetMonthsLineChart_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@UID", UID);
            sp_para[1] = new SqlParameter("@Operation", "GetMonths");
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

        public static DataSet GetMonthLineChart(int DealerID)
        {
            //DataSet ds = new DataSet();
            //string strQuery = "proc_MFPL_DML_DashBoardGetMonthsLineChart_Web";
            //SqlParameter[] sp_para = new SqlParameter[2];
            //sp_para[0] = new SqlParameter("@UID", UID);
            //sp_para[1] = new SqlParameter("@Operation", "GetMonths");
            //try
            //{
            //    ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            //}
            //catch (Exception)
            //{
            //    throw;
            //}
            //return ds;

            if (DealerID == 1)
            {
                DataSet ds = new DataSet();
                string CommandString = "proc_MFPL_DML_MFPLDashBoardGetMonthsLineChart_Web";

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
            else
            {

                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_DML_DealerDashBoardGetMonthsLineChart_Web";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@DealerID", DealerID);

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
        }

        public DataSet FillDataInCouponsDesignation(int UID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_DashBoardCouponsDesignation_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@UID", UID);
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

        public DataSet FillPurchaseDesignationinGrid(int UID)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_DML_PurchaseDesignation_Web";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@UID", UID);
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

        public DataSet FillSaleDesignationinGrid(int UID)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_DML_SaleDesignation_Web";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@UID", UID);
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

        public DataSet FillTrendDesignationinGrid(int UID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_DesignationDashboard_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@UID", UID);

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

        public DataSet FillDataInCoupons(int DealerID)
        {
            if (DealerID == 1)
            {
                DataSet ds = new DataSet();
                string CommandString = "proc_MFPL_DML_MFPLDashBoardCoupons_Web";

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
            else
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_DML_DashBoardCoupons_Web";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@DealerID", DealerID);
                sp_para[1] = new SqlParameter("@Operation", "Coupon");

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
        }

        public DataSet FillPurchaseinGrid(int DealerID)
        {
            if (DealerID == 1)
            {
                DataSet ds = new DataSet();
                string CommandString = "proc_MFPL_DML_MFPLPurchase_Web";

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
            else
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_DML_Purchase_Web";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@DealerID", DealerID);
                sp_para[1] = new SqlParameter("@Operation", "Purchase");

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
        }

        public DataSet FillFav_Grid(string uId)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_showFavInDashboard_dashboard";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@userid", uId);
            sp_para[1] = new SqlParameter("@operation", "BindGrid");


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

        public DataSet FillFav_Grid1(int id)
        {

            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_showFavInDashboard_dashboard";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@Id", id);
            sp_para[1] = new SqlParameter("@operation", "BindColor");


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
    }
}


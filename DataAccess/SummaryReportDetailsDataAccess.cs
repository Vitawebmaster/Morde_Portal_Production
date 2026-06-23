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
   public class SummaryReportDetailsDataAccess
    {
        public DataSet AllDropdown(SummaryReportDTO smdto)
        {

            DataSet ds1 = new DataSet();
            string strQuery = "proc_mfpl_alldropdown ";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@userid", smdto.userid);

            try
            {
                ds1 = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds1;
        }

        public DataSet Productdivision()

        {
            DataSet ds1 = new DataSet();
            string strQuery = "proc_mfpl_prodDivision";
            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }


        public DataSet DropdownForCHS()

        {
            DataSet ds1 = new DataSet();
            string strQuery = "Proc_MFPL_ReportsDropdownForCHS";
            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }


        public DataSet FillCity(string StateRegionCode, string userid)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_citycode";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@RegionCode", StateRegionCode);
            param[1] = new SqlParameter("@userid", userid);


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

        public DataSet FillDesignation(SummaryReportDTO smdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_designation_allreports";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@designationid", smdto.desinationId);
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

        public DataSet FillDDEmployee(string DesignationID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_AllReport";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@DesignationID", DesignationID);
            sp_para[1] = new SqlParameter("@Operation", "Employee");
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

        public DataSet FillDDUser(string UserID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_AllReportusername";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@ManagerID", UserID);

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

        public DataSet IteMDiscription(SummaryReportDTO srdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_itemDescription_division";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Division", srdto.division);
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

        public DataSet AllstateRegion(SummaryReportDTO smdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_bindstateRegion";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@zoneid", smdto.zoneid);
            sp_para[1] = new SqlParameter("@userid", smdto.userid);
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

        public DataSet distrubutor(SummaryReportDTO smdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFpl_Dealer_StockReport";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@DealerCity", smdto.DealerCity);
            sp_para[1] = new SqlParameter("@userid", smdto.userid);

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

        public DataSet GetItemByDealer(SummaryReportDTO smdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_changeItembyDealer";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@DealerID", smdto.dealerid);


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

        /// ///////////////////////////////////////////////////// summary report for dealers BEGIN //////////////////////////////////////////////////////////////


        public DataSet GET_ItemDiscription(SummaryReportDTO smdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_product_StockReport";
            SqlParameter[] sp_para = new SqlParameter[1];

            sp_para[0] = new SqlParameter("@DealerId", smdto.dealerid);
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

        public DataSet IteMDiscription1(SummaryReportDTO smdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_product_by_division";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@Division", smdto.division);
            sp_para[1] = new SqlParameter("@DealerId", smdto.dealerid);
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
        /// ///////////////////////////////////////////////////// summary report for dealers ENDS //////////////////////////////////////////////////////////////
        /// 
        public static DataSet DropdownForCHS1()

        {
            DataSet ds1 = new DataSet();
            string strQuery = "Proc_MFPL_ReportsDropdownForCHS";
            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }
    }
}

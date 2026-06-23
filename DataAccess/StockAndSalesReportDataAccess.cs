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
   public class StockAndSalesReportDataAccess
    {
        public DataSet FillDesignation(StockAndSalesReportDTO stockAndSalesReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_designation_allreports";//proc_MFPL_DML_AllReport
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@designationid", stockAndSalesReportDTO.desinationId);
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

        public DataSet IteMDiscription(StockAndSalesReportDTO stockAndSalesReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_itemDescription_division";//proc_MFPL_DML_AllReport
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Division", stockAndSalesReportDTO.division);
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
        public DataSet AllstateRegion(StockAndSalesReportDTO stockAndSalesReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_bindstateRegion";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@zoneid", stockAndSalesReportDTO.zoneid);
            sp_para[1] = new SqlParameter("@userid", stockAndSalesReportDTO.userid);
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
        public DataSet AllDropdown(StockAndSalesReportDTO stockAndSalesReportDTO)
        {

            DataSet ds1 = new DataSet();
            string strQuery = "proc_mfpl_alldropdown ";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@userid", stockAndSalesReportDTO.userid);
           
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

        public DataSet AllDropdown_Bydealer(StockAndSalesReportDTO stockAndSalesReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPl_ALLDropDown_ByState";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@StateID", stockAndSalesReportDTO.StateID);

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

        public DataSet distrubutor(StockAndSalesReportDTO stockAndSalesReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFpl_Dealer_StockReport";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@DealerCity", stockAndSalesReportDTO.DealerCity);
            sp_para[1] = new SqlParameter("@userid", stockAndSalesReportDTO.userid);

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

        public DataSet ASM(StockAndSalesReportDTO stockAndSalesReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFpl_ASM_StockReport";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@dealerid", stockAndSalesReportDTO.dealerid);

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

        public DataSet SE_SSE(StockAndSalesReportDTO stockAndSalesReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFpl_SE_SSe_StockReport";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@ManagerID", stockAndSalesReportDTO.userid);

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
        public DataSet State()

        {
            DataSet ds1 = new DataSet();
            string strQuery = "select '0' as Region_Code, 'Select' as State from StateMaster union select Region_Code,State from StateMaster where  IsActive=1 and Region_Code !=99"; //// order by Region_Code ace";
            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }
        public DataSet SE_SSE_Dealer(StockAndSalesReportDTO stockAndSalesReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFpl_SE_SSeOfDealer_StockReport_";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@DealerID", stockAndSalesReportDTO.dealerid);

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

        public DataSet FillCity(string StateRegionCode , string userid)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_citycode";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@RegionCode", StateRegionCode);
            param[1] = new SqlParameter("@userid",userid);
          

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
        public DataSet ProductCategory()

        {
            DataSet ds1 = new DataSet();
            string strQuery = "proc_mfpl_productgroup";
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


    }
}

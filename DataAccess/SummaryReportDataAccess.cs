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
using System.Web;

namespace CEMS.DataAccess
{
    public class SummaryReportDataAccess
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
            string strQuery = "select ID,Description from Division";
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

        public DataSet FillProductDescription(string ProductCategoryID)
        {
            DataSet ds = new DataSet();
            string Whertext = "";
            if (!string.IsNullOrEmpty(ProductCategoryID))
            {
                Whertext = "  and ProductCategory in (" + ProductCategoryID + ")";
            }

            string strQuery = "select ItemID,Description as ItemNo from ItemMaster where IsActive=1 and 1=1 " + Whertext;

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet FillProductDescriptionfordealers(string Productdivision, string dealerid)
        {
            DataSet ds = new DataSet();
            string Whertext = "";
            if (!string.IsNullOrEmpty(Productdivision))
            {
                Whertext += "  and Division in (" + Productdivision + ")";
            }

            Whertext += " and dpa.dealerid=" + dealerid + "";
            string strQuery = @"select ItemMaster.ItemID,Description from ItemMaster
                                LEFT JOIN DealerProductAllocation dpa ON ItemMaster.ItemID = dpa.ItemID where 1=1 " + Whertext;

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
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
            string strQuery = "select ID,ProductCategory from ProductCategoryMaster";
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

        public DataSet FillRegion()
        {
            DataSet ds = new DataSet();
            string strQuery = "select RegionID,regionname from regionmaster";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


        public DataSet FillState(string RegionID)
        {
            DataSet ds = new DataSet();
            string Whertext = "";
            string uid = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string did = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["designation"];
            if (did == "5" || did == "9" || did == "14" || did == "2" || did == "7")
            {
                Whertext += "  and (SE_OR_SSE=" + uid + " or ASM=" + uid + " or RSM = " + uid + " or ZSM=" + uid + " )";
            }
            if (!string.IsNullOrEmpty(RegionID))
            {
                Whertext = "  and RegionStateMaster.ZoneID in (" + RegionID + ")";
            }
            string strQuery = @"select distinct Region_Code, state from statemaster
                                left join RegionStateMaster on RegionStateMaster.StateID = StateMaster.Region_Code
                                left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.ZoneID
                                left join  DealerMaster on DealerMaster.RegionStateID = StateMaster.StateID
                                where 1=1 " + Whertext;
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet FillLocation(string state)
        {
            DataSet ds = new DataSet();
            string strQuery = "select citycode, name from CityMaster";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet FillCity(string StateRegionCode)
        {
            string Whertext = "";
            string uid = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string did = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["designation"];
            if (did=="5" || did== "9" || did=="14" || did== "2" || did=="7")
            {
                Whertext += "  and (SE_OR_SSE=" + uid + " or ASM=" + uid + " or RSM = " + uid + " or ZSM=" + uid + " )";
            }
            if (!string.IsNullOrEmpty(StateRegionCode))
            {
                Whertext += "  and RegionCode in (" + StateRegionCode + ")";
            }
            DataSet ds = new DataSet();
            string strQuery = @"select CityCode,Name from CityMaster 
                                left join  DealerMaster on DealerMaster.DealerCity = CityMaster.CityCode and DealerMaster.RegionStateID = CityMaster.RegionCode
                                where 1=1 " + Whertext;
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;



        }
        public DataSet FillDealer(string LocationID)
        {
            DataSet ds = new DataSet();
            string Whertext = "";
            string DID = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string uid = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            if (DID == "1" || DID == "8" || DID == "13" || DID == "22" || DID == "23" || DID == "12")
            {

            }
            else
            {
                Whertext += "and (SE_OR_SSE = " + uid + " or ASM = " + uid + " or RSM = " + uid + " or ZSM = " + uid + ")";
            }
            if (!string.IsNullOrEmpty(LocationID))
            {
                Whertext += "  and DealerCity in (" + LocationID + ")";
            }
            string strQuery = @"select DealerID,DealerName from DealerMaster where 
                             IsManufacturer is NULL  " + Whertext;
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet FillDesignation()
        {
            string DID = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_designation_summaryreport";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@designationid", DID);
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

        public DataSet FillEmployee(string DesignationID)
        {

            DataSet ds = new DataSet();
            string Whertext = "";

            if (!string.IsNullOrEmpty(DesignationID))
            {
                Whertext += "  and um.DesignationID in (" + DesignationID + ")";
            }
            string strQuery = @"select um.UserID,um.Name,um.DesignationID from UserMaster um, DealerMaster dm where dm.DealerID = 1 and
           dm.DealerID = um.DealerID and dm.IsManufacturer = 1 " + Whertext;
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;




        }

        public DataSet FillUser(string Employee)
        {
            DataSet ds = new DataSet();
            string Whertext = "";

            if (!string.IsNullOrEmpty(Employee))
            {
                Whertext += "  and ManagerID in (" + Employee + ")";
            }
            string strQuery = @"select UserID,UserName from DeligationMaster where 1=1 " + Whertext;
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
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

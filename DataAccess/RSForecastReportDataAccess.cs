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
    public class RSForecastReportDataAccess
    {
        public DataSet FillMonth()
        {
            DataSet ds = new DataSet();
            string strQuery = "select ID,MonthName from MonthNumber";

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

        public DataSet FillToMonth(int i)
        {

            switch (i)
            {
                case 11:
                    i = 1;
                    break;
                case 12:
                    i = 2;
                    break;
                default:
                    i=i+2;
                    break;
            }
            //DataSet ds = new DataSet();
            //string strQuery = "select ID, Monthname, 0 as Seq from Monthnumber where ID="+i+
            //                  " union "+
            //                  "select ID, Monthname, 1 as Seq from Monthnumber where ID ="+b+
            //                  " union "+
            //                  "select ID, Monthname, 2 as Seq from Monthnumber where ID ="+c+
            //                  "order by seq";

            DataSet ds = new DataSet();
            string strQuery = "select ID, Monthname from Monthnumber where ID=" + i ;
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

        //public DataSet FillTargetName()
        //{
        //    DataSet ds = new DataSet();
        //    string strQuery = "select ID,TargetName from NationalTargetHeader";

        //    try
        //    {
        //        ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return ds;
        //}

        public DataSet FillForecastName()
        {
            DataSet ds = new DataSet();
            string strQuery = "select fw.ID, ft.TemplateName from ForecastWeekwise fw left join ForeCastTemplate ft on fw.ForecastID=ft.ID";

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

        public DataSet FillFromYear()
        {

            DataSet ds = new DataSet();
            string strQuery = "select YearId,Year from YearMaster ";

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

        public DataSet FillToYear(int ToYearID)
        {
            DataSet ds = new DataSet();
            string strQuery = "select YearId,Year from YearMaster where YearId= "+ ToYearID;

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

        public DataSet FillProductDescription(string Productdivision)
        {
            DataSet ds = new DataSet();
            string Whertext = "";
            if (!string.IsNullOrEmpty(Productdivision))
            {
                Whertext = "  and Division in (" + Productdivision + ")";
            }

            string strQuery = "select ItemID,ItemNo from ItemMaster where 1=1 " + Whertext;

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

        public DataSet FillCity(string StateRegionCode)
        {
            string Whertext = "";
            string uid = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string did = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["designation"];
            if (did == "5" || did == "9" || did == "14" || did == "2" || did == "7")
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

    }
}

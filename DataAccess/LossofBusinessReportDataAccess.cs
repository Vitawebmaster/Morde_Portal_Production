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
    public class LossofBusinessReportDataAccess
    {

        public DataSet FillRegion()
        {
            DataSet ds = new DataSet();
            string strQuery = "select '0' as  RegionID,'Select' as regionname from regionmaster union select RegionID,regionname from regionmaster";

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

        public DataSet FillStateRegionWise(string RegionID)
        {
            DataSet ds = new DataSet();
            string Whertext = "";
            string uid = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string did = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["designation"];
            //if (did == "5" || did == "9" || did == "14" || did == "2" || did == "7")
            //{
            //    Whertext += "  and (SE_OR_SSE=" + uid + " or ASM=" + uid + " or RSM = " + uid + " or ZSM=" + uid + " )";
            //}
            if (!string.IsNullOrEmpty(RegionID))
            {
                Whertext = "  and RegionStateMaster.ZoneID in (" + RegionID + ")";
            }
            string strQuery = @" select '0' as  Region_Code,'Select' as  state from statemaster union select distinct Region_Code, state from statemaster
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

        public DataSet FillASMForZSMLogin(string UserID)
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

        public DataSet FillState()
        {
            DataSet ds = new DataSet();
            string Whertext = "";
            string uid = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string did = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["designation"];
            //if (did == "5" || did == "9" || did == "14" || did == "2" || did == "7")
            //{
            //    Whertext += "  and (SE_OR_SSE=" + uid + " or ASM=" + uid + " or RSM = " + uid + " or ZSM=" + uid + " )";
            //}
           
            string strQuery = @"select '0' as  Region_Code,'Select' as  state from statemaster union select distinct Region_Code, state from statemaster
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

        public DataSet FillASM(string DID, string UID)
        {
            string strQuery = "";
            DataSet ds = new DataSet();
            if (DID == "2")
            {
                strQuery = "select '0' as UserId,'Select' as Name union  select userid,name from UserMaster where userid in (select distinct ASM from dealermaster where zsm = " + UID + ")";
            }

          else  if (DID == "14")
            {
                strQuery = "select '0' as UserId,'Select' as Name union select userid,name from UserMaster where userid in (select distinct ASM from dealermaster where rsm = " + UID + ")";
            }

            else if (DID == "5")
            {
                strQuery = "select '0' as UserId,'Select' as Name union select userid,name from UserMaster where userid in (select distinct ASM from dealermaster where asm = " + UID + ")";
            }

            else if (DID == "9" || DID == "7")
            {
                strQuery = "select '0' as UserId,'Select' as Name union select userid,name from UserMaster where userid in (select distinct ASM from dealermaster where SE_OR_SSE = " + UID + ")";
            }

            else
            {
                strQuery = "select '0' as UserId,'Select' as Name union select userid,name from UserMaster where userid in (select distinct ASM from dealermaster)";
            }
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

     

        public DataSet Fillexecutive(string DID,string UID)
        {
            string strQuery = "";
            DataSet ds = new DataSet();
            if (DID == "2")
            {
                 strQuery = "select '0' as UserId,'Select' as Name union  select userid,name from UserMaster where userid in (select distinct SE_OR_SSE from dealermaster where zsm = " + UID + ")";
            }

            else if (DID == "14")
            {
                strQuery = "select '0' as UserId,'Select' as Name union select userid,name from UserMaster where userid in (select distinct SE_OR_SSE from dealermaster where rsm = " + UID + ")";
            }

            else if (DID == "5")
            {
                strQuery = "select '0' as UserId,'Select' as Name union select userid,name from UserMaster where userid in (select distinct SE_OR_SSE from dealermaster where asm = " + UID + ")";
            }

            else if (DID == "9" || DID == "7")
            {
                strQuery = "select '0' as UserId,'Select' as Name union select userid,name from UserMaster where userid in (select distinct SE_OR_SSE from dealermaster where SE_OR_SSE = " + UID + ")";
            }
            else 
            {
                strQuery = "select '0' as UserId,'Select' as Name union select userid,name from UserMaster where userid in (select distinct SE_OR_SSE from dealermaster)";
            } 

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

        public DataSet FillSegment1()
        {
            DataSet ds = new DataSet();
            string strQuery = "select '0' as  id,'Select' as Segment union select id,Segment from SEGMENT2";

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

        public DataSet FillSegment2(string seg1)
        {
            string strQuery = "";
            DataSet ds = new DataSet();
            if(seg1=="")
            {
                strQuery = "select '0' as  id,'Select' as Segment union select id,Segment from SEGMENT1";
            }
            else
            {
                strQuery = "select '0' as  id,'Select' as Segment union select id,Segment from SEGMENT1 where Segment2ID= " + seg1  ;
            }
            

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


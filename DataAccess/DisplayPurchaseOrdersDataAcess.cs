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
    public class DisplayPurchaseOrdersDataAcess
    {
        public DataSet FillDealerName(string Userid)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_GetDealerName_DisplayCustomerReturns";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@userid", Userid);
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

        public DataSet FillPOStatus()
        {
            DataSet ds = new DataSet();
            string strQuery = "select '0' as  POStatusID,'Select' as POStatus union select POStatusID,POStatus from POStatusMaster";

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
        public DataSet FillPONumber(string DID, string Dealerid, string UID,string dealer)
        {
            string wheretext = "";
            int dealerid = 0;
            DataSet ds = new DataSet();
            if(dealer =="")
            {
                if (DID == "9" || DID == "7" || DID == "5" || DID == "14" || DID == "2")
                {
                    wheretext = " where dealerid in(" + "select DealerId from dealermaster where SE_OR_SSE=" + UID.TrimEnd(',') + " or ASM =" + UID.TrimEnd(',') + " or ZSM=" + UID.TrimEnd(',') + " or RSM=" + UID.TrimEnd(',') + " " + ")";
                }
                else if (DID == "11")
                {
                    wheretext = " where dealerid = " + Dealerid + " ";
                }
                else
                {
                    wheretext = " ";
                }
            }
            else
            {
                wheretext = " where dealerid = " + dealer + " ";

            }
           

            string strQuery = " select '0' as poid,'Select' as PONumber union select poid,PONumber from PurchaseOrder " + wheretext;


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





        public DataSet FillPODate(string DID, string Dealerid, string UID)
        {
            string wheretext = "";
            int dealerid = 0;
            DataSet ds = new DataSet();
            if (DID == "9" || DID == "7" || DID == "5" || DID == "14" || DID == "2")
            {
                wheretext = " where dealerid in(" + "select DealerId from dealermaster where SE_OR_SSE=" + UID.TrimEnd(',') + " or ASM =" + UID.TrimEnd(',') + " or ZSM=" + UID.TrimEnd(',') + " or RSM=" + UID.TrimEnd(',') + " " + ")";
            }
            else if (DID == "11")
            {
                wheretext = " where dealerid = " + Dealerid + " ";
            }
            else
            {
                wheretext = " ";
            }

            string strQuery = "select 'Select' as WhenEntered  union  select distinct convert(varchar,WhenEntered,106) as WhenEntered from PurchaseOrder  " + wheretext + " order by WhenEntered desc ";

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

        public DataSet FillPOMonth()
        {
            string wheretext = "";
            int dealerid = 0;
            DataSet ds = new DataSet();
          

            string strQuery = " select '0' as MonthID,'Select' as Month  union select MonthID,Month from MonthTable   " + wheretext;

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

        public DataSet FillPOType()
        {
            DataSet ds = new DataSet();
            string strQuery = "select '0' as POTypeID,'Select' as POType  union select POTypeID,POType from POTypeMaster ";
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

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
    public class ForecastCountDataAccess
    {
        public DataSet GetASMName()
        {
            DataSet ds = new DataSet();
            string CommandString = "pro_cems_GetASMName_ForecastCount";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


        public DataSet GetDistributorName()
        {
            DataSet ds = new DataSet();
            string CommandString = "pro_cems_GetDistributorName_ForecastCount";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetForecastTemplateName()
        {
            DataSet ds = new DataSet();
            string CommandString = "pro_cems_GetForecastTemplateName";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }





        public DataSet GetMonthName(string id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetMonthNameForTemplate";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@TemplateID", id);

            try
            {
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }

            catch (Exception)
            {
                throw;
            }

            return dsDetails;

        }

        public DataSet GetDesignation(string userid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetDesignation_ForecastReport";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@UserID", userid);

            try
            {
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }

            catch (Exception)
            {
                throw;
            }

            return dsDetails;

        }


        public DataSet Fill_DealerName(string userid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_FillDealerName_Forecast";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@asmid", userid);

            try
            {
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }

            catch (Exception)
            {
                throw;
            }
            return dsDetails;
        }

        public DataSet GetItemName()
        {
            DataSet ds = new DataSet();
            string CommandString = @"select ItemID, Description from ItemMaster";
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

        public DataSet GetForecastStatus()
        {

            DataSet ds = new DataSet();
            string CommandString = @"select ID,Description from ForecastStatus where id in (3,4)";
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

        public int UpdateForecastStaus(string StatusID, string ForecastTemplateID, string Commnet, string DealerID)
        {
            int Result = 0;
            string sp_name = "PROC_MFPL_UpdateforecastStatus";
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@StatusID", StatusID);
            parameter[1] = new SqlParameter("@ForecastTemplateID", ForecastTemplateID);
            parameter[2] = new SqlParameter("@Commnet", Commnet);
            parameter[3] = new SqlParameter("@DealerID", DealerID);

            try
            {
                Result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }

            catch (Exception)
            {
                throw;
            }
            return Result;
        }

    }
}

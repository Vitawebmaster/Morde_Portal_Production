using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.DataAccess
{
    public class CreateRSFTemplateDataAccess
    {
        public DataSet GetStatus()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Pro_CEMS_FillStatus";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet GetYear()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Pro_CEMS_FillYear";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet FillGrid()
        {
            DataSet ds = new DataSet();
            string CommandString = "pro_CEMS_RSFTemplateList";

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

        public DataSet GetMonth()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Pro_CEMS_FillMonth";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }


        public DataSet GetWeekNumber(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Pro_CEMS_FillWeekNumber";           
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ForeCastTemplateID", createForecastDTO.ForeCastTemplateID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }
       

        public DataSet InsertForeCastTemplate(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_CEMS_InsertForeCastTemplate";
            SqlParameter[] parameter = new SqlParameter[9];
            parameter[0] = new SqlParameter("@TemplateName", createForecastDTO.TemplateName);
            parameter[1] = new SqlParameter("@StatusID", 1);
            parameter[2] = new SqlParameter("@FromMonthID", createForecastDTO.FromMonthID);
            parameter[3] = new SqlParameter("@ToMonthID", createForecastDTO.ToMonthID);
            parameter[4] = new SqlParameter("@FromYearID", createForecastDTO.FromYearID);
            parameter[5] = new SqlParameter("@ToYearID", createForecastDTO.ToYearID);
            parameter[6] = new SqlParameter("@UserID", createForecastDTO.UserID);
            parameter[7] = new SqlParameter("@Mode", "Insert");
            parameter[8] = new SqlParameter("@HeaderID", createForecastDTO.HeaderId);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }


        public DataSet UpdateForeCastTemplate(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_CEMS_InsertForeCastTemplate";
            SqlParameter[] parameter = new SqlParameter[9];
            parameter[0] = new SqlParameter("@TemplateName", createForecastDTO.TemplateName);
            parameter[1] = new SqlParameter("@StatusID", createForecastDTO.StatusID);
            parameter[2] = new SqlParameter("@FromMonthID", createForecastDTO.FromMonthID);
            parameter[3] = new SqlParameter("@ToMonthID", createForecastDTO.ToMonthID);
            parameter[4] = new SqlParameter("@FromYearID", createForecastDTO.FromYearID);
            parameter[5] = new SqlParameter("@ToYearID", createForecastDTO.ToYearID);
            parameter[6] = new SqlParameter("@UserID", createForecastDTO.UserID);
            parameter[7] = new SqlParameter("@Mode", "Update");
            parameter[8] = new SqlParameter("@HeaderID", createForecastDTO.HeaderId);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet InsertForeCastTemplateDetails(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_CEMS_InsertForeCastTemplateDetails";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@ForeCastTemplateID", createForecastDTO.ForeCastTemplateID);
            parameter[1] = new SqlParameter("@MonthNumber", createForecastDTO.MonthNumber);
            parameter[2] = new SqlParameter("@FromDate", createForecastDTO.fromDate);
            parameter[3] = new SqlParameter("@ToDate", createForecastDTO.toDate);
            parameter[4] = new SqlParameter("@WeekNumber", createForecastDTO.weeknoid);
            parameter[5] = new SqlParameter("@UserID", createForecastDTO.UserID);
            parameter[6] = new SqlParameter("@Mode", "Insert");
            parameter[7] = new SqlParameter("@Id", createForecastDTO.HeaderId);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet GetFillMonth(string id)
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "Pro_CEMS_FillMonthRevise";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@ID", id);
        
            try
            {
                DatasetName = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet UpdateForeCastTemplateDetails(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_CEMS_InsertForeCastTemplateDetails";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@ForeCastTemplateID", createForecastDTO.ForeCastTemplateID);
            parameter[1] = new SqlParameter("@MonthNumber", createForecastDTO.MonthNumber);
            parameter[2] = new SqlParameter("@FromDate", createForecastDTO.fromDate);
            parameter[3] = new SqlParameter("@ToDate", createForecastDTO.toDate);
            parameter[4] = new SqlParameter("@WeekNumber", createForecastDTO.weeknoid);
            parameter[5] = new SqlParameter("@UserID", createForecastDTO.UserID);
            parameter[6] = new SqlParameter("@Mode", "Update");
            parameter[7] = new SqlParameter("@Id", createForecastDTO.iddetail);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }


        public List<CreateForecastDTO> GetDetailsById(CreateForecastDTO createForecastDTO)
        {
            var list = new List<CreateForecastDTO>();

            try
            {
                DataSet ds = new DataSet();
                string strQuery = "CEMS_Pro_EditAndViewRSFTemplateList";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@id", createForecastDTO.HeaderId);

                try
                {
                    ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);

                    for (int k = 0; k < ds.Tables[0].Rows.Count; k++)
                    {
                        CreateForecastDTO obj = new CreateForecastDTO();
                        obj.Index = k + 1;
                        obj.TemplateName = ds.Tables[0].Rows[k]["TemplateName"].ToString();
                        obj.FromYearID = Convert.ToInt32(ds.Tables[0].Rows[k]["FromYear"].ToString());
                        obj.FromMonthID = Convert.ToInt32(ds.Tables[0].Rows[k]["FromMonth"].ToString());
                        obj.ToYearID = Convert.ToInt32(ds.Tables[0].Rows[k]["ToYear"].ToString());
                        obj.ToMonthID = Convert.ToInt32(ds.Tables[0].Rows[k]["ToMonth"].ToString());
                        obj.StatusID= Convert.ToInt32(ds.Tables[0].Rows[k]["StatusID"].ToString());
                        obj.id = ds.Tables[0].Rows[k]["id"].ToString();
                        obj.MonthNumber = Convert.ToInt32(ds.Tables[0].Rows[k]["MonthNumber"].ToString());
                        obj.fromDate = ds.Tables[0].Rows[k]["fromDate"].ToString();
                        obj.toDate = ds.Tables[0].Rows[k]["toDate"].ToString();
                        obj.WeekNo = ds.Tables[0].Rows[k]["WeekNo"].ToString();
                        obj.iddetail = ds.Tables[0].Rows[k]["Index"].ToString();
                        obj.weeknoid = Convert.ToInt32(ds.Tables[0].Rows[k]["weeknoid"]);
                        list.Add(obj);

                    }

                }
                catch (Exception)
                {
                    throw;
                }
                return list;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public DataSet GetFillyear(string fromMonthid, string fromyearid)
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "";
            int a = Convert.ToInt32(fromyearid);
            if (fromMonthid == "11" || fromMonthid == "12")
            {
                strQuery = @"select YearId ,Year from YearMaster where YearID='" + (a + 1) + "'";
            }
            else
            {
                strQuery = @"select YearId ,Year from YearMaster where YearID='" + fromyearid + "'";
            }
            if (fromyearid == "0")
            {
                strQuery = @" select 0 as YearId , 'Select' as [Year] Union select YearId ,Year from YearMaster where YearID='" + fromyearid + "'";
            }


            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }
    }
}


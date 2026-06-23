using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class CreateDistributorForecastDataAccess
    {
        public DataSet GetDistributorName(string dealerid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_Pro_FillDistributorddl";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DealerID", dealerid);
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

        public DataSet GetDistributorNameSales(string UserID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_Pro_FillSalesDistributorddl";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@UserID", UserID);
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


        public DataSet FillGrid_List(string dealerid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_DistributorForecastlist";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DealerID", dealerid);
           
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

        public DataSet FillSalesGrid_List(string dealerid, string DesignationID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_SalesForecastlist";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@DealerID", dealerid);
            parameter[1] = new SqlParameter("@DesignationID", DesignationID);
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

        public DataSet GetTemplateName(string dealerid)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "CEMS_Pro_FillTemplateName";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DealerID", dealerid);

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

        //public DataSet FillGrid_List()
        //{
        //    DataSet ds = new DataSet();
        //    int result = 0;
        //    string sp_name = "pro_cems_DistributorForecastlist";
        //    try
        //    {
        //        ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }

        //    return ds;
        //}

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


        public DataSet GetStatus()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "CEMS_Pro_FillStatus";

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

        public DataSet GetStatus1()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "CEMS_Pro_FillStatus1";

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


        public DataSet GetData(string id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_CEMS_GetDataAccordingToTemplateName";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ID", id);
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

        public DataSet GetRepeaterData(string dealerid)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetProduct_createdistributorforecast";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DealerId", dealerid);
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

        public DataSet GetExcelData(string dealerid, CreateForecastDTO createForecastDTO,string FromMonth,int StartmonthID,int FromYear,int ToYear,int BetweenmonthID,int EndmonthID,int templateid)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetDataForExcel";
            SqlParameter[] parameter = new SqlParameter[11];
            parameter[0] = new SqlParameter("@DealerId", dealerid);
            parameter[1] = new SqlParameter("@ForecastTemplateID", createForecastDTO.ForeCastTemplateID);
            parameter[2] = new SqlParameter("@DistributorID", createForecastDTO.DistributorID);
            parameter[3] = new SqlParameter("@ItemID", createForecastDTO.ItemID);
            parameter[4] = new SqlParameter("@FromMonthID", FromMonth);
            parameter[5] = new SqlParameter("@ToMonthID", StartmonthID);
            parameter[6] = new SqlParameter("@FromYearID", FromYear);
            parameter[7] = new SqlParameter("@ToYearID", ToYear);
            parameter[8] = new SqlParameter("@BetweenMonthID", BetweenmonthID);
            parameter[9] = new SqlParameter("@EndMonthID", EndmonthID);
            parameter[10] = new SqlParameter("@templateid", templateid);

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



        public DataSet GetMonthNameAsLabel(string FromMonthID, string ToMonthID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetMonth_CreateDistributorTemplate";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@FromMonthID", FromMonthID);
            parameter[1] = new SqlParameter("@ToMonthID", ToMonthID);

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


        public DataSet InsertForeCast(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertForecast_CreateDistributorForecast";
            SqlParameter[] parameter = new SqlParameter[13];
            parameter[0] = new SqlParameter("@DistributorID", createForecastDTO.DistributorID);
            parameter[1] = new SqlParameter("@ItemID", createForecastDTO.ItemID);
            parameter[2] = new SqlParameter("@MonthNumberID", createForecastDTO.MonthNumberID);
            parameter[3] = new SqlParameter("@Quantity", createForecastDTO.Quantity);
            parameter[4] = new SqlParameter("@UserID", createForecastDTO.UserID);
            parameter[5] = new SqlParameter("@ForecastTemplateID", createForecastDTO.ForeCastTemplateID);
            parameter[6] = new SqlParameter("@BetweenMonthID", createForecastDTO.BetweenMonthID);
            parameter[7] = new SqlParameter("@EndMonthID", createForecastDTO.EndMonthID);
            parameter[8] = new SqlParameter("@BetweenMonthQuantity", createForecastDTO.BetweenMonthQuantity);
            parameter[9] = new SqlParameter("@EndMonthQuantity", createForecastDTO.EndMonthQuantity);
            
            parameter[10] = new SqlParameter("@Mode", "Insert");
            parameter[11] = new SqlParameter("@DistributorForecastStatusID", createForecastDTO.DistributorForecastStatusID);
            parameter[12] = new SqlParameter("@IsCreate", 0);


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

        public DataSet InsertSalesForeCast(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertSalesForecast_CreateDistributorForecast";
            SqlParameter[] parameter = new SqlParameter[13];
            parameter[0] = new SqlParameter("@DistributorID", createForecastDTO.DistributorID);
            parameter[1] = new SqlParameter("@ItemID", createForecastDTO.ItemID);
            parameter[2] = new SqlParameter("@MonthNumberID", createForecastDTO.MonthNumberID);
            parameter[3] = new SqlParameter("@Quantity", createForecastDTO.Quantity);
            parameter[4] = new SqlParameter("@UserID", createForecastDTO.UserID);
            parameter[5] = new SqlParameter("@ForecastTemplateID", createForecastDTO.ForeCastTemplateID);
            parameter[6] = new SqlParameter("@BetweenMonthID", createForecastDTO.BetweenMonthID);
            parameter[7] = new SqlParameter("@EndMonthID", createForecastDTO.EndMonthID);
            parameter[8] = new SqlParameter("@BetweenMonthQuantity", createForecastDTO.BetweenMonthQuantity);
            parameter[9] = new SqlParameter("@EndMonthQuantity", createForecastDTO.EndMonthQuantity);
            parameter[10] = new SqlParameter("@Mode", "Insert");
            parameter[11] = new SqlParameter("@DistributorForecastStatusID", createForecastDTO.DistributorForecastStatusID);
            parameter[12] = new SqlParameter("@IsCreate", 0);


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



        public DataSet UpdateForeCast(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertForecast_CreateDistributorForecast";
            SqlParameter[] parameter = new SqlParameter[13];
            parameter[0] = new SqlParameter("@DistributorID", createForecastDTO.DistributorID);
            parameter[1] = new SqlParameter("@ItemID", createForecastDTO.ItemID);
            parameter[2] = new SqlParameter("@MonthNumberID", createForecastDTO.MonthNumberID);
            parameter[3] = new SqlParameter("@Quantity", createForecastDTO.Quantity);
            parameter[4] = new SqlParameter("@UserID", createForecastDTO.UserID);
            parameter[5] = new SqlParameter("@ForecastTemplateID", createForecastDTO.ForeCastTemplateID);
            parameter[6] = new SqlParameter("@BetweenMonthID", createForecastDTO.BetweenMonthID);
            parameter[7] = new SqlParameter("@EndMonthID", createForecastDTO.EndMonthID);
            parameter[8] = new SqlParameter("@BetweenMonthQuantity", createForecastDTO.BetweenMonthQuantity);
            parameter[9] = new SqlParameter("@EndMonthQuantity", createForecastDTO.EndMonthQuantity);

           

            parameter[10] = new SqlParameter("@Mode", "Update");
            parameter[11] = new SqlParameter("@DistributorForecastStatusID", createForecastDTO.DistributorForecastStatusID);
            parameter[12] = new SqlParameter("@IsCreate", 1);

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

        public DataSet UpdateSalesForeCast(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertSalesForecast_CreateDistributorForecast";
            SqlParameter[] parameter = new SqlParameter[13];
            parameter[0] = new SqlParameter("@DistributorID", createForecastDTO.DistributorID);
            parameter[1] = new SqlParameter("@ItemID", createForecastDTO.ItemID);
            parameter[2] = new SqlParameter("@MonthNumberID", createForecastDTO.MonthNumberID);
            parameter[3] = new SqlParameter("@Quantity", createForecastDTO.Quantity);
            parameter[4] = new SqlParameter("@UserID", createForecastDTO.UserID);
            parameter[5] = new SqlParameter("@ForecastTemplateID", createForecastDTO.ForeCastTemplateID);
            parameter[6] = new SqlParameter("@BetweenMonthID", createForecastDTO.BetweenMonthID);
            parameter[7] = new SqlParameter("@EndMonthID", createForecastDTO.EndMonthID);
            parameter[8] = new SqlParameter("@BetweenMonthQuantity", createForecastDTO.BetweenMonthQuantity);
            parameter[9] = new SqlParameter("@EndMonthQuantity", createForecastDTO.EndMonthQuantity);



            parameter[10] = new SqlParameter("@Mode", "Update");
            parameter[11] = new SqlParameter("@DistributorForecastStatusID", createForecastDTO.DistributorForecastStatusID);
            parameter[12] = new SqlParameter("@IsCreate", 1);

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



        public DataSet GetTemplateName_WeekWise(int id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_FillTemplate_Weekwise";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@id", id);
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


        public DataSet GetProductName_WeekWise(int id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_FillProductName_Weekwise";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@id", id);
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


        public DataSet GetMonthName_WeekWise(int id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_FillMonthName_Weekwise";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@id", id);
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


        public DataSet BindRepeater(int id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_FillRepeater_Weekwis";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@id", id);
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


        public DataSet BindRepeater1(int id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Pro_cems_FillRepeater1_weekwise";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@id", id);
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


        public DataSet GetForecastData(int id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetForecastDataForEdit";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@id", id);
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

        public DataSet GetDetailofForecastQuantiy(int templateid, int productid)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetDetailofForecastQuantiy";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@Templateid", templateid);
            parameter[1] = new SqlParameter("@Itemid", productid);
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

        public DataSet GetWeekData(string templateid)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetDetailofForecastWeek";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@Templateid", templateid);
          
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

        public DataSet FellWeekData(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_ShowDetailofForecastWeek";
            SqlParameter[] parameter = new SqlParameter[3]; 
             parameter[0] = new SqlParameter("@ForecastTemplateID", createForecastDTO.ForeCastTemplateID);
             parameter[1] = new SqlParameter("@DistributorID", createForecastDTO.DistributorID);
            parameter[2] = new SqlParameter("@ItemID", createForecastDTO.ItemID);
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



        public DataSet GetPreviousANDLastToPreviousYear(string year)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_CEMS_GetPreviousANDLasttoPreviousYear";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@year", year);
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

       

        public DataSet GetForecastPreviousQuantity(int templateid, string productid, int PreYear1id, int PreYear2id, int dealerid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_PreviousQuantity_DistributorForecast";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@ProductID", productid);
            parameter[1] = new SqlParameter("@Previous1ID", PreYear1id);
            parameter[2] = new SqlParameter("@Previous2ID", PreYear2id);
            parameter[3] = new SqlParameter("@templateid", templateid);
            parameter[4] = new SqlParameter("@DistributorID", dealerid);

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



        public DataSet InsertForecastWeekwise(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertForecastWeekwise";
            SqlParameter[] parameter = new SqlParameter[11];
            parameter[0] = new SqlParameter("@ForecastTemplateID", createForecastDTO.ForeCastTemplateID);
            parameter[1] = new SqlParameter("@DistributorID", createForecastDTO.DistributorID);
            parameter[2] = new SqlParameter("@ItemID", createForecastDTO.ItemID);
            parameter[3] = new SqlParameter("@MonthNumberID", createForecastDTO.MonthNumberID);
            parameter[4] = new SqlParameter("@WeekOneQty", createForecastDTO.WOne);
            parameter[5] = new SqlParameter("@WeekTwoQty", createForecastDTO.WTwo);
            parameter[6] = new SqlParameter("@WeekThreeQty", createForecastDTO.WThree);
            parameter[7] = new SqlParameter("@WeekFourQty", createForecastDTO.WFour);
            parameter[8] = new SqlParameter("@WeekFiveQty", createForecastDTO.WFive);
            parameter[9] = new SqlParameter("@Mode", "Insert");
            parameter[10] = new SqlParameter("@UserID", createForecastDTO.UserID);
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


        public DataSet UpdateForecastWeekwise(CreateForecastDTO createForecastDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertForecastWeekwise";
            SqlParameter[] parameter = new SqlParameter[11];
            parameter[0] = new SqlParameter("@ForecastTemplateID", createForecastDTO.ForeCastTemplateID);
            parameter[1] = new SqlParameter("@DistributorID", createForecastDTO.DistributorID);
            parameter[2] = new SqlParameter("@ItemID", createForecastDTO.ItemID);
            parameter[3] = new SqlParameter("@MonthNumberID", createForecastDTO.MonthNumberID);
            parameter[4] = new SqlParameter("@WeekOneQty", createForecastDTO.WOne);
            parameter[5] = new SqlParameter("@WeekTwoQty", createForecastDTO.WTwo);
            parameter[6] = new SqlParameter("@WeekThreeQty", createForecastDTO.WThree);
            parameter[7] = new SqlParameter("@WeekFourQty", createForecastDTO.WFour);
            parameter[8] = new SqlParameter("@WeekFiveQty", createForecastDTO.WFive);
            parameter[9] = new SqlParameter("@Mode", "Update");
            parameter[10] = new SqlParameter("@UserID", createForecastDTO.UserID);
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

        public DataSet WeekWiseDetail(int forecassttemplateid, int itemid)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Pro_cems_GetWeekWiseDetailForEdit";

            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ItemID", itemid);
            parameter[1] = new SqlParameter("@ForecasttemplateID", forecassttemplateid);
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


        public DataSet GetQuantiy(int Itemid, int ForecastTemplateID, int dealerid)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_showqunatity";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@Itemid", Itemid);
            parameter[1] = new SqlParameter("@ForecastTemplateID", ForecastTemplateID);
            parameter[2] = new SqlParameter("@DistributorID", dealerid);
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

        public DataSet GetUpdateStatus(string id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_UpdateStatus_Forecast";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@id", id);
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


        public DataSet GetTemplateNameForEdit(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_Pro_FillTemplateName1";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ID", id);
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

        public DataSet GetPreviousQuantity_New(int ProductID, string FromMonthID, int ToMonthID, int FromYearID, int ToYearID, int DealerID, int BetweenMonthID, int EndMonthID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetPreviousData_Forecast";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@ProductID", ProductID);
            parameter[1] = new SqlParameter("@FromMonthID", FromMonthID);
            parameter[2] = new SqlParameter("@ToMonthID", ToMonthID);
            parameter[3] = new SqlParameter("@FromYearID", FromYearID);
            parameter[4] = new SqlParameter("@ToYearID", ToYearID);
            parameter[5] = new SqlParameter("@DealerId", DealerID);
            parameter[6] = new SqlParameter("@BetweenMonthID", BetweenMonthID);
            parameter[7] = new SqlParameter("@EndMonthID", EndMonthID);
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

        public DataSet GetMonthID(int templateid, int productid)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetMonthID_Forecast";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@Templateid", templateid);
            parameter[1] = new SqlParameter("@Itemid", productid);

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
    }
}

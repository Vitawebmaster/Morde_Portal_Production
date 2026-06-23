using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using CEMS.DTO;

namespace CEMS.DataAccess
{
    public class DistributorTargetMonthlyBreakupDataAccess
    {

        public DataSet Get_Year1()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "FillYearDdl_DistributorMonthlyBreakup";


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


        public DataSet Get_Year2()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "FillYearDd2_DistributorMonthlyBreakup";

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


        public DataSet Get_TargetName()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetTargetName_DistributorTargetMonthlyBreakup";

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


        public DataSet Get_Fillgrid(string targetid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_CEMS_CreateGridviewdata_distimonthlybreakup1";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@TargetID", targetid);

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

        public DataSet GetPreviousTwoYearAndCurrentYear(string Yearid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_CEMS_GetDropDownYear_DistributorTargetMonthlyBreakup";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@yearid", Yearid);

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


        public DataSet GetGridData(string DealerID, string CurrentYearID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_CEMS_CreateGridviewdata_distimonthlybreakup";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@DealerID", DealerID);
            sp_para[1] = new SqlParameter("@CurrentYearID", CurrentYearID);
            try
            {
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return dsDetails;
        }



        public DataSet GetGridData1(string DealerID, string Previous1ID, string Previous2ID, string CurrentYearID, string NationalTargetID)

        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_CEMS_CreateGridviewdata_distimonthlybreakup1";
            SqlParameter[] sp_para = new SqlParameter[5];
            sp_para[0] = new SqlParameter("@DealerID", DealerID);
            sp_para[1] = new SqlParameter("@Previous1ID", Previous1ID);
            sp_para[2] = new SqlParameter("@Previous2ID", Previous2ID);
            sp_para[3] = new SqlParameter("@CurrentYearID", CurrentYearID);
            sp_para[4] = new SqlParameter("@NationalTargetID", NationalTargetID);
            try
            {
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return dsDetails;
        }

        public DataSet GetMRP(DistributorMonthlyBreakupDto distributorMonthlyBreakupDto)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetMRP_MonthlyBreakup";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@StateID", distributorMonthlyBreakupDto.StateID);
            sp_para[1] = new SqlParameter("@ItemID", distributorMonthlyBreakupDto.ItemID);
            try
            {
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return dsDetails;
        }


        public DataSet InsertDistributorMonthlyBreakup(DistributorMonthlyBreakupDto distributorMonthlyBreakupDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertDistributorTargetMonthlyBreakup";
            SqlParameter[] parameter = new SqlParameter[35];
            parameter[0] = new SqlParameter("@TargetID", distributorMonthlyBreakupDto.TargetID);
            parameter[1] = new SqlParameter("@DistributorID", distributorMonthlyBreakupDto.DistributorID);
            parameter[2] = new SqlParameter("@ProductID", distributorMonthlyBreakupDto.ProductID);
            parameter[3] = new SqlParameter("@FromYearID", distributorMonthlyBreakupDto.FromYearID);
            parameter[4] = new SqlParameter("@ToYearID", distributorMonthlyBreakupDto.ToYearID);
            parameter[5] = new SqlParameter("@LevelID", distributorMonthlyBreakupDto.LevelID);
            parameter[6] = new SqlParameter("@01T", distributorMonthlyBreakupDto.janTonn);
            parameter[7] = new SqlParameter("@01R", distributorMonthlyBreakupDto.janRevenue);
            parameter[8] = new SqlParameter("@02T", distributorMonthlyBreakupDto.febTonn);
            parameter[9] = new SqlParameter("@02R", distributorMonthlyBreakupDto.febRevenue);
            parameter[10] = new SqlParameter("@03T", distributorMonthlyBreakupDto.marTonn);
            parameter[11] = new SqlParameter("@03R", distributorMonthlyBreakupDto.marRevenue);
            parameter[12] = new SqlParameter("@04T", distributorMonthlyBreakupDto.aprilTonn);
            parameter[13] = new SqlParameter("@04R", distributorMonthlyBreakupDto.aprilRevenue);
            parameter[14] = new SqlParameter("@05T", distributorMonthlyBreakupDto.mayTonn);
            parameter[15] = new SqlParameter("@05R", distributorMonthlyBreakupDto.mayRevenue);
            parameter[16] = new SqlParameter("@06T", distributorMonthlyBreakupDto.juneTonn);
            parameter[17] = new SqlParameter("@06R", distributorMonthlyBreakupDto.juneTonn);
            parameter[18] = new SqlParameter("@07T", distributorMonthlyBreakupDto.julyTonn);
            parameter[19] = new SqlParameter("@07R", distributorMonthlyBreakupDto.julyRevenue);
            parameter[20] = new SqlParameter("@08T", distributorMonthlyBreakupDto.augTonn);
            parameter[21] = new SqlParameter("@08R", distributorMonthlyBreakupDto.augRevenue);
            parameter[22] = new SqlParameter("@09T", distributorMonthlyBreakupDto.sepTonn);
            parameter[23] = new SqlParameter("@09R", distributorMonthlyBreakupDto.sepRevenue);
            parameter[24] = new SqlParameter("@010T", distributorMonthlyBreakupDto.octTonn);
            parameter[25] = new SqlParameter("@010R", distributorMonthlyBreakupDto.octRevenue);
            parameter[26] = new SqlParameter("@011T", distributorMonthlyBreakupDto.novTonn);
            parameter[27] = new SqlParameter("@011R", distributorMonthlyBreakupDto.novRevenue);
            parameter[28] = new SqlParameter("@012T", distributorMonthlyBreakupDto.decTonn);
            parameter[29] = new SqlParameter("@012R", distributorMonthlyBreakupDto.decRevenue);
            parameter[30] = new SqlParameter("@TotalTonns", distributorMonthlyBreakupDto.TotalTonns);
            parameter[31] = new SqlParameter("@TotalRevenue", distributorMonthlyBreakupDto.TotalRevene);
            parameter[32] = new SqlParameter("@ID", distributorMonthlyBreakupDto.TotalRevene);
            parameter[33] = new SqlParameter("@CurrentYearID", distributorMonthlyBreakupDto.CurrentYearID);
            parameter[34] = new SqlParameter("@Mode", "Insert");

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



        public DataSet InsertNewDistributorMonthlyBreakup(DistributorMonthlyBreakupDto distributorMonthlyBreakupDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_CEMS_UpdateMonthlyBreakup_DistributorMonthlyBreakup";
            SqlParameter[] parameter = new SqlParameter[28];
            parameter[0] = new SqlParameter("@TargetID", distributorMonthlyBreakupDto.TargetID);
            parameter[1] = new SqlParameter("@01T", distributorMonthlyBreakupDto.janTonn);
            parameter[2] = new SqlParameter("@01R", distributorMonthlyBreakupDto.janRevenue);
            parameter[3] = new SqlParameter("@02T", distributorMonthlyBreakupDto.febTonn);
            parameter[4] = new SqlParameter("@02R", distributorMonthlyBreakupDto.febRevenue);
            parameter[5] = new SqlParameter("@03T", distributorMonthlyBreakupDto.marTonn);
            parameter[6] = new SqlParameter("@03R", distributorMonthlyBreakupDto.marRevenue);
            parameter[7] = new SqlParameter("@04T", distributorMonthlyBreakupDto.aprilTonn);
            parameter[8] = new SqlParameter("@04R", distributorMonthlyBreakupDto.aprilRevenue);
            parameter[9] = new SqlParameter("@05T", distributorMonthlyBreakupDto.mayTonn);
            parameter[10] = new SqlParameter("@05R", distributorMonthlyBreakupDto.mayRevenue);
            parameter[11] = new SqlParameter("@06T", distributorMonthlyBreakupDto.juneTonn);
            parameter[12] = new SqlParameter("@06R", distributorMonthlyBreakupDto.juneTonn);
            parameter[13] = new SqlParameter("@07T", distributorMonthlyBreakupDto.julyTonn);
            parameter[14] = new SqlParameter("@07R", distributorMonthlyBreakupDto.julyRevenue);
            parameter[15] = new SqlParameter("@08T", distributorMonthlyBreakupDto.augTonn);
            parameter[16] = new SqlParameter("@08R", distributorMonthlyBreakupDto.augRevenue);
            parameter[17] = new SqlParameter("@09T", distributorMonthlyBreakupDto.sepTonn);
            parameter[18] = new SqlParameter("@09R", distributorMonthlyBreakupDto.sepRevenue);
            parameter[19] = new SqlParameter("@010T", distributorMonthlyBreakupDto.octTonn);
            parameter[20] = new SqlParameter("@010R", distributorMonthlyBreakupDto.octRevenue);
            parameter[21] = new SqlParameter("@011T", distributorMonthlyBreakupDto.novTonn);
            parameter[22] = new SqlParameter("@011R", distributorMonthlyBreakupDto.novRevenue);
            parameter[23] = new SqlParameter("@012T", distributorMonthlyBreakupDto.decTonn);
            parameter[24] = new SqlParameter("@012R", distributorMonthlyBreakupDto.decRevenue);
            parameter[25] = new SqlParameter("@Mode", "Update");
            parameter[26] = new SqlParameter("@IsUpdated", 1);
            parameter[27] = new SqlParameter("@ItemID", distributorMonthlyBreakupDto.ProductID);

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


        public DataSet Update(DistributorMonthlyBreakupDto distributorMonthlyBreakupDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertDistributorTargetMonthlyBreakup";
            SqlParameter[] parameter = new SqlParameter[35];
            parameter[0] = new SqlParameter("@TargetID", distributorMonthlyBreakupDto.TargetID);
            parameter[1] = new SqlParameter("@DistributorID", distributorMonthlyBreakupDto.DistributorID);
            parameter[2] = new SqlParameter("@ProductID", distributorMonthlyBreakupDto.ProductID);
            parameter[3] = new SqlParameter("@FromYearID", distributorMonthlyBreakupDto.FromYearID);
            parameter[4] = new SqlParameter("@ToYearID", distributorMonthlyBreakupDto.ToYearID);
            parameter[5] = new SqlParameter("@LevelID", distributorMonthlyBreakupDto.LevelID);
            parameter[6] = new SqlParameter("@01T", distributorMonthlyBreakupDto.janTonn);
            parameter[7] = new SqlParameter("@01R", distributorMonthlyBreakupDto.janRevenue);
            parameter[8] = new SqlParameter("@02T", distributorMonthlyBreakupDto.febTonn);
            parameter[9] = new SqlParameter("@02R", distributorMonthlyBreakupDto.febRevenue);
            parameter[10] = new SqlParameter("@03T", distributorMonthlyBreakupDto.marTonn);
            parameter[11] = new SqlParameter("@03R", distributorMonthlyBreakupDto.marRevenue);
            parameter[12] = new SqlParameter("@04T", distributorMonthlyBreakupDto.aprilTonn);
            parameter[13] = new SqlParameter("@04R", distributorMonthlyBreakupDto.aprilRevenue);
            parameter[14] = new SqlParameter("@05T", distributorMonthlyBreakupDto.mayTonn);
            parameter[15] = new SqlParameter("@05R", distributorMonthlyBreakupDto.mayRevenue);
            parameter[16] = new SqlParameter("@06T", distributorMonthlyBreakupDto.juneTonn);
            parameter[17] = new SqlParameter("@06R", distributorMonthlyBreakupDto.juneTonn);
            parameter[18] = new SqlParameter("@07T", distributorMonthlyBreakupDto.julyTonn);
            parameter[19] = new SqlParameter("@07R", distributorMonthlyBreakupDto.julyRevenue);
            parameter[20] = new SqlParameter("@08T", distributorMonthlyBreakupDto.augTonn);
            parameter[21] = new SqlParameter("@08R", distributorMonthlyBreakupDto.augRevenue);
            parameter[22] = new SqlParameter("@09T", distributorMonthlyBreakupDto.sepTonn);
            parameter[23] = new SqlParameter("@09R", distributorMonthlyBreakupDto.sepRevenue);
            parameter[24] = new SqlParameter("@010T", distributorMonthlyBreakupDto.octTonn);
            parameter[25] = new SqlParameter("@010R", distributorMonthlyBreakupDto.octRevenue);
            parameter[26] = new SqlParameter("@011T", distributorMonthlyBreakupDto.novTonn);
            parameter[27] = new SqlParameter("@011R", distributorMonthlyBreakupDto.novRevenue);
            parameter[28] = new SqlParameter("@012T", distributorMonthlyBreakupDto.decTonn);
            parameter[29] = new SqlParameter("@012R", distributorMonthlyBreakupDto.decRevenue);
            parameter[30] = new SqlParameter("@TotalTonns", distributorMonthlyBreakupDto.TotalTonns);
            parameter[31] = new SqlParameter("@TotalRevenue", distributorMonthlyBreakupDto.TotalRevene);
            parameter[32] = new SqlParameter("@ID", distributorMonthlyBreakupDto.ID);
            parameter[33] = new SqlParameter("@CurrentYearID", distributorMonthlyBreakupDto.CurrentYearID);
            parameter[34] = new SqlParameter("@Mode", "Update");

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


        public DataSet UpdateNewDistributorMonthlyBreakup(DistributorMonthlyBreakupDto distributorMonthlyBreakupDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_UpdateNew_DistributorTargetMonthlyBreakup";
            SqlParameter[] parameter = new SqlParameter[28];
            parameter[0] = new SqlParameter("@01T", distributorMonthlyBreakupDto.janTonn);
            parameter[1] = new SqlParameter("@01R", distributorMonthlyBreakupDto.janRevenue);
            parameter[2] = new SqlParameter("@02T", distributorMonthlyBreakupDto.febTonn);
            parameter[3] = new SqlParameter("@02R", distributorMonthlyBreakupDto.febRevenue);
            parameter[4] = new SqlParameter("@03T", distributorMonthlyBreakupDto.marTonn);
            parameter[5] = new SqlParameter("@03R", distributorMonthlyBreakupDto.marRevenue);
            parameter[6] = new SqlParameter("@04T", distributorMonthlyBreakupDto.aprilTonn);
            parameter[7] = new SqlParameter("@04R", distributorMonthlyBreakupDto.aprilRevenue);
            parameter[8] = new SqlParameter("@05T", distributorMonthlyBreakupDto.mayTonn);
            parameter[9] = new SqlParameter("@05R", distributorMonthlyBreakupDto.mayRevenue);
            parameter[10] = new SqlParameter("@06T", distributorMonthlyBreakupDto.juneTonn);
            parameter[11] = new SqlParameter("@06R", distributorMonthlyBreakupDto.juneTonn);
            parameter[12] = new SqlParameter("@07T", distributorMonthlyBreakupDto.julyTonn);
            parameter[13] = new SqlParameter("@07R", distributorMonthlyBreakupDto.julyRevenue);
            parameter[14] = new SqlParameter("@08T", distributorMonthlyBreakupDto.augTonn);
            parameter[15] = new SqlParameter("@08R", distributorMonthlyBreakupDto.augRevenue);
            parameter[16] = new SqlParameter("@09T", distributorMonthlyBreakupDto.sepTonn);
            parameter[17] = new SqlParameter("@09R", distributorMonthlyBreakupDto.sepRevenue);
            parameter[18] = new SqlParameter("@010T", distributorMonthlyBreakupDto.octTonn);
            parameter[19] = new SqlParameter("@010R", distributorMonthlyBreakupDto.octRevenue);
            parameter[20] = new SqlParameter("@011T", distributorMonthlyBreakupDto.novTonn);
            parameter[21] = new SqlParameter("@011R", distributorMonthlyBreakupDto.novRevenue);
            parameter[22] = new SqlParameter("@012T", distributorMonthlyBreakupDto.decTonn);
            parameter[23] = new SqlParameter("@012R", distributorMonthlyBreakupDto.decRevenue);
            parameter[24] = new SqlParameter("@ID", distributorMonthlyBreakupDto.ID);
            parameter[25] = new SqlParameter("@Mode", "Update");
            parameter[26] = new SqlParameter("@ItemID", distributorMonthlyBreakupDto.ProductID);
            parameter[27] = new SqlParameter("@IsUpdated", 1);

            try
            {
                int i = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }


        public DataSet GetGridList(string dealerid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_DistributorMonthlyBreakupList_MonthlyBreakup";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@dealerid", dealerid);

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


        public DataSet SetData(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_SetData_DistributorMonthlyBreakup";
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



        public DataSet SetData1(int id, int productid, int dealerid, int currentyearid, int previous1id, int previous2id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_SetData1_DistributorMonthlyBreakup";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@ID", id);
            parameter[1] = new SqlParameter("@ProductID", productid);
            parameter[2] = new SqlParameter("@DealerID", dealerid);
            parameter[3] = new SqlParameter("@CurrentYearID", currentyearid);
            parameter[4] = new SqlParameter("@Previous1ID", previous1id);
            parameter[5] = new SqlParameter("@Previous2ID", previous2id);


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

        public DataSet GetTonnsRevenue(int nationaltargetid, int productid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetTonnsRevenue_DistributorMonthlyBreakup";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@NationalTargetId", nationaltargetid);
            parameter[1] = new SqlParameter("@ProductID", productid);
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

        public DataSet GetTotalTonnsRevenue(int nationaltargetid, int productid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetTotalTonnsRevenue_DistributorMonthlyBreakup";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@NationalTargetId", nationaltargetid);
            parameter[1] = new SqlParameter("@ProductID", productid);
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



    }


}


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
    public class DistributorTargetDataAccess
    {
        public DataSet Get_Year1()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "FillYearDdl_CreateDistributor";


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
            string sp_name = "FillYearDdl2_CreateDistributor";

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


        public DataSet Get_Level()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "FillLevelDdl_CreateDistributor";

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


        public DataSet Get_TargetName(string id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_CEMS_GetTargetNameForCreate";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@ID", id);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sp_para);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }


        public DataSet NewGet_TargetName(string id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetTargetName_CreateDistributor";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@ID", id);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sp_para);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }



        public DataSet Get_AsmName(string userid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetASMName_CreateDistributorTarget";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@userid", userid);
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



        public DataSet Get_DistributorName(string userid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_Cems_GetDistributorName_CreateDistributorTarget";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@userid", userid);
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


        public DataSet Get_ASMDetails(string dealerid, string asmtargetid)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_CEMS_GetASMDetail_CreateDistributorTarget";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@dealerid", dealerid);
            sp_para[1] = new SqlParameter("@asmtargetid", asmtargetid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, sp_para);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;

        }

        public DataSet FillGridForDistributionCreation1(string lblID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "Pro_CEMS_CreatedASMTargetList_DistributorTarget";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@operation", "Edit");
            parameter[1] = new SqlParameter("@ASMTargetID", lblID);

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

        public DataSet Get_Year(string Yearid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_CEMS_GetDropDownYear_CreateDistributorTarget";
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


        public DataSet InsertDistributorTargetHeader(CreateDistributorTargetDto createDistributorTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertDistributorTargetHeader";
            SqlParameter[] parameter = new SqlParameter[11];
            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@ASMTargetID", createDistributorTargetDto.ASMTargetID);
            parameter[2] = new SqlParameter("@DistributorID", createDistributorTargetDto.DistributorID);
            parameter[3] = new SqlParameter("@SEID", createDistributorTargetDto.SEID);
            parameter[4] = new SqlParameter("@LevelID", createDistributorTargetDto.LevelID);
            parameter[5] = new SqlParameter("@FromYearID", createDistributorTargetDto.FromYearID);
            parameter[6] = new SqlParameter("@ToYearID", createDistributorTargetDto.ToYearID);
            parameter[7] = new SqlParameter("@StatusID", createDistributorTargetDto.StatusID);
            parameter[8] = new SqlParameter("@HeaderID", createDistributorTargetDto.ID);
            parameter[9] = new SqlParameter("@FromMonthID", createDistributorTargetDto.FromMonthID);
            parameter[10] = new SqlParameter("@ToMonthID", createDistributorTargetDto.ToMonthID);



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


        public int UpdateDistributorTargetHeader(CreateDistributorTargetDto createDistributorTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertDistributorTargetHeader";
            SqlParameter[] parameter = new SqlParameter[11];
            parameter[0] = new SqlParameter("@Mode", "Update");
            parameter[1] = new SqlParameter("@ASMTargetID", createDistributorTargetDto.ID);
            parameter[2] = new SqlParameter("@DistributorID", createDistributorTargetDto.DistributorID);
            parameter[3] = new SqlParameter("@SEID", createDistributorTargetDto.SEID);
            parameter[4] = new SqlParameter("@LevelID", createDistributorTargetDto.LevelID);
            parameter[5] = new SqlParameter("@FromYearID", createDistributorTargetDto.FromYearID);
            parameter[6] = new SqlParameter("@ToYearID", createDistributorTargetDto.ToYearID);
            parameter[7] = new SqlParameter("@StatusID", createDistributorTargetDto.StatusID);
            parameter[8] = new SqlParameter("@HeaderID", createDistributorTargetDto.ID);
            parameter[9] = new SqlParameter("@FromMonthID", createDistributorTargetDto.FromMonthID);
            parameter[10] = new SqlParameter("@ToMonthID", createDistributorTargetDto.ToMonthID);

            try
            {
                result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return result;
        }


        public DataSet InsertDistributorTargetDetail(CreateDistributorTargetDto createDistributorTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "InsertDistributorTargetDetail";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@DTHeaderID", createDistributorTargetDto.DTHeaderID);
            parameter[2] = new SqlParameter("@ProductID", createDistributorTargetDto.ProductID);
            parameter[3] = new SqlParameter("@Tonns", createDistributorTargetDto.Tonns);
            parameter[4] = new SqlParameter("@Revenue", createDistributorTargetDto.Revenue);
            parameter[5] = new SqlParameter("@Percentage", createDistributorTargetDto.Percentage);
            parameter[6] = new SqlParameter("@OriginalTonns", createDistributorTargetDto.OriginalTonns);
            parameter[7] = new SqlParameter("@OriginalRevenue", createDistributorTargetDto.OrginalRevenue);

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


        public DataSet InsertInDistributorMonthlyBreakup(CreateDistributorTargetDto createDistributorTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_Cems_InsertInDistiMonthlyBreakup";
            SqlParameter[] parameter = new SqlParameter[12];
            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@DTHeaderID", createDistributorTargetDto.DTHeaderID);
            parameter[2] = new SqlParameter("@ProductID", createDistributorTargetDto.ProductID);
            parameter[3] = new SqlParameter("@Tonns", createDistributorTargetDto.Tonns);
            parameter[4] = new SqlParameter("@Revenue", createDistributorTargetDto.Revenue);
            parameter[5] = new SqlParameter("@Percentage", createDistributorTargetDto.Percentage);
            parameter[6] = new SqlParameter("@FromYearID", createDistributorTargetDto.FromYearID);
            parameter[7] = new SqlParameter("@ToYearID", createDistributorTargetDto.ToYearID);
            parameter[8] = new SqlParameter("@LevelID", createDistributorTargetDto.LevelID);
            parameter[9] = new SqlParameter("@TargetID", createDistributorTargetDto.ASMTargetID);
            parameter[10] = new SqlParameter("@DistributorID", createDistributorTargetDto.DistributorID);
            parameter[11] = new SqlParameter("@StatusID", createDistributorTargetDto.StatusID);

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


        public DataSet UpdateInDistributorMonthlyBreakup(CreateDistributorTargetDto createDistributorTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_Cems_InsertInDistiMonthlyBreakup";
            SqlParameter[] parameter = new SqlParameter[12];
            parameter[0] = new SqlParameter("@Mode", "Update");
            parameter[1] = new SqlParameter("@DTHeaderID", createDistributorTargetDto.DTHeaderID);
            parameter[2] = new SqlParameter("@ProductID", createDistributorTargetDto.ProductID);
            parameter[3] = new SqlParameter("@Tonns", createDistributorTargetDto.Tonns);
            parameter[4] = new SqlParameter("@Revenue", createDistributorTargetDto.Revenue);
            parameter[5] = new SqlParameter("@Percentage", createDistributorTargetDto.Percentage);
            parameter[6] = new SqlParameter("@FromYearID", createDistributorTargetDto.FromYearID);
            parameter[7] = new SqlParameter("@ToYearID", createDistributorTargetDto.ToYearID);
            parameter[8] = new SqlParameter("@LevelID", createDistributorTargetDto.LevelID);
            parameter[9] = new SqlParameter("@TargetID", createDistributorTargetDto.ASMTargetID);
            parameter[10] = new SqlParameter("@DistributorID", createDistributorTargetDto.DistributorID);
            parameter[11] = new SqlParameter("@StatusID", createDistributorTargetDto.StatusID);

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



        public DataSet UpdateDistributorTargetDetail(CreateDistributorTargetDto createDistributorTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "InsertDistributorTargetDetail";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@Mode", "Update");
            parameter[1] = new SqlParameter("@DTHeaderID", createDistributorTargetDto.DTHeaderID);
            parameter[2] = new SqlParameter("@ProductID", createDistributorTargetDto.ProductID);
            parameter[3] = new SqlParameter("@Tonns", createDistributorTargetDto.Tonns);
            parameter[4] = new SqlParameter("@Revenue", createDistributorTargetDto.Revenue);
            parameter[5] = new SqlParameter("@Percentage", createDistributorTargetDto.Percentage);
            parameter[6] = new SqlParameter("@OriginalTonns", createDistributorTargetDto.OriginalTonns);
            parameter[7] = new SqlParameter("@OriginalRevenue", createDistributorTargetDto.OrginalRevenue);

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


        public DataSet Get_BalancePercentage(int productid, int asmtargetid)
        {
            DataSet ds1 = new DataSet();
            string sp_name = "pro_cems_BalanceTargetPercentage_CreateDistributor";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ASMTargetID", asmtargetid);
            parameter[1] = new SqlParameter("@ProductID", productid);

            try
            {
                ds1 = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return ds1;

        }


        public DataSet FillDistributorTargetListGrid(int userid)
        {

            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_FillGrid_DistributorTargetList";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@userid", userid);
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


        public DataSet GetDistributorHeaderDataById(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetHeaderData_CreateDistributor";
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


        public DataSet GetDistributorTonnsRevenue(int id, string productid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetDistributorTonnsRevenue_CreateDistributor";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@DTHeaderID", id);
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

        public DataSet FillGridForDistributionCreation()
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "Pro_CEMS_CreatedASMTargetList_DistributorTarget";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@operation", "FillGrid");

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


        public DataSet GetDistributorDetailDataById(int idtarget, string productid, int PreYear1id, int PreYear2id, int CurrentYearid, int dealerid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetDetailData_CreateDistributor";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@NationalTargetID", idtarget);
            parameter[1] = new SqlParameter("@ProductID", productid);
            parameter[2] = new SqlParameter("@PreYear1id", PreYear1id);
            parameter[3] = new SqlParameter("@PreYear2id", PreYear2id);
            parameter[4] = new SqlParameter("@CurrentYearid", CurrentYearid);
            parameter[5] = new SqlParameter("@DealerId", dealerid);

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


        public DataSet GetData(int idtarget, string productid, int PreYear1id, int PreYear2id, int CurrentYearid, int dealerid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "GetData_CreateDistributor";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@NationalTargetID", idtarget);
            parameter[1] = new SqlParameter("@ProductID", productid);
            parameter[2] = new SqlParameter("@PreYear1id", PreYear1id);
            parameter[3] = new SqlParameter("@PreYear2id", PreYear2id);
            parameter[4] = new SqlParameter("@CurrentYearid", CurrentYearid);
            parameter[5] = new SqlParameter("@DealerId", dealerid);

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


        public DataSet GetDistributorLastYearTonnsRevenue(int Previous1yearid, int distributorid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_ShowDistributorLastyearTonnsRevenue";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@Lastyearid", Previous1yearid);
            parameter[1] = new SqlParameter("@DistributorID", distributorid);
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

        public DataSet GetStatus()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "FillStatus_Target";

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

        public DataSet GetPreviousDataNew(string ProductID, string FromMonthID, string FromYearID, string ToMonthID, string ToYearID,string DealerId)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_NewGetPreviousData_DistributorTarget";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@ProductID", ProductID);
            parameter[1] = new SqlParameter("@FromMonthID", FromMonthID);
            parameter[2] = new SqlParameter("@FromYearID", FromYearID);
            parameter[3] = new SqlParameter("@ToMonthID", ToMonthID);
            parameter[4] = new SqlParameter("@ToYearID", ToYearID);
            parameter[5] = new SqlParameter("@DealerId", DealerId);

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

        public DataSet GetCurrentYearData(int NationalTargetID, string ProductID, int FromYearID,int DealerId)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetCurrentTonnsRevenue_DistributorTarget";
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@NationalTargetID", NationalTargetID);
            parameter[1] = new SqlParameter("@ProductID", ProductID);
            parameter[2] = new SqlParameter("@FromYearID", FromYearID);
            parameter[3] = new SqlParameter("@DealerId", DealerId);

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

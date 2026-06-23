
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace CEMS.DataAccess
{
    public class CreateNationalTargetDataAccess
    {
        public DataSet GetYear()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select  YearID,Year From YearMaster";

            ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            return ds1;
        }


        public DataSet GetMethod()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select  ID,Title From TargetStatus";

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


        public DataSet GetLevel()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select  ID,Levelname From Level where ID=1";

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

        public DataSet FillGridForASmCreation1(string lblID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "Pro_CEMS_CreatedNationalTargetList";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@operation", "Edit");
            parameter[1] = new SqlParameter("@NationalTargetID", lblID);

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

        public DataSet GetMonth()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select  ID,MonthName From MonthNumber";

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

        public DataSet GetNationalDetailsById(string id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "cems_pro_SetItemDetails_CreateAsm";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@NationalTargetID", id);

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
            DataSet ds1 = new DataSet();
            string strQuery = "select ID,Title From TargetStatus";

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


        public DataSet Get_Details()
        {

            string sp_name = "GetDetails";
            DataSet dsDetails = new DataSet();


            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;


        }

        public DataSet GetNationalTonnsRevenue(int nationaltargetid, int productid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetNationalTonnsRevenue_CreateNational";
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


        public DataSet InsertNationalTarget(CreateNationalTargetDto createNationalTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "CEMS_Pro_InsertNationalTargetHeader";
            SqlParameter[] parameter = new SqlParameter[12];
            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@HeaderID", createNationalTargetDto.ID);
            parameter[2] = new SqlParameter("@TargetName", createNationalTargetDto.TargetName);
            parameter[3] = new SqlParameter("@MethodID", createNationalTargetDto.MethodID);
            parameter[4] = new SqlParameter("@LevelID", createNationalTargetDto.LevelID);
            parameter[5] = new SqlParameter("@FromYearID", createNationalTargetDto.FromYearID);
            parameter[6] = new SqlParameter("@ToYearID", createNationalTargetDto.ToYearID);
            parameter[7] = new SqlParameter("@StatusID", createNationalTargetDto.StatusID);
            parameter[8] = new SqlParameter("@AssignToLevelID", createNationalTargetDto.AssignToLevelID);
            parameter[9] = new SqlParameter("@FromMonthID", createNationalTargetDto.FromMonthID);
            parameter[10] = new SqlParameter("@ToMonthID", createNationalTargetDto.ToMonthID);
            parameter[11] = new SqlParameter("@CurrentyearTargetTonn", createNationalTargetDto.CurrentyearTonns);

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


        public int UpdateNationalTarget(CreateNationalTargetDto createNationalTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "CEMS_Pro_InsertNationalTargetHeader";
            SqlParameter[] parameter = new SqlParameter[11];
            parameter[0] = new SqlParameter("@Mode", "Update");
            parameter[1] = new SqlParameter("@HeaderID", createNationalTargetDto.ID);
            parameter[2] = new SqlParameter("@TargetName", createNationalTargetDto.TargetName);
            parameter[3] = new SqlParameter("@MethodID", createNationalTargetDto.MethodID);
            parameter[4] = new SqlParameter("@LevelID", createNationalTargetDto.LevelID);
            parameter[5] = new SqlParameter("@FromYearID", createNationalTargetDto.FromYearID);
            parameter[6] = new SqlParameter("@ToYearID", createNationalTargetDto.ToYearID);
            parameter[7] = new SqlParameter("@StatusID", createNationalTargetDto.StatusID);
            parameter[8] = new SqlParameter("@FromMonthID", createNationalTargetDto.FromMonthID);
            parameter[9] = new SqlParameter("@ToMonthID", createNationalTargetDto.ToMonthID);
            parameter[10] = new SqlParameter("@CurrentyearTargetTonn", createNationalTargetDto.CurrentyearTonns);

            try
            {
                result = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return result;
        }



        public DataSet InsertNationalTargetDetail(CreateNationalTargetDto createNationalTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "CEMS_Pro_InsertNationalTargetDetail";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@NationalTargetID", createNationalTargetDto.NationalTargetID);
            parameter[2] = new SqlParameter("@ProductID", createNationalTargetDto.ProductID);
            parameter[3] = new SqlParameter("@Tonns", createNationalTargetDto.Tonns);
            parameter[4] = new SqlParameter("@Revenue", createNationalTargetDto.Revenue);
            parameter[5] = new SqlParameter("@LastyearPercentage", createNationalTargetDto.LastyearPercentage);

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


        public DataSet UpdateNationalTargetDetail(CreateNationalTargetDto createNationalTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "CEMS_Pro_InsertNationalTargetDetail";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@Mode", "Update");
            parameter[1] = new SqlParameter("@NationalTargetID", createNationalTargetDto.NationalTargetID);
            parameter[2] = new SqlParameter("@ProductID", createNationalTargetDto.ProductID);
            parameter[3] = new SqlParameter("@Tonns", createNationalTargetDto.Tonns);
            parameter[4] = new SqlParameter("@Revenue", createNationalTargetDto.Revenue);
            parameter[5] = new SqlParameter("@LastyearPercentage", createNationalTargetDto.LastyearPercentage);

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


        public DataSet FillGridDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "Pro_CEMS_GridDetail";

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


        public DataSet GetHeaderDataById(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "GetHeaderData";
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


        public DataSet FillGridForASmCreation()
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "Pro_CEMS_CreatedNationalTargetList";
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


        public DataSet GetDetailDataById(int id, string productid, int previous1id, int previous2id, int FromMonthID, int ToMonthID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "GetDetailData";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@NationalTargetID", id);
            parameter[1] = new SqlParameter("@ProductID", productid);
            parameter[2] = new SqlParameter("@PreYear1", previous1id);
            parameter[3] = new SqlParameter("@PreYear2", previous2id);
            parameter[4] = new SqlParameter("@FromMonthID", FromMonthID);
            parameter[5] = new SqlParameter("@ToMonthID", ToMonthID);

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

        public DataSet GetYear(string Yearid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_CEMS_GetDropDownYear";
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


        public DataSet GetMRP(CreateNationalTargetDto createNationalTargetDto)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetMRP_CreateNationalTarget";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@ItemID", createNationalTargetDto.ItemID);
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

        public DataSet GetDetails(string PreYear1, string PreYear2, int ProductID, int FromMonthID, int ToMonthID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "GetData";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@PreYear1", PreYear1);
            parameter[1] = new SqlParameter("@PreYear2", PreYear2);
            parameter[2] = new SqlParameter("@ProductID", ProductID);
            parameter[3] = new SqlParameter("@FromMonthID", FromMonthID);
            parameter[4] = new SqlParameter("@ToMonthID", ToMonthID);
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


        public DataSet GetPrevious1Year(string Yearid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_CEMS_GetPrevious1Year";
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


        public DataSet GetPreviousDataNew(string ProductID, string FromMonthID, string FromYearID, string ToMonthID, string ToYearID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_NewGetPreviousData_NationalTarget";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@ProductID", ProductID);
            parameter[1] = new SqlParameter("@FromMonthID", FromMonthID);
            parameter[2] = new SqlParameter("@FromYearID", FromYearID);
            parameter[3] = new SqlParameter("@ToMonthID", ToMonthID);
            parameter[4] = new SqlParameter("@ToYearID", ToYearID);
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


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
    public class CreateAsmTargetDataAccess
    {

        //public DataSet GetASMName(string UserID)
        //{
        //    DataSet dsDetails = new DataSet();
        //    string sp_name = "pro_cems_GetAsmName";
        //    SqlParameter[] sp_para = new SqlParameter[1];
        //    sp_para[0] = new SqlParameter("@UserID", UserID);
        //    try
        //    {
        //        dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, sp_para);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return dsDetails;

        //}


        public DataSet GetASMName()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetAsmName";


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



        public DataSet GetLevel()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "FillLevelDdl";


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


        public DataSet GetYear1()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "FillYearDdl";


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


        public DataSet GetYear2()
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "FillYearDdl2";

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

        public DataSet FillAsmListGrid()
        {

            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_FillGrid_AsmList";
            //SqlParameter[] sp_para = new SqlParameter[1];
            //sp_para[0] = new SqlParameter("@asmid", asmid);
            //try
            //{
            //    dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, sp_para);
            //}
            //catch (Exception)
            //{
            //    throw;
            //}
            //return dsDetails;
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


        public DataSet GetTargetName(string id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetTargetName_CreateASMTarget";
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


        public DataSet GetTargetNameForEdit(string id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetTargetName_EditASMTarget";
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


        public DataSet GetYear(string Yearid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_CEMS_GetDropDownYear_CreateASM";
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


        public DataSet Get_NationalDetails(string NationlTargetID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_CEMS_GetNationalDetail_CreateAsm";
            SqlParameter[] parameter = new SqlParameter[1];
            //parameter[0] = new SqlParameter("@UserID", UserId);
            parameter[0] = new SqlParameter("@NationlTargetID", NationlTargetID);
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


        public DataSet GetAsmTonnsRevenue(int asmtargetid, int productid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetAsmTonnsRevenue_CreateAsm";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@AsmTargetId", asmtargetid);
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


        public DataSet UpdateLockStatus(string Targetname, string LockBy, string lockStatus)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "Pro_CEMS_LockStatus_CreateASM";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@LockStatus", lockStatus);
            parameter[1] = new SqlParameter("@LockBy", LockBy);
            parameter[2] = new SqlParameter("@Targetname", Targetname);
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


        public DataSet CheckLockStatus(CreateAsmTargetDto createAsmTargetDto)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "Pro_CEMS_CheckLockStatus_CreateASM";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@TargetID", createAsmTargetDto.targetid);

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



        public DataSet InsertAsmTargetHeader(CreateAsmTargetDto createAsmTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertAsmTargetHeader";
            SqlParameter[] parameter = new SqlParameter[11];
            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@HeaderID", createAsmTargetDto.ID);
            parameter[2] = new SqlParameter("@NationalTargetID", createAsmTargetDto.NationalTargetID);
            parameter[3] = new SqlParameter("@LevelID", createAsmTargetDto.LevelID);
            parameter[4] = new SqlParameter("@FromYearID", createAsmTargetDto.FromYearID);
            parameter[5] = new SqlParameter("@ToYearID", createAsmTargetDto.ToYearID);
            parameter[6] = new SqlParameter("@ASMID", createAsmTargetDto.ASMID);
            parameter[7] = new SqlParameter("@StatusID", createAsmTargetDto.StatusID);
            parameter[8] = new SqlParameter("@AssignToLevelID", 3);
            parameter[9] = new SqlParameter("@FromMonthID", createAsmTargetDto.FromMonthID);
            parameter[10] = new SqlParameter("@ToMonthID", createAsmTargetDto.ToMonthID);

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


        public int UpdateAsmTargetHeader(CreateAsmTargetDto createAsmTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertAsmTargetHeader";
            SqlParameter[] parameter = new SqlParameter[10];
            parameter[0] = new SqlParameter("@Mode", "Update");
            parameter[1] = new SqlParameter("@HeaderID", createAsmTargetDto.ID);
            parameter[2] = new SqlParameter("@NationalTargetID", createAsmTargetDto.NationalTargetID);
            parameter[3] = new SqlParameter("@LevelID", createAsmTargetDto.LevelID);
            parameter[4] = new SqlParameter("@FromYearID", createAsmTargetDto.FromYearID);
            parameter[5] = new SqlParameter("@ToYearID", createAsmTargetDto.ToYearID);
            parameter[6] = new SqlParameter("@ASMID", createAsmTargetDto.ASMID);
            parameter[7] = new SqlParameter("@StatusID", createAsmTargetDto.StatusID);
            parameter[8] = new SqlParameter("@FromMonthID", createAsmTargetDto.FromMonthID);
            parameter[9] = new SqlParameter("@ToMonthID", createAsmTargetDto.ToMonthID);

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



        public DataSet InsertAsmTargetDetail(CreateAsmTargetDto createAsmTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Pro_CEMS_InsertASMTargetDetail";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@ASMTargetID", createAsmTargetDto.AsmTargetID);
            parameter[2] = new SqlParameter("@ProductID", createAsmTargetDto.ProductID);
            parameter[3] = new SqlParameter("@Tonns", createAsmTargetDto.Tonns);
            parameter[4] = new SqlParameter("@Revenue", createAsmTargetDto.Revenue);
            parameter[5] = new SqlParameter("@Percentage", createAsmTargetDto.percentage);
            parameter[6] = new SqlParameter("@OriginalTonns", createAsmTargetDto.OriginalTonns);
            parameter[7] = new SqlParameter("@OriginalRevenue", createAsmTargetDto.OriginalRevenue);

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

        public DataSet UpdateAsmTargetDetail(CreateAsmTargetDto createAsmTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Pro_CEMS_InsertASMTargetDetail";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@Mode", "Update");
            parameter[1] = new SqlParameter("@AsmTargetID", createAsmTargetDto.AsmTargetID);
            parameter[2] = new SqlParameter("@ProductID", createAsmTargetDto.ProductID);
            parameter[3] = new SqlParameter("@Tonns", createAsmTargetDto.Tonns);
            parameter[4] = new SqlParameter("@Revenue", createAsmTargetDto.Revenue);
            parameter[5] = new SqlParameter("@Percentage", createAsmTargetDto.percentage);
            parameter[6] = new SqlParameter("@OriginalTonns", createAsmTargetDto.OriginalTonns);
            parameter[7] = new SqlParameter("@OriginalRevenue", createAsmTargetDto.OriginalRevenue);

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


        public DataSet GetAsmHeaderDataById(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetHeaderData_CreateAsm";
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


        public DataSet GetAsmDetailDataById(int id, string productid, int PreYear1id, int PreYear2id, int CurrentYearid, int FromMonthid, int ToMonthid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetDetailData_CreateAsm";
            SqlParameter[] parameter = new SqlParameter[7];
            parameter[0] = new SqlParameter("@NationalTargetID", id);
            parameter[1] = new SqlParameter("@ProductID", productid);
            parameter[2] = new SqlParameter("@PreYear1id", PreYear1id);
            parameter[3] = new SqlParameter("@PreYear2id", PreYear2id);
            parameter[4] = new SqlParameter("@CurrentYearid", CurrentYearid);
            parameter[5] = new SqlParameter("@FromMonthid", FromMonthid);
            parameter[6] = new SqlParameter("@ToMonthid", ToMonthid);

            //parameter[5] = new SqlParameter("@userid", userid);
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


        public DataSet GetBalancePercentage(int productid, int nationaltargetid)
        {
            DataSet ds1 = new DataSet();
            string sp_name = "pro_cems_BalanceTargetPercentage_CreateASM";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@NationalTargetID", nationaltargetid);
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

        public DataSet GetASMLastYearTonnsRevenue(int Previous1yearid,int asmid,int itemid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_ShowASMLastyearTonnsRevenue";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@Lastyearid", Previous1yearid);
            parameter[1] = new SqlParameter("@ASMID", asmid);
            parameter[2] = new SqlParameter("@Productid", itemid);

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

        public DataSet GetDetails(string PreYear1id, string PreYear2id, int ProductID, int FromMonthID, int ToMonthID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "GetData_createASM";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@PreYear1id", PreYear1id);
            parameter[1] = new SqlParameter("@PreYear2id", PreYear2id);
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

        public DataSet GetPreviousDataNew(string ProductID, string FromMonthID, string FromYearID, string ToMonthID, string ToYearID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_NewGetPreviousData_ASMTarget";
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

        public DataSet GetCurrentYearData(int NationalTargetID, string ProductID, int FromYearID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetCurrentTonnsRevenue";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@NationalTargetID", NationalTargetID);
            parameter[1] = new SqlParameter("@ProductID", ProductID);
            parameter[2] = new SqlParameter("@FromYearID", FromYearID);
       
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

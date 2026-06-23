using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using CEMS.DTO;



namespace DataAccess
{
    public class ASMFeedBackDataAccess
    {
        public DataSet FillGridForASmFeedBack(string userid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "AsmTargetCreatedList_AsmFeedBackList";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@operation", "FillGrid");
            parameter[1] = new SqlParameter("@userid", userid);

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


        public DataSet FillGridForEditOfASmFeedBack(string userid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_ASMFeedBackListForEdit";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@userid", userid);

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


        public DataSet GetASMName(string UserID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetAsmName_AsmFeedBack";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@UserID", UserID);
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


        public DataSet GetDetailOfPreviousYear(int id, string productid, int PreYear1id, int PreYear2id, int CurrentYearid, int userid, int FromMonthid, int ToMonthid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetDetailData_ASMFeedBack";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@NationalTargetID", id);
            parameter[1] = new SqlParameter("@ProductID", productid);
            parameter[2] = new SqlParameter("@PreYear1id", PreYear1id);
            parameter[3] = new SqlParameter("@PreYear2id", PreYear2id);
            parameter[4] = new SqlParameter("@CurrentYearid", CurrentYearid);
            parameter[5] = new SqlParameter("@userid", userid);
            parameter[6] = new SqlParameter("@FromMonthid", FromMonthid);
            parameter[7] = new SqlParameter("@ToMonthid", ToMonthid);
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

        public DataSet FillGrid(string ID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_CEMS_GetNationalDetail_CreateASMFeedBack";
            SqlParameter[] parameter = new SqlParameter[1];
            //parameter[0] = new SqlParameter("@UserID", UserId);
            parameter[0] = new SqlParameter("@ID", ID);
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


        public DataSet InsertAsmFeedBackHeader(CreateAsmTargetDto createAsmTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertUpdateASMFeedBack_ASMFeedBack";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@NationalTargetID", createAsmTargetDto.NationalTargetID);
            parameter[2] = new SqlParameter("@LevelID", createAsmTargetDto.LevelID);
            parameter[3] = new SqlParameter("@FromYearID", createAsmTargetDto.FromYearID);
            parameter[4] = new SqlParameter("@ToYearID", createAsmTargetDto.ToYearID);
            parameter[5] = new SqlParameter("@ASMID", createAsmTargetDto.ASMID);
            parameter[6] = new SqlParameter("@StatusID", 1);
            parameter[7] = new SqlParameter("@AssignToLevelID", 4);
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


        public int UpdateAsmFeedBackHeader(CreateAsmTargetDto createAsmTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_InsertUpdateASMFeedBack_ASMFeedBack";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@Mode", "Update");
            parameter[1] = new SqlParameter("@HeaderID", createAsmTargetDto.ID);
            parameter[2] = new SqlParameter("@NationalTargetID", createAsmTargetDto.NationalTargetID);
            parameter[3] = new SqlParameter("@LevelID", createAsmTargetDto.LevelID);
            parameter[4] = new SqlParameter("@FromYearID", createAsmTargetDto.FromYearID);
            parameter[5] = new SqlParameter("@ToYearID", createAsmTargetDto.ToYearID);
            parameter[6] = new SqlParameter("@ASMID", createAsmTargetDto.ASMID);
            parameter[7] = new SqlParameter("@StatusID", 1);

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



        public DataSet InsertAsmFeedBackDetail(CreateAsmTargetDto createAsmTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Pro_CEMS_InsertASMFeedBackDetail_ASMFeedBack";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@ASMFeedBackHeaderID", createAsmTargetDto.ASMFeedBackHeaderID);
            parameter[2] = new SqlParameter("@ProductID", createAsmTargetDto.ProductID);
            parameter[3] = new SqlParameter("@Tonns", createAsmTargetDto.Tonns);
            parameter[4] = new SqlParameter("@Revenue", createAsmTargetDto.Revenue);
            parameter[5] = new SqlParameter("@Percentage", createAsmTargetDto.percentage);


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


        public DataSet UpdateAsmFeedBackDetail(CreateAsmTargetDto createAsmTargetDto)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Pro_CEMS_InsertASMFeedBackDetail_ASMFeedBack";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@Mode", "Update");
            parameter[1] = new SqlParameter("@ASMFeedBackHeaderID", createAsmTargetDto.ASMFeedBackHeaderID);
            parameter[2] = new SqlParameter("@ProductID", createAsmTargetDto.ProductID);
            parameter[3] = new SqlParameter("@Tonns", createAsmTargetDto.Tonns);
            parameter[4] = new SqlParameter("@Revenue", createAsmTargetDto.Revenue);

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


        public DataSet GetTargetNameForEdit(string id)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_cems_GetTargetName_EditASMFeedBack";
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


        public DataSet GetAsmFeedBackTonnsRevenue(int asmtargetid, int productid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetAsmFeedBackTonnsRevenue_EditAsmFeedBack";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ASMTargetID", asmtargetid);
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


        public DataSet FillGridForASmFeedBack1(string lblID, string userid)
        {
            DataSet ds = new DataSet();
            string sp_name = "AsmTargetCreatedList_AsmFeedBackList";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@operation", "Data");
            parameter[1] = new SqlParameter("@NationalTargetID", lblID);
            parameter[2] = new SqlParameter("@userid", userid);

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

        public DataSet NewUpdateASMFeedBack(CreateAsmTargetDto createAsmTargetDto)
        {
            DataSet ds = new DataSet();
            string sp_name = "Pro_cems_UpdateAsmFeedBack";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@Tonns", createAsmTargetDto.Tonns);
            parameter[1] = new SqlParameter("@Revenue", createAsmTargetDto.Revenue);
            parameter[2] = new SqlParameter("@ProductID", createAsmTargetDto.ProductID);
            parameter[3] = new SqlParameter("@ASMTargetID", createAsmTargetDto.ID);
            parameter[4] = new SqlParameter("@StatusID", createAsmTargetDto.StatusID);
            parameter[5] = new SqlParameter("@ID", createAsmTargetDto.ID);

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



        public DataSet UpdateASMFeedBack(CreateAsmTargetDto createAsmTargetDto)
        {
            DataSet ds = new DataSet();
            string sp_name = "UpdateASMTarget";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@StatusID", createAsmTargetDto.StatusID);
            parameter[1] = new SqlParameter("@ID", createAsmTargetDto.ID);
            parameter[2] = new SqlParameter("@ASMID", createAsmTargetDto.ASMID);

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
        public DataSet CheackStatus(int nationaltargetid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_StatusCheack_ASMFeedBack";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@NationalTargetID", nationaltargetid);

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

        public DataSet GetPreviousDataNew(string ProductID, string FromMonthID, string FromYearID, string ToMonthID, string ToYearID,string UserID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_NewGetPreviousData_ASMFeedBack";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@ProductID", ProductID);
            parameter[1] = new SqlParameter("@FromMonthID", FromMonthID);
            parameter[2] = new SqlParameter("@FromYearID", FromYearID);
            parameter[3] = new SqlParameter("@ToMonthID", ToMonthID);
            parameter[4] = new SqlParameter("@ToYearID", ToYearID);
            parameter[5] = new SqlParameter("@userid", UserID);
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

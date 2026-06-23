using CEMS.DTO;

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
    public class DistributorFeedBackDataAccess
    {
        CreateDistributorTargetDto createDistributorTargetDto = new CreateDistributorTargetDto();

        public DataSet FillDistributorFeedbackListGrid(string dealerid)
        {

            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_FillGrid_DistributorFeedBackList";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@DealerID", dealerid);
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


        public DataSet GetAsmName(string dealerid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetASMName_DistributorFeedback";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@dealerid", dealerid);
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


        public DataSet GetDistributorName(string dealerid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetDistributorName_DistributorFeedBack";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@dealerid", dealerid);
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


        public DataSet GetDistributorDetails(string dealerid, string asmtargetid)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "pro_CEMS_GetASMDetail_CreateDistributorFeedback";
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

        public DataSet GetDistributorDetailDataById(int idtarget, string productid, int PreYear1id, int PreYear2id, int CurrentYearid, int dealerid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetDetailData_CreateDistributorFeedBack";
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

        public DataSet NewUpdateDistributorFeedBack(CreateDistributorTargetDto createDistributorTargetDto)
        {
            DataSet ds = new DataSet();
            string sp_name = "Pro_cems_UpdateDistributorFeedBack";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@Tonns", createDistributorTargetDto.Tonns);
            parameter[1] = new SqlParameter("@Revenue", createDistributorTargetDto.Revenue);
            parameter[2] = new SqlParameter("@ProductID", createDistributorTargetDto.ProductID);
            parameter[3] = new SqlParameter("@DTHeaderID", createDistributorTargetDto.DTHeaderID);
            parameter[4] = new SqlParameter("@StatusID", createDistributorTargetDto.StatusID);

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

        public DataSet UpdateDistributorFeedBack(CreateDistributorTargetDto createDistributorTargetDto)
        {
            DataSet ds = new DataSet();
            string sp_name = "pro_cems_updateDistiorfeedback_target";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@StatusID", createDistributorTargetDto.StatusID);
            parameter[1] = new SqlParameter("@DistributorID", createDistributorTargetDto.DistributorID);
            parameter[2] = new SqlParameter("@ID", createDistributorTargetDto.ID);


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

        public DataSet CheackStatus_distributor(int asmtargetid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_StatusCheack_DistributorFeedBack";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ASMTargetID", asmtargetid);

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

        public DataSet GetPreviousDataNew(string ProductID, string FromMonthID, string FromYearID, string ToMonthID, string ToYearID, string DealerId, string NationalTargetID)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_NewGetPreviousData_DistributorFeedback";
            SqlParameter[] parameter = new SqlParameter[7];
            parameter[0] = new SqlParameter("@ProductID", ProductID);
            parameter[1] = new SqlParameter("@FromMonthID", FromMonthID);
            parameter[2] = new SqlParameter("@FromYearID", FromYearID);
            parameter[3] = new SqlParameter("@ToMonthID", ToMonthID);
            parameter[4] = new SqlParameter("@ToYearID", ToYearID);
            parameter[5] = new SqlParameter("@DealerId", DealerId);
            parameter[6] = new SqlParameter("@NationalTargetID", NationalTargetID);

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

        public DataSet GetDistributorPreviousData( string productid, int PreYear1id, int dealerid)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "pro_cems_GetDistributorPreviousData_DTFeedBack";
            SqlParameter[] parameter = new SqlParameter[3];
            
            parameter[0] = new SqlParameter("@ProductID", productid);
            parameter[1] = new SqlParameter("@PreYear1id", PreYear1id);
            parameter[2] = new SqlParameter("@DealerId", dealerid);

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

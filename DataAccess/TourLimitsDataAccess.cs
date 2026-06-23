using CEMS.DTO;
using CEMS.IDataAccess;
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
    public class TourLimitsDataAccess : ITourLimitsDataAccess
    {
        public DataSet FillGrid()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_TourLimits";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation","ShowGrid");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery,sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }
    public DataSet GetDescription(TourLimitsDTO tourTypeDTO)
        {
            DataSet ds = new DataSet();
        string strQuery = "Proc_DML_TourLimits";
        SqlParameter[] sp_para = new SqlParameter[2];
        sp_para[0] = new SqlParameter("@Designations",tourTypeDTO.Designation);
        sp_para[1] = new SqlParameter("@Operation","FillDataInTextControl");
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
        public DataSet FillTourLimitsDropdown()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_TourLimits";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation","FillDataInDropdown");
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
        public DataSet FillTourType()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_TourLimits";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation","FillDataInDDLTourType");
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
        public DataSet ModeOfTransportBind()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_TourLimits";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation","FillDataInDDLModeOfTransport");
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
        public DataSet FillTransportType()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_TourLimits";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation","FillDataInDDLTransportType");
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
        public bool INSERTTourLimits(TourLimitsDTO tourLimitsDTO)
        {

            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_TourLimits";
            SqlParameter[] parameter = new SqlParameter[7];
            parameter[0] = new SqlParameter("@Designation", tourLimitsDTO.Designation);
            parameter[1] = new SqlParameter("@Description", tourLimitsDTO.Description);
            parameter[2] = new SqlParameter("@TourType", tourLimitsDTO.TourType);
            parameter[3] = new SqlParameter("@TransportType",tourLimitsDTO.TransportType);
            parameter[4] = new SqlParameter("@ModeOfTransport",tourLimitsDTO.ModeOfTransport);
            parameter[5] = new SqlParameter("@DailyLimit", tourLimitsDTO.DailyLimit);
          
            parameter[6] = new SqlParameter("@Operation", "INSERTTourLimits");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }
        public bool UpdateTourLimits(TourLimitsDTO tourLimitsDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_TourLimits";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@Designation",tourLimitsDTO.Designation);
            parameter[1] = new SqlParameter("@Description",tourLimitsDTO.Description);
            parameter[2] = new SqlParameter("@TourType",tourLimitsDTO.TourType);
            parameter[3] = new SqlParameter("@TransportType",tourLimitsDTO.TransportType);
            parameter[4] = new SqlParameter("@ModeOfTransport", tourLimitsDTO.ModeOfTransport);
            parameter[5] = new SqlParameter("@DailyLimit",tourLimitsDTO.DailyLimit);
            parameter[6] = new SqlParameter("@ID",tourLimitsDTO.ID);
            parameter[7] = new SqlParameter("@Operation","UpdateTourLimits");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }
        public int ActivateDeactivate(TourLimitsDTO tourLimitsDTO)
        {
            string sp_name = "Proc_DML_TourLimits";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ID", tourLimitsDTO.ID);
            parameter[1] = new SqlParameter("@IsActive", tourLimitsDTO.status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;

        }
        //public DataSet CheckData(TourLimitsDTO tourLimitsDTO)
        //{
        //    DataSet ds = new DataSet();
        //    string strQuery = "Proc_DML_TourLimits";
        //    SqlParameter[] param = new SqlParameter[4];
        //    param[0] = new SqlParameter("@Designation", tourLimitsDTO.Designation);
        //    param[1] = new SqlParameter("@TourType", tourLimitsDTO.TourType);
        //    param[2] = new SqlParameter("@TransportType", tourLimitsDTO.TransportType);
        //    param[3] = new SqlParameter("@Operation", "CheckRecord");
        //    try
        //    {
        //        ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return ds;

        //}

    }
}

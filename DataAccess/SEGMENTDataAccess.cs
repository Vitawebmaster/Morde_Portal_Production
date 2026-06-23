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
    public class SEGMENTDataAccess : ISEGMENTDataAccess
    {
        public bool INSERTSEGMENT(SEGMENTDTO sEGMENTDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_SEGMENT1";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@Segment", sEGMENTDTO.Segment);
            parameter[1] = new SqlParameter("@Description", sEGMENTDTO.Description);
            parameter[2] = new SqlParameter("@Segment2", sEGMENTDTO.Segment2);
            parameter[3] = new SqlParameter("@Segment2ID", sEGMENTDTO.Segment2ID);
            parameter[4] = new SqlParameter("@Operation", "INSERTSEGMENT");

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
        public DataSet cpccus1()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_SEGMENT1";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ShowAllGrid1");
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
        public bool ActivateDeactivate(SEGMENTDTO sEGMENTDTO)
        {
            string sp_name = "Proc_DML_SEGMENT1";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ID", sEGMENTDTO.ID);
            parameter[1] = new SqlParameter("@IsActive", sEGMENTDTO.status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
        public bool Update(SEGMENTDTO sEGMENTDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_DML_SEGMENT1";

            SqlParameter[] parameter = new SqlParameter[6];

            parameter[0] = new SqlParameter("@ID", sEGMENTDTO.ID);
            parameter[1] = new SqlParameter("@Segment", sEGMENTDTO.Segment);
            parameter[2] = new SqlParameter("@Description", sEGMENTDTO.Description);
            parameter[3] = new SqlParameter("@Segment2", sEGMENTDTO.Segment2);
            parameter[4] = new SqlParameter("@Segment2ID", sEGMENTDTO.Segment2ID);
            parameter[5] = new SqlParameter("@Mode", "Update");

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

        public DataSet FillDD()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_FillDropDown_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillDropDown");

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
    }
}

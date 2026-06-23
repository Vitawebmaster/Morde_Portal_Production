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
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace CEMS.DataAccess
{
    public class StateRegionMappingDataAccess
    {
        public DataSet FillddlState()
        {

            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_StateRegionMapping_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ddlState");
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

        public DataSet FillddlRegionName()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_StateRegionMapping_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ddlRegionName");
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

        public DataSet FillGrid()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_StateRegionMapping_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
           
            sp_para[0] = new SqlParameter("@Operation","ShowGrid");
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

        public bool Insert(StateRegionMappingDTO stateRegionMappingDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_StateRegionMapping4_Web";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@StateID", stateRegionMappingDTO.State);
            parameter[1] = new SqlParameter("@zoneid", stateRegionMappingDTO.RegionName);
           // parameter[2] = new SqlParameter("@Operation", "Insert");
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
    }
}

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
    public class DesignationhierarchyDataAccess
    {
        

        public DataSet FillddlDesignation()
        {

            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_DesignationHira_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation","ddlDesignation");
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

        public DataSet FillddlpDesignation()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_DesignationHira_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ddlpDesignation");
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
            string strQuery = "proc_CEMSRevamp_DML_DesignationHira_Web";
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

        public bool Insert(DesignationhierarchyDTO designationhierarchyDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_designationInsert_Web";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ParentDesignationID", designationhierarchyDTO.ParentDesignationID);
            parameter[1] = new SqlParameter("@ChildDesignationID", designationhierarchyDTO.ChildDesignationID);
            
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

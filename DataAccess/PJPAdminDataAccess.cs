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
  public  class PJPAdminDataAccess
    {
        

        public DataSet FillddlRegionName()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_StateRegionPJPAdmin_Web";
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

        public bool Insert(PJPAdminDTO pJPAdminDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_StateRegionPJPAdmin_Web";
            SqlParameter[] parameter = new SqlParameter[7];
            parameter[0] = new SqlParameter("@CitiesMarketName", pJPAdminDTO.CitiesMarketName);
            parameter[1] = new SqlParameter("@RegionId", pJPAdminDTO.RegionName);
            parameter[2] = new SqlParameter("@FirstMonth", pJPAdminDTO.FirstMonth);
            parameter[3] = new SqlParameter("@SecondMonth", pJPAdminDTO.SecondMonth);
            parameter[4] = new SqlParameter("@ThirdMonth", pJPAdminDTO.ThirdMonth);
            parameter[5] = new SqlParameter("@USERID", pJPAdminDTO.UserID);
            parameter[6] = new SqlParameter("@Operation", "Insert");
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

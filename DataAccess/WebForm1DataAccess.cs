using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;

namespace CEMS.DataAccess
{
    public class WebForm1DataAccess
    {
        public DataSet GetRoles(int RoleId)
        {
            DataSet ds = new DataSet();
            string strQuery = "UserRoleMapping";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@RoleID", RoleId);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }
    }
}

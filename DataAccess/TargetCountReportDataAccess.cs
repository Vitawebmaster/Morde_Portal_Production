using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.Utility.DataAccessUtility;
using System.Data;
using System.Data.SqlClient;


namespace CEMS.DataAccess
{
    public class TargetCountReportDataAccess
    {
       

        public DataSet GetTargetTemplateName()
        {
            DataSet ds = new DataSet();
            string CommandString = "pro_cems_GetTargetTemplateName";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

    }
}

using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.Utility.DataAccessUtility
{
    public class AutoComplete
    {
        public static DataSet FetchAutoComplete(string prefixText,string selectDetails,string storedProcedure)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", selectDetails);
            dsDetails = DBConnection.ExecuteDataSetSPDB(storedProcedure, parameter);
            return dsDetails;
        }
    }
}

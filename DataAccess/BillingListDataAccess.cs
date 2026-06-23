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
   public class BillingListDataAccess:IBillingListDataAccess
    {
       public DataSet FillGV(BillingListDTO billingListDTO)
       {
           DataSet ds = new DataSet();
           //string CommandString = "";//[dbo].[Proc_CEMS_FillGridGRList]
           SqlParameter[] sp = new SqlParameter[7];
           sp[0] = new SqlParameter("@Searchval", billingListDTO.searchval);
           sp[1] = new SqlParameter("@Searchtearm", billingListDTO.searchtearm);
           sp[2] = new SqlParameter("@Searchtearm1", billingListDTO.searchtearm1);
           sp[3] = new SqlParameter("@Searchtearm2", billingListDTO.searchtearm2);
           sp[4] = new SqlParameter("@Fromdate", billingListDTO.Fromdate);
           sp[5] = new SqlParameter("@Todate", billingListDTO.Todate);
           sp[6] = new SqlParameter("@DealerID", billingListDTO.DealerID);

            try
           {
               ds = DBConnection.ExecuteDataSetSPDB("proc_CEMS_BillingList", sp);
           }
           catch (Exception)
           {
               throw;
           }
           return ds;
       }

        public DataSet GetObjectType()
        {

            DataSet dsDetails = new DataSet();

            string strQuery = "pooc_MFPL_ddlObjectType";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }
    }
}

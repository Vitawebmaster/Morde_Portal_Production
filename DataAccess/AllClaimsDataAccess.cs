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
   public class AllClaimsDataAccess
    {
        public DataSet GetAllClaimsGrid(DTO.AllClaimsDTO allclaimsDTO)



        {

            DataSet ds = new DataSet();
            SqlParameter[] sparam = new SqlParameter[1];


            sparam[0] = new SqlParameter("@DealerID", allclaimsDTO.DealerID);
            string CommandString = "Proc_MFPL_GridAllClaims";



            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, sparam);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }


        public DataSet FillDropdown()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_DropBoxproduct";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }


        //public DataSet InsertSAP(DTO.AllClaimsDTO allclaimsDTO)
        //{
        //    DataSet ds = new DataSet();
        //    SqlParameter[] sparam = new SqlParameter[2];
        //    sparam[0] = new SqlParameter("@SAPClaimNo", allclaimsDTO.SAPClaimNo);
        //    sparam[1] = new SqlParameter("@SettlementNo", allclaimsDTO.SettlementNo);

        //    try
        //    {
        //        ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_InsertSAPClaimNo", sparam);
        //    }

        //    catch (Exception)
        //    {

        //        throw;
        //    }

        //    return ds;
        //}
    }
}

using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data.SqlClient;

namespace CEMS.DataAccess
{
    public class MFPLAllClaimsDataAccess
    {
        public DataSet GetAllClaimsGrid()
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_CEMS_MFPL_GridMFPLAllClaims";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }

        //public DataSet Sortbystatus(MFPLAllClaimsDTO mfplAllClaimsDTO)
        //{
        //    DataSet ds = new DataSet();

        //    SqlParameter[] parameter = new SqlParameter[1];

        //    parameter[0] = new SqlParameter("@status", mfplAllClaimsDTO.status);
        //    string CommandString = "Proc_MFPL_GridMFPLAllClaimsSort";
        //    try
        //    {

        //        ds = DBConnection.ExecuteDataSetSPDB(CommandString, parameter);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return ds;
        //}

        public DataSet FillDropdown()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_DropBoxproduct";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }
    }
}

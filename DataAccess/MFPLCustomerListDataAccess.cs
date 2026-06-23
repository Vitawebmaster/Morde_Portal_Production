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
    public class MFPLCustomerListDataAccess
    {
        public DataSet FillGrid()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "CEMS_FillMFPLCustomerGrid_WEB";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;

        }


        public int ActiDeacti(CustomerMasterDTO customermasterDTO)
        {
            int result = 0;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_CustomerMaster_Web";

            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("customerId", customermasterDTO.CustomerID);
            parameter[1] = new SqlParameter("@IsActive", customermasterDTO.Status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");

            try
            {
                RowsAffected = DBConnection.ExecuteNonQuery(sp_name, parameter);

                if (RowsAffected > 0)
                {
                    result = 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
    }
}

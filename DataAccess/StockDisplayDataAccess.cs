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
    public class StockDisplayDataAccess : IStockDisplayDataAccess
    {

        public DataSet SearchStockDisplay(StockDisplayDTO stocklistingdto)
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "proc_CEMSRevamp_SearchStockDisplay_Web";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@FIRSTNAME", stocklistingdto.FIRSTNAME);
            parameter[1] = new SqlParameter("@partnumber", stocklistingdto.partnumber);
            parameter[2] = new SqlParameter("@Description", stocklistingdto.Description);

            try
            {
                dsUsers = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                //dsUsers = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUsers;
        }
       
         
        public DataSet SearchWHNameNo()
        {
            DataSet dsDetails = new DataSet();

            System.Data.SqlClient.SqlParameter[] parameter = new SqlParameter[2];

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSRevamp_SearchWHNameNo_Web");
            return dsDetails;
        }
    }
}

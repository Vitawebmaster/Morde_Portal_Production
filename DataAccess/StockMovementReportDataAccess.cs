using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using CEMS.DTO;
using System.Data.SqlClient;

namespace CEMS.DataAccess
{
    public class StockMovementReportDataAccess : IStockMovementReportDataAccess
    {

        //public DataSet GetWHDetails()
        //{
        //    DataSet ds = new DataSet();
        //    string strQuery = "proc_CEMS_getWHDetails";
        //    try
        //    {
        //        ds = DBConnection.ExecuteDataSetSPDB(strQuery);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return ds;
        //}
        public DataSet GetWHDetails()
        {

            DataSet ds = new DataSet();
            string strQuery = "proc_CEMS_getWHDetails";
            SqlParameter[] param = new SqlParameter[0];
            //param[0] = new SqlParameter("@Operation", "FillWarehouseDD");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
            //DataSet ds = new DataSet();
            //string CommandString = "proc_CEMS_getWHDetails";


            //try
            //{
            //    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString);
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
            //return ds;
        }

        // public DataSet FillWH()
        //{
        //    DataSet ds = new DataSet();
        //    string strQuery = "proc_CEMS_getWHDetails";
        //    try
        //    {
        //        ds = DBConnection.ExecuteDataSetSPDB(strQuery);
        //    }        
        //    catch(Exception )
        //    {
        //        throw;
        //    }
        //    return ds;
        //}

        public DataSet FillGV(StockMovementReportDTO stockMovementReportDTO)
        {
            DataSet ds = new DataSet();
            //string CommandString = "";//[dbo].[Proc_CEMS_FillGridGRList]
            SqlParameter[] sp = new SqlParameter[4];
            //sp[0] = new SqlParameter("@Searchval", stockMovementReportDTO.searchval);
            sp[0] = new SqlParameter("@Searchtearm", stockMovementReportDTO.searchtearm);
            sp[1] = new SqlParameter("@Searchtearm1", stockMovementReportDTO.searchtearm1);

            sp[2] = new SqlParameter("@Fromdate", stockMovementReportDTO.FrmDate);
            sp[3] = new SqlParameter("@Todate", stockMovementReportDTO.TDate);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEM_stockmovementreport", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
    }
}

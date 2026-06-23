using CEMS.DTO;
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
   public class StockAndSalesForDealersDataAccess
    {
        public DataSet GET_ItemDiscription(StockAndSalesForDealersDTO stockAndSalesReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_product_StockReport";//proc_MFPL_DML_AllReport
            SqlParameter[] sp_para = new SqlParameter[1];
          
            sp_para[0] = new SqlParameter("@DealerId", stockAndSalesReportDTO.dealerid);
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

        public DataSet IteMDiscription(StockAndSalesForDealersDTO stockAndSalesReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_product_by_division";//proc_MFPL_DML_AllReport
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@Division", stockAndSalesReportDTO.division);
            sp_para[1] = new SqlParameter("@DealerId", stockAndSalesReportDTO.dealerid);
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
  
        
       
        public DataSet ProductCategory()

        {
            DataSet ds1 = new DataSet();
            string strQuery = "proc_mfpl_productgroup";
            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }


        public DataSet Productdivision()

        {
            DataSet ds1 = new DataSet();
            string strQuery = "proc_mfpl_prodDivision";
            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }


    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using CEMS.IDataAccess;
using System.Data;
using System.Data.SqlClient;
using CEMS.Utility.DataAccessUtility;

namespace CEMS.DataAccess
{
    public class SalesOrderListDataAccess : IsalesOrderListDataAccess
    {
        public DataSet FillSOLGrid(SalesOrderListDTO salesOrderLiistDTO)
        {
            DataSet ds = new DataSet();

            SqlParameter[] parameter = new SqlParameter[9];
            parameter[0] = new SqlParameter("@Dealername", salesOrderLiistDTO.Dealername);
            parameter[1] = new SqlParameter("@Customername", salesOrderLiistDTO.Customername);
            parameter[2] = new SqlParameter("@Status", salesOrderLiistDTO.Status);
            parameter[3] = new SqlParameter("@userID", salesOrderLiistDTO.userID);
            parameter[4] = new SqlParameter("@Salesorderno", salesOrderLiistDTO.Salesorderno);
            parameter[5] = new SqlParameter("@Billno", salesOrderLiistDTO.Billno);
            parameter[6] = new SqlParameter("@FromDate", salesOrderLiistDTO.FromDate);
            parameter[7] = new SqlParameter("@ToDate", salesOrderLiistDTO.ToDate);
            parameter[8] = new SqlParameter("@ObjectTypeID", salesOrderLiistDTO.ObjectType);
            //parameter[8] = new SqlParameter("@OnlyDate", salesOrderLiistDTO.OnlyDate);

            //string strQuery = "[dbo].[CEMS_StockVariance_WEB]";
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("CEMS_SalesOrderListFillGrid_WEB", parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;

        }

        public DataSet FillChart(SalesOrderListDTO salesOrderLiistDTO)
        {
            DataSet chartds = new DataSet();


            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@Dealername", salesOrderLiistDTO.Dealername);
            parameter[1] = new SqlParameter("@Customername", salesOrderLiistDTO.Customername);
            parameter[2] = new SqlParameter("@Status", salesOrderLiistDTO.Status);
            parameter[3] = new SqlParameter("@userID", salesOrderLiistDTO.userID);
            parameter[4] = new SqlParameter("@Salesorderno", salesOrderLiistDTO.Salesorderno);
            parameter[5] = new SqlParameter("@Billno", salesOrderLiistDTO.Billno);
            parameter[6] = new SqlParameter("@FromDate", salesOrderLiistDTO.FromDate);
            parameter[7] = new SqlParameter("@ToDate", salesOrderLiistDTO.ToDate);
            //parameter[8] = new SqlParameter("@OnlyDate", salesOrderLiistDTO.OnlyDate);

            //string strQuery = "[dbo].[CEMS_StockVariance_WEB]";
            try
            {
                chartds = DBConnection.ExecuteDataSetSPDB("[dbo].[CEMS_SalesOrderListFillGrid_WEB]", parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return chartds;
        }

        public DataSet GetObjectType()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "pooc_MFPL_ddlObjectType";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet FillStatus(SalesOrderListDTO salesOrderLiistDTO)
        {
            DataSet ddlDS = new DataSet();


            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ddlStatus", salesOrderLiistDTO.DDLlStatus);


            //string strQuery = "[dbo].[CEMS_StockVariance_WEB]";
            try
            {
                ddlDS = DBConnection.ExecuteDataSetSPDB("[dbo].[CEMS_SalesOrderStatusFillDDL_WEB]", parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return ddlDS;
        }

        public DataSet FilterwiseSOList(string Filters)
        {
            DataSet ds = new DataSet();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@Filters", Filters);
            //parameter[1] = new SqlParameter("@Customername", salesOrderLiistDTO.Customername);
            //parameter[2] = new SqlParameter("@Status", salesOrderLiistDTO.Status);
            //parameter[3] = new SqlParameter("@userID", salesOrderLiistDTO.userID);
            //parameter[4] = new SqlParameter("@Salesorderno", salesOrderLiistDTO.Salesorderno);
            //parameter[5] = new SqlParameter("@Billno", salesOrderLiistDTO.Billno);
            //parameter[6] = new SqlParameter("@FromDate", salesOrderLiistDTO.FromDate);
            //parameter[7] = new SqlParameter("@ToDate", salesOrderLiistDTO.ToDate);
            //parameter[8] = new SqlParameter("@OnlyDate", salesOrderLiistDTO.OnlyDate);

            //string strQuery = "[dbo].[CEMS_StockVariance_WEB]";
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("CEMS_FilterwiseSalesOrderListFillGrid_WEB", parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }
    }



        
}

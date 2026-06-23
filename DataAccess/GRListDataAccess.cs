using CEMS.IDataAccess;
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
    public class GRListDataAccess : IGRListDataAccess
    {
        public DataSet FillGV(GRListDTO grListDTO)
        {

            DataSet ds = new DataSet();
           // string CommandString = "";//[dbo].[Proc_CEMS_FillGridGRList]
            SqlParameter[] sp=new SqlParameter[6];
          //  sp[0] = new SqlParameter("@Searchval", grListDTO.searchval);
            sp[0] = new SqlParameter("@Searchtearm", grListDTO.searchtearm);
            sp[1] = new SqlParameter("@Searchtearm1", grListDTO.searchtearm1);
            sp[2] = new SqlParameter("@Searchtearm2",grListDTO.searchtearm2);
            sp[3] = new SqlParameter("@Fromdate", grListDTO.FromDate);
            sp[4] = new SqlParameter("@Todate", grListDTO.ToDate);
            sp[5] = new SqlParameter("@DealerID", grListDTO.DealerID);
            //sp[3] = new SqlParameter("@Invoicenumber", grListDTO.Invoicenumber);
            //sp[4] = new SqlParameter("@ProductNo", grListDTO.ProductNo);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMS_GRListSearch1",sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet GVListDetails(GRListDTO grListDTO)
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMS_GVListSearch1";

              SqlParameter[] parameter = new SqlParameter[8];
            //parameter[0] = new SqlParameter("@Operation", "UpdateRegion");
            parameter[0] = new SqlParameter("@POID", grListDTO.POID);
            parameter[1] = new SqlParameter("@POCuurentDate", grListDTO.POCuurentDate);
            parameter[2] = new SqlParameter("@GR No", grListDTO.GRNo);
            parameter[3] = new SqlParameter("@GR Date", grListDTO.GRDate);
            parameter[4] = new SqlParameter("@InvoiceNo", grListDTO.InvoiceNo);
            parameter[5] = new SqlParameter("@InvoiceDate", grListDTO.InvoiceDate);
            parameter[6] = new SqlParameter("@ItemID", grListDTO.ItemID);
            parameter[7] = new SqlParameter("@PO Qty", grListDTO.POQty);
            parameter[8] = new SqlParameter("@ReceiptQty", grListDTO.ReceiptQty);

            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet FillGVSearchALL(GRListDTO grListDTO)
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMS_GRListSearchALL";

            SqlParameter[] parameter = new SqlParameter[1];
            //parameter[0] = new SqlParameter("@Operation", "UpdateRegion");
            parameter[0] = new SqlParameter("@DealerID", grListDTO.DealerID);
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }
    }
}

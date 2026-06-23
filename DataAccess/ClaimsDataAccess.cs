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
    public class ClaimsDataAccess : IClaimsDataAccess
    {
        public DataSet InsertClaim(ClaimsDTO ClaimDto)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sparam = new SqlParameter[17];
            sparam[0] = new SqlParameter("@DealerID", ClaimDto.DealerID);
            sparam[1] = new SqlParameter("@DealerName", ClaimDto.DealerName);
            sparam[2] = new SqlParameter("@ClaimType", ClaimDto.ClaimType);
            sparam[3] = new SqlParameter("@BillNo", ClaimDto.BillNo);
            // sparam[4] = new SqlParameter("@CustomerName", ClaimDto.CustomerName);
            sparam[4] = new SqlParameter("@CustomerID", ClaimDto.CustomerID);
            sparam[5] = new SqlParameter("@DiscountAmount", ClaimDto.DiscountAmount);
            sparam[6] = new SqlParameter("@ItemID", ClaimDto.ProductNo);
            sparam[7] = new SqlParameter("@SODate", ClaimDto.SODate);
            sparam[8] = new SqlParameter("@SONo", ClaimDto.SONo);
            sparam[9] = new SqlParameter("@InvoiceAmt", ClaimDto.InvoiceAmt);
            sparam[10] = new SqlParameter("@InvoiceDate", ClaimDto.InvoiceDate);
            sparam[11] = new SqlParameter("@ClaimAmount", ClaimDto.ClaimAmount);
            sparam[12] = new SqlParameter("@Comments", ClaimDto.Comments);
            sparam[13] = new SqlParameter("@ClaimDate", ClaimDto.ClaimDate);
            sparam[14] = new SqlParameter("@Status", ClaimDto.Status);
            //   sparam[15] = new SqlParameter("@ItemID", ClaimDto.ProductNo);
            sparam[15] = new SqlParameter("@DocumentType", "400");
            sparam[16] = new SqlParameter("@ProductQuantity", ClaimDto.ProductQuantity);
            // sparam[18] = new SqlParameter("@CustomerID", ClaimDto.CustomerID);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_InsertClaimData", sparam);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet FillClaimType()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_DropBoxClaimType";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }



        public DataSet GetClaimGrid(ClaimsDTO ClaimDto)
        {
            DataSet ds = new DataSet();

            SqlParameter[] sparam = new SqlParameter[1];


            sparam[0] = new SqlParameter("@DealerID", ClaimDto.DealerID);

            string CommandString = "Proc_MFPL_GridClaim";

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
    }
}

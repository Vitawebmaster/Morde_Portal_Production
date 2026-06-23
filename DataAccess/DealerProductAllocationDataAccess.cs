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
    public class DealerProductAllocationDataAccess
    {
        public DataSet GetProductDetails(DealerProductAllocationDTO dealerProductAllocationDTO)
        {

            DataSet dsDetails = new DataSet();

            string sp_name = "Proc_CEMS_GRIDDPAllocation";
           SqlParameter[] parameter = new SqlParameter[1];

           parameter[0] = new SqlParameter("@StateID", dealerProductAllocationDTO.StateID);


            try
            {

                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;



        }

        public DataSet FillDropdown()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_DropBoxDPAllocation";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public int AllocateProducts(DealerProductAllocationDTO dealerProductAllocationDTO)
        {
            int result = 0;
            DataSet ds = new DataSet();
            int RowsAffected = 0;
            SqlParameter[] parameterParts = new SqlParameter[3];

            parameterParts[0] = new SqlParameter("@ItemID", dealerProductAllocationDTO.ProductID);
            parameterParts[1] = new SqlParameter("@DealerID", dealerProductAllocationDTO.DealerID);
            parameterParts[2] = new SqlParameter("@Status", dealerProductAllocationDTO.status);

            string strQuery = "proc_CEMSMFPL_DealerProductAllocatio";

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameterParts);


            }
            catch (Exception)
            {
                throw;
            }


            return RowsAffected;
        }

        public DataSet GETState(DealerProductAllocationDTO dealerProductAllocationDTO)
        {

            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_DealerName";
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@RegionStateID", dealerProductAllocationDTO.RegionStateID);
 

          

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);

            return dsDetails;
        }

        public DataSet GetDealersProduct(DealerProductAllocationDTO dealerProductAllocationDTO)
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_MFPL_GetDealersProduct";
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@DealerID", dealerProductAllocationDTO.DealerID);
            parameter[1]= new SqlParameter("@ItemId", dealerProductAllocationDTO.ProductID);
            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);

            return dsDetails;
        }

        public int DEAllocateProducts(DealerProductAllocationDTO dealerProductAllocationDTO)
        {
            int result = 0;
            DataSet ds = new DataSet();
            int RowsAffected = 0;
            SqlParameter[] parameterParts = new SqlParameter[3];

            parameterParts[0] = new SqlParameter("@ItemID", dealerProductAllocationDTO.ProductID);
            parameterParts[1] = new SqlParameter("@DealerID", dealerProductAllocationDTO.DealerID);
            parameterParts[2] = new SqlParameter("@Status", dealerProductAllocationDTO.status);

            string strQuery = "proc_CEMSMFPL_DealerProductDEAllocation";

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameterParts);


            }
            catch (Exception)
            {
                throw;
            }


            return RowsAffected;
        }

        public DataSet sortdealerproduct(DealerProductAllocationDTO dealerProductAllocationDTO)
        {
            DataSet dsDetails = new DataSet();

            string sp_name = "Proc_CEMS_SortDealerProducts";
            SqlParameter[] parameter = new SqlParameter[1];

         
            parameter[0] = new SqlParameter("@DealerID", dealerProductAllocationDTO.DealerID);


            try
            {

                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;

        }

        public DataSet Sortbystatus(DealerProductAllocationDTO dealerProductAllocationDTO)
        {
            DataSet dsDetails = new DataSet();

            string sp_name = "Proc_CEMS_SortByStatus";
            SqlParameter[] parameter = new SqlParameter[2];


            parameter[0] = new SqlParameter("@DealerID", dealerProductAllocationDTO.DealerID);
            parameter[1] = new SqlParameter("@Status", dealerProductAllocationDTO.status);



            try
            {

                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;

        }
    }
}

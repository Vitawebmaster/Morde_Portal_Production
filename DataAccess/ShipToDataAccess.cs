using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class ShipToDataAccess
    {
        public DataSet FillRegion()
        {

            //string strQuery = "proc_CEMSRevamp_FillRegion_Web";

            DataSet ds1 = new DataSet();
            string strQuery = "select Region_Code,State from StateMaster where  IsActive=1 order by WhenEntered desc";
            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;

        }
        public DataSet InsertShiptoDetails(ShiptoDTO shipttoDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Proc_MFPL_InsertCustomerShipToDetails";

            SqlParameter[] parameter = new SqlParameter[9];

            parameter[0] = new SqlParameter("@CustomerID", shipttoDTO.CustomerID);
            parameter[1] = new SqlParameter("@Address1", shipttoDTO.Address1);
            parameter[2] = new SqlParameter("@Address2", shipttoDTO.Address2);
            parameter[3] = new SqlParameter("@Location", shipttoDTO.Location);
            parameter[4] = new SqlParameter("@StateID", shipttoDTO.StateID);
            parameter[5] = new SqlParameter("@DistrictID", shipttoDTO.District);
            parameter[6] = new SqlParameter("@MobilNo", shipttoDTO.MobileNo);
            parameter[7] = new SqlParameter("@PhonNo", shipttoDTO.PhoneNo);
            parameter[8] = new SqlParameter("@ShipToName", shipttoDTO.shiptoName);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public bool UpdateShipToDetails(ShiptoDTO shipttoDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_UpdateShipToDetail";
            SqlParameter[] parameter = new SqlParameter[10];

            parameter[0] = new SqlParameter("@CustomerID", shipttoDTO.CustomerID);
            parameter[1] = new SqlParameter("@Address1", shipttoDTO.Address1);
            parameter[2] = new SqlParameter("@Address2", shipttoDTO.Address2);
            parameter[3] = new SqlParameter("@Location", shipttoDTO.Location);
            parameter[4] = new SqlParameter("@StateID", shipttoDTO.StateID);
            parameter[5] = new SqlParameter("@DistrictID", shipttoDTO.District);
            parameter[6] = new SqlParameter("@MobilNo", shipttoDTO.MobileNo);
            parameter[7] = new SqlParameter("@PhonNo", shipttoDTO.PhoneNo);
            parameter[8] = new SqlParameter("@ShiptoID", shipttoDTO.ShiptoID);
            parameter[9] = new SqlParameter("@ShipToName", shipttoDTO.shiptoName);
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }

        public DataSet FillDistrict(ShiptoDTO shipttoDTO)
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select id,CityCode ,Name from CityMaster where RegionCode='" + shipttoDTO.p + "' and IsActive=1 ";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }



        public DataSet FillState()
        {

            DataSet ds1 = new DataSet();
            string strQuery = "select Region_Code,State from StateMaster where  IsActive=1 order by WhenEntered desc";
            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }

        public DataSet GetSHipToGrid()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "Proc_MFPL_FillGridShiptoCustomer";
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

        public DataSet GetSHipToGrid(int customerId)
        {
            DataSet ds1 = new DataSet();
            // string strQuery = "";
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@CustomerID", customerId);
            try
            {

                //ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
                ds1 = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_FillGridShiptoOwnCustomer", sp);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }

        public int ActiDeactivate(ShiptoDTO shipttoDTO)
        {
            throw new NotImplementedException();
        }

        public DataSet GetCustomerDetailsById(int customerId)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_FillCustomerDetailsById_WEB";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@CustomerId", customerId);

            try
            {
                //dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
        }



        public bool Delete(ShiptoDTO shipttoDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "DeleteShipToRecord";

            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@ShipTOID", shipttoDTO.ShiptoID);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }

        public DataSet GetShipttoDetails(int shiptoID)
        {
            DataSet ds1 = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@ShiptoID", shiptoID);
            try
            {
                ds1 = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetShiptoData", sp);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }
    }
}

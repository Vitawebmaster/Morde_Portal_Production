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
    public class WareHouseMasterDataAccess : IWareHouseMasterDataAccess
    {
        public DataSet GetContactPerson(WareHouseMasterDTO wareHouseMasterDTO)
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select ContactID,ContactPerson from VendorContactMaster where  IsActive=1 order by WhenEntered desc";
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
        public bool UpdateWarehouse(WareHouseMasterDTO wareHouseMasterDTO)//
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMS_UpdateWarehouse";

            SqlParameter[] parameter = new SqlParameter[7];

            //parameter[0] = new SqlParameter("@DealerID", wareHouseMasterDTO.DealerName);
            parameter[0] = new SqlParameter("@DealerID", wareHouseMasterDTO.DealerName);
            parameter[1] = new SqlParameter("@WHName", wareHouseMasterDTO.Warehousename);
            parameter[2] = new SqlParameter("@WHAddress", wareHouseMasterDTO.WarehouseAddress);
            parameter[3] = new SqlParameter("@StateID", wareHouseMasterDTO.stateID);
            parameter[4] = new SqlParameter("@DistrictID", wareHouseMasterDTO.DistrictID);
            parameter[5] = new SqlParameter("@Pincode", wareHouseMasterDTO.Pincoad);
            parameter[6] = new SqlParameter("@WHID", wareHouseMasterDTO.wareHouseNo);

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
        public bool InsertWareHouse(WareHouseMasterDTO wareHouseMasterDTO)//string wareHouseNo, string Warehousename, string WarehouseAddress, string p1, string p2, string Pincoad
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_WareHouse_Web";

            SqlParameter[] parameter = new SqlParameter[7];

            parameter[0] = new SqlParameter("@DealerID", wareHouseMasterDTO.DealerName);
            parameter[1] = new SqlParameter("@WareHouseName", wareHouseMasterDTO.Warehousename);
            parameter[2] = new SqlParameter("@WareHouseAddress", wareHouseMasterDTO.WarehouseAddress);
            parameter[3] = new SqlParameter("@State", wareHouseMasterDTO.p1);
            parameter[4] = new SqlParameter("@District", wareHouseMasterDTO.p2);
            parameter[5] = new SqlParameter("@Pincode", wareHouseMasterDTO.Pincoad);
            parameter[6] = new SqlParameter("@Operation", "Insert_WareHouse");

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

        public System.Data.DataSet GetVendorDetails(WareHouseMasterDTO wareHouseMasterDTO)
        {
            DataSet DatasetName = new DataSet();
            string strQyery = "pro_CEMSRevamp_VendorDetails_Web";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQyery);
            }
            catch (Exception)
            {
                throw;
            }
            return DatasetName;
        }

        public bool InsertVendor(WareHouseMasterDTO wareHouseMasterDTO)//string VendorName, string Address1, string Address2, string City, string State, string District, string PinCode, string Email, string PhoneNo, string MobilNo, string Fax,string WareHouseID
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_InsertVendor";
            SqlParameter[] parameter = new SqlParameter[12];
            parameter[0] = new SqlParameter("@VendorName", wareHouseMasterDTO.VendorName);
            parameter[1] = new SqlParameter("@Address1", wareHouseMasterDTO.Address1);
            parameter[2] = new SqlParameter("@Address2", wareHouseMasterDTO.Address2);
            parameter[3] = new SqlParameter("@City", wareHouseMasterDTO.City);
            parameter[4] = new SqlParameter("@State", wareHouseMasterDTO.State);
            parameter[5] = new SqlParameter("@District", wareHouseMasterDTO.District);
            parameter[6] = new SqlParameter("@PinCode", wareHouseMasterDTO.PinCode);
            parameter[7] = new SqlParameter("@Email", wareHouseMasterDTO.Email);
            parameter[8] = new SqlParameter("@PhoneNo", wareHouseMasterDTO.PhoneNo);
            parameter[9] = new SqlParameter("@MobilNo", wareHouseMasterDTO.MobilNo);
            parameter[10] = new SqlParameter("@Fax", wareHouseMasterDTO.Fax);
            parameter[11] = new SqlParameter("@WHID", wareHouseMasterDTO.WareHouseID);

            try
            {
                //            RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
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

        public bool UpdateVendor(WareHouseMasterDTO wareHouseMasterDTO)//string @VendorID, string VendorName, string Address1, string Address2, string City, string State, string District, string PinCode, string Email, string PhoneNo, string MobilNo, string Fax, string WHID
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_UpdateVendor_Web";
            SqlParameter[] parameter = new SqlParameter[12];
            parameter[0] = new SqlParameter("@VendorID", wareHouseMasterDTO.@VendorID);
            parameter[1] = new SqlParameter("@VendorName", wareHouseMasterDTO.VendorName);
            parameter[2] = new SqlParameter("@Address1", wareHouseMasterDTO.Address1);
            parameter[3] = new SqlParameter("@Address2", wareHouseMasterDTO.Address2);
            parameter[4] = new SqlParameter("@City", wareHouseMasterDTO.City);
            parameter[5] = new SqlParameter("@State", wareHouseMasterDTO.State);
            parameter[6] = new SqlParameter("@District", wareHouseMasterDTO.District);
            parameter[7] = new SqlParameter("@PinCode", wareHouseMasterDTO.PinCode);
            parameter[8] = new SqlParameter("@Email", wareHouseMasterDTO.Email);
            parameter[9] = new SqlParameter("@PhoneNo", wareHouseMasterDTO.PhoneNo);
            parameter[10] = new SqlParameter("@MobilNo", wareHouseMasterDTO.MobilNo);
            parameter[11] = new SqlParameter("@Fax", wareHouseMasterDTO.Fax);
            parameter[12] = new SqlParameter("@WHID", wareHouseMasterDTO.WHID);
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

        public DataSet GetStateName()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select '0' as StateID ,'Select' as State from StateMaster union select Region_Code AS StateID,State from StateMaster where  IsActive=1 AND Region_Code<>99 order by StateID asc";
            //string strQuery = "select '0' as[StateID], 'select' as [State] union select StateID,State from StateMaster";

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

        public DataSet GetDistrictName(WareHouseMasterDTO wareHouseMasterDTO)//string p
        {
            //DataSet ds1 = new DataSet();
            //string strQuery = "select DistrictID ,DistrictName from DistrictMaster where StateID='" + wareHouseMasterDTO.stateID + "' and IsActive=1 order by WhenEntered desc";

            //try
            //{
            //    ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            //return ds1;

            DataSet ds = new DataSet();
            string strQuery = "pro_CEMSRevamp_GetDistrictName_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@stateID", wareHouseMasterDTO.stateID);
            param[1] = new SqlParameter("@Operation", "CheckRecord");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


        public bool ActivateDeactivate(WareHouseMasterDTO wareHouseMasterDTO)//string VendorID, bool status
        {
            string sp_name = "proc_CEMSRevamp_ADVendor_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@WareHouseID", wareHouseMasterDTO.WareHouseID);
            parameter[1] = new SqlParameter("@IsActive", wareHouseMasterDTO.status);
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public DataSet GetSearchVendor(WareHouseMasterDTO wareHouseMasterDTO)//string searchTearm, string searchType
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "proc_CEMS_VendorSearch";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@searchTearm", wareHouseMasterDTO.searchTearm);
            parameter[1] = new SqlParameter("@searchType", wareHouseMasterDTO.searchType);

            try
            {
                //  dsUsers = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                dsUsers = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return dsUsers;
        }

        public DataSet GetVendorWareHouse()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select WHName,WHNO from warehousemaster";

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

        public DataSet GetVendorGridDropdown(WareHouseMasterDTO wareHouseMasterDTO)
        {
            DataSet DatasetName = new DataSet();
            string strQyery = "Proc_CEMSRevamp_FIllDropdown";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQyery);
            }
            catch (Exception)
            {
                throw;
            }
            return DatasetName;

        }

        public DataSet getWareHouse1()
        {
            // throw new NotImplementedException();
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_CEMSRevamp_WareHouseDetails";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);


            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet GetDealerName()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select '0' as DealerId ,'Select' as DealerName from DealerMaster union select DealerID,DealerName from DealerMaster where  IsActive=1";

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

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO.QuickSaleUpload;
using CEMS.DTO;
using CEMS.IDataAccess;
using CEMS.Utility.DataAccessUtility;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.DTO.CustomerMasterUpload;

namespace CEMS.DataAccess
{
   public class CustomerMasterUploadDataAccess
    {
        public DataSet FillDropdown()
        {

            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_MFPL_GetDealers";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;

            // throw new NotImplementedException();
        }
        public DataSet GetWareHouseForDealer(int DealerId)
        {
            DataSet ds = new DataSet();
            {
                try
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
                    SqlCommand cmdSalesOrderID = new SqlCommand("Proc_Revamp_GetWareHouseForDealer", Con);
                    cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
                    cmdSalesOrderID.Parameters.AddWithValue("@DealerId", DealerId);
                    ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
                    da.Fill(ds);
                }
                catch
                {
                }
                return ds;
            }
            //throw new NotImplementedException();
        }

        public void SaveUploadedData(List<CustomerMasterUploadDTO> list, int distributorID, int userId, string fileName)
        {
            foreach (var item in list)
            {
                DataSet ds = new DataSet();
                int result = 0;
                string sp_name = "proc_CEMSRevamp_DML_CustomerMaster_Upload";
                SqlParameter[] parameter = new SqlParameter[63];

                parameter[0] = new SqlParameter("@Mode", "Insert");
                parameter[1] = new SqlParameter("@DealerID", distributorID);
                parameter[2] = new SqlParameter("@CustomerName", item.CustomerName);
                parameter[3] = new SqlParameter("@Alias", item.Alias);
                parameter[4] = new SqlParameter("@Segment1Description", item.Segment1);
                parameter[5] = new SqlParameter("@Segment2Description", item.Segment2);
                parameter[6] = new SqlParameter("@CPCName", item.CPCDetails);
                parameter[7] = new SqlParameter("@CustomerTypeDesc", item.CustomerType);
                parameter[8] = new SqlParameter("@SubSegment", item.SubSegment);
                parameter[9] = new SqlParameter("@IndustryType2", item.IndustryType2);
                parameter[10] = new SqlParameter("@IndustryType3", item.IndustryType3);
                parameter[11] = new SqlParameter("@IndustryType4", item.IndustryType4);
                parameter[12] = new SqlParameter("@IndustryType5", item.IndustryType5);
                parameter[13] = new SqlParameter("@PriceCondition", item.PriceCondition);

                parameter[14] = new SqlParameter("@Address1", item.Address1);
                parameter[15] = new SqlParameter("@Address2", item.Address2);
                parameter[16] = new SqlParameter("@Location", item.Location);
                parameter[17] = new SqlParameter("@State", item.State);
                parameter[18] = new SqlParameter("@Distributor", item.DistributorName);
                parameter[19] = new SqlParameter("@SalesEmployee", item.SalesEmployee);
                //parameter[20] = new SqlParameter("@ContactPerson", customermasterDTO.ContactPerson);
                parameter[20] = new SqlParameter("@Email", item.Email);
                parameter[21] = new SqlParameter("@PhoneNo", item.PhoneNo);
                parameter[22] = new SqlParameter("@MobileNo", item.MobileNo);
                //parameter[24] = new SqlParameter("@LandLineNo", customermasterDTO.LandLineNo);
                //parameter[25] = new SqlParameter("@KeyDecisionInfluenceLevel", customermasterDTO.KeyDecisionInfluenceLevel);
                parameter[23] = new SqlParameter("@MobileNo2", item.MobileNo2);
                parameter[24] = new SqlParameter("@LandLineNo2", item.LandLineNo2);
                parameter[25] = new SqlParameter("@KeyDecisionInflulevel", item.KeyDecisionInflulevel);
                parameter[26] = new SqlParameter("@EccNo", item.EccNo);
                parameter[27] = new SqlParameter("@ExciseRegNo", item.ExciseRegNo);
                parameter[28] = new SqlParameter("@Exciserange", item.Exciserange);
                parameter[29] = new SqlParameter("@ExciseDivision", item.ExciseDivision);
                parameter[30] = new SqlParameter("@ExciseCommissionrate", item.ExciseCommissionrate);
                parameter[31] = new SqlParameter("@ExciseIndicator", item.ExciseIndicator);
                parameter[32] = new SqlParameter("@CSTNumber", item.CSTNumber);
                parameter[33] = new SqlParameter("@VATNumberorLST", item.VATNumberorLST);
                parameter[34] = new SqlParameter("@PermanentAccNo", item.PermanentAccNo);
                parameter[35] = new SqlParameter("@PANReferenceNo", item.PANReferenceNo);
                parameter[36] = new SqlParameter("@Country", item.CountryID);
                parameter[37] = new SqlParameter("@BankKey", item.BankKey);
                parameter[38] = new SqlParameter("@BankAccNo", item.BankAccNo);
                parameter[39] = new SqlParameter("@StreetName", item.StreetName);
                parameter[40] = new SqlParameter("@City", item.BankCity);

                parameter[41] = new SqlParameter("@BankBranch", item.BankBranch);
                parameter[42] = new SqlParameter("@MICR", item.MICR);
                parameter[43] = new SqlParameter("@IFSC", item.IFSC);
                parameter[44] = new SqlParameter("@BatchAndExpiryPrint", item.BatchAndExpiryPrint);
                parameter[45] = new SqlParameter("@ReceivingPoint", item.ReceivingPoint);
                parameter[46] = new SqlParameter("@UnloadingPoint", item.UnloadingPoint);
                parameter[47] = new SqlParameter("@DepartmentNo", item.DepartmentNo);
                parameter[48] = new SqlParameter("@FSSAILicense", item.FSSAILicense);
                parameter[49] = new SqlParameter("@ValidFrom", item.ValidFrom);
                parameter[50] = new SqlParameter("@ValidTo", item.ValidTo);
                parameter[51] = new SqlParameter("@AccountGroup", item.AccountGroup);
                parameter[52] = new SqlParameter("@District", item.District);
                //parameter[56] = new SqlParameter("@DesignationID", customermasterDTO.designationID);
                parameter[53] = new SqlParameter("@DistributorName", item.DistributorName);
                parameter[54] = new SqlParameter("@CustomerSAPNo", item.CustomerSAPNo);
                parameter[55] = new SqlParameter("@CustomerStatus", item.CustomerStatus);
                parameter[56] = new SqlParameter("@Alias2", item.Alias2);
                parameter[57] = new SqlParameter("@BankName", item.BankName);
                parameter[58] = new SqlParameter("@PaymentTermID", item.PaymentTermID);
                parameter[59] = new SqlParameter("@PinCode", item.Pincode);
                parameter[60] = new SqlParameter("@GSTIN", item.GSTIN);
                parameter[61] = new SqlParameter("@GSTRegistered", item.GSTRegistered);
                parameter[62] = new SqlParameter("@SEZCustomer", item.SEZCustomer);
                try
                {
                    ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
                }

                catch (Exception)
                {

                    throw;
                }
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    item.CustomerID = ds.Tables[0].Rows[0]["CustomerID"].ToString();
                    item.StateId= ds.Tables[0].Rows[0]["Region"].ToString();
                    item.DistrictID= ds.Tables[0].Rows[0]["DistrictID"].ToString();
                }



                DataSet ds1 = new DataSet();
               
                string sp_name1 = "proc_CEMSRevamp_DML_CustomerMaster_Upload";

                SqlParameter[] parameter1 = new SqlParameter[10];

                parameter1[0] = new SqlParameter("@CustomerID", item.CustomerID);
                parameter1[1] = new SqlParameter("@Address1", item.Address1);
                parameter1[2] = new SqlParameter("@Address2", item.Address2);
                parameter1[3] = new SqlParameter("@Location", item.Location);
                parameter1[4] = new SqlParameter("@Region", item.StateId);
                parameter1[5] = new SqlParameter("@DistrictID", item.DistrictID);
                parameter1[6] = new SqlParameter("@MobileNo", item.MobileNo);
                parameter1[7] = new SqlParameter("@PhoneNo", item.PhoneNo);
                parameter1[8] = new SqlParameter("@ShipToName", item.CustomerName);
                parameter1[9] = new SqlParameter("@Mode", "ShipTo");
                try
                {
                    ds = DBConnection.ExecuteDataSetSPDB(sp_name1, parameter1);
                }

                catch (Exception)
                {

                    throw;
                }


            }
        }
    }
}

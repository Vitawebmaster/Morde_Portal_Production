using CEMS.DTO;
using CEMS.IDataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Threading.Tasks;
namespace CEMS.DataAccess
{
    public class ProductMasterDataAccess : IProductMasterDataAccess
    {
        static string connection = ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString();

        public DataSet GetUnitOfMeasure()
        {
            DataSet ds = new DataSet();
       
            string CommandString = "proc_CEMSRevamp_getDetails";


            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetAltUnitOfMeasure()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getDetails";


            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetProductDetails()
        {
            DataSet dsDetails = new DataSet();
          
       
            string strQuery = "CEMS_FillProductGrid_WEB";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;


        }

        public DataSet GetProductDetailsById(ProductMasterDTO productmasterDTO)//method used for update the product details
        {
            DataSet dsDetails = new DataSet();
        
            string sp_name = "CEMS_FillProductDetailsById_WEB";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ProductId", productmasterDTO.ProductID);
        

            try
            {
                //  dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;

        }

        //public DataSet getsalesUOMQty(ProductMasterDTO productmasterDTO)
        //{
        //    DataSet ds = new DataSet();

        //    string sp_name = "Proc_MFPL_getsalesUOMQty";
        //    SqlParameter[] parameter = new SqlParameter[1];
        //    parameter[0] = new SqlParameter("@BaseUOM", productmasterDTO.BaseUOM);

        //    ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);

        //    return ds;
        //}
      

        public DataSet InsertProductDetails(ProductMasterDTO productmasterDTO)//string DivisionID, string ProductName, string ProductDescription, string ExciseDuty, string ProductType
        {
            DataSet ds = new  DataSet();
            int result = 0;
            string sp_name = "proc_CEMSRevamp_DML_ProductMaster_Web";
            SqlParameter[] parameter = new SqlParameter[43];
            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@ItemNo", productmasterDTO.Materialcode);
            parameter[2] = new SqlParameter("@Description", productmasterDTO.MaterialDescription);
            parameter[3] = new SqlParameter("@ForPrintingonInvoice", productmasterDTO.ForPrintingonInvoice);
            parameter[4] = new SqlParameter("@ActualProductCode", productmasterDTO.ActualProductCode);
            parameter[5] = new SqlParameter("@OriginalNomenclatureoftheProduct", productmasterDTO.OriginalNomenclatureoftheProduct);
            parameter[6] = new SqlParameter("@Division", productmasterDTO.Division);
            parameter[7] = new SqlParameter("@SlaesOrg", productmasterDTO.SlaesOrg);
            parameter[8] = new SqlParameter("@DistrChannel", productmasterDTO.DistrChannel);
            parameter[9] = new SqlParameter("@SalesUnit", productmasterDTO.SalesUnit);
            parameter[10] = new SqlParameter("@ProductionLeadTime", productmasterDTO.ProductionLeadTime);
            parameter[11] = new SqlParameter("@BatchManagement", productmasterDTO.BatchManagement);
            parameter[12] = new SqlParameter("@GRprocessingtime", productmasterDTO.GRprocessingtime);
            parameter[13] = new SqlParameter("@SafetyStockRequired", productmasterDTO.SafetyStockRequired);
            parameter[14] = new SqlParameter("@MinimumShelfLife", productmasterDTO.MinimumShelfLife);
            parameter[15] = new SqlParameter("@TotalShelf", productmasterDTO.TotalShelf);
            parameter[16] = new SqlParameter("@ValuationClass", productmasterDTO.ValuationClass);
            parameter[17] = new SqlParameter("@Storagecondition", productmasterDTO.Storagecondition);
            parameter[18] = new SqlParameter("@TaxDataVAT", productmasterDTO.TaxDataVAT);
            parameter[19] = new SqlParameter("@MRPAbatement", productmasterDTO.MRPAbatement);
            parameter[20] = new SqlParameter("@ExciseDuty", productmasterDTO.ExciseDuty);
            parameter[21] = new SqlParameter("@MaterialTarriff", productmasterDTO.MaterialTarriff);
            parameter[22] = new SqlParameter("@Brand", productmasterDTO.Brand);
            parameter[23] = new SqlParameter("@CommissionGroup", productmasterDTO.CommissionGroup);
            parameter[24] = new SqlParameter("@MaterialGroup", productmasterDTO.MaterialGroup);
            parameter[25] = new SqlParameter("@MaterialGroup1", productmasterDTO.MaterialGroup1);
            parameter[26] = new SqlParameter("@MaterialGroup2", productmasterDTO.MaterialGroup2);
            parameter[27] = new SqlParameter("@MaterialGroup3", productmasterDTO.MaterialGroup3);
            parameter[28] = new SqlParameter("@MaterialGroup4", productmasterDTO.MaterialGroup4);
            parameter[29] = new SqlParameter("@MaterialGroup5", productmasterDTO.MaterialGroup5);
            parameter[30] = new SqlParameter("@MaterialFreightGroup", productmasterDTO.MaterialFreightGroup);
            parameter[31] = new SqlParameter("@BaseUOM", productmasterDTO.BaseUOM);
            parameter[32] = new SqlParameter("@AltUOM1", productmasterDTO.AltUOM1);
            parameter[33] = new SqlParameter("@AltUOM2", productmasterDTO.AltUOM2);
            parameter[34] = new SqlParameter("@AltUOM3", productmasterDTO.AltUOM3);
            parameter[35] = new SqlParameter("@AltUOM4", productmasterDTO.AltUOM4);
            parameter[36] = new SqlParameter("@AltUOM5", productmasterDTO.AltUOM5);
            parameter[37] = new SqlParameter("@AltUOM6", productmasterDTO.AltUOM6);
            parameter[38] = new SqlParameter("@WeightUnit", productmasterDTO.WeightUnit);
            parameter[39] = new SqlParameter("@GrossWeight", productmasterDTO.GrossWeight);
            parameter[40] = new SqlParameter("@NetWeight", productmasterDTO.NetWeight);
            parameter[41] = new SqlParameter("ItemID", productmasterDTO.ItemID);
            parameter[42] = new SqlParameter("@StateID", productmasterDTO.StateID);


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

        public int UpdateProduct(ProductMasterDTO productmasterDTO)
        {
            int result = 0;
            string sp_name = "proc_CEMSRevamp_DML_ProductMaster_Web";


            SqlParameter[] parameter = new SqlParameter[43];
            parameter[0] = new SqlParameter("@Mode", "UPDATE");
            parameter[1] = new SqlParameter("@ItemNo", productmasterDTO.Materialcode);
            parameter[2] = new SqlParameter("@Description", productmasterDTO.MaterialDescription);
            parameter[3] = new SqlParameter("@ForPrintingonInvoice", productmasterDTO.ForPrintingonInvoice);
            parameter[4] = new SqlParameter("@ActualProductCode", productmasterDTO.ActualProductCode);
            parameter[5] = new SqlParameter("@OriginalNomenclatureoftheProduct", productmasterDTO.OriginalNomenclatureoftheProduct);
            parameter[6] = new SqlParameter("@Division", productmasterDTO.Division);
            parameter[7] = new SqlParameter("@SlaesOrg", productmasterDTO.SlaesOrg);
            parameter[8] = new SqlParameter("@DistrChannel", productmasterDTO.DistrChannel);
            parameter[9] = new SqlParameter("@SalesUnit", productmasterDTO.SalesUnit);
            parameter[10] = new SqlParameter("@ProductionLeadTime", productmasterDTO.ProductionLeadTime);
            parameter[11] = new SqlParameter("@BatchManagement", productmasterDTO.BatchManagement);
            parameter[12] = new SqlParameter("@GRprocessingtime", productmasterDTO.GRprocessingtime);
            parameter[13] = new SqlParameter("@SafetyStockRequired", productmasterDTO.SafetyStockRequired);
            parameter[14] = new SqlParameter("@MinimumShelfLife", productmasterDTO.MinimumShelfLife);
            parameter[15] = new SqlParameter("@TotalShelf", productmasterDTO.TotalShelf);
            parameter[16] = new SqlParameter("@ValuationClass", productmasterDTO.ValuationClass);
            parameter[17] = new SqlParameter("@Storagecondition", productmasterDTO.Storagecondition);
            parameter[18] = new SqlParameter("@TaxDataVAT", productmasterDTO.TaxDataVAT);
            parameter[19] = new SqlParameter("@MRPAbatement", productmasterDTO.MRPAbatement);
            parameter[20] = new SqlParameter("@ExciseDuty", productmasterDTO.ExciseDuty);
            parameter[21] = new SqlParameter("@MaterialTarriff", productmasterDTO.MaterialTarriff);
            parameter[22] = new SqlParameter("@Brand", productmasterDTO.Brand);
            parameter[23] = new SqlParameter("@CommissionGroup", productmasterDTO.CommissionGroup);
            parameter[24] = new SqlParameter("@MaterialGroup", productmasterDTO.MaterialGroup);
            parameter[25] = new SqlParameter("@MaterialGroup1", productmasterDTO.MaterialGroup1);
            parameter[26] = new SqlParameter("@MaterialGroup2", productmasterDTO.MaterialGroup2);
            parameter[27] = new SqlParameter("@MaterialGroup3", productmasterDTO.MaterialGroup3);
            parameter[28] = new SqlParameter("@MaterialGroup4", productmasterDTO.MaterialGroup4);
            parameter[29] = new SqlParameter("@MaterialGroup5", productmasterDTO.MaterialGroup5);
            parameter[30] = new SqlParameter("@MaterialFreightGroup", productmasterDTO.MaterialFreightGroup);
            parameter[31] = new SqlParameter("@BaseUOM", productmasterDTO.BaseUOM);
            parameter[32] = new SqlParameter("@AltUOM1", productmasterDTO.AltUOM1);
            parameter[33] = new SqlParameter("@AltUOM2", productmasterDTO.AltUOM2);
            parameter[34] = new SqlParameter("@AltUOM3", productmasterDTO.AltUOM3);
            parameter[35] = new SqlParameter("@AltUOM4", productmasterDTO.AltUOM4);
            parameter[36] = new SqlParameter("@AltUOM5", productmasterDTO.AltUOM5);
            parameter[37] = new SqlParameter("@AltUOM6", productmasterDTO.AltUOM6);
            parameter[38] = new SqlParameter("@WeightUnit", productmasterDTO.WeightUnit);
            parameter[39] = new SqlParameter("@GrossWeight", productmasterDTO.GrossWeight);
            parameter[40] = new SqlParameter("@NetWeight", productmasterDTO.NetWeight);
            parameter[41] = new SqlParameter("ItemID", productmasterDTO.ItemID);
            parameter[42] = new SqlParameter("@StateID", productmasterDTO.StateID);

            try
            {
              //  result = DBConnection.ExecuteNonQuery(sp_name, parameter);
                result = SqlHelper.ExecuteNonQuery(connection, CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }


        public int ActivateDeactivate(ProductMasterDTO productmasterDTO)//string ProductID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_ProductMaster_Web";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
           parameter[0] = new SqlParameter("@ItemID", productmasterDTO.ProductID);
            parameter[1] = new SqlParameter("@IsActive", productmasterDTO.status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }


       
    }
}

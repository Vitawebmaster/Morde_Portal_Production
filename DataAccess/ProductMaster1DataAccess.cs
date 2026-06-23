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
    public class ProductMaster1DataAccess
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


        public DataSet GetDivision()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getDivision";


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

        //public DataSet GetProductDetailsById(ProductMasterDTO productmasterDTO)//method used for update the product details
        //{
        //    DataSet dsDetails = new DataSet();

        //    string sp_name = "CEMS_FillProductDetailsById_WEB";
        //    SqlParameter[] parameter = new SqlParameter[1];
        //    parameter[0] = new SqlParameter("@ProductId", productmasterDTO.ProductID);


        //    try
        //    {
        //        //  dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
        //        dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //    return dsDetails;

        //}


        public int UpdateProduct(ProductMasterDTO productMasterDTO)
        {
            int result = 0;
            string sp_name = "proc_CEMSRevamp_DML_ProductMaster_Web";


            SqlParameter[] parameter = new SqlParameter[46];
            parameter[0] = new SqlParameter("@Mode", "UPDATE");
            parameter[1] = new SqlParameter("@ItemNo", productMasterDTO.Materialcode);
            parameter[2] = new SqlParameter("@Description", productMasterDTO.MaterialDescription);
            parameter[3] = new SqlParameter("@ForPrintingonInvoice", productMasterDTO.ForPrintingonInvoice);
            parameter[4] = new SqlParameter("@ActualProductCode", productMasterDTO.ActualProductCode);
            parameter[5] = new SqlParameter("@OriginalNomenclatureoftheProduct", productMasterDTO.OriginalNomenclatureoftheProduct);
            parameter[6] = new SqlParameter("@Division", productMasterDTO.Division);
            parameter[7] = new SqlParameter("@SlaesOrg", productMasterDTO.SlaesOrg);
            parameter[8] = new SqlParameter("@DistrChannel", productMasterDTO.DistrChannel);
            parameter[9] = new SqlParameter("@SalesUnit", productMasterDTO.SalesUnit);
            parameter[10] = new SqlParameter("@ProductionLeadTime", productMasterDTO.ProductionLeadTime);
            parameter[11] = new SqlParameter("@BatchManagement", productMasterDTO.BatchManagement);
            parameter[12] = new SqlParameter("@GRprocessingtime", productMasterDTO.GRprocessingtime);
            parameter[13] = new SqlParameter("@SafetyStockRequired", productMasterDTO.SafetyStockRequired);
            parameter[14] = new SqlParameter("@MinimumShelfLife", productMasterDTO.MinimumShelfLife);
            parameter[15] = new SqlParameter("@TotalShelf", productMasterDTO.TotalShelf);
            parameter[16] = new SqlParameter("@ValuationClass", productMasterDTO.ValuationClass);
            parameter[17] = new SqlParameter("@Storagecondition", productMasterDTO.Storagecondition);
            parameter[18] = new SqlParameter("@TaxDataVAT", productMasterDTO.TaxDataVAT);
            parameter[19] = new SqlParameter("@MRPAbatement", productMasterDTO.MRPAbatement);
            parameter[20] = new SqlParameter("@ExciseDuty", productMasterDTO.ExciseDuty);
            parameter[21] = new SqlParameter("@MaterialTarriff", productMasterDTO.MaterialTarriff);
            parameter[22] = new SqlParameter("@Brand", productMasterDTO.Brand);
            parameter[23] = new SqlParameter("@CommissionGroup", productMasterDTO.CommissionGroup);
            parameter[24] = new SqlParameter("@MaterialGroup", productMasterDTO.MaterialGroup);
            parameter[25] = new SqlParameter("@MaterialGroup1", productMasterDTO.MaterialGroup1);
            parameter[26] = new SqlParameter("@MaterialGroup2", productMasterDTO.MaterialGroup2);
            parameter[27] = new SqlParameter("@MaterialGroup3", productMasterDTO.MaterialGroup3);
            parameter[28] = new SqlParameter("@MaterialGroup4", productMasterDTO.MaterialGroup4);
            parameter[29] = new SqlParameter("@MaterialGroup5", productMasterDTO.MaterialGroup5);
            parameter[30] = new SqlParameter("@MaterialFreightGroup", productMasterDTO.MaterialFreightGroup);
            parameter[31] = new SqlParameter("@BaseUOM", productMasterDTO.BaseUOM);
            parameter[32] = new SqlParameter("@AltUOM1", productMasterDTO.AltUOM1);
            parameter[33] = new SqlParameter("@SalesUnitQty", productMasterDTO.SalesUnitQty);
            parameter[34] = new SqlParameter("@AltUOM3", productMasterDTO.AltUOM3);
            parameter[35] = new SqlParameter("@AltUOM4", productMasterDTO.AltUOM4);
            parameter[36] = new SqlParameter("@AltUOM5", productMasterDTO.AltUOM5);
            parameter[37] = new SqlParameter("@AltUOM6", productMasterDTO.AltUOM6);
            parameter[38] = new SqlParameter("@WeightUnit", productMasterDTO.WeightUnit);
            parameter[39] = new SqlParameter("@GrossWeight", productMasterDTO.GrossWeight);
            parameter[40] = new SqlParameter("@NetWeight", productMasterDTO.NetWeight);
            parameter[41] = new SqlParameter("@ItemID", productMasterDTO.ItemID);
            parameter[42] = new SqlParameter("@StateID", productMasterDTO.StateID);
            parameter[43] = new SqlParameter("@AltUOM2", productMasterDTO.SalesUnittwo);
            parameter[44] = new SqlParameter("@SalesUnittwoQt", productMasterDTO.AltUOM3);
            parameter[45] = new SqlParameter("@GSTType", productMasterDTO.GSTType);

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

        public DataSet InsertProductDetails(ProductMasterDTO productMasterDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "proc_CEMSRevamp_DML_ProductMaster_Web";
            SqlParameter[] parameter = new SqlParameter[46];
            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@ItemNo", productMasterDTO.Materialcode);
            parameter[2] = new SqlParameter("@Description", productMasterDTO.MaterialDescription);
            parameter[3] = new SqlParameter("@ForPrintingonInvoice", productMasterDTO.ForPrintingonInvoice);
            parameter[4] = new SqlParameter("@ActualProductCode", productMasterDTO.ActualProductCode);
            parameter[5] = new SqlParameter("@OriginalNomenclatureoftheProduct", productMasterDTO.OriginalNomenclatureoftheProduct);
            parameter[6] = new SqlParameter("@Division", productMasterDTO.Division);
            parameter[7] = new SqlParameter("@SlaesOrg", productMasterDTO.SlaesOrg);
            parameter[8] = new SqlParameter("@DistrChannel", productMasterDTO.DistrChannel);
            parameter[9] = new SqlParameter("@SalesUnit", productMasterDTO.SalesUnit);
            parameter[10] = new SqlParameter("@ProductionLeadTime", productMasterDTO.ProductionLeadTime);
            parameter[11] = new SqlParameter("@BatchManagement", productMasterDTO.BatchManagement);
            parameter[12] = new SqlParameter("@GRprocessingtime", productMasterDTO.GRprocessingtime);
            parameter[13] = new SqlParameter("@SafetyStockRequired", productMasterDTO.SafetyStockRequired);
            parameter[14] = new SqlParameter("@MinimumShelfLife", productMasterDTO.MinimumShelfLife);
            parameter[15] = new SqlParameter("@TotalShelf", productMasterDTO.TotalShelf);
            parameter[16] = new SqlParameter("@ValuationClass", productMasterDTO.ValuationClass);
            parameter[17] = new SqlParameter("@Storagecondition", productMasterDTO.Storagecondition);
            parameter[18] = new SqlParameter("@TaxDataVAT", productMasterDTO.TaxDataVAT);
            parameter[19] = new SqlParameter("@MRPAbatement", productMasterDTO.MRPAbatement);
            parameter[20] = new SqlParameter("@ExciseDuty", productMasterDTO.ExciseDuty);
            parameter[21] = new SqlParameter("@MaterialTarriff", productMasterDTO.MaterialTarriff);
            parameter[22] = new SqlParameter("@Brand", productMasterDTO.Brand);
            parameter[23] = new SqlParameter("@CommissionGroup", productMasterDTO.CommissionGroup);
            parameter[24] = new SqlParameter("@MaterialGroup", productMasterDTO.MaterialGroup);
            parameter[25] = new SqlParameter("@MaterialGroup1", productMasterDTO.MaterialGroup1);
            parameter[26] = new SqlParameter("@MaterialGroup2", productMasterDTO.MaterialGroup2);
            parameter[27] = new SqlParameter("@MaterialGroup3", productMasterDTO.MaterialGroup3);
            parameter[28] = new SqlParameter("@MaterialGroup4", productMasterDTO.MaterialGroup4);
            parameter[29] = new SqlParameter("@MaterialGroup5", productMasterDTO.MaterialGroup5);
            parameter[30] = new SqlParameter("@MaterialFreightGroup", productMasterDTO.MaterialFreightGroup);
            parameter[31] = new SqlParameter("@BaseUOM", productMasterDTO.BaseUOM);
            parameter[32] = new SqlParameter("@AltUOM1", productMasterDTO.AltUOM1);
            parameter[33] = new SqlParameter("@SalesUnitQty", productMasterDTO.SalesUnitQty);
            parameter[34] = new SqlParameter("@AltUOM3", productMasterDTO.AltUOM3);
            parameter[35] = new SqlParameter("@AltUOM4", productMasterDTO.AltUOM4);
            parameter[36] = new SqlParameter("@AltUOM5", productMasterDTO.AltUOM5);
            parameter[37] = new SqlParameter("@AltUOM6", productMasterDTO.AltUOM6);
            parameter[38] = new SqlParameter("@WeightUnit", productMasterDTO.WeightUnit);
            parameter[39] = new SqlParameter("@GrossWeight", productMasterDTO.GrossWeight);
            parameter[40] = new SqlParameter("@NetWeight", productMasterDTO.NetWeight);
            parameter[41] = new SqlParameter("ItemID", productMasterDTO.ItemID);
            parameter[42] = new SqlParameter("@StateID", productMasterDTO.StateID);
            parameter[43] = new SqlParameter("@AltUOM2", productMasterDTO.SalesUnittwo);
            parameter[44] = new SqlParameter("@SalesUnittwoQt", productMasterDTO.AltUOM3);
            parameter[45] = new SqlParameter("@GSTType", productMasterDTO.GSTType);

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

        public DataSet GetStateCode()
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_CEMS_MFPL_DistributerStateCode";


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

        public DataSet FillDropdown()
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_CEMS_MFPL_MaterialGroupDDL";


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

        public DataSet GetDistChannel()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMS_getDistributionChannel";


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

        public DataSet GetddlSalesOrg()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMS_getSalesOrganisation";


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

        public DataSet GetCommission()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getCommissionGroup";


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
    }
}

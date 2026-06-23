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
    public class BasicSalesPriceDataAccess : IBasicSalesPriceDataAccess
    {
        public DataSet FillDropDownCity()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_BasicSalesPrice_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillCityDD");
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

        public DataSet FillDropDownState()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_BasicSalesPrice_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillStateDD");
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

        public bool InsertBasicSalesPrice(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_BasicSalesPriceMasterData_Web";
            SqlParameter[] parameter = new SqlParameter[10];
            parameter[0] = new SqlParameter("@ItemID", basicSalesPriceDTO.MaterialCode);

            parameter[1] = new SqlParameter("@PriceGroup", basicSalesPriceDTO.PriceGroup);
            parameter[2] = new SqlParameter("@Region_StateID", basicSalesPriceDTO.State);
            parameter[3] = new SqlParameter("@BasicSalesPrice", basicSalesPriceDTO.BasicSalesPrice);
            parameter[4] = new SqlParameter("@City", basicSalesPriceDTO.City);
            parameter[5] = new SqlParameter("@BaseUOMID", basicSalesPriceDTO.BaseUOM);
            parameter[6] = new SqlParameter("@Currency", basicSalesPriceDTO.Currency);
            parameter[7] = new SqlParameter("@StartDate", basicSalesPriceDTO.StartDate);
            parameter[8] = new SqlParameter("@EndDate", basicSalesPriceDTO.EndDate);
            parameter[9] = new SqlParameter("@Mode", "Insert");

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

        public bool UpdateBasicSalesPrice(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_BasicSalesPriceMasterData_Web";
            SqlParameter[] parameter = new SqlParameter[12];
            parameter[0] = new SqlParameter("@ID", basicSalesPriceDTO.ID);
            parameter[1] = new SqlParameter("@ItemID", basicSalesPriceDTO.MaterialCode);
            //  parameter[2] = new SqlParameter("@Description", basicSalesPriceDTO.Description);
            parameter[3] = new SqlParameter("@PriceGroup", basicSalesPriceDTO.PriceGroup);
            parameter[4] = new SqlParameter("@Region_StateID", basicSalesPriceDTO.State);
            parameter[5] = new SqlParameter("@BasicSalesPrice", basicSalesPriceDTO.BasicSalesPrice);
            parameter[6] = new SqlParameter("@City", basicSalesPriceDTO.City);
            parameter[7] = new SqlParameter("@BaseUOMID", basicSalesPriceDTO.BaseUOM);
            parameter[8] = new SqlParameter("@Currency", basicSalesPriceDTO.Currency);
            parameter[9] = new SqlParameter("@StartDate", basicSalesPriceDTO.StartDate);
            parameter[10] = new SqlParameter("@EndDate", basicSalesPriceDTO.EndDate);
            parameter[11] = new SqlParameter("@Mode", "Update");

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

        public DataSet BasicSalesPriceDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_BasicSalesPriceDetails_Web";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet FillDropDownPriceGroup()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_BasicSalesPrice_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillPriceGroupDD");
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

        public bool ActivateDeactivate(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            string sp_name = "proc_CEMSRevamp_DML_BasicSalesPriceMasterData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ID", basicSalesPriceDTO.ID);
            parameter[1] = new SqlParameter("@IsActive", basicSalesPriceDTO.status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");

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

        public DataSet FillDropDownBaseUOM()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_BasicSalesPrice_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillBaseUOMDD");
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

        public DataSet FillDropDownStateCity(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_FillDropDownStateCity_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@StateID", basicSalesPriceDTO.StateID);
            param[1] = new SqlParameter("@Operation", "FillCity");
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

        public DataSet GetBasicSalesPriceDetailsById(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_FillBasicSalesPriceDetailsById_WEB";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ID", id);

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
        public DataSet InsertBasicSalesPrice1(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "proc_CEMSRevamp_DML_BasicSalesPriceMasterData_Web";

            SqlParameter[] parameter = new SqlParameter[10];



            parameter[0] = new SqlParameter("@ItemID", basicSalesPriceDTO.MaterialCode);

            parameter[1] = new SqlParameter("@PriceGroup", basicSalesPriceDTO.PriceGroup);
            parameter[2] = new SqlParameter("@Region_StateID", basicSalesPriceDTO.State);
            parameter[3] = new SqlParameter("@BasicSalesPrice", basicSalesPriceDTO.BasicSalesPrice);
            parameter[4] = new SqlParameter("@City", basicSalesPriceDTO.City);
            parameter[5] = new SqlParameter("@BaseUOMID", basicSalesPriceDTO.BaseUOM);
            parameter[6] = new SqlParameter("@Currency", basicSalesPriceDTO.Currency);
            parameter[7] = new SqlParameter("@StartDate", basicSalesPriceDTO.StartDate);
            parameter[8] = new SqlParameter("@EndDate", basicSalesPriceDTO.EndDate);
            parameter[9] = new SqlParameter("@Mode", "Insert");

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

        public int UpdateBasicSalesPrice1(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            int result = 0;
            string sp_name = "proc_CEMSRevamp_DML_BasicSalesPriceMasterData_Web";

            SqlParameter[] parameter = new SqlParameter[11];
            
            parameter[0] = new SqlParameter("@ID", basicSalesPriceDTO.ID);
            parameter[1] = new SqlParameter("@ItemID", basicSalesPriceDTO.MaterialCode);
            //  parameter[2] = new SqlParameter("@Description", basicSalesPriceDTO.Description);
            parameter[2] = new SqlParameter("@PriceGroup", basicSalesPriceDTO.PriceGroup);
            parameter[3] = new SqlParameter("@Region_StateID", basicSalesPriceDTO.State);
            parameter[4] = new SqlParameter("@BasicSalesPrice", basicSalesPriceDTO.BasicSalesPrice);
            parameter[5] = new SqlParameter("@City", basicSalesPriceDTO.City);
            parameter[6] = new SqlParameter("@BaseUOMID", basicSalesPriceDTO.BaseUOM);
            parameter[7] = new SqlParameter("@Currency", basicSalesPriceDTO.Currency);
            parameter[8] = new SqlParameter("@StartDate", basicSalesPriceDTO.StartDate);
            parameter[9] = new SqlParameter("@EndDate", basicSalesPriceDTO.EndDate);
            parameter[10] = new SqlParameter("@Mode", "UPDATE");
            try
            {
                result = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }

        public int UpdatePriceChangeStatus(string ItemNo, string UserID)
        {
            int result = 0;
            string Query = "Proc_MFPL_UpdateItemPriceChangeStatus";
            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@ItemNo", ItemNo);
            param[1] = new SqlParameter("@Mode", "BasicSalesPriceChange");
            param[2] = new SqlParameter("@UserId", UserID);
            result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, Query, param);
            return result;
        }


        public DataSet getSelectedBasicSalesPrice(string iD)
        {
            DataSet ds = new DataSet();
            string CommandString = @"select  BasicSalesPriceMaster.ID,ItemMaster.ItemNo as [Material],BasicSalesPriceMaster.PriceGroup as[Price Group],
                                    StateMaster.state as [State],BasicSalesPriceMaster.City as[City],BasicSalesPriceMaster.BasicSalesPrice as [Basic Sales Price],UOMMaster.UOMName as[Base UOM],BasicSalesPriceMaster.Currency as [Currency],
									Convert(varchar,BasicSalesPriceMaster.StartDate,106) as [Start Date] ,Convert(varchar,BasicSalesPriceMaster.EndDate,106) as [End Date]
                                    ,BasicSalesPriceMaster.IsActive as [Status],
                                    BasicSalesPriceMaster.PreviousBasicSAlesPrice as [Previous Basic Sale Price],Convert(varchar,BasicSalesPriceMaster.PreviousStartDate,106) as [P_Start Date],
									Convert(varchar,BasicSalesPriceMaster.PreviousEndDate,106) as [P_End Date] from BasicSalesPriceMaster  
                                    left join StateMaster on StateMaster.StateID=BasicSalesPriceMaster.Region_StateID   
                                    left join ItemMaster on ItemMaster.ItemID=BasicSalesPriceMaster.ItemID  
                                    left join UOMMaster on UOMMaster.UOMID=BasicSalesPriceMaster.BaseUOMID  
                                    where StateMaster.region_Code=BasicSalesPriceMaster.Region_StateID  and BasicSalesPriceMaster.ID in (" + iD + ")";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
    }
    }



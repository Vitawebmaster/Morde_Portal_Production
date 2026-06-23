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
    public class BasicPriceDataAccess : IBasicPriceDataAccess
    {
        public DataSet GetBasicPriceDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_MFPL_FillGridBasicPrice";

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


        public DataSet GetPriceGroup()
        {
            DataSet ds1 = new DataSet();
            // string strQuery = "select PriceGroupID,PriceGroup from PriceGroupMaster";
            string strQuery = "select '00' as PriceGroup, 'Select' as Description from PriceGroupMaster union select PriceGroup,Description from PriceGroupMaster";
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

        public int ActivateDeactivate(BasicPriceDTO basicpricedto)
        {
            string sp_name = "proc_CEMSMFPL_ActivateDeactivateBasicPrice";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ID", basicpricedto.ID);
            parameter[1] = new SqlParameter("@IsActive", basicpricedto.status);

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

        public DataSet GetStates()
        {
            DataSet ds = new DataSet();

            string CommandString = "select Region_Code,State from StateMaster where  IsActive=1 order by WhenEntered desc";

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

        public DataSet FillCity(BasicPriceDTO basicpricedto)
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select CityCode ,Name from CityMaster where RegionCode='" + basicpricedto.p + "' and IsActive=1 ";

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
        public bool InsertBasicPrice(BasicPriceDTO basicpricedto)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertBasicPriceMaster";

            SqlParameter[] parameter = new SqlParameter[9];

            parameter[0] = new SqlParameter("@Region_StateID", basicpricedto.State);
            parameter[1] = new SqlParameter("@ItemID", basicpricedto.ItemID);
            parameter[2] = new SqlParameter("@BaseUOMID", basicpricedto.BaseUOM);
            parameter[3] = new SqlParameter("@City", basicpricedto.City);
            parameter[4] = new SqlParameter("@PriceGroup", basicpricedto.PriceGroup);
            parameter[5] = new SqlParameter("@BasicPrice", basicpricedto.BasicPrice);
            parameter[6] = new SqlParameter("@Currency", basicpricedto.Currency);
            parameter[7] = new SqlParameter("@StartDate", basicpricedto.StartDate);
            parameter[8] = new SqlParameter("@EndDate", basicpricedto.EndDate);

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
        public DataSet ViewBasicPrice(BasicPriceDTO basicpricedto)
        {
            DataSet dsDetails = new DataSet();
            string CommandString = "CEMS_MFPL_ViewBasisPrice";
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@ID", basicpricedto.ID);

            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, parameter);
            }

            catch (Exception)
            {
                throw;
            }

            return dsDetails;
        }

        public DataSet CheckData(BasicPriceDTO basicpricedto)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckBasicPriceMasterData";
            SqlParameter[] param = new SqlParameter[3];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@StateID", basicpricedto.State);
            param[1] = new SqlParameter("@ItemID", basicpricedto.ItemID);
            param[2] = new SqlParameter("@Operation", "CheckRecord");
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

        public int UpdatePriceChangeStatus(string ItemNo, string UserID)
        {
            int result = 0;
            string Query = "Proc_MFPL_UpdateItemPriceChangeStatus";
            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@ItemNo", ItemNo);
            param[1] = new SqlParameter("@Mode", "BasicPriceChange");
            param[2] = new SqlParameter("@UserId", UserID);
            result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, Query, param);
            return result;
            // throw new NotImplementedException();
        }

        public DataSet getSelectedBasicPrice(string iD)
        {
            DataSet ds = new DataSet();
            string CommandString = @"select  BasicPriceMaster.ID,ItemMaster.Description as [Material],BasicPriceMaster.PriceGroup as[PriceGroup],
                                    StateMaster.state as [State],BasicPriceMaster.City as[City],BasicPriceMaster.BasicPrice,UOMMaster.UOMName as[Base UOM],Convert(varchar,BasicPriceMaster.StartDate,106) as [Start Date] ,Convert(varchar,BasicPriceMaster.EndDate,106) as [End Date]
                                    ,BasicPriceMaster.IsActive as [Status],ItemMaster.ItemNo,
                                    BasicPriceMaster.PreviousBasicPrice as [Previous Basic Price],Convert(varchar,BasicPriceMaster.PreviousStartDate,106) as [P_Start Date],Convert(varchar,BasicPriceMaster.PreviousEndDate,106) as [P_End Date] from BasicPriceMaster  
                                    left join StateMaster on StateMaster.StateID=BasicPriceMaster.Region_StateID   
                                    left join ItemMaster on ItemMaster.ItemID=BasicPriceMaster.ItemID  
                                    left join UOMMaster on UOMMaster.UOMID=BasicPriceMaster.BaseUOMID  
                                    where StateMaster.region_Code=BasicPriceMaster.Region_StateID and BasicPriceMaster.ID in (" + iD + ")";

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

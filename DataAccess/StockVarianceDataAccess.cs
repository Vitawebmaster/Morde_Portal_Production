using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using CEMS.IDataAccess;
using System.Data;
using System.Data.SqlClient;
using CEMS.Utility.DataAccessUtility;

namespace CEMS.DataAccess
{
    public class StockVarianceDataAccess : IStockVarianceDataAccess
    {
        public DataSet FillChart(StockVarianceDTO stockVariancedto)
        {
            DataSet chartds = new DataSet();


            SqlParameter[] parameter = new SqlParameter[9];
            parameter[0] = new SqlParameter("@searchTerm", stockVariancedto.searchTerm);
            parameter[1] = new SqlParameter("@searchTerm1", stockVariancedto.searchTerm1);
            parameter[2] = new SqlParameter("@FromDate", stockVariancedto.FromDate);
            parameter[3] = new SqlParameter("@ToDate", stockVariancedto.ToDate);
            parameter[4] = new SqlParameter("@OnlyDate", stockVariancedto.OnlyDate);
            parameter[5] = new SqlParameter("@FromDate1", stockVariancedto.FromDate1);
            parameter[6] = new SqlParameter("@ToDate1", stockVariancedto.ToDate1);
            parameter[7] = new SqlParameter("@Group", stockVariancedto.Group);
            parameter[8] = new SqlParameter("@UserID", stockVariancedto.UserID);
            //parameter[8] = new SqlParameter("@StateID", stockVariancedto.DealerStateID);

            //string strQuery = "[dbo].[CEMS_StockVariance_WEB]";
            try
            {
                chartds = DBConnection.ExecuteDataSetSPDB("[dbo].[CEMS_StockVariance_WEB1]", parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return chartds;
        }

        public DataSet FillGrid(string WareHouseId, string Product, string FromDate, string ToDate, string UserId)
        {
            //DataSet ds = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[5];
            //parameter[0] = new SqlParameter("@WarehouseId", WareHouseId);
            //parameter[1] = new SqlParameter("@Description", Product);
            //parameter[2] = new SqlParameter("@FromDate", FromDate);
            //parameter[3] = new SqlParameter("@ToDate", ToDate);
            //parameter[4] = new SqlParameter("@UserID", UserId);

            //try
            //{
            //    ds = DBConnection.ExecuteDataSetSPDB("[dbo].[CEMS_StockVariance_WEB1]", parameter);
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
            //return ds;

            DataSet ds = new DataSet();
            string WhereText = "";

            if (WareHouseId != "" || WareHouseId != "0" || Product != "" || FromDate != "" || ToDate != "" || UserId != "")
            {
                if (WareHouseId != "" && WareHouseId != "0")
                {
                    WhereText += "and wm.WHID='" + WareHouseId + "' ";
                }

                if (Product != "")
                {
                    if (WhereText != "")
                    {
                        WhereText += " and ST.Description='" + Product + "' ";
                    }
                    else
                    {
                        WhereText += " and ST.Description='" + Product + "' ";
                    }
                }

                if (FromDate != "" || ToDate != "")
                {
                    if (WhereText != "")
                    {
                        WhereText += " and convert (varchar,pd.WhenModified,112) between '" + FromDate + "' and '" + ToDate + "'";
                    }
                    else
                    {
                        WhereText += " and convert (varchar,pd.WhenModified,112) between '" + FromDate + "' and '" + ToDate + "'";
                    }
                }

                string CommandString = " Select IM.ItemNO as [Product No],PD.PIDetailID AS [PI NO], ST.PartNumber as[ItemCode], ST.Description AS [Description], pd.WhenModified as [Count Date], " +
                                        " cast(PD.Stock as decimal(18,2)) as [System Stock],cast(ST.Stock as decimal(18,2)) as [Count Stock],ST.WarehouseNo as[WarehouseNo], (CAST (pd.stock as decimal(18,2)))-(CAST(st.stock as decimal(18,2))) as [Variance],WM.WHName, WM.dealerID, WM.WHID " +
                                        " from PIDetails PD,StockItem ST,ItemMaster IM,WarehouseMaster WM,PIHDR PDR,DealerMaster DM,UserMaster UM " +
                                        " where im.ItemID=pd.ItemID and pd.ItemID= st.PartNumber and um.DealerID = dm.DealerID and um.UserID=pd.CreatedBy and st.WareHouseNo=wm.WHID and " +
                                        " pd.PIID = pdr.PIID and um.UserID = " + UserId + " " + WhereText + " order by pd.WhenModified desc ";

                try
                {
                    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
                }
                catch (Exception)
                {
                    throw;
                }
            }
            return ds;
        }

        public DataSet FillddlWHN(StockVarianceDTO stockVariancedto)
        {
            DataSet ddlWHN = new DataSet();


            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@UserID", stockVariancedto.UserID);


            //string strQuery = "[dbo].[CEMS_StockVariance_WEB]";
            try
            {
                ddlWHN = DBConnection.ExecuteDataSetSPDB("[dbo].[CEMS_StockVarianceFillddlWHN_WEB]", parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return ddlWHN;
        }
    }
}

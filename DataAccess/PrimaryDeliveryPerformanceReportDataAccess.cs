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
   public class PrimaryDeliveryPerformanceReportDataAccess
    {
        public DataSet FillDealerName(string Userid)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_GetDealerName_DisplayCustomerReturns";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@userid", Userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }

        public static DataSet BindDetails_PreviousMeetings(string id,string Dealer, string productDescription, string InvoiceStatus, string FromDateValue, string TodateValue)
        {
            DataSet ds = new DataSet();
            string Whertext = "";
           
            if (!string.IsNullOrEmpty(id))
            {
                Whertext += " and InvoiceDetailMaster.InvoiceNo=" + id + "";
            }
            if (!string.IsNullOrEmpty(Dealer))
            {
                Whertext += " and DealerMaster.DealerId =" + Dealer + "";
            }
            if (!string.IsNullOrEmpty(productDescription))
            {
                Whertext += "  and itemmaster.ItemId =" + productDescription + "";
            }
            if (!string.IsNullOrEmpty(InvoiceStatus))
            {
                Whertext += " and InvoiceDetailMaster.IsGoodsReceipt =" + InvoiceStatus + "";
            }
            if (!string.IsNullOrEmpty(FromDateValue) && !string.IsNullOrEmpty(TodateValue))
            {
                Whertext += " and  InvoiceHDR.InvoiceDate between '" + FromDateValue + "' and '" + TodateValue + "'";
            }
           
            string strQuery = @"select ItemMaster.Description,isnull(sum(InvoiceDetailMaster.InvoiceQty),0) as [Invoice Qty],
                                isnull(sum(GoodsReceiptItem.ReceiptQty),0) as [Delivery Qty] ,
                                (isnull(sum(InvoiceDetailMaster.InvoiceQty),0)- isnull(sum(GoodsReceiptItem.ReceiptQty),0)) as [Not Delivered Qty]
                                from InvoiceDetailMaster
                              left join InvoiceHDR on InvoiceHDR.InvoiceID=InvoiceDetailMaster.InvoiceID
                                   left join GoodReceipt on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo
                        left join DealerMaster on DealerMaster.Dealer_SAP_ID=InvoiceHDR.payer
                        left join statemaster on statemaster.region_code = dealermaster.regionstateid
                        left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity 
                        left join purchaseorder on invoicehdr.POPortalID=purchaseorder.POID 
	                    left join ItemMaster on InvoiceDetailMaster.ItemID=ItemMaster.itemno
                        left join GoodsReceiptItem on InvoiceDetailMaster.InvoiceDetailID=GoodsReceiptItem.InvoiceDetailID where 1=1 " + Whertext + @" group by ItemMaster.Description ";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
            //try
            //{
            //    DataSet ds = new DataSet();
            //    string strQuery = @"proc_mfpl_PrimaryDeliveryPerformanceReport_ItemDetails";
            //    SqlParameter[] sp_para = new SqlParameter[1];

            //    sp_para[0] = new SqlParameter("@InvoiceNo", id);

            //    try
            //    {
            //        ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            //    }
            //    catch (Exception)
            //    {
            //        throw;
            //    }
            //    return ds;
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
        }
    }
}

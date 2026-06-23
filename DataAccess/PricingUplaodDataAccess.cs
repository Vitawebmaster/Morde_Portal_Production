using CEMS.DTO.PricingMasterExcel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using CEMS.Utility.DataAccessUtility;
using System.Web;


namespace DataAccess
{
   public  class PricingUplaodDataAccess
    {
        public void UploadData(List<PricingMasterUploadDTO> BasicpriceuploadDTO, int userId, string filename)
        {
            SqlParameter[] error = new SqlParameter[11];
            try
            {
                foreach (var item in BasicpriceuploadDTO)

                {
                    try
                    {
                        SqlParameter[] parameter = new SqlParameter[11];
                        parameter[0] = new SqlParameter("@State", item.State);
                        parameter[1] = new SqlParameter("@BasicPrice", item.BasicPrice);
                        parameter[2] = new SqlParameter("@StartDate", item.StartDate);
                        parameter[3] = new SqlParameter("@EndDate ", item.EndDate);
                        parameter[4] = new SqlParameter("@PriceGroup", item.PriceGroup);
                        parameter[5] = new SqlParameter("@City", item.City);
                        parameter[6] = new SqlParameter("@ItemNo", item.ItemNo);
                        parameter[7] = new SqlParameter("@BasicPriceID", item.ID);
                        parameter[8] = new SqlParameter("@MRP", item.MRP);
                        parameter[9] = new SqlParameter("@BasicSalesPrice", item.BasicSalesPrice);
                        parameter[10] = new SqlParameter("@DLP", item.DLP);
                        error = parameter;
                        int ds = DBConnection.ExecuteNonQuery("PROC_MFPL_PriceingMaster", parameter);
                    }
                    catch (Exception ex)
                    {
                        var error1 = error;
                        throw ex;
                        //SaveErrorLog(userId, ex.Message, ExcelUploadType.SoUpload, FileName);
                    }

                }
            }
            catch (Exception ex)
            {
                // SaveErrorLog(userId, "Main Catch Exception - " + ex.Message, ExcelUploadType.SoUpload, FileName);
                throw;
            }
        }
    }
}

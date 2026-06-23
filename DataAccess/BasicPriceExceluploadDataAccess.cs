using CEMS.DTO.BasicPriceExcel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using CEMS.Utility.DataAccessUtility;
using System.Web;

namespace CEMS.WebView
{
    public class BasicPriceExceluploadDataAccess
    {
        public void UploadData(List<BasicpriceuploadDTO> BasicpriceuploadDTO, int userId, string filename)
        {
            try
            {


                foreach (var item in BasicpriceuploadDTO)

                {
                    try
                    {

                        SqlParameter[] parameter = new SqlParameter[8];
                         parameter[0] = new SqlParameter("@State", item.State);
                        //  parameter[1] = new SqlParameter("@ID", item.ID);
                      //  parameter[0] = new SqlParameter("@Description", item.Description);
                        // parameter[3] = new SqlParameter("@BaseUOMID", item.BaseUOM);
                        parameter[1] = new SqlParameter("@BasicPrice", item.BasicPrice);
                        //  parameter[5] = new SqlParameter("@Currency", item.Currency);
                        parameter[2] = new SqlParameter("@StartDate", item.StartDate);
                        parameter[3] = new SqlParameter("@EndDate ", item.EndDate);
                        parameter[4] = new SqlParameter("@PriceGroup", item.PriceGroup);
                         parameter[5] = new SqlParameter("@City", item.City);
                        parameter[6] = new SqlParameter("@ItemNo", item.ItemNo);
                        //  parameter[5] = new SqlParameter("@ItemID", item.ItemID);
                          parameter[7] = new SqlParameter("@BasicPriceID", item.ID);


                        int ds = DBConnection.ExecuteNonQuery("PROC_MFPL_BasicPriceMaster", parameter);
                    }
                    catch (Exception ex)
                    {
                        throw;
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
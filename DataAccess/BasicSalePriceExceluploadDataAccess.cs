using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO.BasicsalePriceExcel;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;

namespace DataAccess
{
    public class BasicSalePriceExceluploadDataAccess
    {
        public void UploadData(List<BasicsalepriceuploadDTO> BasicsalepriceuploadDTO, int userId, string filename)
        {
            try
            {


                foreach (var item in BasicsalepriceuploadDTO)

                {
                    try
                    {

                        SqlParameter[] parameter = new SqlParameter[8];
                     //   parameter[0] = new SqlParameter("@StateID", item.State);
                        //  parameter[1] = new SqlParameter("@ID", item.ID);
                        //  parameter[0] = new SqlParameter("@Description", item.Description);
                        // parameter[3] = new SqlParameter("@BaseUOMID", item.BaseUOM);
                        parameter[0] = new SqlParameter("@BasicSalesPrice", item.BasicSalesPrice);
                        parameter[1] = new SqlParameter("@ItemNo", item.Material);
                        parameter[2] = new SqlParameter("@PriceGroup", item.PriceGroup);
                        parameter[3] = new SqlParameter("@StartDate", item.StartDate);
                        parameter[4] = new SqlParameter("@EndDate ", item.EndDate);
                        parameter[5] = new SqlParameter("@City", item.City);
                        parameter[6] = new SqlParameter("@State", item.State);
                        parameter[7] = new SqlParameter("@BasicPriceID", item.ID);
                        // parameter[3] = new SqlParameter("@ItemNo", item.ItemNo);
                        //  parameter[5] = new SqlParameter("@ItemID", item.ItemID);


                        int ds = DBConnection.ExecuteNonQuery("PROC_MFPL_BasicSalesPriceMasterExcel", parameter);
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

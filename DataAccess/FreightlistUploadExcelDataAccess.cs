using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO.FreightlistExcel;
using System.Data.SqlClient;
using CEMS.Utility.DataAccessUtility;

namespace DataAccess
{
    public class FreightlistUploadExcelDataAccess
    {
        public void UploadData(List<FreightlistExcelDTO> FreightlistExcelDTO, int userId, string fileName)
        {
            try
            {


                foreach (var item in FreightlistExcelDTO)

                {
                    try
                    {

                        SqlParameter[] parameter = new SqlParameter[6];
                         parameter[0] = new SqlParameter("@StateID", item.State);
                        //  parameter[1] = new SqlParameter("@ID", item.ID);
                        //  parameter[0] = new SqlParameter("@Description", item.Description);
                        // parameter[3] = new SqlParameter("@BaseUOMID", item.BaseUOM);
                        parameter[1] = new SqlParameter("@PriceGroup", item.PriceGroup);
                        //  parameter[5] = new SqlParameter("@Currency", item.Currency);
                        parameter[2] = new SqlParameter("@start_date", item.StartDate);
                        parameter[3] = new SqlParameter("@end_date ", item.EndDate);
                         parameter[4] = new SqlParameter("@City", item.City);
                        parameter[5] = new SqlParameter("@Freight", item.Freight);
                     //   parameter[6] = new SqlParameter("@ItemNo", item.ItemNo);


                        int ds = DBConnection.ExecuteNonQuery("PROC_MFPL_FreightmasterExcel", parameter);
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

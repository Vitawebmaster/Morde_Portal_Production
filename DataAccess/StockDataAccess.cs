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


namespace  CEMS.DataAccess
{
    public class StockDataAccess
    {
        public void Uploadstock(List<StockUploadDTO> StockUploadDTO, string fileName,StockUploadDTO STDTO)
        {
            try
            {


                foreach (var item in StockUploadDTO)

                {
                    try
                    {

                        SqlParameter[] parameter = new SqlParameter[7];
                        //   parameter[0] = new SqlParameter("@StateID", item.State);
                        //  parameter[1] = new SqlParameter("@ID", item.ID);
                        //  parameter[0] = new SqlParameter("@Description", item.Description);
                        // parameter[3] = new SqlParameter("@BaseUOMID", item.BaseUOM);
                        parameter[0] = new SqlParameter("@SAPCODE", item.SAPCODE);
                        parameter[1] = new SqlParameter("@Description", item.Description);
                        parameter[2] = new SqlParameter("@closingstock", item.closingstock);
                        parameter[3] = new SqlParameter("@MAP", item.MAP);
                        parameter[4] = new SqlParameter("@Stockvalue ", item.Stockvalue);
                        parameter[5] = new SqlParameter("@warehouse", STDTO.warehouse);
                        parameter[6] = new SqlParameter("@DealerID", STDTO.DealerID);
                        // parameter[3] = new SqlParameter("@ItemNo", item.ItemNo);
                        //  parameter[5] = new SqlParameter("@ItemID", item.ItemID);


                        int ds = DBConnection.ExecuteNonQuery("Proc_MFPL_StockUpload", parameter);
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
            //throw new NotImplementedException();
        }
    }
}

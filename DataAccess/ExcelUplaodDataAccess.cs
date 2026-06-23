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
using CEMS.DTO.ExcelUpoad;
using System.Configuration;


namespace CEMS.DataAccess
{
    public class ExcelUplaodDataAccess
    {
        public void UploadData(List<ExcelUploadDTO> ExcelUploadDTO, int userId, string filename)
        {
            try
            {


                foreach (var item in ExcelUploadDTO)

                {
                    try
                    {
                        SqlParameter[] parameter = new SqlParameter[5];
                       parameter[0] = new SqlParameter("@StateID", item.State);
                      //  parameter[1] = new SqlParameter("@ID", item.ID);
                        parameter[1] = new SqlParameter("@ItemNo", item.Material);
                       // parameter[3] = new SqlParameter("@BaseUOMID", item.BaseUOM);
                        parameter[2] = new SqlParameter("@MRP", item.MRP);
                      //  parameter[5] = new SqlParameter("@Currency", item.Currency);
                        parameter[3] = new SqlParameter("@StartDate", item.StartDate);
                        parameter[4] = new SqlParameter("@EndDate ", item.EndDate);
                       // parameter[8] = new SqlParameter("@IsActive", item.IsActive);
                       

                        int ds = DBConnection.ExecuteNonQuery("PROC_MFPL_UpdateMRPMaster", parameter);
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
                    //throw new NotImplementedException();
}
    


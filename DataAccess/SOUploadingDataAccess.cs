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
using CEMS.DTO.SalesOrderUpload;
using System.Configuration;

namespace CEMS.DataAccess
{
    public class SOUploadingDataAccess
    {
        public void UpdateData(List<SODatadto> sodataDto, int userId, string FileName)
        {
            try
            {


                foreach (var item in sodataDto)

                {

                    try
                    {
                        SqlParameter[] parameter = new SqlParameter[4];
                        parameter[0] = new SqlParameter("@ExcelPOID", item.PONoID);
                        parameter[1] = new SqlParameter("@ExcelPOItemID", item.POItemNoID);
                        parameter[2] = new SqlParameter("@ExcelSapSoNo", item.SAPSONo);
                        parameter[3] = new SqlParameter("@ExcelSapItemID", item.SAPSOItemNo);

                        DataSet ds = DBConnection.ExecuteDataSetSPDB("UpdatePO", parameter);

                    }
                    catch (Exception ex)
                    {
                        SaveErrorLog(userId, ex.Message, ExcelUploadType.SoUpload, FileName);
                    }
                }
            }


            catch (Exception ex)
            {
                SaveErrorLog(userId, "Main Catch Exception - " + ex.Message, ExcelUploadType.SoUpload, FileName);
                throw;
            }

        }

        public void SaveErrorLog(int userId, string errormessage, string type, string filename)
        {

            string sp_name = "ErrorInsert";

            try
            {
                SqlParameter[] parameter = new SqlParameter[4];

                parameter[0] = new SqlParameter("@userid", userId);
                parameter[1] = new SqlParameter("@errormsg", errormessage);
                parameter[2] = new SqlParameter("@type", type);
                parameter[3] = new SqlParameter("@filename", filename);

                SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
    }
}




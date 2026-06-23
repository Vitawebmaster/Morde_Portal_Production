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
   public class BuildMasterDataAccess : IBuilMasterDataAccess

    {
        public bool UploadBuild(BuildMasterDTO buildmasterDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_UploadBuild_Web";

            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@FileName", buildmasterDTO.FileName);
            parameter[1] = new SqlParameter("@BuildVersion", buildmasterDTO.BuildVersion);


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

        public DataSet GetBuildDetails()
        {
            DataSet dsBuilds = new DataSet();
            string strQuery = "select BuildID,BuildName,Version from BuildMaster";

            try
            {

                dsBuilds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return dsBuilds;
        }

        public string ValidateAPKFile(BuildMasterDTO buildmasterDTO)
        {
            string errorMessage = "";
            try
            {
                if (postedFile.FileName != "")
                {
                    string[] validFileTypes = { ".apk", ".APK" };
                    string ext = System.IO.Path.GetExtension(postedFile.FileName);

                    if (ext != validFileTypes[0] || ext != validFileTypes[1])
                    {
                        errorMessage = "";
                    }
                }
                else
                {
                    errorMessage = "Please select a file to upload";
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Unknown error has occurred.";
                throw ex;
            }

            return errorMessage;
        }
    }
}

using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.IO;
using System.Collections.Generic;
using DAL;
using System.Text;

/// <summary>
/// Summary description for FileManager
/// </summary>
public class FileManager
{
    public FileManager()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    public string CreateFileName(HttpPostedFile postedFile)
    {
        string fileName = "";

        //Get the file extension of the file
        string postedFileExtension = postedFile.FileName.Substring(postedFile.FileName.LastIndexOf('.') + 1);
        try
        {
            fileName = Guid.NewGuid().ToString();
            fileName = fileName + "." + postedFileExtension;

        }
        catch (Exception)
        {
            fileName = "";
            throw;
        }

        return fileName;

    }

    public string ValidateFile(HttpPostedFile postedFile)
    {
        string errorMessage = "";
        try
        {
            if (postedFile.FileName != "")
            {
                if (!(postedFile.ContentType.ToString().Contains("application/msword") || postedFile.ContentType.ToString().Contains("application/pdf") || postedFile.ContentType.ToString().Contains("application/docx") || postedFile.ContentType.ToString().Contains("application/vnd.openxmlformats-officedocument.wordprocessingml.document")))
                {
                    errorMessage += "Only .pdf, .doc, and .docx files are allowed.";
                }
            }
            else
            {
                errorMessage = "Please select a file to upload";
            }
        }
        catch (Exception)
        {
            errorMessage = "Unknown error has occurred.";
            throw;
        }

        return errorMessage;
    }

    public string ValidateExcelFile(HttpPostedFile postedFile)
    {
        string errorMessage = "";
        try
        {
            if (postedFile.FileName != "")
            {
                if (!postedFile.ContentType.ToString().Contains("application/vnd.ms-excel") || !postedFile.ContentType.ToString().Contains("application/octet-stream"))
                {
                    errorMessage += "";
                }
                else if ((postedFile.ContentType.ToString().Contains("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")))
                {
                    errorMessage += "";
                }
                else
                {
                    errorMessage += "Only .xls and .xlsx files are allowed.";
                }
            }
            else
            {
                errorMessage = "Please select a file to upload";
            }
        }
        catch (Exception)
        {
            errorMessage = "Unknown error has occurred.";
            //throw;
        }

        return errorMessage;
    }

    public string ValidateAPKFile(HttpPostedFile postedFile)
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
        catch (Exception)
        {
            errorMessage = "Unknown error has occurred.";
            throw;
        }

        return errorMessage;
    }

    public  void DownloadToExcel(DataSet dsExcelData, string FileName)
    {
        HttpResponse response = HttpContext.Current.Response;
        DataTable dtSource = new DataTable();
        dtSource = dsExcelData.Tables[0];
        response.Clear();

        var dataTable = dsExcelData.Tables[0];
        StringBuilder builder = new StringBuilder();
        List<string> columnNames = new List<string>();
        List<string> rows = new List<string>();

        foreach (DataColumn column in dataTable.Columns)
        {
            columnNames.Add(column.ColumnName);
        }

        builder.Append(string.Join(",", columnNames.ToArray())).Append("\n");

        foreach (DataRow row in dataTable.Rows)
        {
            List<string> currentRow = new List<string>();

            foreach (DataColumn column in dataTable.Columns)
            {
                object item = row[column];

                currentRow.Add(item.ToString());
            }

            rows.Add(string.Join(",", currentRow.ToArray()));
        }

        builder.Append(string.Join("\n", rows.ToArray()));

        //For csv Download
        //response.ContentType = "text/csv";        
        //string myfileName = FileName + "_" + DateTime.Now.ToString("dd-MMM-yyyy") + ".csv";

        response.ContentType = "application/vnd.ms-excel";
        string myfileName = FileName/* + "_" + DateTime.Now.ToString("dd-MMM-yyyy")*/ + ".xls";
        response.AddHeader("Content-Disposition", "attachment;filename=" + myfileName);
        response.Write(builder.ToString());
        response.End();
    }
}

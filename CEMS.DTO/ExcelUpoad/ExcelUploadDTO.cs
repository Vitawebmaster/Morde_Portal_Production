using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Globalization;
using System.Threading;

namespace CEMS.DTO.ExcelUpoad
{
   public class ExcelUploadDTO
    {
       // public int ItemNo { get; set; }
        public ExcelUploadDTO()
        { }
        public ExcelUploadDTO(DataRow row)
        {


            State = row["State"].ToString();
            ID = row["ID"].ToString();
            Material = row["Material"].ToString();
            BaseUOM = row["Base UOM"].ToString();             
            MRP = row["MRP"].ToString();
            Currency = row["Currency"].ToString();
            //StartDate =DateTime.Parse(row["Start Date"].ToString());
            //EndDate =DateTime.Parse( row["End Date"].ToString());
            IsActive = row["IsActive"].ToString();

            if (!string.IsNullOrEmpty(row["Start Date"].ToString().Trim()))
            {
                if (row["Start Date"].ToString().Trim() == "00.00.0000" || row["Start Date"].ToString().Trim() == "" || row["Start Date"].ToString().Trim() == "00/00/0000")
                {
                    StartDate = null;
                }
                else
                {

                    CultureInfo newCulture = (CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
                    newCulture.DateTimeFormat.ShortDatePattern = "dd-MMM-yyyy";
                    newCulture.DateTimeFormat.DateSeparator = "-";
                    Thread.CurrentThread.CurrentCulture = newCulture;
                    var tempManufacturerDate = row["Start Date"].ToString();
                    //Line Develope By Paresh 
                    DateTime ProperDate = Convert.ToDateTime(tempManufacturerDate);
                    var format = new string[] { "yyyy-MM-dd", "MM/dd/yyyy", "yyyyMMdd", "MM-dd-yy", "dd.MM.yyyy", "dd/mm/yyyy", "dd/M/yyyy", "dd-M-yyyy", "dd/mm/yy", "dd/mm/yyyy", "dd-mm-yy", "dd-mm-yyyy","dd-mmm-yy" }.ToString().Trim();
                    //string d = "" + ProperDate + "";
                    //Line Develope By Paresh 
                    DateTime Date = ProperDate;
                    DateTime dt = Date;
                    //DateTime dt = DateTime.ParseExact(d, format, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    string newString = dt.ToString("yyyy-MM-dd 00:00:00.000");
                    DateTime dateTime;
                    if (DateTime.TryParse(newString, out dateTime))
                    {
                        StartDate = dateTime;
                    }
                }
            }
            else
            {
                StartDate = null;
            }

            if (!string.IsNullOrEmpty(row["End Date"].ToString().Trim()))
            {
                if (row["End Date"].ToString().Trim() == "00.00.0000" || row["End Date"].ToString().Trim() == "" || row["End Date"].ToString().Trim() == "00/00/0000")
                {
                    EndDate = null;
                }
                else
                {
                    CultureInfo newCulture = (CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
                    newCulture.DateTimeFormat.ShortDatePattern = "dd-MMM-yyyy";
                    newCulture.DateTimeFormat.DateSeparator = "-";
                    Thread.CurrentThread.CurrentCulture = newCulture;
                    var tempManufacturerDate = row["End Date"].ToString();
                    DateTime ProperDate = Convert.ToDateTime(tempManufacturerDate);
                    var format = new string[] { "yyyy-MM-dd", "MM/dd/yyyy", "yyyyMMdd", "MM-dd-yy", "dd.MM.yyyy", "dd/mm/yyyy", "dd/M/yyyy", "dd-M-yyyy", "dd/mm/yy", "dd/mm/yyyy", "dd-mm-yy", "dd-mm-yyyy" , "dd-mmm-yy" };
                    //string d = "" + tempManufacturerDate + "";
                    DateTime Date = ProperDate;
                    DateTime dt = Date;
                    //DateTime dt = DateTime.ParseExact(d, format, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    string newString = dt.ToString("yyyy-MM-dd 00:00:00.000");
                    DateTime dateTime;
                    if (DateTime.TryParse(newString, out dateTime))
                    {
                        EndDate = dateTime;
                    }

                }
            }
            else
            {
                EndDate = null;
            }


        }

        public string State { get; set; }
        public string ID { get; set; }
        public string Material { get; set; }
        public string BaseUOM { get; set; }
        public string MRP { get; set; }
        public string Currency { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string IsActive { get; set; }
 

    }
}

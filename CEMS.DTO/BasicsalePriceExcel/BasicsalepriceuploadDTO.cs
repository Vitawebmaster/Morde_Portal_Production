using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CEMS.DTO.BasicsalePriceExcel
{
    public class BasicsalepriceuploadDTO
    {
        public BasicsalepriceuploadDTO()
        {}


        public BasicsalepriceuploadDTO(DataRow row)
        {
            ID = row["ID"].ToString();
            Material = row["Material"].ToString();
             PriceGroup = row["Price Group"].ToString();
            State = row["State"].ToString();
            BasicSalesPrice = row["Basic Sales Price"].ToString();
            City = row["City"].ToString();
            // ItemNo = row["ItemNo"].ToString();
            //  ItemID = row["ItemID"].ToString();
            //EndDate =DateTime.Parse( row["End Date"].ToString());
            Status = row["Status"].ToString();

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
                    var format = new string[] { "yyyy-MM-dd", "MM/dd/yyyy", "yyyyMMdd", "MM-dd-yy", "dd.MM.yyyy", "dd/mm/yyyy", "dd/M/yyyy", "dd-M-yyyy", "dd/mm/yy", "dd/mm/yyyy", "dd-mm-yy", "dd-mm-yyyy", "dd-mmm-yy" }.ToString().Trim();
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
                    var format = new string[] { "yyyy-MM-dd", "MM/dd/yyyy", "yyyyMMdd", "MM-dd-yy", "dd.MM.yyyy", "dd/mm/yyyy", "dd/M/yyyy", "dd-M-yyyy", "dd/mm/yy", "dd/mm/yyyy", "dd-mm-yy", "dd-mm-yyyy", "dd-mmm-yy" };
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

      //  public string BasicPrice { get;  set; }
        public string BasicSalesPrice { get; private set; }
        public object EndDate { get;  set; }
        public string ID { get;  set; }
     //   public string ItemID { get;  set; }
        public string ItemNo { get;  set; }
        public string Material { get;  set; }
        public string PriceGroup { get;  set; }
        public object StartDate { get;  set; }
        public string State { get;  set; }
        public string Status { get;  set; }
        public string City { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CEMS.DTO.PricingMasterExcel
{
    public class PricingMasterUploadDTO
    {
        public PricingMasterUploadDTO()
        {
        }

        public PricingMasterUploadDTO(DataRow row)
        {


            ID = row["ID"].ToString();
            PriceGroup = row["PriceGroup"].ToString();
            State = row["Region"].ToString();
            Description = row["Material"].ToString();
            BaseUOM = row["Base UOM"].ToString();
            BasicPrice = row["BasicPrice"].ToString();
            BasicSalesPrice= row["BasicSalesPrice"].ToString();
            MRP = row["MRP"].ToString();
            DLP = row["DistributorLandedPrice"].ToString();
            City = row["City Code"].ToString();

            ItemNo = row["ItemNo"].ToString();
            //ItemID =row["ItemID"].ToString();
            //EndDate =DateTime.Parse( row["End Date"].ToString());
            Status = row["Status"].ToString();

            // string Status = "C";
            if (!string.IsNullOrEmpty(row["StartDate"].ToString().Trim()))
            {
                if (row["StartDate"].ToString().Trim() == "00.00.0000" || row["StartDate"].ToString().Trim() == "" || row["StartDate"].ToString().Trim() == "00/00/0000")
                {
                    StartDate = null;
                }
                else
                {

                    CultureInfo newCulture = (CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
                    newCulture.DateTimeFormat.ShortDatePattern = "dd-MMM-yyyy";
                    newCulture.DateTimeFormat.DateSeparator = "-";
                    Thread.CurrentThread.CurrentCulture = newCulture;
                    var tempManufacturerDate = row["StartDate"].ToString();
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

            if (!string.IsNullOrEmpty(row["EndDate"].ToString().Trim()))
            {
                if (row["EndDate"].ToString().Trim() == "00.00.0000" || row["EndDate"].ToString().Trim() == "" || row["EndDate"].ToString().Trim() == "00/00/0000")
                {
                    EndDate = null;
                }
                else
                {
                    CultureInfo newCulture = (CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
                    newCulture.DateTimeFormat.ShortDatePattern = "dd-MMM-yyyy";
                    newCulture.DateTimeFormat.DateSeparator = "-";
                    Thread.CurrentThread.CurrentCulture = newCulture;
                    var tempManufacturerDate = row["EndDate"].ToString();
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

        public string State { get; set; }
        public string ID { get; set; }
        public string PriceGroup { get; set; }
        public string Description { get; set; }
        public string BaseUOM { get; set; }
        public string BasicPrice { get; set; }
        public string BasicSalesPrice { get; set; }
        public string MRP { get; set; }
        public string DLP { get; set; }
        //   public string Currency { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }
        public string ItemNo { get; set; }
        public string ItemID { get; set; }
        public string City { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class CreateForecastDTO
    {
        public string id;
        public string TemplateName;
        public int StatusID;
        public int FromMonthID;
        public int ToMonthID;
        public int FromYearID;
        public int ToYearID;
        public int UserID;
        public string HeaderId;
        public int ForeCastTemplateID;
        public int MonthNumber;
        public DateTime FromDate;
        public DateTime ToDate;
        public int WeekNumber;

        public int weeknoid { get; set; }
        public string WeekNo { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public int Index { get; set; }
        public string iddetail { get; set; }

        //Inserting data in Forecast

        public int DistributorID;
        public int ItemID;
        public int MonthNumberID;
        public string Quantity;
        public int BetweenMonthID;
        public int EndMonthID;
        public string BetweenMonthQuantity;
        public string EndMonthQuantity;
        public int DistributorForecastStatusID;
        public Decimal WOne;
        public Decimal WTwo;
        public Decimal WThree;
        public Decimal WFour;
        public Decimal WFive;

        //#insertinweekwise#

        //public decimal WeekOneQty;
        //public decimal WeekTwoQty;
        //public decimal WeekThreeQty;
        //public decimal WeekFourQty;
        //public decimal WeekFiveQty;

        public string WeekOneQty;
        public string WeekTwoQty;
        public string WeekThreeQty;
        public string WeekFourQty;
        public string WeekFiveQty;

    }
}

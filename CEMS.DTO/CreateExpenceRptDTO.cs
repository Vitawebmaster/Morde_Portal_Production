using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
   public class CreateExpenceRptDTO
    {
        public string ExpRptID;
        public string Report_Name;
        public string TravelDestinationName;
        public string EmployeeName;
        public string Emp_Name;
        public string Report_Date;
        public string Location;
        public string Designation;
        public string Tour_Name;
        public string Tour_Type;
        public string Expense_Type;
        public string Transport_Type;
        public string Mode_Of_Transport;
        public string Transport_DailyLimit;
        public string Lodging_Type;
        public string Lodging_DailyLimit;
        public string Amount_Spend;
        public string Vendor_Name;
        public string Reciept;
        public string Attach_Reciept;
        public string Expense_Comment;
        public string FoodLimit;
        public string UserID;
        public string Status;
        public string ExpnseType;
        public string CityType;
        public string MonthlyEntitlement;
        public string MonthlyDaliyLimit;
        public string TotalAmount;
        public string UploadImage;
        public string paidstatus;
        public string ammountpaid;
        public string StateID;
        public string DistrictID;

        public string BackOfficeApprovedStatus;
        public string BackOfficeApprovedAmount;
        public string BackOfficeComment;


        #region Food
        public string FoodDailyLimit;
        public string FoodAmmountSpend;
        public string UploadFoodImage;
        public string FoodVender;
        public string FoodReceipt;
        public string FoodComment;
        #endregion

        #region Lodging
        public string UploadLodgingImage;
        #endregion

        #region Other
        public string UploadOtherImage;
        #endregion
    }
}

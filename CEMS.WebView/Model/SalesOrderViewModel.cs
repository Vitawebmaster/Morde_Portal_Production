using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using CEMS.DTO;
namespace CEMS.WebView.Model
{
   
        public class SalesOrderViewModel
        {
            public List<SalesOrderDTO> SalesOrder { get; set; }
            public List<SalesOrderDTONew> SalesOrderNew { get; set; }
        }

    public class TourPlanViewModel
    {
        public List<TourPlanDTO> TourPlan { get; set; }
      
    }

    public class ChefDemoViewModel
    {
        public List<ChefDemoRequestDTO> ChefDemo { get; set; }

    }

    public class SurveyAssignModel
    {
        public List<SurveyAssignDTO> AssignSurvey { get; set; }
    }

    public class SurveyTextAreaModel
    {
        public List<SurveyTextAreaDTO> SurveyTextArea { get; set; }
    }
    public class SurveyTextModel
    {
        public List<SurveyTextDTO> SurveyText { get; set; }
    }

    public class SurveyRadioButtonModel
    {
        public List<SurveyRadioDTO> SurveyRadioButton { get; set; }
    }
    public class SurveyCheckBoxModel
    {
        public List<SurveyCheckBoxDTO> SurveyCheckBox { get; set; }
    }
    public class SurveyDropDownModel
    {
        public List<SurveyDropDownDTO> SurveyDropDown { get; set; }
    }
}
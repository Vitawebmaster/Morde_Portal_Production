using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class SurveyAssignDTO
    {
        public int SurveyId { get; set; }
        public string AssignTo { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string AssignToId { get; set; }
        public string StateCode { get; set; }
        public string CityCode { get; set; }
        public string Email { get; set; }
        public int Segment1 { get; set; }
        public int Segment2 { get; set; }
        public string Segment1Text { get; set; }
        public string Segment2Text { get; set; }
    }

    public class SurveyTextAreaDTO
    {
        public int SurveyId { get; set; }
        public string Question { get; set; }
        public int QuestionNumber { get; set; }
        public string ControlType { get; set; }
        public bool IsMandatory { get; set; }

    }

    public class SurveyTextDTO
    {
        public int SurveyId { get; set; }
        public string Question { get; set; }
        public int QuestionNumber { get; set; }
        public string ControlType { get; set; }
        public bool IsMandatory { get; set; }
    }

    public class SurveyRadioDTO
    {
        public int SurveyId { get; set; }
        public string Question { get; set; }
        public string Tilte { get; set; }
        public int OptionNumber { get; set; }
        public string ControlType { get; set; }
        public bool IsMandatory { get; set; }
    }

    public class SurveyCheckBoxDTO
    {
        public int SurveyId { get; set; }
        public string Question { get; set; }
        public string Tilte { get; set; }
        public int OptionNumber { get; set; }
        public string ControlType { get; set; }
        public bool IsMandatory { get; set; }
    }

    public class SurveyDropDownDTO
    {
        public int SurveyId { get; set; }
        public string Question { get; set; }
        public string Tilte { get; set; }
        public int OptionNumber { get; set; }
        public string ControlType { get; set; }
        public bool IsMandatory { get; set; }
    }
}

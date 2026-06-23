using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System.Data;
using System.Data.SqlClient;

namespace CEMS.DataAccess
{
    public class SurveyListDataAccess
    {
        public DataSet GetSurveyList(string status)
        {
            string wheretext = "";
            if (status == "")
            {
                wheretext = "";
            }
            else if (status == "1")
            {
                wheretext = "where status.ID=1 ";
            }
            else if (status == "2")
            {
                wheretext = "where status.ID=2 ";
            }
            else if (status == "3")
            {
                wheretext = "where status.ID=3 ";
            }
            else if (status == "4")
            {
                wheretext = "where status.ID=4 ";
            }
            else if (status == "5")
            {
                wheretext = "where status.ID=5 ";
            }
            else if (status == "6")
            {
                wheretext = "where status.ID=6 ";
            }
            else 
            {
                wheretext = "";
            }
            DataSet ds = new DataSet();
            string CommandString = @"select sh.ID, sh.SurveyName, sh.StartDate, sh.EndDate, sh.AssignTo,sh.Status, sh.WhenEntered, sh.WhenModified,
                                     status.Title from SurveyHeader Sh join SurveyStatus Status on sh.Status = status.ID "+ wheretext + " order by sh.ID desc";
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            return ds;
        }

        public DataSet getQuestions(string SurveyId)
        {
            DataSet ds = new DataSet();
            string CommandString = @"select SurveyQuestions.ID,Question,SurveyQuestions.IsMandotry,ControlId,ControlType.EnumName as Control,SurveyQuestions.CreatedAt from SurveyQuestions
                                    join  ControlType on SurveyQuestions.ControlID=ControlType.Id
                                    where SurveyId= '" + SurveyId + "'" +
                                    @"order by SurveyQuestions.CreatedAt  asc 
                                     select Id,SurveyName,Convert(varchar,StartDate,106) as [StartDate],Convert(varchar,EndDate,106)as [EndDate],Details from SurveyHeader  where Id= '" + SurveyId + "'";
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            return ds;
        }

        public DataSet getSurveyDetails(string surveyId)
        {
            DataSet ds = new DataSet();
           // DataSet ds = new DataSet();
            string CommandString = @"select Id,SurveyName,Convert(Varchar,StartDate,106) as StartDate,Convert(Varchar,EndDate,106) as EndDate,Details from SurveyHeader where Id = "+ surveyId +
                                    @"Select SurveyQuestions.ID as QuestionId,Question,IsMandotry, ControlId,ControlType.EnumName from SurveyQuestions
                                    join ControlType on ControlType.Id=SurveyQuestions.controlId where SurveyQuestions.SurveyId = " + surveyId;
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            return ds;
          
        }

        public DataSet getSurveyAssignToList(string surveyId, string AssignToId)
        {
            DataSet ds = new DataSet();
            string CommandString = "";
            if (AssignToId == "")
            {
                CommandString = @"select 0 as AssignToId, 'Select' as AssignTo union 
                                    select PublishSurvey.AssignTo as AssignToId, Assignment.AssignTo from PublishSurvey
                                    join  Assignment on PublishSurvey.AssignTo=Assignment.Id
                                    where SurveyId= '" + surveyId + "'" +
                                       @"select 0 as StateID, 'Select' as State union
                                     select Distinct(PublishSurvey.StateID),State from PublishSurvey
                                     join stateMAster on StateMaster.Region_Code=PublishSurvey.StateID  where SurveyId = '" + surveyId + "'";
            }
            else
            {
                CommandString = @"select 0 as StateID, 'Select' as State union
                                     select Distinct(PublishSurvey.StateID),State from PublishSurvey
                                     join stateMAster on StateMaster.Region_Code=PublishSurvey.StateID 
                                     join  Assignment on PublishSurvey.AssignTo=Assignment.Id  where SurveyId = '" + surveyId + "' and Assignment.Id= '" + AssignToId + "' ";
            }
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            return ds;
        }
        
        public DataSet getSurveyCity(string RegonCode)
        {
            DataSet ds = new DataSet();
            string CommandString = @"select 0 as CityCode,'Select' as Name  union 
                                    select PublishSurvey.CityCode,Name from CityMaster 
                                    join PublishSurvey on PublishSurvey.CityCode=CityMAster.CityCode and CityMaster.RegionCode=PublishSurvey.StateID
                                    where RegionCode= '" + RegonCode + "'";
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            return ds;
        }
        
        public DataSet getState()
        {
            DataSet ds = new DataSet();
            string CommandString = @"select 0 as Region_Code,'Select' as State union select Region_Code,State from StateMaster order by Region_code asc";
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            return ds;
        }

        public DataSet getAssignTo()
        {
            DataSet ds = new DataSet();
            string CommandString = @"select 0 as Id,'Select' as AssignTo  union select Id,AssignTo from Assignment";
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            return ds;
        }

        public DataSet getCity(string RegonCode)
        {
            DataSet ds = new DataSet();
            string CommandString = @"select 0 as CityCode,'Select' as Name  union select CityCode,Name from CityMaster where RegionCode= '" + RegonCode + "'";
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            return ds;
        }

        public int insertAssignSurvey(SurveyAssignDTO obj)
        {
            int resultAssignSurvey = 0;
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@SurveyId", obj.SurveyId);
            param[1] = new SqlParameter("@AssignToId", obj.AssignToId);
            param[2] = new SqlParameter("@StateCode", obj.StateCode);
            param[3] = new SqlParameter("@CityCode", obj.CityCode);
            param[4] = new SqlParameter("@Email", obj.Email);
            resultAssignSurvey = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_AssignSurvey", param);
            return resultAssignSurvey;
        }

        public DataSet getUsersCustomer(string UserID, string SateId, string CityId)
        {
            throw new NotImplementedException();
        }

        public int CloseSurvey(string surveyID)
        {
            int resultAssignSurvey = 0;
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@SurveyId", surveyID);

            resultAssignSurvey = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_CloseSurvey", param);
            return resultAssignSurvey;
        }

        public int createSurvey(string SurveyName, string StartDate, string EndDate, string SurveyDetail, string UserId)
        {
            int result = 0;
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@SurveyName", SurveyName);
            param[1] = new SqlParameter("@StartDate", StartDate);
            param[2] = new SqlParameter("@EndDate", EndDate);
            param[3] = new SqlParameter("@SurveyDetail", SurveyDetail);
            param[4] = new SqlParameter("@UserId", UserId);
            result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_CreateSurvey", param);
            return result;
        }

        public DataSet FillControlType()
        {
            DataSet ds = new DataSet();
            string CommandString = @"Select 0 as Id,'Select' as EnumName
                                    union
                                    select Id,EnumName from ControlType order by Id Asc";
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            return ds;
        }

        public int insertSurveyTextQuestions(SurveyTextDTO sTDTO)
        {
            int result = 0;
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@SurveyId", sTDTO.SurveyId);
            param[1] = new SqlParameter("@ControlType", sTDTO.ControlType);
            param[2] = new SqlParameter("@Question", sTDTO.Question);
            param[3] = new SqlParameter("@QuestionNumber", sTDTO.QuestionNumber);
            param[4] = new SqlParameter("@IsMandatory", sTDTO.IsMandatory);
            result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_InsertSurveyTextQuestions", param);
            return result;
           // throw new NotImplementedException();
        }

        public int insertRadioButtonQuestions(SurveyRadioDTO sTRDTO)
        {
            int result = 0;
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@SurveyId", sTRDTO.SurveyId);
            param[1] = new SqlParameter("@ControlType", sTRDTO.ControlType);
            param[2] = new SqlParameter("@Question", sTRDTO.Question);
            param[3] = new SqlParameter("@QuestionNumber", sTRDTO.OptionNumber);
            param[4] = new SqlParameter("@Title", sTRDTO.Tilte);
            param[5] = new SqlParameter("@IsMandatory", sTRDTO.IsMandatory);
            result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_InsertCheckBoxQuestions", param);
            return result;
        }

        public int insertDropDownQuestions(SurveyDropDownDTO sDDTO)
        {
            int result = 0;
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@SurveyId", sDDTO.SurveyId);
            param[1] = new SqlParameter("@ControlType", sDDTO.ControlType);
            param[2] = new SqlParameter("@Question", sDDTO.Question);
            param[3] = new SqlParameter("@QuestionNumber", sDDTO.OptionNumber);
            param[4] = new SqlParameter("@Title", sDDTO.Tilte);
            param[5] = new SqlParameter("@IsMandatory", sDDTO.IsMandatory);
            result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_InsertDropDownQuestions", param);
            return result;
        }
    }
}

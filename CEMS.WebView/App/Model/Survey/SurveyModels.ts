module CemsAppModule.SurveyModels {
    'use strict';
    //import interface modules
    import Contracts = CemsAppModule.SurveyContracts;
    //survey header model declaration
    export class SurveyHeaderModel implements Contracts.ISurveyHeaderModel {
        constructor(public ID: number = 0,
            public SurveyName: string = "",
            public Status: number = 0,
            public StartDate: Date = new Date(),
            public EndDate: Date = new Date(),
            public Details: string = "",
            public AssignTo: string = "",
            public WhenEntered: Date = new Date(),
            public WhenModified: Date,
            public StatusTitle: string,
            public SurveyQuestion: Contracts.ISurveyQuestionModel[]
        ) {
            if (ID > 0)
                this.ID = ID;
            if (SurveyName !== null)
                this.SurveyName = SurveyName;
            if (Status > 0)
                this.Status = Status;
            if (StartDate !== null)
                this.StartDate = StartDate;
            if (EndDate !== null)
                this.EndDate = EndDate;
            if (Details !== null)
                this.Details = Details;
            if (AssignTo !== null)
                this.AssignTo = AssignTo;
            if (WhenEntered !== null)
                this.WhenEntered = WhenEntered;
            if (WhenModified !== null)
                this.WhenModified = WhenModified;
            if (StatusTitle !== null)
                this.StatusTitle = StatusTitle;
            if (SurveyQuestion != null)
                this.SurveyQuestion = SurveyQuestion;
        }
    }
    //survey status model declaration
    export class SurveyStatusModel implements Contracts.ISurveyStatusModel {
        constructor(public ID: number = 0, public Title = "") {
            this.ID = ID;
            this.Title = Title;
        }
    }
    //control type model declaration
    export class ControlTypeModel implements Contracts.ISurveyControlTypeModel {
        constructor(public ID: number = 0,
            public EnumName: string = "",
            public CreatedBy: number = 0,
            public CreatedAt: Date = new Date(),
            public IsActive: boolean = true,
            public FriendlyName: string = "",
            public WhenEntered: Date,
            public WhenModified: Date
        ) {
            if (ID > 0)
                this.ID = ID;
            if (EnumName !== null)
                this.EnumName = EnumName;
            if (CreatedBy > 0)
                this.CreatedBy = CreatedBy;
            if (CreatedAt !== null)
                this.CreatedAt = CreatedAt;
            if (IsActive !== null)
                this.IsActive = IsActive;
            if (FriendlyName !== null)
                this.FriendlyName = FriendlyName;
            if (WhenEntered !== null)
                this.WhenEntered = WhenEntered;
            if (WhenModified !== null)
                this.WhenModified = WhenModified;
        }
    }
    //survey question model declaration
    export class SurveyQuentionModel implements Contracts.ISurveyQuestionModel {
        constructor(public ID: number = 0,
            public SurveyID: number = 0,
            public ControlID: number = 0,
            public QuestionType: string = '',
            public IsMandotry: boolean = false,
            public Question: string = '',
            public CreatedBy: number = 0,
            public CreatedAt: Date = new Date(),
            public IsActive: boolean = false,
            public WhenEntered: Date,
            public WhenModified: Date,
            public QuestionTemplateRadioCheckboxes: Contracts.IQuestionTemplateRadioCheckBoxModel[] = [],
            public QuestionTemplateTextboxMultitexts: Contracts.IQuestionTemplateMultilineTextBoxModel[] = [],
            public QuestionTemplateDDMultiSels: Contracts.IQuestionTemplateAnswerDDMultiSelectModel[] = []
        ) {
            if (ID > 0)
                this.ID = ID;
            if (SurveyID > 0)
                this.SurveyID = SurveyID;
            if (ControlID > 0)
                this.ControlID = ControlID;
            if (QuestionType !== null)
                this.QuestionType = QuestionType;
            if (Question !== null)
                this.Question = Question;
            if (CreatedBy > 0)
                this.CreatedBy = CreatedBy;
            if (CreatedAt !== null)
                this.CreatedAt = CreatedAt;
            if (IsActive !== null)
                this.IsActive = IsActive;
            if (WhenEntered !== null)
                this.WhenEntered = WhenEntered;
            if (WhenModified !== null)
                this.WhenModified = WhenModified;
            if (QuestionTemplateRadioCheckboxes !== null)
                this.QuestionTemplateRadioCheckboxes = QuestionTemplateRadioCheckboxes;
            if (QuestionTemplateTextboxMultitexts !== null)
                this.QuestionTemplateTextboxMultitexts = QuestionTemplateTextboxMultitexts;
            if (QuestionTemplateDDMultiSels !== null)
                this.QuestionTemplateDDMultiSels = QuestionTemplateDDMultiSels;
        }
    }
    //survey questiontype model declaretion
    export class SurveyQuestionTypeModel implements Contracts.ISurveyQuestionTypeModel {
        constructor(public ID: number = 0,
            public QuestionName: string = '') {
            if (ID >= 0)
                this.ID = ID;
            if (QuestionName !== null)
                this.QuestionName = QuestionName;
        }
    }
    export class SurveyQuestionAnswerModel implements Contracts.ISurveyQuestionAnswerModel {
        constructor(public AnswerDDMultiselectList: Contracts.ISurveyAnswerDDMultiSelectTemplateModel[],
            public AnswerRadioCheckboxList: Contracts.ISurveyAnswerCheckBoxRadioTemplateModel[],
            public AnswerTextboxMultilineTextboxList: Contracts.ISurveyAnswerTextBoxMultiLineTemplateModel[]) {
            this.AnswerDDMultiselectList = AnswerDDMultiselectList;
            this.AnswerRadioCheckboxList = AnswerRadioCheckboxList;
            this.AnswerTextboxMultilineTextboxList = AnswerTextboxMultilineTextboxList;
        }
    }
    //survey answer model declaration
    export class SurveyAnswersModel implements Contracts.ISurveyAnswersModel {
        constructor(public ID: number,
            public SurveyQuestionID: number,
            public Value: string,
            public CreatedAt: Date,
            public CreatedBy: number,
            public Type: string,
            public Answers: string,
            public WhenEntered: Date,
            public WhenModified: Date,
            public IsActive: boolean) {
            if (ID >= 0)
                this.ID = ID;
            if (SurveyQuestionID >= 0)
                this.SurveyQuestionID = SurveyQuestionID;
            if (Value !== null)
                this.Value = Value;
            if (CreatedAt !== null)
                this.CreatedAt = CreatedAt;
            if (CreatedBy !== null)
                this.CreatedBy = CreatedBy;
            if (Type !== null)
                this.Type = Type;
            if (Answers !== null)
                this.Answers = Answers;
            if (WhenEntered !== null)
                this.WhenEntered = WhenEntered;
            if (WhenModified !== null)
                this.WhenModified = WhenModified;
            if (IsActive !== null)
                this.IsActive = IsActive;
        }
    }
    //class declaration for SurveyAnswerTextBoxMultiLineTemplate
    export class SurveyAnswerTextBoxMultiLineTemplateModel implements Contracts.ISurveyAnswerTextBoxMultiLineTemplateModel {
        constructor(public Id: number, public QTemplateId: number, public UserId: number,
            public Answer: string, public CreatedAt: Date) {
            this.Id = Id;
            this.QTemplateId = QTemplateId;
            this.UserId = UserId;
            this.Answer = Answer;
            this.CreatedAt = CreatedAt;
        }
    }
    //class declaration for SurveyAnswerCheckBoxRadioTemplate
    export class SurveyAnswerCheckBoxRadioTemplateModel implements Contracts.ISurveyAnswerCheckBoxRadioTemplateModel {
        constructor(public Id: number, public QTemplateId: number, public UserId: number,
            public Value: boolean, public CreatedAt: Date) {
            this.Id = Id;
            this.QTemplateId = QTemplateId;
            this.UserId = UserId;
            this.Value = Value;
            this.CreatedAt = CreatedAt;
        }
    }
    //class to store take survey id
    export class TakeSurveyIdModel implements Contracts.ITakeSurveyIdModel {
        constructor(public QuestionId: number, public ControlId: number, public Id: number) {
            this.QuestionId = QuestionId;
            this.ControlId = ControlId;
            this.Id = Id;
        }
    }
    //class declaration for SurveyAnswerDDMultiSelectTemplate
    export class SurveyAnswerDDMultiSelectTemplateModel implements Contracts.ISurveyAnswerDDMultiSelectTemplateModel {
        constructor(public Id: number, public QTemplateId: number, public UserId: number,
            public Value: string, public CreatedAt: Date) {
            this.Id = Id;
            this.QTemplateId = QTemplateId;
            this.UserId = UserId;
            this.Value = Value;
            this.CreatedAt = CreatedAt;
        }
    }
    //survey question template model declaration
    export class QuestionTemplateMultilineTextBoxModel implements Contracts.IQuestionTemplateMultilineTextBoxModel {
        constructor(public Id: number,
            public QuestionId: number,
            public CreatedAt: Date,
            public IsMultilineTextBox: boolean, public RowCounter: number = 0) {
            this.Id = Id;
            this.IsMultilineTextBox = IsMultilineTextBox;
            this.CreatedAt = CreatedAt;
            this.QuestionId = QuestionId;
            this.RowCounter = RowCounter;
        }
    }
    //survey question template model declaration
    export class QuestionTemplateAnswerDdMultiSelectModel implements Contracts.IQuestionTemplateAnswerDDMultiSelectModel {
        constructor(public Id: number,
            public QuestionId: number,
            public Name: string,
            public SequenceNo: number,
            public CreatedAt: Date,
            public RowCounter: number = 0) {
            this.Id = Id;
            this.SequenceNo = SequenceNo;
            this.Name = Name;
            this.CreatedAt = CreatedAt;
            this.QuestionId = QuestionId;
            this.RowCounter = RowCounter;
        }
    }
    //survey question template model declaration
    export class QuestionTemplateRadioCheckBoxModel implements Contracts.IQuestionTemplateRadioCheckBoxModel {
        constructor(public Id: number, public QuestionId: number, public Title: string, public GridDataType: string, public IsControlTypeGrid: boolean,
            public CreatedAt: Date, public RowCounter: number = 0) {
            this.Id = Id;
            this.Title = Title;
            this.GridDataType = GridDataType;
            this.CreatedAt = CreatedAt;
            this.QuestionId = QuestionId;
            this.RowCounter = RowCounter;
        }
    }
    export class PublishSurveyDisplayModel implements Contracts.IPublishSurveyDisplayModel {
        constructor(public Id: number, public AssignToId: number, public AssignTo: string, public StateId: number, public State: string, public CityId: number, public City: string) {
            this.Id = Id;
            this.AssignToId = AssignToId;
            this.AssignTo = AssignTo;
            this.StateId = StateId;
            this.State = State;
            this.CityId = CityId;
            this.City = City;

        }
    }
    export class StateModel implements Contracts.IStateModel {
        constructor(public Id: number, public Region_Code: number, public State: string) {
            this.Region_Code = Region_Code;
            this.State = State;
            this.Id = Id;
        }
    }

    export class SurveyAssignmentModel implements Contracts.ISurveyAssignmentModel {
        constructor(public RowCount: number, public Id: number, public AssignTo: string) {
            this.RowCount = RowCount;
            this.Id = Id;
            this.AssignTo = AssignTo;
        }
    }
    export class PublishSurveyModel implements Contracts.IPublishSurveyModel {
        constructor(public Id: number, public SurveyId: number, public AssignToId: Array<number>,
            public StateId: Array<number>, public CreatedBy: number) {
            this.AssignToId = AssignToId;
            this.CreatedBy = CreatedBy;
            this.StateId = StateId;
            this.SurveyId = SurveyId;
        }
    }

    export class CityModel implements Contracts.ICityModel {
        constructor(public Id: number, public CityCode: number, public Name: string) {
            this.CityCode = CityCode;
            this.Name = Name;
            this.Id = Id;
        }
    }
}

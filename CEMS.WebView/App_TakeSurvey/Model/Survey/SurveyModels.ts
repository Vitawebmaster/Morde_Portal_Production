module CemsAppModuletakeSurvey.SurveyModelstakeSurvey {
    'use strict';
    //import interface modules
    import Contracts = CemsAppModuletakeSurvey.SurveyContractstakeSurvey;
    //survey header model declaration
    export class SurveyHeaderModeltakeSurvey implements Contracts.ISurveyHeaderModeltakeSurvey {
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
            public SurveyQuestion: Contracts.ISurveyQuestionModeltakeSurvey[]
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
     //survey question model declaration
    export class SurveyQuentionModeltakeSurvey implements Contracts.ISurveyQuestionModeltakeSurvey {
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
            public QuestionTemplateRadioCheckboxes: Contracts.IQuestionTemplateRadioCheckBoxModeltakeSurvey[] = [],
            public QuestionTemplateTextboxMultitexts: Contracts.IQuestionTemplateMultilineTextBoxModeltakeSurvey[] = [],
            public QuestionTemplateDDMultiSels: Contracts.IQuestionTemplateAnswerDDMultiSelectModeltakeSurvey[] = []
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
    export class SurveyQuestionAnswerModeltakeSurvey implements Contracts.ISurveyQuestionAnswerModeltakeSurvey {
        constructor(public AnswerDDMultiselectList: Contracts.ISurveyAnswerDDMultiSelectTemplateModeltakeSurvey[],
            public AnswerRadioCheckboxList: Contracts.ISurveyAnswerCheckBoxRadioTemplateModeltakeSurvey[],
            public AnswerTextboxMultilineTextboxList: Contracts.ISurveyAnswerTextBoxMultiLineTemplateModeltakeSurvey[]) {
            this.AnswerDDMultiselectList = AnswerDDMultiselectList;
            this.AnswerRadioCheckboxList = AnswerRadioCheckboxList;
            this.AnswerTextboxMultilineTextboxList = AnswerTextboxMultilineTextboxList;
        }
    }
    //survey answer model declaration
    export class SurveyAnswersModeltakeSurvey implements Contracts.ISurveyAnswersModeltakeSurvey {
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
    export class SurveyAnswerTextBoxMultiLineTemplateModeltakeSurvey implements Contracts.ISurveyAnswerTextBoxMultiLineTemplateModeltakeSurvey {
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
    export class SurveyAnswerCheckBoxRadioTemplateModeltakeSurvey implements Contracts.ISurveyAnswerCheckBoxRadioTemplateModeltakeSurvey {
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
    export class TakeSurveyIdModeltakeSurvey implements Contracts.ITakeSurveyIdModeltakeSurvey {
        constructor(public QuestionId: number, public ControlId: number, public Id: number) {
            this.QuestionId = QuestionId;
            this.ControlId = ControlId;
            this.Id = Id;
        }
    }
    //class declaration for SurveyAnswerDDMultiSelectTemplate
    export class SurveyAnswerDDMultiSelectTemplateModeltakeSurvey implements Contracts.ISurveyAnswerDDMultiSelectTemplateModeltakeSurvey {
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
    export class QuestionTemplateMultilineTextBoxModeltakeSurvey implements Contracts.IQuestionTemplateMultilineTextBoxModeltakeSurvey {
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
    export class QuestionTemplateAnswerDdMultiSelectModeltakeSurvey implements Contracts.IQuestionTemplateAnswerDDMultiSelectModeltakeSurvey {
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
    export class QuestionTemplateRadioCheckBoxModeltakeSurvey implements Contracts.IQuestionTemplateRadioCheckBoxModeltakeSurvey {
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
 }
 
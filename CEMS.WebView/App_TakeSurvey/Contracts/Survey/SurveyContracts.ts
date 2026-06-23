/// <reference path="../../../script/typings/angularjs/angular.d.ts" />
module CemsAppModuletakeSurvey.SurveyContractstakeSurvey {
    'use strict';
    //interface declaration for survey header data
    export interface ISurveyHeaderModeltakeSurvey {
        ID: number;
        SurveyName: string;
        Status: number;
        StartDate: Date;
        EndDate: Date;
        Details: string;
        AssignTo: string;
        WhenEntered: Date;
        WhenModified: Date;
        StatusTitle: string;
        SurveyQuestion: ISurveyQuestionModeltakeSurvey[];
    }
    //interface declaration for survey question data
    export interface ISurveyQuestionModeltakeSurvey {
        ID: number;
        SurveyID: number;
        ControlID: number;
        QuestionType: string;
        IsMandotry: boolean;
        Question: string;
        CreatedBy: number;
        CreatedAt: Date;
        IsActive: boolean;
        WhenEntered: Date;
        WhenModified: Date;
        QuestionTemplateDDMultiSels: IQuestionTemplateAnswerDDMultiSelectModeltakeSurvey[];
        QuestionTemplateRadioCheckboxes: IQuestionTemplateRadioCheckBoxModeltakeSurvey[];
        QuestionTemplateTextboxMultitexts: IQuestionTemplateMultilineTextBoxModeltakeSurvey[];
    }
    //interface declaration for survey answers data
    export interface ISurveyAnswersModeltakeSurvey {
        ID: number;
        SurveyQuestionID: number;
        Value: string;
        CreatedAt: Date;
        CreatedBy: number;
        Type: string;
        Answers: string;
        WhenEntered: Date;
        WhenModified: Date;
        IsActive: boolean;
    }
    //interface declaration for survey templates data
    export interface IQuestionTemplateRadioCheckBoxModeltakeSurvey {
        Id: number;
        QuestionId: number;
        Title: string;
        GridDataType: string;
        IsControlTypeGrid: boolean;
        CreatedAt: Date;
        RowCounter: number;
    }
    //interface declaration for survey templates data
    export interface IQuestionTemplateAnswerDDMultiSelectModeltakeSurvey {
        Id: number;
        QuestionId: number;
        Name: string;
        SequenceNo: number;
        CreatedAt: Date;
        RowCounter: number;
    }
    //interface declaration for survey templates data
    export interface IQuestionTemplateMultilineTextBoxModeltakeSurvey {
        Id: number;
        QuestionId: number;
        CreatedAt: Date;
        IsMultilineTextBox: boolean;
        RowCounter: number;
    }
    //interface declaration for survey header view scope data
    export interface ITakeSurveyControllerScopetakeSurvey extends ng.IScope {
        SurveyData: ISurveyHeaderModeltakeSurvey;
        questionNo: number;
        controlNo: number;
    }
    export interface ISurveyQuestionHeaderModeltakeSurvey {
        SurveyHeader: ISurveyHeaderModeltakeSurvey;
        SurveyQuestion: ISurveyQuestionModeltakeSurvey[];
    }
    export interface ITakeSurveyIdModeltakeSurvey {
        QuestionId: number;
        ControlId: number;
        Id: number;
    }
    export interface ISurveyQuestionAnswerModeltakeSurvey {
        AnswerTextboxMultilineTextboxList: ISurveyAnswerTextBoxMultiLineTemplateModeltakeSurvey[];
        AnswerRadioCheckboxList: ISurveyAnswerCheckBoxRadioTemplateModeltakeSurvey[];
        AnswerDDMultiselectList: ISurveyAnswerDDMultiSelectTemplateModeltakeSurvey[];
    }
    //interface declaration for ISurveyAnswerTextBoxMultiLineTemplate
    export interface ISurveyAnswerTextBoxMultiLineTemplateModeltakeSurvey {
        Id: number;
        QTemplateId: number;
        UserId: number;
        Answer: string;
        CreatedAt: Date;
    }
    //interface declaration for ISurveyAnswerCheckBoxRadioTemplate
    export interface ISurveyAnswerCheckBoxRadioTemplateModeltakeSurvey {
        Id: number;
        QTemplateId: number;
        UserId: number;
        Value: boolean;
        CreatedAt: Date;
    }
    //interface declaration for ISurveyAnswerDDMultiSelectTemplate
    export interface ISurveyAnswerDDMultiSelectTemplateModeltakeSurvey {
        Id: number;
        QTemplateId: number;
        UserId: number;
        Value: string;
        CreatedAt: Date;
    }
    //interface declaration for surveyHeader service
    export interface ISurveyHeaderServicetakeSurvey {
        save(data: ISurveyHeaderModeltakeSurvey): ng.IPromise<any>;
        find(id: number): ng.IPromise<ISurveyHeaderModeltakeSurvey>;
        getHeader(): ISurveyHeaderModeltakeSurvey;
        getSurveyId(): number;
        findAll(): ng.IPromise<ISurveyHeaderModeltakeSurvey[]>;
        Delete(id: number): ng.IPromise<any>;
    }
       //interface declaration for survey state service
    export interface ISurveyAnswerServicetakeSurvey {
        save(data: ISurveyQuestionAnswerModeltakeSurvey): ng.IPromise<any>;
        find(id: number): ng.IPromise<ISurveyQuestionAnswerModeltakeSurvey>;
    }
   
}


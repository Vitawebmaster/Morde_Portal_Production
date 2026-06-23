/// <reference path="../../../script/typings/angularjs/angular.d.ts" />
module CemsAppModule.SurveyContracts {
    'use strict';
    //interface declaration for survey header data
    export interface ISurveyHeaderModel {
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
        SurveyQuestion: ISurveyQuestionModel[];
    }
    //interface declaration for survey status data
    export interface ISurveyStatusModel {
        ID: number;
        Title: string
    }
    //interface declaration for survey controltype data
    export interface ISurveyControlTypeModel {
        ID: number;
        EnumName: string;
        CreatedBy: number;
        CreatedAt: Date;
        IsActive: boolean;
        FriendlyName: string;
        WhenEntered: Date;
        WhenModified: Date;
    }
    //interface declaration for survey questiontype data
    export interface ISurveyQuestionTypeModel {
        ID: number;
        QuestionName: string;
    }
    //interface declaration for survey question data
    export interface ISurveyQuestionModel {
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
        QuestionTemplateDDMultiSels: IQuestionTemplateAnswerDDMultiSelectModel[];
        QuestionTemplateRadioCheckboxes: IQuestionTemplateRadioCheckBoxModel[];
        QuestionTemplateTextboxMultitexts: IQuestionTemplateMultilineTextBoxModel[];
    }
    //interface declaration for survey answers data
    export interface ISurveyAnswersModel {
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
    export interface IQuestionTemplateRadioCheckBoxModel {
        Id: number;
        QuestionId: number;
        Title: string;
        GridDataType: string;
        IsControlTypeGrid: boolean;
        CreatedAt: Date;
        RowCounter: number;
    }
    //interface declaration for survey templates data
    export interface IQuestionTemplateAnswerDDMultiSelectModel {
        Id: number;
        QuestionId: number;
        Name: string;
        SequenceNo: number;
        CreatedAt: Date;
        RowCounter: number;
    }
    //interface declaration for survey templates data
    export interface IQuestionTemplateMultilineTextBoxModel {
        Id: number;
        QuestionId: number;
        CreatedAt: Date;
        IsMultilineTextBox: boolean;
        RowCounter: number;
    }
    //interface declaration for survey headerList controller scope data
    export interface ISurveyListControllerScope extends ng.IScope {
        surveyHeaderList: ISurveyHeaderModel[];
        statusfilter: string;
        pager: any;
        setPage: number;
        predicate: string;
        reverse: boolean;
        isPublished: boolean;
        isAssignable: boolean;
        currentPage: number;
        totalItems: number;
        numPerPage: number;
        maxPageNumbers: number;
        itemsPerPage: number;
        numberOfItemsToShow: number;
        itemsPerPageList: Array<number>;
    }
    //interface declaration for survey header save controller scope data
    export interface ISurveyHeaderSaveControllerScope extends ng.IScope {
        surveyHeader: ISurveyHeaderModel;
    }
    //interface declaration for survey header edit scope data
    export interface ISurveyHeaderControllerEditScope extends ng.IScope {
        surveyHeader: ISurveyHeaderModel;
    }
    //interface declaration for survey header edit scope data
    export interface ISurveyHeaderQuestionListControllerScope extends ng.IScope {
        surveyHeader: ISurveyQuestionHeaderModel;
        pager: any;
        setPage: number;
        predicate: string;
        reverse: boolean;
        isPublished: boolean;
        currentPage: number;
        totalItems: number;
        numPerPage: number;
        maxPageNumbers: number;
        itemsPerPage: number;
        numberOfItemsToShow: number;
        itemsPerPageList: Array<number>;
    }
    //interface declaration for survey header view scope data
    export interface ISurveyHeaderControllerViewScope extends ng.IScope {
        SurveyData: ISurveyHeaderModel;
        pager: any;
        setPage: number;
        predicate: string;
        reverse: boolean;
        currentPage: number;
        totalItems: number;
        numPerPage: number;
        maxPageNumbers: number;
        itemsPerPage: number;
        numberOfItemsToShow: number;
        itemsPerPageList: Array<number>;
    }
    //interface declaration for survey question scope
    export interface ISurveyQuestionControllerScope extends ng.IScope {
        selectedSurveyControlTypeId: number;
        selectedSurveyQuestionMandatoryId: number;
        selectedSurveyQuestionCheckBoxIsGridTypeId: number;
        selectedSurveyQuestionCheckBoxGridTypeId: number;
        IsSaveAndEnd: boolean;
        IsLabel: boolean;
        IsTextBox: boolean;
        IsMultiLineTextBox: boolean;
        IsCheckBox: boolean;
        IsCheckBoxGrid: boolean;
        IsRadioButton: boolean;
        IsRadioButtonGrid: boolean;
        IsGender: boolean;
        IsRating: boolean;
        IsDropDown: boolean;
        IsMultiSelectDropDown: boolean;
        isEditModeEnabled: boolean;
        surveyControlTypeList: ISurveyControlTypeModel[];
        surveyQuestionMandatoryList: any;
        surveyQuestionCheckBoxGridTypeList: any;
        surveyQuestion: ISurveyQuestionModel;
        surveyHeader: ISurveyHeaderModel;
        pager: any;
        setPage: number;
        predicate: string;
        reverse: boolean;
        isPublished: boolean;
        currentPage: number;
        totalItems: number;
        numPerPage: number;
        maxPageNumbers: number;
        itemsPerPage: number;
        numberOfItemsToShow: number;
        itemsPerPageList: Array<number>;
    }
    export interface ISurveyPublishControllerScope extends ng.IScope {
        SurveyData: ISurveyHeaderModel;
        StateList: IStateModel[];
        CityList: ICityModel[];
        SurveyAssignmentList: ISurveyAssignmentModel[];
        PublishSurveyDisplayModelList: IPublishSurveyDisplayModel[];
        selectedSurveyStateId: number;
        selectedSurveyCityId: number;
        selectedSurveyAssignmentId: number;
        AssignToIdList: ISurveyAssignmentModel[];
        StateIdList: IStateModel[];
        pager: any;
        setPage: number;
        predicate: string;
        reverse: boolean;
        currentPage: number;
        totalItems: number;
        numPerPage: number;
        maxPageNumbers: number;
        itemsPerPage: number;
        numberOfItemsToShow: number;
        itemsPerPageList: Array<number>;
    }
    //interface declaration for survey header view scope data
    export interface ITakeSurveyControllerScope extends ng.IScope {
        SurveyData: ISurveyHeaderModel;
        questionNo: number;
        controlNo: number;
    }
    export interface ISurveyQuestionHeaderModel {
        SurveyHeader: ISurveyHeaderModel;
        SurveyQuestion: ISurveyQuestionModel[];
    }
    export interface IStateModel {
        Id: number;
        Region_Code: number;
        State: string;
    }
    export interface ICityModel
    {
        Id: number;
        CityCode: number;
        Name: string;
    }
    export interface ISurveyAssignmentModel {
        RowCount: number;
        Id: number;
        AssignTo: string;
    }
    export interface IPublishSurveyDisplayModel {
        Id: number;
        AssignToId: number;
        AssignTo: string;
        StateId: number;
        State: string;
    }
    export interface ITakeSurveyIdModel {
        QuestionId: number;
        ControlId: number;
        Id: number;
    }
    //interface for publish survey model
    export interface IPublishSurveyModel {
        Id: number;
        SurveyId: number;
        AssignToId: Array<number>;
        StateId: Array<number>;
        CreatedBy: number;
    }
    export interface ISurveyQuestionAnswerModel {
        AnswerTextboxMultilineTextboxList: ISurveyAnswerTextBoxMultiLineTemplateModel[];
        AnswerRadioCheckboxList: ISurveyAnswerCheckBoxRadioTemplateModel[];
        AnswerDDMultiselectList: ISurveyAnswerDDMultiSelectTemplateModel[];
    }
    //interface declaration for ISurveyAnswerTextBoxMultiLineTemplate
    export interface ISurveyAnswerTextBoxMultiLineTemplateModel {
        Id: number;
        QTemplateId: number;
        UserId: number;
        Answer: string;
        CreatedAt: Date;
    }
    //interface declaration for ISurveyAnswerCheckBoxRadioTemplate
    export interface ISurveyAnswerCheckBoxRadioTemplateModel {
        Id: number;
        QTemplateId: number;
        UserId: number;
        Value: boolean;
        CreatedAt: Date;
    }
    //interface declaration for ISurveyAnswerDDMultiSelectTemplate
    export interface ISurveyAnswerDDMultiSelectTemplateModel {
        Id: number;
        QTemplateId: number;
        UserId: number;
        Value: string;
        CreatedAt: Date;
    }
    //interface declaration for surveyHeader service
    export interface ISurveyHeaderService {
        save(data: ISurveyHeaderModel): ng.IPromise<any>;
        find(id: number): ng.IPromise<ISurveyHeaderModel>;
        getHeader(): ISurveyHeaderModel;
        getSurveyId(): number;
        findAll(): ng.IPromise<ISurveyHeaderModel[]>;
        Delete(id: number): ng.IPromise<any>;
    }
    //interface declaration for survey status service
    export interface ISurveyStatusService {
        findAll(): ng.IPromise<ISurveyStatusModel[]>;
    }

    //interface declaration for survey control type
    export interface ISurveyControlTypeService {
        save(data: ISurveyControlTypeModel): ng.IPromise<any>;
        find(id: number): ng.IPromise<ISurveyControlTypeModel>;
        getSurveyControlType(): ISurveyControlTypeModel;
        findAll(): ng.IPromise<ISurveyControlTypeModel[]>;
        Delete(id: number): ng.IPromise<any>;
    }
    //interface declaration for survey question service
    export interface ISurveyQuestionService {
        save(data: ISurveyQuestionModel): ng.IPromise<any>;
        find(id: number): ng.IPromise<ISurveyQuestionHeaderModel>;
        getSurveyQuestion(): ISurveyQuestionHeaderModel;
        findAll(): ng.IPromise<ISurveyQuestionModel[]>;
        Delete(id: number): ng.IPromise<any>;
    }
    //interface declaration for survey state service
    export interface ISurveyPublishService {
        save(data: IPublishSurveyModel): ng.IPromise<any>;
        find(id: number): ng.IPromise<IPublishSurveyModel>;
    }
    //interface declaration for survey state service
    export interface ISurveyAnswerService {
        save(data: ISurveyQuestionAnswerModel): ng.IPromise<any>;
        find(id: number): ng.IPromise<ISurveyQuestionAnswerModel>;
    }
    //interface declaration for survey state service
    export interface IStatesService {
        findAll(): ng.IPromise<IStateModel[]>;

    }
    //interface declaration for survey assignment service
    export interface ISurveyAssignmentService {
        findAll(): ng.IPromise<ISurveyAssignmentModel[]>;
    }
    export interface ICityService {
        findAll(): ng.IPromise<ICityModel[]>;
    }
}


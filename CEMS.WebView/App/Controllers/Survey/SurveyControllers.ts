/// <reference path="../../../script/typings/angularjs/angular.d.ts" />
module CemsAppModule.SurveyControllers {
    "use strict";
    import Contracts = CemsAppModule.SurveyContracts;
    import CommonContracts = CemsAppModule.CommonContracts;
    import constants = ConstantsModule;
    import Model = CemsAppModule.SurveyModels;
    import cemsApp = CemsAppModule.cemsApp;
    //Survey header controller
    class SurveyHeaderController {
        public static $inject = ["$scope", "$state", "CemsAppModule.SurveyServices.SurveyHeaderService", "CemsAppModule.CommonServices.PagerService", "CemsAppModule.CommonServices.ModalService"];
        constructor(
            private $scope: Contracts.ISurveyListControllerScope, private $state: ng.ui.IStateService,
            private headerService: Contracts.ISurveyHeaderService, private pagerService: CommonContracts.IPagerService, private modalService: CommonContracts.IModalService) {
            this.init();
            this.$scope.predicate = "SurveyName";
            this.$scope.reverse = true;
            this.$scope.currentPage = 1;
            this.$scope.numPerPage = 0;
            this.$scope.itemsPerPage = 10;
            this.$scope.numberOfItemsToShow = 10;
            this.$scope.maxPageNumbers = 5;
            this.$scope.isPublished = false;
            this.$scope.isAssignable = false;
        }
        init = (): void => {
            debugger;
            this.bind();
        }
        bind = (): void => {
            this.headerService.findAll().then((response: Array<Contracts.ISurveyHeaderModel>) => {
                this.$scope.surveyHeaderList = response;
                this.$scope.totalItems = this.$scope.surveyHeaderList.length;
                this.$scope.numPerPage = this.$scope.surveyHeaderList.length / this.$scope.itemsPerPage;
                this.$scope.itemsPerPageList = this.pagerService.getItemsDropDrownList(this.$scope.totalItems);
            });
        }
        editSurveyHeader = (id: string,status:number): void => {
            if (status !== constants.SurveyStatus.SurveySent && status !== constants.SurveyStatus.Completed) {
                //status !== constants.SurveyStatus.SurveySent && 
                this.headerService.find(parseInt(id)).then((response: Contracts.ISurveyHeaderModel) => {
                    var data = response;
                    this.$state.go("editSurvey", { "Id": id });
                });
            }
            else if (status === constants.SurveyStatus.SurveySent || status === constants.SurveyStatus.Completed || status === constants.SurveyStatus.Assigned)
            {
                //status === constants.SurveyStatus.SurveySent |||| status === constants.SurveyStatus.Assigned
                let headerData: string = "Not allowed to edit this Survey";
                var modalOptions = {
                    closeButtonText: "Close",
                    actionButtonText: "OK",
                    headerText: headerData,
                    bodyText: "This survey is Completed hence you are not allowed to edit this survey!"
                };
                this.modalService.showModal({}, modalOptions).then(result => {
                    this.$state.go("surveyHeader");
                });
            }
        }
        viewSurveyHeader = (id: string): void => {
            this.headerService.find(parseInt(id)).then((response: Contracts.ISurveyHeaderModel) => {
                this.$state.go("ViewSurvey");
            });
        }

        PreviewSurvey = (id: string): void => {
         
            this.headerService.find(parseInt(id)).then((response: Contracts.ISurveyHeaderModel) => {
            this.$state.go("PreviewSurvey");
            });
        }
        setItemsPerPage = (itemsPerPage: string): void => {
            this.$scope.itemsPerPage = parseInt(itemsPerPage);
        }
        orderBy = (predicate: string): void => {
            this.$scope.reverse = (this.$scope.predicate === predicate) ? !this.$scope.reverse : false;
            this.$scope.predicate = predicate;
        }
        checkSurveyStatus = (Id: number) => {
            if (Id === constants.SurveyStatus.SurveySent || Id === constants.SurveyStatus.Completed)
                this.$scope.isPublished = true;
            else
                this.$scope.isPublished = false;
        }
        checkSurveyAssignStatus = (Id: number) => {
            if (Id === constants.SurveyStatus.SurveySent || Id === constants.SurveyStatus.Completed)
                this.$scope.isAssignable = true;
            else
                this.$scope.isAssignable = false;
        }
        assignSurveyHeader = (id: string, status: number): void => {
            if (status === constants.SurveyStatus.ReadyToAssign) {
                this.headerService.find(parseInt(id)).then((response: Contracts.ISurveyHeaderModel) => {
                    this.$state.go("SurveyPublish");
                });
            }
            else if (status === constants.SurveyStatus.SurveySent || status === constants.SurveyStatus.Completed || status === constants.SurveyStatus.Created) {
                //status === constants.SurveyStatus.SurveySent |||| status === constants.SurveyStatus.Created
                let headerData: string = "Not allowed to assign this Survey";
                var modalOptions = {
                    closeButtonText: "Close",
                    actionButtonText: "OK",
                    headerText: headerData,
                    bodyText: "This survey published hence you are not allowed to edit this survey!"
                };
                if (status === constants.SurveyStatus.SurveySent)
                    modalOptions.bodyText = "This survey published hence you are not allowed to assign this survey!";
                else if (status === constants.SurveyStatus.Created)
                    modalOptions.bodyText = "This survey has no questions created hence you are not allowed to assign this survey!";

                this.modalService.showModal({}, modalOptions).then(result => {
                    this.$state.go("surveyHeader");
                });
            }
        }
        checkNull = (itemList: any) => {
            if (itemList === undefined || itemList.length<=0)
                return false;
            else
                return true;
        }
    }
    //inject the controller
    cemsApp.addController("CemsAppModule.SurveyControllers.SurveyHeaderController", SurveyHeaderController);

    //survey header save controller
    class SurveyHeaderSaveController {
        public static $inject = ["$scope", "$state", "CemsAppModule.SurveyServices.SurveyHeaderService", "CemsAppModule.CommonServices.ModalService"];
        constructor(private $scope: Contracts.ISurveyHeaderSaveControllerScope, private $state: ng.ui.IStateService, private headerService: Contracts.ISurveyHeaderService
                    , private modalService: CommonContracts.IModalService) {
        }
        save(): void {
            if (this.$scope.surveyHeader !== null) {
                this.$scope.surveyHeader.Status = constants.SurveyStatus.Created;
                this.$scope.surveyHeader.WhenEntered = new Date();
                this.headerService.save(this.$scope.surveyHeader).then((response: any) => {
                    this.$scope.surveyHeader = null;
                    this.$state.go("surveyHeader");
                });
            }
        }
        cancel = (): void => {
            this.$scope.surveyHeader = null;
        }
    }
    //inject the controller
    cemsApp.addController("CemsAppModule.SurveyControllers.SurveyHeaderSaveController", SurveyHeaderSaveController);
    //survey header edit controller
    class SurveyHeaderEditController {
        public static $inject = ["$scope", "$state", "CemsAppModule.SurveyServices.SurveyHeaderService", "CemsAppModule.CommonServices.ModalService"];
        constructor(private $scope: Contracts.ISurveyHeaderControllerEditScope, private $state: ng.ui.IStateService, private headerService: Contracts.ISurveyHeaderService, private modalService: CommonContracts.IModalService
        ) {
            this.init();
        }
        init = (): void => {
            this.getSurveyHeader();
        }
        updateHeader = (): void => {
            if (this.$scope.surveyHeader !== null) {
                this.headerService.save(this.$scope.surveyHeader).then((response: any) => {
                    this.$scope.surveyHeader = null;
                    this.$state.go("surveyHeader");
                });
            }
        }
        getSurveyHeader = (): void => {
            let data: Contracts.ISurveyHeaderModel = this.headerService.getHeader();
            if (data !== null) {
                if (data.StartDate !== null && data.StartDate!==undefined)
                    data.StartDate = new Date(data.StartDate.toString());
                if (data.EndDate !== null && data.EndDate !== undefined)
                    data.EndDate = new Date(data.EndDate.toString())
                this.$scope.surveyHeader = data;
            }
        }
        deleteSurveyHeader = (id: number) => {
            if (id !== null) {
                    let headerData: string = "delete " + this.$scope.surveyHeader.SurveyName + "?";
                    var modalOptions = {
                        closeButtonText: "Cancel",
                        actionButtonText: "delete Survey",
                        headerText: headerData,
                        bodyText: "Are you sure you want to Delete this Survey?"
                    };
                    this.modalService.showModal({}, modalOptions).then(result => {
                        this.$scope.surveyHeader.Status = null;
                        this.headerService.save(this.$scope.surveyHeader).then(() => {
                            this.$state.go("surveyHeader");
                        });
                    });
            }
            else
                return false;
        }
        publishSurvey = () => {
            this.$state.go("SurveyPublish");
        }
        checkNull = (itemList: any ) => {
            if (itemList === undefined || itemList.length <= 0)
                return false;
            else
                return true;
        }
    }
    //inject the controller
    cemsApp.addController("CemsAppModule.SurveyControllers.SurveyHeaderEditController", SurveyHeaderEditController);
    //survey header view controller
    class SurveyHeaderViewController {
        public static $inject = ["$scope", "$state", "CemsAppModule.SurveyServices.SurveyHeaderService", "CemsAppModule.CommonServices.PagerService"];
        constructor(private $scope: Contracts.ISurveyHeaderControllerViewScope, private $state: ng.ui.IStateService,
            private headerService: Contracts.ISurveyHeaderService, private pagerService: CommonContracts.IPagerService,private surveyId) {
            this.init();
            this.$scope.predicate = "SurveyName";
            this.$scope.reverse = true;
            this.$scope.currentPage = 1;
            this.$scope.numPerPage = 0;
            this.$scope.itemsPerPage = 10;
            this.$scope.numberOfItemsToShow = 10;
            this.$scope.maxPageNumbers = 5;
        }
        init = (): void => {
            this.bind();
        }
        getSurveyId = (): void => {
            let id:number = this.headerService.getSurveyId();
            if (id >0 ) {
                this.surveyId = id;
            }
        }
        bind = (): void => {
            this.$scope.SurveyData = this.headerService.getHeader();
            debugger;
            this.$scope.totalItems = this.$scope.SurveyData.SurveyQuestion.length;
            this.$scope.numPerPage = this.$scope.SurveyData.SurveyQuestion.length / this.$scope.itemsPerPage;
            this.$scope.itemsPerPageList = this.pagerService.getItemsDropDrownList(this.$scope.totalItems);
        }
        setItemsPerPage = (itemsPerPage: string): void => {
            this.$scope.itemsPerPage = parseInt(itemsPerPage);
        }
        orderBy = (predicate: string): void => {
            this.$scope.reverse = (this.$scope.predicate === predicate) ? !this.$scope.reverse : false;
            this.$scope.predicate = predicate;
        }
        checkNull = (itemList: any) => {
            if (itemList === undefined || itemList.length <= 0)
                return false;
            else
                return true;
        }

    }
    //inject the controller
    cemsApp.addController("CemsAppModule.SurveyControllers.SurveyHeaderViewController", SurveyHeaderViewController);
    //Survey header controller
    class SurveyQuestionController {
        public static $inject = ["$scope", "$state", "CemsAppModule.SurveyServices.SurveyControlTypeService", "CemsAppModule.SurveyServices.SurveyHeaderService",
            "CemsAppModule.CommonServices.ModalService", "CemsAppModule.SurveyServices.SurveyQuestionService", "CemsAppModule.CommonServices.PagerService"];
        constructor(private $scope: Contracts.ISurveyQuestionControllerScope, private $state: ng.ui.IStateService, private surveyControlTypeService: Contracts.ISurveyControlTypeService,
            private headerService: Contracts.ISurveyHeaderService, private modalService: CommonContracts.IModalService
            , private surveyQuestionService: Contracts.ISurveyQuestionService, private pagerService: CommonContracts.IPagerService, private RowCounter: number,private questionTemplateMultilineTextBox: Contracts.IQuestionTemplateMultilineTextBoxModel,
            private questionTemplateRadioCheckBoxModel: Contracts.IQuestionTemplateRadioCheckBoxModel, private questionTemplateAnswerDdMultiSelectModel: Contracts.IQuestionTemplateAnswerDDMultiSelectModel, private isUpdate: boolean, private questionId: number,private isNewRecordAdded: boolean) {
            this.isNewRecordAdded = false;
            this.init();
            this.$scope.predicate = "SurveyName";
            this.$scope.reverse = true;
            this.$scope.currentPage = 1;
            this.$scope.numPerPage = 0;
            this.$scope.itemsPerPage = 10;
            this.$scope.numberOfItemsToShow = 10;
            this.$scope.maxPageNumbers = 5;
        }
        init = (): void => {
            debugger;
            this.$scope.surveyQuestion = null;
            let gridTypeList = [{ ID: 1, value: "ROW" }, { ID: 2, value: "COL" }, { ID: 0, value: "Null" }];
            let questionMandatoryList: any = [{ ID: 1, value: "Yes" }, { ID: 0, value: "No" }];
            this.RowCounter = 0;
            this.$scope.IsTextBox = false;
            this.$scope.IsMultiLineTextBox = false;
            this.$scope.IsCheckBox = false;
            this.$scope.IsCheckBoxGrid = false;
            this.$scope.IsGender = false;
            this.$scope.IsDropDown = false;
            this.$scope.IsMultiSelectDropDown = false;
            this.$scope.IsRadioButton = false;
            this.$scope.IsRadioButtonGrid = false;
            this.$scope.IsRating = false;
            this.$scope.isEditModeEnabled = false;
            this.$scope.IsSaveAndEnd = false;
            this.questionId = 0;
            this.$scope.selectedSurveyQuestionMandatoryId = 0;
            this.$scope.selectedSurveyControlTypeId = 0;
            this.$scope.surveyQuestionMandatoryList = questionMandatoryList;
            this.$scope.surveyQuestionCheckBoxGridTypeList = gridTypeList;
            this.$scope.selectedSurveyQuestionCheckBoxGridTypeId = 0;
            this.$scope.selectedSurveyQuestionCheckBoxIsGridTypeId = 0;
            this.bind();
            this.getSurveyQuestionList();
            this.isNewRecordAdded = false;
        }
        bind = (): void => {
            this.surveyControlTypeService.findAll().then((response: Array<Contracts.ISurveyControlTypeModel>) => {
                this.$scope.surveyControlTypeList = response;
                this.updateControlTypeFlag(this.$scope.selectedSurveyControlTypeId);
                debugger;
            });
        }
        save = (): void => {
            if (this.$scope.surveyQuestion !== null) {
                if (this.$scope.selectedSurveyQuestionMandatoryId === 1)
                    this.$scope.surveyQuestion.IsMandotry = true;
                else
                    this.$scope.surveyQuestion.IsMandotry = false;
                this.$scope.surveyQuestion.SurveyID = this.$scope.surveyHeader.ID;
                this.$scope.surveyQuestion.ControlID = this.$scope.selectedSurveyControlTypeId;
                this.$scope.surveyQuestion.IsActive = true;
                this.$scope.surveyQuestion.CreatedBy = 1;
                this.$scope.surveyQuestion.CreatedAt = new Date();
                this.$scope.surveyQuestion.ID = this.questionId;
                this.surveyQuestionService.save(this.$scope.surveyQuestion).then((response: any) => {
                    if (this.$scope.IsSaveAndEnd === true)
                        this.$state.go("surveyHeader");
                    else {
                        this.isNewRecordAdded = true;
                        this.init();
                        //this.$state.go("editSurvey");
                    }
                });
            }
        }
        saveAndEnd = (): void => {
            this.$scope.IsSaveAndEnd = true;
        }
        addRow = (Id: number) => {
            if (Id > 0) {
                switch (Id) {
                    case constants.ControlNames.TextBox:
                        if (this.RowCounter === 0) {
                            this.$scope.surveyQuestion.QuestionTemplateTextboxMultitexts = [];
                        }
                        this.questionTemplateMultilineTextBox = new Model.QuestionTemplateMultilineTextBoxModel(0, this.questionId, new Date(), false, this.RowCounter);
                        this.$scope.surveyQuestion.QuestionTemplateTextboxMultitexts.push(this.questionTemplateMultilineTextBox);
                        this.RowCounter = this.RowCounter + 1;
                        this.questionTemplateMultilineTextBox = null;
                        break;
                    case constants.ControlNames.TextBoxMultiLine:
                        if (this.RowCounter === 0) {
                            this.$scope.surveyQuestion.QuestionTemplateTextboxMultitexts = [];
                        }
                        this.questionTemplateMultilineTextBox = new Model.QuestionTemplateMultilineTextBoxModel(0, this.questionId, new Date(), true, this.RowCounter);
                        this.$scope.surveyQuestion.QuestionTemplateTextboxMultitexts.push(this.questionTemplateMultilineTextBox);
                        this.RowCounter = this.RowCounter + 1;
                        this.questionTemplateMultilineTextBox = null;
                        break;
                    case constants.ControlNames.CheckBox:
                    case constants.ControlNames.CheckBoxGrid:
                        if (this.RowCounter === 0) {
                            this.$scope.surveyQuestion.QuestionTemplateRadioCheckboxes = [];
                        }
                        this.questionTemplateRadioCheckBoxModel.CreatedAt = new Date();
                        switch (this.$scope.selectedSurveyQuestionCheckBoxGridTypeId) {
                            case 0:
                                this.questionTemplateRadioCheckBoxModel.GridDataType = "NULL";
                                break;
                            case 1:
                                this.questionTemplateRadioCheckBoxModel.GridDataType = "ROW";
                                break;
                            case 2:
                                this.questionTemplateRadioCheckBoxModel.GridDataType = "COL";
                                break;
                            default:
                                this.questionTemplateRadioCheckBoxModel.GridDataType = "NULL";
                                break;
                        }
                        if (this.$scope.selectedSurveyQuestionCheckBoxIsGridTypeId === 1)
                            this.questionTemplateRadioCheckBoxModel.IsControlTypeGrid = true;
                        else
                            this.questionTemplateRadioCheckBoxModel.IsControlTypeGrid = false;
                        this.questionTemplateRadioCheckBoxModel.RowCounter = this.RowCounter;
                        this.questionTemplateRadioCheckBoxModel.QuestionId = this.questionId;
                        this.$scope.surveyQuestion.QuestionTemplateRadioCheckboxes.push(this.questionTemplateRadioCheckBoxModel);
                        this.RowCounter = this.RowCounter + 1;
                        this.questionTemplateRadioCheckBoxModel = null;
                        break;
                    case constants.ControlNames.RadioBox:
                    case constants.ControlNames.RadioBoxGrid:
                        if (this.RowCounter === 0) {
                            this.$scope.surveyQuestion.QuestionTemplateRadioCheckboxes = [];
                        }
                        this.questionTemplateRadioCheckBoxModel.CreatedAt = new Date();
                        switch (this.$scope.selectedSurveyQuestionCheckBoxGridTypeId) {
                            case 0:
                                this.questionTemplateRadioCheckBoxModel.GridDataType = "NULL";
                                break;
                            case 1:
                                this.questionTemplateRadioCheckBoxModel.GridDataType = "ROW";
                                break;
                            case 2:
                                this.questionTemplateRadioCheckBoxModel.GridDataType = "COL";
                                break;
                            default:
                                this.questionTemplateRadioCheckBoxModel.GridDataType = "NULL";
                                break;
                        }
                        if (this.$scope.selectedSurveyQuestionCheckBoxIsGridTypeId === 1)
                            this.questionTemplateRadioCheckBoxModel.IsControlTypeGrid = true;
                        else
                            this.questionTemplateRadioCheckBoxModel.IsControlTypeGrid = false;
                        this.questionTemplateRadioCheckBoxModel.RowCounter = this.RowCounter;
                        this.questionTemplateRadioCheckBoxModel.QuestionId = this.questionId;
                        this.$scope.surveyQuestion.QuestionTemplateRadioCheckboxes.push(this.questionTemplateRadioCheckBoxModel);
                        this.RowCounter = this.RowCounter + 1;
                        this.questionTemplateRadioCheckBoxModel = null;
                        break;
                    case constants.ControlNames.DropDown:
                        if (this.RowCounter === 0) {
                            this.$scope.surveyQuestion.QuestionTemplateDDMultiSels = [];
                        }
                        this.questionTemplateAnswerDdMultiSelectModel.CreatedAt = new Date();
                        this.questionTemplateAnswerDdMultiSelectModel.QuestionId = this.questionId;
                        this.$scope.surveyQuestion.QuestionTemplateDDMultiSels.push(this.questionTemplateAnswerDdMultiSelectModel);
                        this.RowCounter = this.RowCounter + 1;
                        this.questionTemplateAnswerDdMultiSelectModel = null;
                        break;
                    default:
                        break;
                }
            }
        }
        removeRow = (Id: number, rowCount: number) => {
            if (Id > 0) {
                switch (Id) {
                    case constants.ControlNames.TextBox:
                        this.$scope.surveyQuestion.QuestionTemplateTextboxMultitexts = this.removeRows(rowCount, this.$scope.surveyQuestion.QuestionTemplateTextboxMultitexts);
                        break;
                    case constants.ControlNames.TextBoxMultiLine:
                        this.$scope.surveyQuestion.QuestionTemplateTextboxMultitexts = this.removeRows(rowCount, this.$scope.surveyQuestion.QuestionTemplateTextboxMultitexts);
                        break;
                    case constants.ControlNames.CheckBox:
                    case constants.ControlNames.CheckBoxGrid:
                        this.$scope.surveyQuestion.QuestionTemplateRadioCheckboxes = this.removeRows(rowCount, this.$scope.surveyQuestion.QuestionTemplateRadioCheckboxes);
                        break;
                    case constants.ControlNames.RadioBox:
                    case constants.ControlNames.RadioBoxGrid:
                        this.$scope.surveyQuestion.QuestionTemplateRadioCheckboxes = this.removeRows(rowCount, this.$scope.surveyQuestion.QuestionTemplateRadioCheckboxes);
                        break;
                    case constants.ControlNames.DropDown:
                        this.$scope.surveyQuestion.QuestionTemplateDDMultiSels = this.removeRows(rowCount, this.$scope.surveyQuestion.QuestionTemplateDDMultiSels);
                        break;
                    default:
                        break;
                }
            }
        }
        removeRows = (rowId: number, questionTemplateList: any): any => {
            var index = -1;
            var comArr = questionTemplateList;
            for (var i = 0; i < comArr.length; i++) {
                if (comArr[i].RowCounter === rowId) {
                    index = i;
                    break;
                }
            }
            if (index === -1) {
                console.log("Something gone wrong");
            }
            var result = questionTemplateList.splice(index, 1);
            return questionTemplateList;
        }
        checkNull = (itemList: any) => {
            if (itemList === undefined || itemList.length <= 0)
                return false;
            else
                return true;
        }
        updateControlTypeFlag = (Id: number) => {
            if (Id == null) {
                Id = 0;
            }
            if (Id >= 0) {
                switch (Id) {
                    case constants.ControlNames.TextBox:
                        this.$scope.IsTextBox = true;
                        this.$scope.IsLabel = false;
                        this.$scope.IsMultiLineTextBox = false;
                        this.$scope.IsCheckBox = false;
                        this.$scope.IsRadioButton = false;
                        this.$scope.IsGender = false;
                        this.$scope.IsRating = false;
                        this.$scope.IsDropDown = false;
                        this.$scope.IsMultiSelectDropDown = false;
                        this.$scope.IsCheckBoxGrid = false;
                        this.$scope.IsRadioButtonGrid = false;
                        break;
                    case constants.ControlNames.TextBoxMultiLine:
                        this.$scope.IsTextBox = false;
                        this.$scope.IsLabel = false;
                        this.$scope.IsMultiLineTextBox = true;
                        this.$scope.IsCheckBox = false;
                        this.$scope.IsRadioButton = false;
                        this.$scope.IsGender = false;
                        this.$scope.IsRating = false;
                        this.$scope.IsDropDown = false;
                        this.$scope.IsMultiSelectDropDown = false;
                        this.$scope.IsCheckBoxGrid = false;
                        this.$scope.IsRadioButtonGrid = false;
                        break;
                    case constants.ControlNames.CheckBox:
                        this.$scope.IsTextBox = false;
                        this.$scope.IsLabel = false;
                        this.$scope.IsMultiLineTextBox = false;
                        this.$scope.IsCheckBox = true;
                        this.$scope.IsRadioButton = false;
                        this.$scope.IsGender = false;
                        this.$scope.IsRating = false;
                        this.$scope.IsDropDown = false;
                        this.$scope.IsMultiSelectDropDown = false;
                        this.$scope.IsCheckBoxGrid = false;
                        this.$scope.IsRadioButtonGrid = false;
                        break;
                    case constants.ControlNames.CheckBoxGrid:
                        this.$scope.IsTextBox = false;
                        this.$scope.IsLabel = false;
                        this.$scope.IsMultiLineTextBox = false;
                        this.$scope.IsCheckBox = false;
                        this.$scope.IsCheckBoxGrid = true;
                        this.$scope.IsRadioButton = false;
                        this.$scope.IsGender = false;
                        this.$scope.IsRating = false;
                        this.$scope.IsDropDown = false;
                        this.$scope.IsMultiSelectDropDown = false;
                        this.$scope.IsRadioButtonGrid = false;
                        break;
                    case constants.ControlNames.RadioBox:
                        this.$scope.IsTextBox = false;
                        this.$scope.IsLabel = false;
                        this.$scope.IsMultiLineTextBox = false;
                        this.$scope.IsCheckBox = false;
                        this.$scope.IsRadioButton = true;
                        this.$scope.IsGender = false;
                        this.$scope.IsRating = false;
                        this.$scope.IsDropDown = false;
                        this.$scope.IsMultiSelectDropDown = false;
                        this.$scope.IsCheckBoxGrid = false;
                        this.$scope.IsRadioButtonGrid = false;
                        break;
                    case constants.ControlNames.RadioBoxGrid:
                        this.$scope.IsTextBox = false;
                        this.$scope.IsLabel = false;
                        this.$scope.IsMultiLineTextBox = false;
                        this.$scope.IsCheckBox = false;
                        this.$scope.IsRadioButton = false;
                        this.$scope.IsGender = false;
                        this.$scope.IsRating = false;
                        this.$scope.IsDropDown = false;
                        this.$scope.IsMultiSelectDropDown = false;
                        this.$scope.IsCheckBoxGrid = false;
                        this.$scope.IsRadioButtonGrid = true;
                        break;
                    case constants.ControlNames.DropDown:
                        this.$scope.IsTextBox = false;
                        this.$scope.IsLabel = false;
                        this.$scope.IsMultiLineTextBox = false;
                        this.$scope.IsCheckBox = false;
                        this.$scope.IsRadioButton = false;
                        this.$scope.IsGender = false;
                        this.$scope.IsRating = false;
                        this.$scope.IsDropDown = true;
                        this.$scope.IsMultiSelectDropDown = false;
                        this.$scope.IsCheckBoxGrid = false;
                        this.$scope.IsRadioButtonGrid = false;
                        break;
                    default:
                        this.$scope.IsTextBox = false;
                        this.$scope.IsLabel = false;
                        this.$scope.IsMultiLineTextBox = false;
                        this.$scope.IsCheckBox = false;
                        this.$scope.IsRadioButton = false;
                        this.$scope.IsGender = false;
                        this.$scope.IsRating = false;
                        this.$scope.IsDropDown = false;
                        this.$scope.IsMultiSelectDropDown = false;
                        this.$scope.IsCheckBoxGrid = false;
                        this.$scope.IsRadioButtonGrid = false;
                        break;
                }
                this.RowCounter = 0;
            }
        }
        getSurveyQuestionList = (): void => {
            debugger;
            if (this.isNewRecordAdded === false) {
                let data: Contracts.ISurveyHeaderModel = this.headerService.getHeader();
                if (data.SurveyQuestion !== null) {
                    if (data.StartDate !== null && data.StartDate !== undefined)
                        data.StartDate = new Date(data.StartDate.toString());
                    if (data.EndDate !== null && data.EndDate !== undefined)
                        data.EndDate = new Date(data.EndDate.toString());
                    this.$scope.surveyHeader = data;
                    debugger;
                    this.$scope.totalItems = data.SurveyQuestion.length;
                    this.$scope.numPerPage = data.SurveyQuestion.length / this.$scope.itemsPerPage;
                    this.$scope.itemsPerPageList = this.pagerService.getItemsDropDrownList(this.$scope.totalItems);
                }
            }
            else {
                this.headerService.find(this.$scope.surveyHeader.ID).then((data: Contracts.ISurveyHeaderModel) => {
                    if (data.SurveyQuestion !== null) {
                        if (data.StartDate !== null && data.StartDate !== undefined)
                            data.StartDate = new Date(data.StartDate.toString());
                        if (data.EndDate !== null && data.EndDate !== undefined)
                            data.EndDate = new Date(data.EndDate.toString());
                        this.$scope.surveyHeader = data;
                        this.$scope.totalItems = data.SurveyQuestion.length;
                        this.$scope.numPerPage = data.SurveyQuestion.length / this.$scope.itemsPerPage;
                        this.$scope.itemsPerPageList = this.pagerService.getItemsDropDrownList(this.$scope.totalItems);
                    }
                });
            }
        }
        setItemsPerPage = (itemsPerPage: string): void => {
            this.$scope.itemsPerPage = parseInt(itemsPerPage);
        }
        orderBy = (predicate: string): void => {
            this.$scope.reverse = (this.$scope.predicate === predicate) ? !this.$scope.reverse : false;
            this.$scope.predicate = predicate;
        }
        editSurveyQuestion = (id: number) => {
            for (let i: number = 0; i <= this.$scope.surveyHeader.SurveyQuestion.length; i++) {
                if (this.$scope.surveyHeader.SurveyQuestion[i].ID === id) {
                    this.$scope.surveyQuestion = null;
                    this.$scope.surveyQuestion = this.$scope.surveyHeader.SurveyQuestion[i];
                    if (this.$scope.surveyHeader.SurveyQuestion[i].QuestionTemplateTextboxMultitexts !== null && this.$scope.surveyHeader.SurveyQuestion[i].QuestionTemplateTextboxMultitexts.length > 0)
                        this.RowCounter = this.$scope.surveyHeader.SurveyQuestion[i].QuestionTemplateTextboxMultitexts.length;
                    else if (this.$scope.surveyHeader.SurveyQuestion[i].QuestionTemplateDDMultiSels !== null && this.$scope.surveyHeader.SurveyQuestion[i].QuestionTemplateDDMultiSels.length > 0)
                        this.RowCounter = this.$scope.surveyHeader.SurveyQuestion[i].QuestionTemplateDDMultiSels.length;
                    else if (this.$scope.surveyHeader.SurveyQuestion[i].QuestionTemplateRadioCheckboxes !== null && this.$scope.surveyHeader.SurveyQuestion[i].QuestionTemplateRadioCheckboxes.length > 0)
                        this.RowCounter = this.$scope.surveyHeader.SurveyQuestion[i].QuestionTemplateRadioCheckboxes.length;
                    else {
                        this.RowCounter = 0;
                        this.$scope.surveyQuestion.QuestionTemplateDDMultiSels = null;
                        this.$scope.surveyQuestion.QuestionTemplateRadioCheckboxes = null;
                        this.$scope.surveyQuestion.QuestionTemplateTextboxMultitexts = null;
                    }
                    this.questionId = this.$scope.surveyHeader.SurveyQuestion[i].ID;
                    break;
                }
            }
            this.$scope.selectedSurveyControlTypeId = this.$scope.surveyQuestion.ControlID;
            this.$scope.surveyQuestion.IsMandotry === true ? this.$scope.selectedSurveyQuestionMandatoryId = 1 : this.$scope.selectedSurveyQuestionMandatoryId = 0;
            this.$scope.isEditModeEnabled = true;
            this.updateControlTypeFlag(this.$scope.selectedSurveyControlTypeId);
        }
        deleteSurveyQuestion = (id: number) => {
            if (id !== null) {
                    let questionData: string = "delete " + this.$scope.surveyQuestion.ID + "?";
                    var modalOptions = {
                        closeButtonText: "Cancel",
                        actionButtonText: "delete Survey Question",
                        headerText: questionData,
                        bodyText: "Are you sure you want to Delete this Survey Question?"
                    };
                    this.modalService.showModal({}, modalOptions).then(result => {
                        this.$scope.surveyQuestion.IsActive = false;
                        this.surveyQuestionService.save(this.$scope.surveyQuestion).then(() => {
                            this.isNewRecordAdded = true;
                            this.init();
                        });
                    });
            }
            else
                return false;
        }
        clear = () => {
            this.$scope.surveyQuestion = null;
            this.$scope.selectedSurveyControlTypeId = 0;
            this.$scope.selectedSurveyQuestionMandatoryId = 0;
            this.updateControlTypeFlag(this.$scope.selectedSurveyControlTypeId);
            this.questionId = 0;
            this.RowCounter = 0;
            this.$scope.isEditModeEnabled = false;
        }
    }
    //inject the controller
    cemsApp.addController("CemsAppModule.SurveyControllers.SurveyQuestionController", SurveyQuestionController);
    //survey question controller end
    class SurveyPublishController {
        public static $inject = ["$scope", "$state", "CemsAppModule.SurveyServices.SurveyHeaderService", "CemsAppModule.SurveyServices.StatesService", "CemsAppModule.SurveyServices.SurveyAssignmentService",
            "CemsAppModule.SurveyServices.SurveyPublishService", "CemsAppModule.CommonServices.PagerService","CemsAppModule.CommonServices.ModalService"];
        constructor(
            private $scope: Contracts.ISurveyPublishControllerScope, private $state: ng.ui.IStateService,
            private headerService: Contracts.ISurveyHeaderService, private statesService: Contracts.IStatesService,
            private surveyAssignmentService: Contracts.ISurveyAssignmentService,private surveyPublishService: Contracts.ISurveyPublishService,
            private pagerService: CommonContracts.IPagerService, private modalService: CommonContracts.IModalService, private RowCounter: number, private CityService: Contracts.ICityService) {
            this.init();
            this.$scope.predicate = "SurveyName";
            this.$scope.reverse = true;
            this.$scope.currentPage = 1;
            this.$scope.numPerPage = 0;
            this.$scope.itemsPerPage = 10;
            this.$scope.numberOfItemsToShow = 10;
            this.$scope.maxPageNumbers = 5;
            this.$scope.selectedSurveyStateId = 0;
            this.$scope.selectedSurveyAssignmentId = 0;
            this.RowCounter = 0;
        }
        init = (): void => {
            this.bind();
        }
        bind = (): void => {
            this.$scope.SurveyData = this.headerService.getHeader();
            debugger;
                this.statesService.findAll().then((response: any) => {
                    this.$scope.StateList = response;
                });
                this.surveyAssignmentService.findAll().then((response: any) => {
                    this.$scope.SurveyAssignmentList = response;
                });
                this.$scope.totalItems = this.$scope.SurveyData.SurveyQuestion.length;
                this.$scope.numPerPage = this.$scope.SurveyData.SurveyQuestion.length / this.$scope.itemsPerPage;
                this.$scope.itemsPerPageList = this.pagerService.getItemsDropDrownList(this.$scope.totalItems);
        }
        save = (): void => {
            let headerData: string = "Assign " + this.$scope.SurveyData.SurveyName + "?";
            var modalOptions = {
                closeButtonText: "Cancel",
                actionButtonText: "Assign Survey",
                headerText: headerData,
                bodyText: "Are you sure you want to Assign this Survey?"
            };
            this.modalService.showModal({}, modalOptions).then(result => {
                let assignToIdList: Array<number>=[];
                let stateIdList: Array<number>=[];
                for (let i: number = 0; i < this.$scope.AssignToIdList.length; i++)
                    assignToIdList.push(this.$scope.AssignToIdList[i].Id);
                for (let i: number = 0; i < this.$scope.StateIdList.length; i++)
                    stateIdList.push(this.$scope.StateIdList[i].Region_Code);
                let publishSurveyData: Contracts.IPublishSurveyModel = new Model.PublishSurveyModel(0, this.$scope.SurveyData.ID, assignToIdList, stateIdList,1);
                this.surveyPublishService.save(publishSurveyData).then(() => {
                    this.$state.go("surveyHeader");
                });
            });
        }
        addStateAndAssignTo = () => {
            if (this.RowCounter === 0) {
                this.$scope.PublishSurveyDisplayModelList = [];
                this.$scope.StateIdList = [];
                this.$scope.AssignToIdList = [];
            }
            this.RowCounter = this.RowCounter + 1;
            var states = this.$scope.StateList.filter(x => x.Region_Code === this.$scope.selectedSurveyStateId).pop();
            var assignments = this.$scope.SurveyAssignmentList.filter(x => x.Id === this.$scope.selectedSurveyAssignmentId).pop();
            var city = this.$scope.CityList.filter(x => x.Id === this.$scope.selectedSurveyCityId).pop();
            let model: Model.PublishSurveyDisplayModel = new Model.PublishSurveyDisplayModel(this.RowCounter, assignments.Id, assignments.AssignTo, states.Region_Code, states.State, city.CityCode, city.Name);
            this.$scope.PublishSurveyDisplayModelList.push(model);

            let stateModel: Contracts.IStateModel = new Model.StateModel(this.RowCounter, this.$scope.selectedSurveyStateId, states.State);
            let assignModel: Contracts.ISurveyAssignmentModel = new Model.SurveyAssignmentModel(this.RowCounter, this.$scope.selectedSurveyAssignmentId, assignments.AssignTo);
            let citymodel: Contracts.ICityModel = new Model.CityModel(this.RowCounter, this.$scope.selectedSurveyCityId, city.Name);
            this.$scope.StateIdList.push(stateModel);
            this.$scope.AssignToIdList.push(assignModel);
            this.$scope.CityList.push(citymodel);
          }
        removeStateAndAssignTo = (rowCounter: number) => {
            if (rowCounter > 0) {
                this.$scope.PublishSurveyDisplayModelList=this.removeRows(rowCounter, this.$scope.PublishSurveyDisplayModelList);
            }
        }
        removeRows = (rowId: number, questionTemplateList: any): any => {
            var index = -1;
            var comArr = questionTemplateList;
            for (var i = 0; i < comArr.length; i++) {
                if (comArr[i].Id === rowId) {
                    index = i;
                    break;
                }
            }
            if (index === -1) {
                console.log("Something gone wrong");
            }
            debugger;
            var result = questionTemplateList.splice(index, 1);
            var stateResult = this.$scope.StateIdList.splice(index, 1);
            var assignResult = this.$scope.AssignToIdList.splice(index, 1);
            var cityReSult = this.$scope.CityList.splice(index, 1);
            return questionTemplateList;
        }
        checkNull = (itemList: any) => {
            if (itemList === undefined || itemList.length <= 0)
                return false;
            else
                return true;
        }
        setItemsPerPage = (itemsPerPage: string): void => {
            this.$scope.itemsPerPage = parseInt(itemsPerPage);
        }
        orderBy = (predicate: string): void => {
            this.$scope.reverse = (this.$scope.predicate === predicate) ? !this.$scope.reverse : false;
            this.$scope.predicate = predicate;
        }
    }
    //inject the controller
    cemsApp.addController("CemsAppModule.SurveyControllers.SurveyPublishController", SurveyPublishController);
    //survey publish controller end
    //survey header view controller
    class TakeSurveyController {
        public static $inject = ["$scope", "$state", "CemsAppModule.SurveyServices.SurveyHeaderService", "CemsAppModule.SurveyServices.SurveyAnswerService",
            "CemsAppModule.CommonServices.ModalService", "$location"]; 
        constructor(private $scope: Contracts.ITakeSurveyControllerScope, private $state: ng.ui.IStateService,
                    private headerService: Contracts.ISurveyHeaderService, private surveyAnswerService: Contracts.ISurveyAnswerService,
                    private modalService: CommonContracts.IModalService, private $location: ng.ILocationService, private SurveyQuestionAnswer: Contracts.ISurveyQuestionAnswerModel,
                    private surveyId: number, private UserId: number, private multiOptions: any,
                    private answerTextBoxTemplateList: Contracts.ISurveyAnswerTextBoxMultiLineTemplateModel[], private answerRadioCheckBoxTemplateList: Contracts.ISurveyAnswerCheckBoxRadioTemplateModel[],
                    private answerDropDownTemplateList: Contracts.ISurveyAnswerDDMultiSelectTemplateModel[]) {
            //let Id: any = $location.search().Id;
            let Id: number = this.headerService.getSurveyId();
            if (Id > 0) {
                this.surveyId = Id;
            }
            let userId: any = $location.search().userId;
            
            if(Id!==null && Id!==undefined)
                this.surveyId = Id;  //get survey id from query string
            else
                this.surveyId = 70;  //hard coded for testing
            if (userId !== null && userId !== undefined)
                this.UserId = userId;  //get survey id from query string
            else
                this.UserId = 0;  //hard coded for testing
            this.$scope.questionNo = 1; 
            this.$scope.controlNo = 0;
            this.init();
        }
        init = (): void => {
            this.answerDropDownTemplateList = [];
            this.answerRadioCheckBoxTemplateList = [];
            this.answerTextBoxTemplateList = [];
            this.bind();
        }
       
        bind = (): void => {
            this.headerService.find(this.surveyId).then((response:Contracts.ISurveyHeaderModel)=>{
                this.$scope.SurveyData = response;
            });
        }
        populateAnswerModels = ():void => {
            let controlId: number;
                for (let i: number = 0; i < this.$scope.SurveyData.SurveyQuestion.length; i++) {
                    controlId = this.$scope.SurveyData.SurveyQuestion[i].ControlID;
                    switch (controlId) {
                        case constants.ControlNames.TextBox:
                                if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts !== null && this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts !== undefined) {
                                    for (let j: number = 0; j < this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts.length; j++) {
                                        if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id in this.multiOptions) {
                                            let answer: string = this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id];
                                            let textBoxAnswerModel: Contracts.ISurveyAnswerTextBoxMultiLineTemplateModel = new Model.SurveyAnswerTextBoxMultiLineTemplateModel
                                                (0, this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id, this.UserId, answer, new Date());
                                            this.answerTextBoxTemplateList.push(textBoxAnswerModel);
                                            delete this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id];
                                        }
                                    }
                                }
                            break;
                        case constants.ControlNames.TextBoxMultiLine:
                                if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts !== null && this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts !== undefined) {
                                    for (let j: number = 0; j < this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts.length; j++) {
                                        if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id in this.multiOptions) {
                                            let answer: string = this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id];
                                            let textBoxAnswerModel: Contracts.ISurveyAnswerTextBoxMultiLineTemplateModel = new Model.SurveyAnswerTextBoxMultiLineTemplateModel
                                                (0, this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id, this.UserId, answer, new Date());
                                            this.answerTextBoxTemplateList.push(textBoxAnswerModel);
                                            delete this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id];
                                        }
                                    }
                                }
                            break;
                        case constants.ControlNames.CheckBox:
                        case constants.ControlNames.CheckBoxGrid:
                                if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes !== null && this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes !== undefined) {
                                    for (let j: number = 0; j < this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes.length; j++) {
                                        if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id in this.multiOptions) {
                                            let answer: boolean = this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id];
                                            let checkBoxRadioAnswerModel: Contracts.ISurveyAnswerCheckBoxRadioTemplateModel = new Model.SurveyAnswerCheckBoxRadioTemplateModel
                                                (0, this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id, this.UserId, true, new Date());
                                            this.answerRadioCheckBoxTemplateList.push(checkBoxRadioAnswerModel);
                                            delete this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id];
                                        }
                                    }
                                }
                            break;
                        case constants.ControlNames.RadioBox:
                        case constants.ControlNames.RadioBoxGrid:
                                if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes !== null && this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes !== undefined) {
                                    for (let j: number = 0; j < this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes.length; j++) {
                                        if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id in this.multiOptions) {
                                            let answer: boolean = this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id];
                                            let checkBoxRadioAnswerModel: Contracts.ISurveyAnswerCheckBoxRadioTemplateModel = new Model.SurveyAnswerCheckBoxRadioTemplateModel
                                                (0, this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id, this.UserId, false, new Date());
                                            this.answerRadioCheckBoxTemplateList.push(checkBoxRadioAnswerModel);
                                            delete this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id];
                                        }
                                    }
                                }
                            break;
                        case constants.ControlNames.DropDown:
                                if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels !== null && this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels !== undefined) {
                                    for (let j: number = 0; j < this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels.length; j++) {
                                        if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels[j].Id === this.multiOptions) {
                                            let answer: string = this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels[j].Name;
                                            let checkBoxRadioAnswerModel: Contracts.ISurveyAnswerDDMultiSelectTemplateModel = new Model.SurveyAnswerDDMultiSelectTemplateModel
                                                (0, this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels[j].Id, this.UserId, answer, new Date());
                                            this.answerDropDownTemplateList.push(checkBoxRadioAnswerModel);
                                            delete this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels[j].Id];
                                        }
                                    }
                                }
                            break;
                        default:
                            break;
                    }
                }
        }
    save = (): void => {
        if ((this.multiOptions !== undefined && this.multiOptions !== null)) {
            this.populateAnswerModels();
            let headerData: string = "Submit " + this.$scope.SurveyData.SurveyName + "?";
            var modalOptions = {
                closeButtonText: "Cancel",
                actionButtonText: "Submit Survey",
                headerText: headerData,
                bodyText: "Are you sure you want to Submit this Survey?"
            };
            this.SurveyQuestionAnswer = new Model.SurveyQuestionAnswerModel(this.answerDropDownTemplateList, this.answerRadioCheckBoxTemplateList, this.answerTextBoxTemplateList);
            this.modalService.showModal({}, modalOptions).then(result => {
                this.surveyAnswerService.save(this.SurveyQuestionAnswer).then(() => {
                    this.multiOptions = null;
                    this.$state.go("SurveySuccess");
                });
            }).catch(result => {
                this.multiOptions = null;
                this.$state.go("SurveyCancel");
                });
            this.multiOptions = null;
        }
       }
    }
    //inject the controller
    cemsApp.addController("CemsAppModule.SurveyControllers.TakeSurveyController", TakeSurveyController);
}
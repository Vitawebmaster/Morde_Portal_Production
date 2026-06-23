/// <reference path="../../../script/typings/angularjs/angular.d.ts" />
module CemsAppModuletakeSurvey.SurveyControllerstakeSurvey {
    "use strict";
    import Contracts = CemsAppModuletakeSurvey.SurveyContractstakeSurvey;
    import CommonContracts = CemsAppModuletakeSurvey.CommonContractstakeSurvey;
    import constants = ConstantsModuletakeSurvey;
    import Model = CemsAppModuletakeSurvey.SurveyModelstakeSurvey;
    import cemsApp = CemsAppModuletakeSurvey.CemsApptakeSurvey;
    //survey header view controller
    class TakeSurveyControllertakeSurvey {
        public static $inject = ["$scope", "$state", "CemsAppModuletakeSurvey.SurveyServicestakeSurvey.SurveyHeaderServicetakeSurvey", "CemsAppModuletakeSurvey.SurveyServicestakeSurvey.SurveyAnswerServicetakeSurvey",
            "CemsAppModuletakeSurvey.CommonServicestakeSurvey.ModalServicetakeSurvey", "$location"]; 
        constructor(private $scope: Contracts.ITakeSurveyControllerScopetakeSurvey, private $state: ng.ui.IStateService,
            private headerService: Contracts.ISurveyHeaderServicetakeSurvey, private surveyAnswerService: Contracts.ISurveyAnswerServicetakeSurvey,
            private modalService: CommonContracts.IModalServicetakeSurvey, private $location: ng.ILocationService, private SurveyQuestionAnswer: Contracts.ISurveyQuestionAnswerModeltakeSurvey,
                    private surveyId: number, private UserId: number, private multiOptions: any, private multichoice: any,
                    private answerTextBoxTemplateList: Contracts.ISurveyAnswerTextBoxMultiLineTemplateModeltakeSurvey[], private answerRadioCheckBoxTemplateList: Contracts.ISurveyAnswerCheckBoxRadioTemplateModeltakeSurvey[],
                    private answerDropDownTemplateList: Contracts.ISurveyAnswerDDMultiSelectTemplateModeltakeSurvey[]) {
            let Id: any = $location.search().Id;
           let userId: any = $location.search().userId;
           
            if(Id!==null && Id!==undefined)
                this.surveyId = Id;  //get survey id from query string
            else
                $state.go("\dashboard");  //hard coded for testing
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
            this.headerService.find(this.surveyId).then((response: Contracts.ISurveyHeaderModeltakeSurvey)=>{
                this.$scope.SurveyData = response;
            });
        }
        populateAnswerModels = ():void => {
            let controlId: number;
                for (let i: number = 0; i < this.$scope.SurveyData.SurveyQuestion.length; i++) {
                    controlId = this.$scope.SurveyData.SurveyQuestion[i].ControlID;
                    switch (controlId) {
                        case constants.ControlNamestakeSurvey.TextBox:
                            if ((this.multiOptions !== undefined && this.multiOptions !== null)) {
                                if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts !== null && this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts !== undefined) {
                                    for (let j: number = 0; j < this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts.length; j++) {
                                        if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id in this.multiOptions) {
                                            let answer: string = this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id];
                                            let textBoxAnswerModel: Contracts.ISurveyAnswerTextBoxMultiLineTemplateModeltakeSurvey = new Model.SurveyAnswerTextBoxMultiLineTemplateModeltakeSurvey
                                                (0, this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id, this.UserId, answer, new Date());
                                            this.answerTextBoxTemplateList.push(textBoxAnswerModel);
                                            delete this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id];
                                        }
                                    }
                                }
                            }
                            break;
                        case constants.ControlNamestakeSurvey.TextBoxMultiLine:
                            if ((this.multiOptions !== undefined && this.multiOptions !== null)) {
                                if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts !== null && this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts !== undefined) {
                                    for (let j: number = 0; j < this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts.length; j++) {
                                        if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id in this.multiOptions) {
                                            let answer: string = this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id];
                                            let textBoxAnswerModel: Contracts.ISurveyAnswerTextBoxMultiLineTemplateModeltakeSurvey = new Model.SurveyAnswerTextBoxMultiLineTemplateModeltakeSurvey
                                                (0, this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id, this.UserId, answer, new Date());
                                            this.answerTextBoxTemplateList.push(textBoxAnswerModel);
                                            delete this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateTextboxMultitexts[j].Id];
                                        }
                                    }
                                }
                            }
                            break;
                        case constants.ControlNamestakeSurvey.CheckBox:
                        case constants.ControlNamestakeSurvey.CheckBoxGrid:
                            if ((this.multiOptions !== undefined && this.multiOptions !== null)) {
                                if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes !== null && this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes !== undefined) {
                                    for (let j: number = 0; j < this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes.length; j++) {
                                        if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id in this.multiOptions) {
                                            let answer: boolean = this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id];
                                            let checkBoxRadioAnswerModel: Contracts.ISurveyAnswerCheckBoxRadioTemplateModeltakeSurvey = new Model.SurveyAnswerCheckBoxRadioTemplateModeltakeSurvey
                                                (0, this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id, this.UserId, true, new Date());
                                            this.answerRadioCheckBoxTemplateList.push(checkBoxRadioAnswerModel);
                                            delete this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id];

                                        }
                                    }
                                }
                            }
                            break;
                        case constants.ControlNamestakeSurvey.RadioBox:
                        case constants.ControlNamestakeSurvey.RadioBoxGrid:
                            if ((this.multiOptions !== undefined && this.multiOptions !== null)) {
                                if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes !== null && this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes !== undefined) {
                                    for (let j: number = 0; j < this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes.length; j++) {
                                        if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id in this.multiOptions) {
                                            let answer: boolean = this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id];
                                            let checkBoxRadioAnswerModel: Contracts.ISurveyAnswerCheckBoxRadioTemplateModeltakeSurvey = new Model.SurveyAnswerCheckBoxRadioTemplateModeltakeSurvey
                                                (0, this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id, this.UserId, true, new Date());
                                            this.answerRadioCheckBoxTemplateList.push(checkBoxRadioAnswerModel);
                                            delete this.multiOptions[this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateRadioCheckboxes[j].Id];
                                        }
                                    }
                                }
                            }
                            break;
                        case constants.ControlNamestakeSurvey.DropDown:
                            if ((this.multichoice !== undefined && this.multichoice !== null)) {
                                if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels !== null && this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels !== undefined) {
                                    for (let j: number = 0; j < this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels.length; j++) {
                                        if (this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels[j].Id === this.multichoice) {
                                            let answer: string = this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels[j].Name;
                                            let checkBoxRadioAnswerModel: Contracts.ISurveyAnswerDDMultiSelectTemplateModeltakeSurvey = new Model.SurveyAnswerDDMultiSelectTemplateModeltakeSurvey
                                                (0, this.$scope.SurveyData.SurveyQuestion[i].QuestionTemplateDDMultiSels[j].Id, this.UserId, answer, new Date());
                                            this.answerDropDownTemplateList.push(checkBoxRadioAnswerModel);
                                        }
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
        if ((this.multiOptions !== undefined && this.multiOptions !== null) || (this.multichoice !== undefined && this.multichoice !== null)) {
            this.populateAnswerModels();
            let headerData: string = "Submit " + this.$scope.SurveyData.SurveyName + "?";
            var modalOptions = {
                closeButtonText: "Cancel",
                actionButtonText: "Submit Survey",
                headerText: headerData,
                bodyText: "Are you sure you want to Submit this Survey?"
            };
            this.SurveyQuestionAnswer = new Model.SurveyQuestionAnswerModeltakeSurvey(this.answerDropDownTemplateList, this.answerRadioCheckBoxTemplateList, this.answerTextBoxTemplateList);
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
    cemsApp.addController("CemsAppModuletakeSurvey.SurveyControllerstakeSurvey.TakeSurveyControllertakeSurvey", TakeSurveyControllertakeSurvey);
}
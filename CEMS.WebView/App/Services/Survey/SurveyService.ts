module CemsAppModule.SurveyServices {
    "use strict";
    //import dependent modules
    import Contracts = CemsAppModule.SurveyContracts;
    import HttpContracts = CemsAppModule.HttpFactoryContracts;
    import ApiEndPoints = ConstantsModule.ApiEndPonts;
    import cemsApp = CemsAppModule.cemsApp;
    //declare services and there implementation
    class SurveyHeaderService implements Contracts.ISurveyHeaderService {
        static $inject = ["CemsAppModule.HttpFactory.AsyncHttpFactory"];
        constructor(private httpAsyncFactory: HttpContracts.IAsyncHttpFactory, public headerInfo: Contracts.ISurveyHeaderModel,public surveyId:number) {
            this.headerInfo = null;
            this.surveyId = null;
        }
        find = (id: number): ng.IPromise<Contracts.ISurveyHeaderModel> => {
           
            let url: string = ApiEndPoints.SURVEYHEADER + "/" + id.toString();
          
            return this.httpAsyncFactory.Get(url).then((response) => {
                let item: any = response.Result;
                debugger;
                this.headerInfo = item;// new Models.SurveyHeaderModel(item.ID, item.SurveyName, item.Status, item.StartDate, item.EndDate, item.Details,item.AssignTo, item.WhenEntered, item.WhenModified, item.StatusTitle);
                this.surveyId = this.headerInfo.ID;
                return this.headerInfo;
            });
        }
        getHeader = () => {
            if (this.headerInfo !== null)
                return this.headerInfo;
            else
                return null;
        }
        getSurveyId = ():number => {
            if (this.surveyId !== null)
                return this.surveyId;
            else
                return null;
        }
        findAll(): ng.IPromise<Contracts.ISurveyHeaderModel[]> {
            debugger;

            let list: Array<Contracts.ISurveyHeaderModel[]> = [];
            return this.httpAsyncFactory.Get(ApiEndPoints.SURVEYHEADER).then((response) => {
                let data: Array<Contracts.ISurveyHeaderModel[]> = response.Result;
                if (data.length > 0) {
                    angular.forEach(data,x=>{
                        if (x !== null) {
                           list.push(x);
                        }
                    });
                }
                return list;
            });
        }
        save=(data: Contracts.ISurveyHeaderModel)=> {
            return this.httpAsyncFactory.post(ApiEndPoints.SURVEYHEADER, data).then((response) => {
                return response;
            });
        }
        Delete = (id: number) => {
            let url: string = ApiEndPoints.SURVEYHEADER+ "/" + id.toString();
            return this.httpAsyncFactory.Delete(url).then((response) => {
                return response;
            });
        }
    }
       //inject services to cemsapp
    cemsApp.addService("CemsAppModule.SurveyServices.SurveyHeaderService", SurveyHeaderService);

    //survey status service
    class SurveyStatusService implements Contracts.ISurveyStatusService {
        static $inject = ["CemsAppModule.HttpFactory.AsyncHttpFactory"];
        constructor(private httpAsyncFactory: HttpContracts.IAsyncHttpFactory) {
        }
        findAll(): ng.IPromise<Contracts.ISurveyStatusModel[]> {
            let list: Array<Contracts.ISurveyStatusModel> = [];
            return this.httpAsyncFactory.Get(ApiEndPoints.SURVEYHEADERSTATUS).then((response) => {
                let data: any = response;
                if (data.Result.length > 0) {
                    angular.forEach(data.Result, x=> {
                        if (x !== null) {
                            list.push(x);
                        }
                    });
                }
                return list;
            });
        }
    }
        //inject services to cemsapp
    cemsApp.addService("CemsAppModule.SurveyServices.SurveyStatusService", SurveyStatusService);
    //survey control type service
    class SurveyControlTypeService implements Contracts.ISurveyControlTypeService {
        static $inject = ["CemsAppModule.HttpFactory.AsyncHttpFactory"];
        constructor(private httpAsyncFactory: HttpContracts.IAsyncHttpFactory,
            public surveyControlType: Contracts.ISurveyControlTypeModel) {
            this.surveyControlType = null;
        }
         find(id: number): ng.IPromise<Contracts.ISurveyControlTypeModel> {
            let url: string = ApiEndPoints.SURVEYCONTROLTYPE + "/" + id.toString();
            return this.httpAsyncFactory.Get(url).then((response) => {
                let item: any = response.Result;
                debugger;
                this.surveyControlType = item;
                return this.surveyControlType;
            });
        }
        getSurveyControlType = () => {
            if (this.surveyControlType !== null)
                return this.surveyControlType;
            else
                return null;
        }
        findAll(): ng.IPromise<Contracts.ISurveyControlTypeModel[]> {
            debugger;

            let list: Array<Contracts.ISurveyControlTypeModel[]> = [];
            return this.httpAsyncFactory.Get(ApiEndPoints.SURVEYCONTROLTYPE).then((response) => {
                let data: Array<Contracts.ISurveyControlTypeModel[]> = response.Result;
                if (data.length > 0) {
                    angular.forEach(data,x=>{
                        if (x !== null) {
                           list.push(x);
                        }
                    });
                }
                return list;
            });
        }
        save=(data: Contracts.ISurveyControlTypeModel)=> {
            return this.httpAsyncFactory.post(ApiEndPoints.SURVEYCONTROLTYPE, data).then((response) => {
                return response;
            });
        }
        Delete = (id: number) => {
            let url: string = ApiEndPoints.SURVEYCONTROLTYPE+ "/" + id.toString();
            return this.httpAsyncFactory.Delete(url).then((response) => {
                return response;
            });
        }
    }
    //inject services to cemsapp
    cemsApp.addService("CemsAppModule.SurveyServices.SurveyControlTypeService", SurveyControlTypeService);
    
     //survey question service
    class SurveyQuestionService implements Contracts.ISurveyQuestionService {
        static $inject = ["CemsAppModule.HttpFactory.AsyncHttpFactory"];
        constructor(private httpAsyncFactory: HttpContracts.IAsyncHttpFactory,
            public surveyQuestion: Contracts.ISurveyQuestionHeaderModel) {
            this.surveyQuestion = null;
        }
        find(id: number): ng.IPromise<Contracts.ISurveyQuestionHeaderModel> {
            let url: string = ApiEndPoints.SURVEYQUESTION + "/" + id.toString();
            return this.httpAsyncFactory.Get(url).then((response) => {
                let item: any = response.Result;
                debugger;
                this.surveyQuestion = item.Result;
                return this.surveyQuestion;
            });
        }
        getSurveyQuestion = () => {
            if (this.surveyQuestion !== null)
                return this.surveyQuestion;
            else
                return null;
        }
        findAll(): ng.IPromise<Contracts.ISurveyQuestionModel[]> {
            debugger;

            let list: Array<Contracts.ISurveyQuestionModel[]> = [];
            return this.httpAsyncFactory.Get(ApiEndPoints.SURVEYQUESTION).then((response) => {
                let data: Array<Contracts.ISurveyQuestionModel[]> = response.Result;
                if (data.length > 0) {
                    angular.forEach(data,x=>{
                        if (x !== null) {
                           list.push(x);
                        }
                    });
                }
                return list;
            });
        }
        save=(data: Contracts.ISurveyQuestionModel)=> {
            return this.httpAsyncFactory.post(ApiEndPoints.SURVEYQUESTION, data).then((response) => {
                return response;
            });
        }
        Delete = (id: number) => {
            let url: string = ApiEndPoints.SURVEYQUESTION + "/" + id.toString();
            return this.httpAsyncFactory.Delete(url).then((response) => {
                return response;
            });
        }
    }
    //inject services to cemsapp
    cemsApp.addService("CemsAppModule.SurveyServices.SurveyQuestionService", SurveyQuestionService);
    //survey question service
    class StatesService implements Contracts.IStatesService {
        static $inject = ["CemsAppModule.HttpFactory.AsyncHttpFactory"];
        constructor(private httpAsyncFactory: HttpContracts.IAsyncHttpFactory) {
            
        }
        findAll=(): ng.IPromise<Contracts.IStateModel[]>=> {
            let list: Array<Contracts.IStateModel[]> = [];
            return this.httpAsyncFactory.Get(ApiEndPoints.STATE).then((response) => {
                debugger;
                let data: Array<Contracts.IStateModel[]> = response.Result;
                if (data.length > 0) {
                    angular.forEach(data, x => {
                        if (x !== null) {
                            list.push(x);
                        }
                    });
                }
                return list;
            });
        }
    }
    //inject services to cemsapp
    cemsApp.addService("CemsAppModule.SurveyServices.StatesService", StatesService);
    //------------------------------By Atul------------------------//
    class CityService implements Contracts.ICityService {
        static $inject = ["CemsAppModule.HttpFactory.AsyncHttpFactory"];
        constructor(private httpAsyncFactory: HttpContracts.IAsyncHttpFactory) {

        }
        findAll = (): ng.IPromise<Contracts.ICityModel[]> => {
            let list: Array<Contracts.ICityModel[]> = [];
            return this.httpAsyncFactory.Get(ApiEndPoints.City).then((response) => {
                debugger;
                let data: Array<Contracts.ICityModel[]> = response.Result;
                if (data.length > 0) {
                    angular.forEach(data, x => {
                        if (x !== null) {
                            list.push(x);
                        }
                    });
                }
                return list;
            });
        }
    }
    //inject services to cemsapp
    cemsApp.addService("CemsAppModule.SurveyServices.CityService", CityService);
    //---------End By Atul-------------//
    class SurveyAssignmentService implements Contracts.ISurveyAssignmentService {
        static $inject = ["CemsAppModule.HttpFactory.AsyncHttpFactory"];
        constructor(private httpAsyncFactory: HttpContracts.IAsyncHttpFactory) {

        }
        findAll = (): ng.IPromise<Contracts.ISurveyAssignmentModel[]> => {
            let list: Array<Contracts.ISurveyAssignmentModel[]> = [];
            return this.httpAsyncFactory.Get(ApiEndPoints.SURVEYASSIGNMENT).then((response) => {
                debugger;
                let data: Array<Contracts.ISurveyAssignmentModel[]> = response.Result;
                if (data.length > 0) {
                    angular.forEach(data, x => {
                        if (x !== null) {
                            list.push(x);
                        }
                    });
                }
                return list;
            });
        }
    }
    //inject services to cemsapp
    cemsApp.addService("CemsAppModule.SurveyServices.SurveyAssignmentService", SurveyAssignmentService);
    //survey publish service
    class SurveyPublishService implements Contracts.ISurveyPublishService {
        static $inject = ["CemsAppModule.HttpFactory.AsyncHttpFactory"];
        constructor(private httpAsyncFactory: HttpContracts.IAsyncHttpFactory) {

        }
        save = (data: Contracts.IPublishSurveyModel) => {
            return this.httpAsyncFactory.post(ApiEndPoints.SURVEYPUBLISH, data).then((response) => {
                return response;
            });
        }
        find=(id: number): ng.IPromise<Contracts.IPublishSurveyModel>=> {
            let url: string = ApiEndPoints.SURVEYPUBLISH + "/" + id.toString();
            return this.httpAsyncFactory.Get(url).then((response) => {
                return response.Result;
            });
        }
    }
    //inject services to cemsapp
    cemsApp.addService("CemsAppModule.SurveyServices.SurveyPublishService", SurveyPublishService);

    //survey answer service
    class SurveyAnswerService implements Contracts.ISurveyAnswerService {
        static $inject = ["CemsAppModule.HttpFactory.AsyncHttpFactory"];
        constructor(private httpAsyncFactory: HttpContracts.IAsyncHttpFactory) {

        }
        save = (data: Contracts.ISurveyQuestionAnswerModel) => {
            return this.httpAsyncFactory.post(ApiEndPoints.SURVEYQUESTIONANSWER, data).then((response) => {
                return response;
            });
        }
        find = (id: number): ng.IPromise<Contracts.ISurveyQuestionAnswerModel> => {
            let url: string = ApiEndPoints.SURVEYQUESTIONANSWER + "/" + id.toString();
            return this.httpAsyncFactory.Get(url).then((response) => {
                return response.Result;
            });
        }
    }
    //inject services to cemsapp
    cemsApp.addService("CemsAppModule.SurveyServices.SurveyAnswerService", SurveyAnswerService);
}
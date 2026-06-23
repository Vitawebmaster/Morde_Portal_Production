module CemsAppModuletakeSurvey.SurveyServicestakeSurvey {
    "use strict";
    //import dependent modules
    import Contracts = CemsAppModuletakeSurvey.SurveyContractstakeSurvey;
    import HttpContracts = CemsAppModuletakeSurvey.HttpFactoryContractstakeSurvey;
    import ApiEndPoints = ConstantsModuletakeSurvey.ApiEndPontstakeSurvey;
    import cemsApp = CemsAppModuletakeSurvey.CemsApptakeSurvey;
    console.log(ApiEndPoints);
    //declare services and there implementation
    class SurveyHeaderServicetakeSurvey implements Contracts.ISurveyHeaderServicetakeSurvey {
        static $inject = ["CemsAppModuletakeSurvey.HttpFactorytakeSurvey.AsyncHttpFactorytakeSurvey"];
        constructor(private httpAsyncFactory: HttpContracts.IAsyncHttpFactorytakeSurvey, public headerInfo: Contracts.ISurveyHeaderModeltakeSurvey, public surveyId: number) {
            this.headerInfo = null;
            this.surveyId = null;
        }
        find = (id: number): ng.IPromise<Contracts.ISurveyHeaderModeltakeSurvey> => {
            let url: string = ApiEndPoints.SURVEYHEADERtakeSurvey + "/" + id.toString();
           
            //let url: string = "http://119.81.68.40:82/Services" + ApiEndPoints.SURVEYHEADERtakeSurvey + "/" + id.toString();
         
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
        getSurveyId = (): number => {
            if (this.surveyId !== null)
                return this.surveyId;
            else
                return null;
        }
        findAll(): ng.IPromise<Contracts.ISurveyHeaderModeltakeSurvey[]> {
            debugger;

            let list: Array<Contracts.ISurveyHeaderModeltakeSurvey[]> = [];
            return this.httpAsyncFactory.Get(ApiEndPoints.SURVEYHEADERtakeSurvey).then((response) => {
                let data: Array<Contracts.ISurveyHeaderModeltakeSurvey[]> = response.Result;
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
        save = (data: Contracts.ISurveyHeaderModeltakeSurvey) => {
            return this.httpAsyncFactory.post(ApiEndPoints.SURVEYHEADERtakeSurvey, data).then((response) => {
                return response;
            });
        }
        Delete = (id: number) => {
            let url: string = ApiEndPoints.SURVEYHEADERtakeSurvey + "/" + id.toString();
            return this.httpAsyncFactory.Delete(url).then((response) => {
                return response;
            });
        }
    }
    //inject services to cemsapp
    cemsApp.addService("CemsAppModuletakeSurvey.SurveyServicestakeSurvey.SurveyHeaderServicetakeSurvey", SurveyHeaderServicetakeSurvey);

    //survey answer service
    class SurveyAnswerServicetakeSurvey implements Contracts.ISurveyAnswerServicetakeSurvey {
        static $inject = ["CemsAppModuletakeSurvey.HttpFactorytakeSurvey.AsyncHttpFactorytakeSurvey"];
        constructor(private httpAsyncFactory: HttpContracts.IAsyncHttpFactorytakeSurvey) {

        }
        save = (data: Contracts.ISurveyQuestionAnswerModeltakeSurvey) => {
            return this.httpAsyncFactory.post(ApiEndPoints.SURVEYQUESTIONANSWERtakeSurvey, data).then((response) => {
                return response;
            });
        }
        find = (id: number): ng.IPromise<Contracts.ISurveyQuestionAnswerModeltakeSurvey> => {
            let url: string = ApiEndPoints.SURVEYQUESTIONANSWERtakeSurvey + "/" + id.toString();
            return this.httpAsyncFactory.Get(url).then((response) => {
                return response.Result;
            });
        }
    }
    //inject services to cemsapp
    cemsApp.addService("CemsAppModuletakeSurvey.SurveyServicestakeSurvey.SurveyAnswerServicetakeSurvey", SurveyAnswerServicetakeSurvey);
}
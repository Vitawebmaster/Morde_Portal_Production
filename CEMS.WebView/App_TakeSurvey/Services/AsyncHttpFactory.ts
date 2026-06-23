module CemsAppModuletakeSurvery.HttpFactorytakeSurvery {
    "use strict";
    //import dependent modules
    import cemsApp = CemsAppModuletakeSurvey.CemsApptakeSurvey;
    //async http factory declaration
    class AsyncHttpFactorytakeSurvey implements CemsAppModuletakeSurvey.HttpFactoryContractstakeSurvey.IAsyncHttpFactorytakeSurvey {
        static $inject = ["$http", "$log", "$q", "Copia_SurveyPortal_CONFIG"];
        constructor(private $httpService: ng.IHttpService, private $log: ng.ILogService, private $q: ng.IQService, private $CopiaSurveyPortalConfig: any) {
        }
        Get = (url: string) => {
            
            this.$log.debug("asyncFactory:_get:url->" + this.buildUrl(url));
            return this.$httpService.get(this.buildUrl(url))
                .then((response: ng.IHttpPromiseCallbackArg<any>): any => {
                    this.$log.debug("asyncFactory:_get:success:data->" + JSON.stringify(response));
                    return <any>response.data;
                }).catch(result => {
                    return this.onErrorCallBack(result);
                });
        }
        post = (url: string, data: any) => {
            this.$log.debug("asyncFactory:_post:url->" + this.buildUrl(url));
            this.$log.debug("asyncFactory:_post:data->" + JSON.stringify(data));
            return this.$httpService.post(this.buildUrl(url), data)
                .then((response: ng.IHttpPromiseCallbackArg<any>): any => {
                    this.$log.debug("asyncFactory:_post:success:data->" + JSON.stringify(response));
                    return <any>response.data;
                }).catch(result => {
                    return this.onErrorCallBack(result);
                });
        }
        put = (url: string, data: any) => {
            this.$log.debug("asyncFactory:_put:url->" + this.buildUrl(url));
            this.$log.debug("asyncFactory:_put:data->" + data);

            return this.$httpService.put(this.buildUrl(url), data)
                .then((response: ng.IHttpPromiseCallbackArg<any>): any => {
                    this.$log.debug("asyncFactory:_put:success:data->" + JSON.stringify(response));
                    return <any>response.data;
                }).catch(result => {
                    return this.onErrorCallBack(result);
                });
        }
        Delete = (url: string) => {
            this.$log.debug("asyncFactory:_delete:url->" + this.buildUrl(url));

            return this.$httpService.delete(this.buildUrl(url))
                .then((response: ng.IHttpPromiseCallbackArg<any>): any => {
                    this.$log.debug("asyncFactory:_Delete:success:data->" + JSON.stringify(response));
                    return <any>response.data;
                }).catch(result => {
                    return this.onErrorCallBack(result);
                });
        }
        onErrorCallBack = (response: ng.IHttpPromiseCallbackArg<any>) => {
            this.$log.debug("asyncFactory::error:data->" + JSON.stringify(response.data));
            this.$log.debug("asyncFactory::error:status->" + JSON.stringify(response.status));
            this.$log.debug("asyncFactory::error:statusText->" + JSON.stringify(response.statusText));
            this.$log.debug("asyncFactory::error:headers->" + JSON.stringify(response.headers));
            this.$log.debug("asyncFactory::error:config->" + JSON.stringify(response.config));
            return response.data;
        }
        buildUrl=(apiEndPoint: string) =>{
            return this.$CopiaSurveyPortalConfig.BASE_URL + apiEndPoint;
            //return apiEndPoint;
        }
    } // end of HttpasyncFactory class

    //declare factory method for factory implementation
    let factory: Function = ($httpService: ng.IHttpService, $log: ng.ILogService, $q: ng.IQService, $CopiaSurveyPortalConfig: any): CemsAppModuletakeSurvey.HttpFactoryContractstakeSurvey.IAsyncHttpFactorytakeSurvey => {
        return new AsyncHttpFactorytakeSurvey($httpService, $log, $q, $CopiaSurveyPortalConfig);
    }
    //injetc dependecy for factory
    factory.$inject = ["$http", "$log", "$q", "Copia_SurveyPortal_CONFIG"];
    //inject factories and services to cemsapp
    cemsApp.addFactory("CemsAppModuletakeSurvey.HttpFactorytakeSurvey.AsyncHttpFactorytakeSurvey", factory);
}
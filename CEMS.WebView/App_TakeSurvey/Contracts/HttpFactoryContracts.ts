/// <reference path="../../script/typings/angularjs/angular.d.ts" />
module CemsAppModuletakeSurvey.HttpFactoryContractstakeSurvey {
    'use strict';
    //interface declaration for AsyncHttpService
    export interface IAsyncHttpFactorytakeSurvey {
        Get: (url: string) => any;
        post: (url: string, data: any) => any;
        put: (url: string, data: any) => any;
        Delete: (url: string) => any;
    }
}


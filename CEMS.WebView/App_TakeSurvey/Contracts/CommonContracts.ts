/// <reference path="../../script/typings/angularjs/angular.d.ts" />
module CemsAppModuletakeSurvey.CommonContractstakeSurvey {
    'use strict';
    //interface declaration for survey modal service
    export interface IModalServicetakeSurvey {
        showModal(customModalDefaults, customModalOptions): any;
        show(customModalDefaults, customModalOptions): any;
    }
}
/// <reference path="../script/typings/angularjs/angular.d.ts" />
/// <reference path="../script/typings/angularjs/angular-route.d.ts" />
/// <reference path="../script/typings/angularjs/angular-ui-router.d.ts" />

module CemsAppModuletakeSurvey.RouteConfigModuletakeSurvey {
    'use strict';
    //class to define routes
    export class RoutestakeSurvey {
        static $inject = ["$stateProvider", "$urlRouterProvider"/*, "$locationProvider"*/];
        static configureRoutes($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.route.IRouteProvider /*, $locationProvider:ng.ILocationProvider*/) {
            /* Redirects and Otherwise */
            
            $stateProvider
                .state('dashboard',
                {
                    url: "/dashboard"
                })
                .state('takesurvey',
                {
                    url: "/takesurvey",
                    templateUrl: "../App_TakeSurvey/views/HtmlPages/SurveyTake.html" //,
                })
                .state('SurveySuccess',
                {
                    url: "/surveysuccess",
                    templateUrl: "../App_TakeSurvey/views/HtmlPages/SurveySuccessfull.html" //,
                })
                .state('SurveyCancel',
                {
                    url: "/surveycancel",
                    templateUrl: "../App_TakeSurvey/views/HtmlPages/SurveyCancelPage.html" //,
                });
            //$locationProvider.html5Mode(true); 
        }
    }
}
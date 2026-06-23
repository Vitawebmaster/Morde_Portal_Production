/// <reference path="../script/typings/angularjs/angular.d.ts" />
/// <reference path="../script/typings/angularjs/angular-route.d.ts" />
/// <reference path="../script/typings/angularjs/angular-ui-router.d.ts" />

module CemsAppModule.RouteConfigModule {
    'use strict';
    //class to define routes
    export class Routes {
        static $inject = ["$stateProvider", "$urlRouterProvider"/*, "$locationProvider"*/];
        static configureRoutes($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.route.IRouteProvider /*, $locationProvider:ng.ILocationProvider*/) {
            /* Redirects and Otherwise */
            $stateProvider
                .state('dashboard',
                {
                    url: "/dashboard"
                })
                .state('tourplan',
                {
                    url: "/tourplan",
                    templateUrl: "../app/Views/HtmlPages/Tour_Planner.html" //,
                })
                .state('tourplanApproval',
                {
                    url: "/tourplanApproval",
                    templateUrl: "../app/Views/HtmlPages/Tour_approval_list.html" //,
                })
                .state('CMRList',
                {
                    url: "/CMRList",
                    templateUrl: "../app/Views/HtmlPages/CMRList.html" //,
                })
                .state('Customer360',
                {
                    url: "/Customer360",
                    templateUrl: "../app/Views/HtmlPages/Customer_360.html" //,
                })
                .state('surveyHeader',
                {
                    url: "/surveyHeader",
                    templateUrl: "../app/Views/HtmlPages/SurveyMgmtList.html",
                    //controller: "CemsAppModule.SurveyControllers.SurveyHeaderController"
                })
                .state('NewSurvey',
                {
                    url: "/NewSurvey",
                    templateUrl: "../app/Views/HtmlPages/SurveyNew.html",
                    //controller: "CemsAppModule.SurveyControllers.SurveyHeaderSaveController"
                })
                .state('editSurvey',
                {
                    url: "/editSurvey",
                    templateUrl: "../app/Views/HtmlPages/SurveyEdit.html",
                    //controller: "CemsAppModule.SurveyControllers.SurveyHeaderEditController",
                    params: {
                        'Id': '1'
                    }
                })
                .state('ViewSurvey',
                {
                    url: "/viewsurvey",
                    templateUrl: "../app/Views/HtmlPages/SurveyView.html",
                    //controller: "CemsAppModule.SurveyControllers.SurveyHeaderViewController"
                })

                .state('PreviewSurvey',
                {
                    url: "/PreviewSurvey",
                    templateUrl: "../app/Views/HtmlPages/SurveyTake.html",
                    
                    //controller: "CemsAppModule.SurveyControllers.TakeSurveyController"
                })
                .state('SurveyConfiguration',
                {
                    url: "/SurveyConfiguration",
                    templateUrl: "../app/Views/HtmlPages/BuildQuestionnaire.html",
                    //controller: "CemsAppModule.SurveyControllers.SurveyQuestionController"
                })
                .state('SurveyPublish',
                {
                    url: "/SurveyPublish",
                    templateUrl: "../app/views/HtmlPages/SurveyPublish.html",
                    //controller: "CemsAppModule.SurveyControllers.SurveyHeaderController"
                })
                .state('takesurvey',
                {
                    url: "/TakeSurvey",
                    templateUrl: "../app/views/HtmlPages/SurveyTake.html" //,
                })
                .state('TourPlanner',
                {
                    url: "/appointmentlist",
                    templateUrl: "../app/views/HtmlPages/appointmentlist.html" //,
                })
                .state('SurveySuccess',
                {
                    url: "/surveysuccess",
                    templateUrl: "../app/views/HtmlPages/SurveySuccessfull.html" //,
                })
                .state('SurveyCancel',
                {
                    url: "/surveycancel",
                    templateUrl: "../app/views/HtmlPages/SurveyCancelPage.html" //,
                });
            //$locationProvider.html5Mode(true); 
        }
    }
}
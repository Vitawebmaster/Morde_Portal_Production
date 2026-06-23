/// <reference path="../script/typings/angularjs/angular.d.ts" />
/// <reference path="../script/typings/angularjs/angular-ui-router.d.ts" />
module CemsAppModuletakeSurvey {
    //import required modules
    import constants = ConstantsModuletakeSurvey.ApiEndPontstakeSurvey;
    import routes = RouteConfigModuletakeSurvey;
    export let CemsApptakeSurvey: AppModuletakeSurvey;
    //class used for app configuration
    class AppModuletakeSurvey {
        app: ng.IModule;
        constructor(name: string, modules: Array<string>) {
            this.app = angular.module(name, modules);
            this.app.constant("Copia_SurveyPortal_CONFIG",
                {
                    "BASE_URL": constants.BASEURLtakeSurvey

        });
            this.app.directive("loading", ["$http", ($http) => {   //used to show loading spinner on ajax calls
                return {
                    restrict: 'A',
                    link: (scope, elm, attrs)=> {
                        scope.isLoading = ()=> {
                            return $http.pendingRequests.length > 0;
                        };

                        scope.$watch(scope.isLoading, (v)=> {
                            if (v) {
                                elm.show();
                            } else {
                                elm.hide();
                            }
                        });
                    }
                };
            }]);
            
            
        }
        addConfig = (config: Function) => {
            this.app.config(config);
        }
        addController = (name: string, controller: Function) => {
            this.app.controller(name, controller);
        }
        addService = (name: string, service: Function) => {
            this.app.service(name, service);
        }
        addFactory = (name: string, service: Function) => {
            this.app.service(name, service);
        }
    } // Module class
    //inject dependencies in cemsapp
    CemsApptakeSurvey = new AppModuletakeSurvey("CemsApp", ["ui.router", "ui.bootstrap"]);
    CemsApptakeSurvey.addConfig(routes.RoutestakeSurvey.configureRoutes);
}
/// <reference path="../script/typings/angularjs/angular.d.ts" />
/// <reference path="../script/typings/angularjs/angular-ui-router.d.ts" />
module CemsAppModule {
    //import required modules
    import constants = ConstantsModule.ApiEndPonts;
    import routes=RouteConfigModule;
    export let cemsApp: AppModule;
    //class used for app configuration
    class AppModule {
        app: ng.IModule;
        constructor(name: string, modules: Array<string>) {
            this.app = angular.module(name, modules);
            this.app.constant("Copia_SurveyPortal_CONFIG",
                {   
                    "BASE_URL": constants.BASEURL
        });
            this.app.directive("loading", ["$http", ($http) => {                  //used to show loading spinner on ajax calls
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
            //this.app.directive('aDisabled', ()=> {
            //    return {
            //        compile: (tElement, tAttrs, transclude)=> {
            //            //Disable ngClick
            //            tAttrs["ngClick"] = "!(" + tAttrs["aDisabled"] + ") && (" + tAttrs["ngClick"] + ")";

            //            //Toggle "disabled" to class when aDisabled becomes true
            //            return (scope, iElement, iAttrs)=> {
            //                scope.$watch(iAttrs["aDisabled"], (newValue)=> {
            //                    if (newValue !== undefined) {
            //                        iElement.toggleClass("disabled", newValue);
            //                    }
            //                });

            //                //Disable href on click
            //                iElement.on("click", (e)=> {
            //                    if (scope.$eval(iAttrs["aDisabled"])) {
            //                        e.preventDefault();
            //                    }
            //                });
            //            };
            //        }
            //    };
            //});
            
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
    cemsApp = new AppModule("CemsApp", ["ui.router", "ui.bootstrap", "angularUtils.directives.dirPagination"]);
    cemsApp.addConfig(routes.Routes.configureRoutes);
}
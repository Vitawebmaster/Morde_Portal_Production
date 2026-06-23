module CemsAppModuletakeSurvey.CommonServicestakeSurvey {
    "use strict";
    //import dependent modules
    import Contracts = CemsAppModuletakeSurvey.CommonContractstakeSurvey;
    import cemsApp = CemsAppModuletakeSurvey.CemsApptakeSurvey;
    //modal service
    class ModalServicetakeSurvey implements Contracts.IModalServicetakeSurvey {
        static $inject = ["$uibModal"];
        constructor(private $modal: any, private modalDefaults: any, private modalOptions: any) {
            this.modalDefaults = {
                backdrop: true,
                keyboard: true,
                modalFade: true,
                templateUrl: "../App/Views/PartialViews/ModalPopUp.html"
            };

            this.modalOptions = {
                closeButtonText: "Close",
                actionButtonText: "OK",
                headerText: "Proceed?",
                bodyText: "Perform this action?"
            };
        }
        showModal = (customModalDefaults, customModalOptions) => {
            if (!customModalDefaults) customModalDefaults = {};
            customModalDefaults.backdrop = "static";
            return this.show(customModalDefaults, customModalOptions);
        };

        show = (customModalDefaults, customModalOptions) => {
            //temp objects to work with since we"re in a singleton service
            let tempModalDefaults: any = {};
            let tempModalOptions: any = {};

            //Map angular-ui modal custom defaults to modal defaults defined in service
            angular.extend(tempModalDefaults, this.modalDefaults, customModalDefaults);

            //Map modal.html $scope custom properties to defaults defined in service
            angular.extend(tempModalOptions, this.modalOptions, customModalOptions);

            if (!tempModalDefaults.controller) {
                tempModalDefaults.controller = ($scope, $uibModalInstance) => {
                    $scope.modalOptions = tempModalOptions;
                    $scope.modalOptions.ok = (result) => {
                        $uibModalInstance.close(result);
                    };
                    $scope.modalOptions.close = (result) => {
                        $uibModalInstance.dismiss("cancel");
                    };
                }
            }
            return this.$modal.open(tempModalDefaults).result;
        };
    }
    //inject services to cemsapp
    cemsApp.addService("CemsAppModuletakeSurvey.CommonServicestakeSurvey.ModalServicetakeSurvey", ModalServicetakeSurvey);
}
/// <reference path="../../script/typings/angularjs/angular.d.ts" />
module CemsAppModule.CommonContracts {
    'use strict';
    //interface declaration for survey pager service
    export interface IPagerService {
        getItemsDropDrownList(totalItems: number): Array<number>;
    }
    //interface declaration for survey modal service
    export interface IModalService {
        showModal(customModalDefaults, customModalOptions): any;
        show(customModalDefaults, customModalOptions): any;
    }
}
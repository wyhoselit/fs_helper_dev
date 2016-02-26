(function () {
    'use strict';

    angular.module('app-fsDashboard', [
        // Angular modules
        'ngRoute',
        "ngResource",
        'ngSanitize',

        // Custom modules
        "simpleControls",
        "optMessageControls",

        // 3rd Party Modules
        "ngTable",
        "xeditable", // https://vitalets.github.io/angular-xeditable/
        'cgBusy', // https://github.com/cgross/angular-busy
        //"ngTableDemos"
    ])
        .config(['$routeProvider', function ($routeProvider) {

                $routeProvider.when("/", {
                    controller: "fsdbController",
                    controllerAs: "vm",
                    templateUrl: "/Views/fsdashboard/configView.html"
                });

                $routeProvider.when("/healthstate", {
                    controller: "fsdbHealthStateController",
                    controllerAs: "vm",
                    templateUrl: "/Views/fsdashboard/healthStateView.html"
                });
                $routeProvider.when("/performance", {
                    controller: "fsdbPerformanceController",
                    controllerAs: "vm",
                    templateUrl: "/Views/fsdashboard/performanceView.html"
                });

                $routeProvider.otherwise(
                    {
                        redirectTo: "/"
                    }
                    );
        }])
    .run(function( editableOptions){
        editableOptions.theme = "bs3" // bootstrap3 theme. Can be also 'bs2', 'default'
    }
    )            
        ;
})();

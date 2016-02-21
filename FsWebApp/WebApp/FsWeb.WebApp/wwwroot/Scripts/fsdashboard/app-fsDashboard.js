(function () {
    'use strict';

    angular.module('app-fsDashboard', [
        // Angular modules
        'ngRoute',
        "ngResource",

        // Custom modules
        "simpleControls",
        "optMessageControls",

        // 3rd Party Modules
        "ngTable",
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
        ;
})();

(function() {
    "use strict";

    angular.module("app-fsDashboard", [
            // Angular modules
            "ngRoute",
            "ngResource",
            "ngSanitize",
            "ngAnimate",
            // Custom modules
            "simpleControls",
            "optMessageControls",

            // 3rd Party Modules
            "ngTable",
            "anguFixedHeaderTable", // https://github.com/cornflourblue/angu-fixed-header-table
            "xeditable", // https://vitalets.github.io/angular-xeditable/
            //'cgBusy', // https://github.com/cgross/angular-busy
            "mgcrea.ngStrap",
            "angular-loading-bar",
        ])
        .config([
            "$routeProvider", function($routeProvider) {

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
            }
        ])
        .config([
            "cfpLoadingBarProvider", function(cfpLoadingBarProvider) {
                cfpLoadingBarProvider.parentSelector = "#loading-bar-container";
                cfpLoadingBarProvider.spinnerTemplate = "<div class=\"overlay\"><i class=\"fa fa-refresh fa-spin\"></i></div>";
            }
        ])
        .filter("split", function() {
            return function(input, delimiter) {
                var delimiter = delimiter || ",";
                //console.log(input.split(delimiter))
                return (input && input.length) ? input.split(delimiter) : [];
            };
        })
        .run(function(editableOptions) {
                editableOptions.theme = "bs3"; // bootstrap3 theme. Can be also 'bs2', 'default'
            }
        )
    ;

    
})();

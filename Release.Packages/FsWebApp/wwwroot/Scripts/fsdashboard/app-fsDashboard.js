(function() {
    "use strict";

    angular.module("app", [
            // Angular modules
            "ngRoute",
            "ngResource",
            "ngSanitize",
            "ngAnimate",
            // Custom modules
            "simpleControls",
            "optMessageControls",
            'app.fsweb',

            // 3rd Party Modules
            "ngTable",
            "anguFixedHeaderTable", // https://github.com/cornflourblue/angu-fixed-header-table
            "xeditable", // https://vitalets.github.io/angular-xeditable/
            "ui.bootstrap",  //https://vitalets.github.io/angular-xeditable/#typeahead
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

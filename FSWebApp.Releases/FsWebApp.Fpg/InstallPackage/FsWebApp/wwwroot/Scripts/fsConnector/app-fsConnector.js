(function() {
    "use strict";

    angular.module("app.fsConnector", [
            // Angular modules
            "ngRoute",
            "ngResource",
            "ngSanitize",
            "ngAnimate",
            // Custom modules
            'app.fsweb',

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
                    controller: "fsConnector",
                    controllerAs: "vm",
                    templateUrl: "/Views/fsConnector/fsconnectorView.tpl.html"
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
        .config([
            "cfpLoadingBarProvider", function (cfpLoadingBarProvider) {
                cfpLoadingBarProvider.includeSpinner = true;
                cfpLoadingBarProvider.includeBar = true;
                cfpLoadingBarProvider.parentSelector = "#loading-bar-container";
                cfpLoadingBarProvider.spinnerTemplate = "<div class=\"overlay\"><i class=\"fa fa-refresh fa-spin\"></i></div>";
            }
        ])
        .run(function(editableOptions) {
                editableOptions.theme = "bs3"; // bootstrap3 theme. Can be also 'bs2', 'default'
            }
        )
    ;

    
})();

//app-icingaConfig.js

(function () {

    "use strict";
    //Creating the module
    ////http://mgcrea.github.io/angular-strap/#/getting-started
    angular.module("app", [
        //Angular modules
        'ngRoute',
        "ngResource",
        'ngSanitize',
        'ui.bootstrap',
        'ngAnimate',
        // Custom modules        
        "simpleControls",
        "optMessageControls",
        'app.fsweb',


        //3rd Party Modules
        'mgcrea.ngStrap', 
        //'as.sortable',
        'dialogs.main',
        'ui.knob',
        //'cgBusy',
         "mgcrea.ngStrap",
        'angular-loading-bar',
        ])
        
        .config(['$routeProvider', function ($routeProvider) {
            
            $routeProvider.when("/", {
                controller: "icingaConfigController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/icingaView.html"
            });
            $routeProvider.when("/:id", {
                controller: "icingaManageController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/icingaManage.html"
            });

            $routeProvider.otherwise(
                {
                    redirectTo: "/"
                }
                );
        }])
        .config([
            "$compileProvider", function ($compileProvider) {
                $compileProvider.debugInfoEnabled(true); // testing issue #144
            }
        ])
        .config([
            "cfpLoadingBarProvider", function (cfpLoadingBarProvider) {
                cfpLoadingBarProvider.includeSpinner = true;
                cfpLoadingBarProvider.includeBar = true;
                cfpLoadingBarProvider.parentSelector = "#loading-bar-container";
                cfpLoadingBarProvider.spinnerTemplate = "<div class=\"overlay\"><i class=\"fa fa-refresh fa-spin\"></i></div>";
            }
        ])
        .controller('webAppController', ['$scope', '$location', function ($scope, $location) {
            $scope.isActive = function (viewLocation) {
                var active = false;
                if ($location.$$path.endsWith(viewLocation)) {
                    active = true;
                }
                return active;
            };

        }]);
})();

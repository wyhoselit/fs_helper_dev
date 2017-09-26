//app-webAppConfig.js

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
                controller: "webAppConfigController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/configView.html"
            });

            $routeProvider.when("/nagios", {
                controller: "nagiosConfigController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/nagiosView.html"
            });
            $routeProvider.when("/nagiosmanage/:id", {
                controller: "nagiosManageController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/nagiosManage.html"
            });

            $routeProvider.when("/netiq", {
                controller: "netiqConfigController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/netiqView.html"
            });
            $routeProvider.when("/netiqmanage/:id", {
                controller: "netiqManageController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/netiqManage.html"
            });

            $routeProvider.when("/scom", {
                controller: "scomConfigController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/scomView.html"
            });
            $routeProvider.when("/scommanage/:id", {
                controller: "scomManageController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/scomManage.html"
            });

            $routeProvider.when("/sitescope", {
                controller: "sitescopeConfigController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/sitescopeView.html"
            });
            $routeProvider.when("/sitescopemanage/:id", {
                controller: "sitescopeManageController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/sitescopeManage.html"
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

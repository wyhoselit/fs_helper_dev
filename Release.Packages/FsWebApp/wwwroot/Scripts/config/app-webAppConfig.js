//app-webAppConfig.js

(function () {

    "use strict";
    //Creating the module
    angular.module("app-webAppConfig", ["ui.bootstrap",
        "simpleControls", "ngRoute"])
        .config(function ($routeProvider) {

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
            $routeProvider.when("/nagioseditor/:id", {
                controller: "nagiosConfigController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/nagiosView.html"
            });

            $routeProvider.when("/netiq", {
                controller: "netiqConfigController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/netiqView.html"
            });

            $routeProvider.when("/scom", {
                controller: "scomConfigController",
                controllerAs: "vm",
                templateUrl: "/Views/webappConfig/scomView.html"
            });

            $routeProvider.otherwise(
                {
                    redirectTo: "/"
                }
                );
        });

})();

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
            $routeProvider.otherwise(
                {
                    redirectTo: "/"
                }
                );
        });

})();

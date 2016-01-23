//webAppConfigController.js

(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app-webAppConfig")
       .controller("netiqConfigController", netiqConfigController);

    function netiqConfigController($http) {
        var vm = this;
        vm.title = "NetIQ Connector Setting"
        vm.NetiqConfigs = [];
        vm.isBusy = true;

        vm.errorMessage = "";
        $http.get("/api/config/netiq")
        .then(function (response) {
            //Success
            angular.copy(response.data, vm.NetiqConfigs);
        }, function (error) {
            //Failure
            vm.errorMessage = "Failed to Load NetIQ Connector." + error.message;
        }
            ).finally(function () {
                vm.isBusy = false;
            });
        //add Nagios
        vm.newNetiq = {};

        //
        //
        //Password
        //CacheDatabaseMinute
        //CacheFolder
        vm.addNetiq = function () {
            vm.isBusy = true;
            vm.errorMessage = "";
            $http.post("/api/config/netiq", vm.newNetiq)
                .then(function (response) {
                    //success
                    vm.message = response.data.message;

                    vm.NetiqConfigs.push(response.data.data);
                    vm.newNetiq = {}
                },
                function (error) {
                    //failure
                    vm.errorMessage = "Failed to Add NetIQ Configuration. " + error;
                })
                .finally(function () {
                    vm.isBusy = false;
                }
                );
        };

    };


})();
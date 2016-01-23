//webAppConfigController.js

(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app-webAppConfig")
       .controller("nagiosConfigController", nagiosConfigController);

    function nagiosConfigController($http) {
        var vm = this;
        vm.NagiosConfigs = [];
        vm.isBusy = true;

        vm.errorMessage = "";
        $http.get("/api/config/nagios")
        .then(function (response) {
            //Success
            angular.copy(response.data, vm.NagiosConfigs);
        }, function (error) {
            //Failure
            vm.errorMessage = "Failed to Load Data." + error;
        }
            ).finally(function () {
                vm.isBusy = false;
            });
        //add Nagios
        vm.newNagios = {};

        vm.addNagios = function () {
            vm.isBusy = true;
            vm.errorMessage = "";
            $http.post("/api/config/nagios", vm.newNagios)
                .then(function (response) {
                    //success
                    vm.message = response.data.message;

                    vm.NagiosConfigs.push(response.data.data);
                    vm.newNagios = {}
                },
                function (error) {
                    //failure
                    vm.errorMessage = "Failed to Load NetIQ Connector."+ error;
                })
                .finally(function () {
                    vm.isBusy = false;
                }
                );
        };

        
    };


})();
//webAppConfigController.js

(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app")
        .controller("webAppConnectorController", webAppConnectorController);

    function webAppConnectorController($http) {
        var vm = this; //viewmodel

        vm.webAppConfig = {};
        vm.NagiosConfigs = [];
        vm.isBusy = true;
        vm.webAppConfigMessage = "";

        vm.errorMessage = "";
        //get,post,delete...
        vm.configPromise = $http.get("/api/connector")
            .then(function (response){
                //Success
                angular.copy(response.data, vm.webAppConfig);
            }, function (error) {
                //Failure
                vm.errorMessage = "Failed to Load Data." + error;
            }
            ).finally(function () {
                vm.isBusy = false;
            });


        //vm.ResetMessageTimer = function (delay) {
        //    window.setTimeout(function () {
        //        vm.webAppConfigMessage = ""
        //    },
        //        delay);
        //};
        vm.modifyConfig = function () {
            vm.isBusy = true;
            vm.errorMessage = ""; //reset errorMessage.
            vm.webAppConfigMessage = "";
            vm.configPromise = $http.put("/api/connector", vm.webAppConfig)
                .then(function (response) {
                    //success
                    vm.webAppConfigMessage = response.data.message;

                    if (response.data.status) {
                        angular.copy(response.data.data, vm.webAppConfig);
                    }
                    
                    //vm.ResetMessageTimer(3000);
                },
                function (error) {
                    //failure
                    vm.errorMessage = "Failed to modify Configuration. ";
                    vm.errorMessage += error.data.message;
                    vm.errorMessage += error.data.exception;
                })
                .finally(function () {
                    vm.isBusy = false;
                }
                );
        };
    }


})();


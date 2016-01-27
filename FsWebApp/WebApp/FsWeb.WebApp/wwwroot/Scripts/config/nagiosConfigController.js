//webAppConfigController.js

(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app-webAppConfig")
       .controller("nagiosConfigController", nagiosConfigController);

    function nagiosConfigController($http, $uibModal) {
        var vm = this;
        vm.NagiosConfigs = [];
        vm.isBusy = true;
        var nagiosModule = "/api/config/nagios"
        vm.errorMessage = "";
        $http.get(nagiosModule)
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

        vm.newNagios = {};
        vm.addNagios = function (newNagios) {
            var modalInstance = $uibModal.open({
                templateUrl: '/views/webappConfig/partials/nagiosForm.html',
                controller: 'nagiosNewController',
                controllerAs: 'vm',
                backdrop: 'static',
                resolve: {
                    newNagios: function () {
                        return newNagios;
                    }
                }
            });
            modalInstance.result.then(function (newNagios) {
                if (newNagios) {
                    vm.NagiosConfigs.push(newNagios);
               }
            });
        }


        ////add Nagios
        //vm.newNagios = {};

        //vm.addNagios = function () {
        //    vm.isBusy = true;
        //    vm.errorMessage = "";
        //    $http.post(nagiosModule, vm.newNagios)
        //        .then(function (response) {
        //            //success
        //            vm.message = response.data.message;

        //            vm.NagiosConfigs.push(response.data.data);
        //            vm.newNagios = {}
        //        },
        //        function (error) {
        //            //failure
        //            vm.errorMessage = "Failed to Load NetIQ Connector."+ error;
        //        })
        //        .finally(function () {
        //            vm.isBusy = false;
        //        }
        //        );
        //};

        
    };


})();
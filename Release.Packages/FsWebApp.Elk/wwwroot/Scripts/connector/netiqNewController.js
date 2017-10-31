(function () {
    'use strict';

    angular
        .module('app')
        .controller('netiqNewController', netiqNewController);
    
    function netiqNewController($scope, $uibModalInstance, $http) {
        var vm = this;
        vm.title = "Add New Netiq Connector."
        vm.errorMessage = "";
        vm.isBusy = true;

        vm.title = 'Add New Netiq Connector';
        //add netiq
        vm.newNetiq = {
            outdateHours: 0,
            cacheDatabaseMinute: 2
        };
        var url = "/api/connector/netiq";
        vm.addNetiq = function () {
            vm.isBusy = true;
            vm.errorMessage = "";
            $http.post(url, vm.newNetiq)
                .then(function (response) {
                    //success
                    vm.message = response.data.message;
                    vm.newNetiq = { cacheDatabaseMinute: 2, outdateHours: 0 }
                    $uibModalInstance.close(response.data.data);
                },
                function (error) {
                    //failure
                    vm.errorMessage = "Failed to Add new Netiq Connector." + error;
                })
                .finally(function () {
                    vm.isBusy = false;
                }
                );
        };


        vm.close = function () {
            $uibModalInstance.close();
        };

    }
})();

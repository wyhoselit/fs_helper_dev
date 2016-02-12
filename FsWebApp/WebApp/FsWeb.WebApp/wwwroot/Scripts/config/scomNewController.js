(function () {
    'use strict';

    angular
        .module('app-webAppConfig')
        .controller('scomNewController', scomNewController);
    
    function scomNewController($scope, $uibModalInstance, $http, newScom) {
        var vm = this;
        vm.title = "Add New Scom Connector."
        vm.errorMessage = "";
        vm.isBusy = true;

        vm.title = 'Add New Scom Connector';
        //add scom
        vm.newScom = newScom;
        var url = "/api/config/Scom";
        vm.addScom = function () {
            vm.isBusy = true;
            vm.errorMessage = "";
            $http.post(url, vm.newScom)
                .then(function (response) {
                    //success
                    vm.message = response.data.message;
                    vm.newScom = {}
                    $uibModalInstance.close(response.data.data);
                },
                function (error) {
                    //failure
                    vm.errorMessage = "Failed to Add new Scom Connector." + error;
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

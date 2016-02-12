(function () {
    'use strict';

    angular
        .module('app-webAppConfig')
        .controller('nagiosNewController', nagiosNewController);
    
    function nagiosNewController($scope, $uibModalInstance, $http) {
        var vm = this;
        vm.title = "Add New Nagios Connector."
        vm.errorMessage = "";
        vm.isBusy = true;

        vm.title = 'Add New Nagios Filter';
        //add Nagios
        vm.newNagios = { "mysqlPort": 3306 };
        var url = "/api/config/nagios";
        vm.addNagios = function () {
            vm.isBusy = true;
            vm.errorMessage = "";
            $http.post(url, vm.newNagios)
                .then(function (response) {
                    //success
                    vm.message = response.data.message;
                    vm.newNagios = {"mysqlPort":3306}
                    $uibModalInstance.close(response.data.data);
                },
                function (error) {
                    //failure
                    vm.errorMessage = "Failed to Add new Nagios Connector." + error;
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

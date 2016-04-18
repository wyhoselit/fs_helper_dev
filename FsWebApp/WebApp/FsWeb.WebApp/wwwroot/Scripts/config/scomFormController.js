(function () {
    'use strict';

    angular
        .module('app-webAppConfig')
        .controller('scomFormController', scomFormController);

    scomFormController.$inject = ['$http','$scope', 'options','$alert'];

    function scomFormController($http, $scope, options, $alert) {
        //http://stackoverflow.com/questions/33526505/return-data-from-angular-strap-modal
        var vm = this;
        vm.title = "Add New Scom Connector."
        vm.errorMessage = $alert(

            );

        vm.title = 'Add New Scom Connector';
        //add scom
        vm.newScom = options.scomConfig;

        var url = "/api/config/Scom";
        vm.addConfig = function () {
            debugger;
            vm.errorMessage = $alert();
            $http.post(url, vm.newScom)
                .then(function (response) {
                    //success
                    vm.alertDisplay(response.data);
                    vm.newScom = {};
                    options.submit(response.data.data);
                    $scope.$hide(); //Close modal after submit
                },
                function (error) {
                    //failure
                    vm.alertDisplay(error.data);
                });
        };

        vm.alertDisplay = function (msg) {
            debugger;
            switch (msg.status) {
                default:
        
            }
            var myAlert = $alert({
                title: msg.title,
                content: msg.message,
                placement: 'top',
                type: msg.status ? 'info' : 'danger',
                show: true,
                duration: 5
            });
        }

        vm.close = function () {
            $scope.$hide();
        };

    }
})();

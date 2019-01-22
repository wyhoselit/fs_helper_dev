(function () {
    'use strict';

    angular
        .module('app')
        .controller('icingaFormController', icingaFormController);

    icingaFormController.$inject = ['$http', '$scope', 'options', '$alert'];

    function icingaFormController($http, $scope, options, $alert) {
        //http://stackoverflow.com/questions/33526505/return-data-from-angular-strap-modal
        var vm = this;
        vm.title = "Add New Icinga Connector."
        vm.errorMessage = $alert(

            );
        //add Icinga
        vm.newIcinga = options.icingaConfig;

        var url = "/api/config/icinga";
        vm.addConfig = function () {
            debugger;
            vm.errorMessage = $alert();
            $http.post(url, vm.newIcinga)
                .then(function (response) {
                    //success
                    vm.alertDisplay(response.data);
                    vm.newIcinga = {};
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

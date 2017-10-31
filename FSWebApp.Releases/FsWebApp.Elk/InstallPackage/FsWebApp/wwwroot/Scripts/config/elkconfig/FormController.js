(function () {
    'use strict';

    angular
        .module('app')
        .controller('elkConfigFormController', elkConfigFormController);

    elkConfigFormController.$inject = ['$http', '$scope', 'options', '$alert'];

    function elkConfigFormController($http, $scope, options, $alert) {
        //http://stackoverflow.com/questions/33526505/return-data-from-angular-strap-modal
        var vm = this;
        vm.title = "Add/Update elkConfig."
        vm.errorMessage = $alert(

            );
        //add elkConfig
        vm.elkConfigUpdate = options.elkConfig;

        var url = "/api/config/elkconfig";
        vm.addConfig = function () {
            //debugger;
            vm.errorMessage = $alert();
            $http.post(url, vm.elkConfigUpdate)
                .then(function (response) {
                    //success
                    vm.alertDisplay(response.data);
                    vm.elkConfigUpdate = {};
                    options.submit(response.data.data);
                    $scope.$hide(); //Close modal after submit
                },
                function (error) {
                    //failure
                    vm.alertDisplay(error.data);
                });
        };

        vm.alertDisplay = function (msg) {
            //debugger;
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

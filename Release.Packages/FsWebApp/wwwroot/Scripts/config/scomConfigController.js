//webAppConfigController.js

(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app-webAppConfig")
       .controller("scomConfigController", scomConfigController);

    function scomConfigController($http, $uibModal) {
        var vm = this;
        vm.ScomConfigs = [];
        vm.isBusy = true;
        var scomModule = "/api/config/scom"
        vm.errorMessage = "";
        $http.get(scomModule)
        .then(function (response) {
            //Success
            angular.copy(response.data, vm.ScomConfigs);
        }, function (error) {
            //Failure
            vm.errorMessage = "Failed to Load Data." + error;
        }
            ).finally(function () {
                vm.isBusy = false;
            });

        vm.newScom = {};
        vm.addScom = function (newScom) {
            var modalInstance = $uibModal.open({
                templateUrl: '/views/webappConfig/partials/scomForm.html',
                controller: 'scomNewController',
                controllerAs: 'vm',
                backdrop: 'static',
                resolve: {
                    newScom: function () {
                        return newScom;
                    }
                }
            });
            modalInstance.result.then(function (newScom) {
                if (newScom) {
                    vm.ScomConfigs.push(newScom);
               }
            });
        }

        vm.deleteItem = function (item) {
            var msgbox = $uibModal.messageBox('Delete Item', 'Are you sure?',
                [{ label: 'Yes, I\'m sure', result: 'yes' },
                    { label: 'Nope', result: 'no' }]);
            msgbox.open().then(function (result) {
                if (result === 'yes') {
                    //code to delete here
                    console.log("deleting item " + item.id);
                }
            });
        };

        ////add Nagios
        //vm.newScom = {};

        //vm.addScom = function () {
        //    vm.isBusy = true;
        //    vm.errorMessage = "";
        //    $http.post(scomModule, vm.newScom)
        //        .then(function (response) {
        //            //success
        //            vm.message = response.data.message;

        //            vm.ScomConfigs.push(response.data.data);
        //            vm.newScom = {}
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
//webAppConfigController.js

(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app-webAppConfig")
       .controller("nagiosConfigController", nagiosConfigController);

    function nagiosConfigController($http, $uibModal, dialogs) {
        var vm = this;
        vm.NagiosConfigs = [];
        vm.isBusy = true;
        var nagiosModule = "/api/config/nagios"
        vm.errorMessage = "";
        vm.errorState = {};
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


        vm.deleteItem = function (item) {
            vm.isBusy = true;
            //dialogs.confirm(header, msg, opts)
            var dlg = dialogs.confirm("Please Confirm delete",
                "Delete " + item.id
                + " <br/>Server:" + item.mysqlServer +":"+item.mysqlPort
                + " <br/> Database:" + item.mysqlDatabase);
            dlg.result.then(function (btn) {
                //$scope.confirmed = 'You confirmed "Yes."';
                $http.delete(nagiosModule + "/" + item.id)
                        .then(function (response) {
                            //Success
                            var index = vm.NagiosConfigs.indexOf(item);
                            vm.NagiosConfigs.splice(index, 1);
                        }, function (error) {
                            //Failure
                            vm.errorState = error;
                            //vm.errorMessage = "Failed to Delete Data." + error;
                        }
                        ).finally(function () {
                            vm.isBusy = false;
                        });
            }, function (btn) {
                //$scope.confirmed = 'You confirmed "No."';
                vm.isBusy = false;
            });

        };

        
    };


})();
//webAppConfigController.js

(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app-webAppConfig")
       .controller("scomConfigController", scomConfigController);

    function scomConfigController($http, $uibModal,dialogs, $scope, $modal) {
        var vm = this;
        vm.ScomConfigs = [];
        vm.isBusy = true;
        var scomModule = "/api/config/scom";
        vm.errorState = {}
        vm.errorMessage = "";

        $http.get(scomModule)
        .then(function (response) {
            //Success
            angular.copy(response.data, vm.ScomConfigs);
            vm.errorState = {}
        }, function (error) {
            //Failure
            vm.errorState = error;
            vm.errorMessage = "Failed to Load Data." + error;
        }
            ).finally(function () {
                vm.isBusy = false;
            });

        //https://github.com/mgcrea/angular-strap/issues/14
        //https://github.com/mgcrea/angular-strap/issues/692
        //http://plnkr.co/edit/KnRMGw5Avz2MW3TnzuVT?p=preview
        var addModal = $modal(
                                            {
                                                scope: $scope,
                                                templateUrl: '/views/webappConfig/partials/scomForm.html',
                                                show: false,
                                                controller: 'scomNewController',
                                                controllerAs: 'vm' });
        vm.showAddModal = function (newScom) {
            addModal.$promise.then(addModal.show);
            //addModal.resolve: {
            //    newScom: function () {
            //        return newScom;
            //    }
            //};
            //addModel.result.then(function (newScom) {
            //    if (newScom) {
            //        vm.ScomConfigs.push(newScom);
            //    }
            //});
            addModal.$promise.then(addModal.hide)
        };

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
            vm.isBusy = true;
            //dialogs.confirm(header, msg, opts)
            var dlg = dialogs.confirm("Please Confirm delete",
                "Delete " + item.id
                + " <br/>Datasource:" + item.scomDbDataSource
                + " <br/> Database:" + item.scomDbDatabase);
            dlg.result.then(function (btn) {
                vm.errorState = {}
                //$scope.confirmed = 'You confirmed "Yes."';
                $http.delete(scomModule + "/" + item.id)
                        .then(function (response) {
                            //Success
                            var index = vm.ScomConfigs.indexOf(item);
                            vm.ScomConfigs.splice(index, 1);
                        }, function (error) {
                            //Failure
                            vm.errorState = error;
                        }
                        ).finally(function () {
                            vm.isBusy = false;
                        });
            }, function (btn) {
                //$scope.confirmed = 'You confirmed "No."';
                vm.errorState = {}
                vm.isBusy = false;
            });

        };
                
    };


})();
//webAppConfigController.js

(function () {

    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app")
       .controller("netiqConfigController", netiqConfigController);

    function netiqConfigController($http, $uibModal, dialogs, $scope, $modal) {
        var vm = this;
        vm.NetiqConfigs = [];
        vm.isBusy = true;
        var netiqModule = "/api/config/netiq";
        vm.errorState = {}
        vm.errorMessage = "";

        $http.get(netiqModule)
        .then(function (response) {
            //Success
            angular.copy(response.data, vm.NetiqConfigs);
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
                                                templateUrl: '/views/webappConfig/partials/netiqForm.html',
                                                show: false,
                                                controller: 'netiqNewController',
                                                controllerAs: 'vm'
                                            });
        vm.showAddModal = function (newNetiq) {
            addModal.$promise.then(addModal.show);
            //addModal.resolve: {
            //    newNetiq: function () {
            //        return newNetiq;
            //    }
            //};
            //addModel.result.then(function (newNetiq) {
            //    if (newNetiq) {
            //        vm.NetiqConfigs.push(newNetiq);
            //    }
            //});
            addModal.$promise.then(addModal.hide)
        };

        vm.newNetiq = {
            

        };
        vm.addNetiq = function (newNetiq) {
            var modalInstance = $uibModal.open({
                templateUrl: '/views/webappConfig/partials/netiqForm.html',
                controller: 'netiqNewController',
                controllerAs: 'vm',
                backdrop: 'static',
                resolve: {
                    newNetiq: function () {
                        return newNetiq;
                    }
                }
            });
            modalInstance.result.then(function (newNetiq) {
                if (newNetiq) {
                    vm.NetiqConfigs.push(newNetiq);
                }
            });
        }

        vm.deleteItem = function (item) {
            vm.isBusy = true;
            //dialogs.confirm(header, msg, opts)
            var dlg = dialogs.confirm("Please Confirm delete",
                "Delete " + item.id
                + " <br/>Datasource:" + item.netiqDbDataSource
                + " <br/> Database:" + item.netiqDbDatabase);
            dlg.result.then(function (btn) {
                vm.errorState = {}
                //$scope.confirmed = 'You confirmed "Yes."';
                $http.delete(netiqModule + "/" + item.id)
                        .then(function (response) {
                            //Success
                            var index = vm.NetiqConfigs.indexOf(item);
                            vm.NetiqConfigs.splice(index, 1);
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
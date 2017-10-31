
(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app")
       .controller("elkConfigController", elkConfigController);

    function elkConfigController($http, $uibModal, dialogs, $scope, $modal, $alert) {

        var vm = this;
        vm.elkConfigs = [];
        var elkModule = "/api/config/elkconfig";
        vm.errorState = {}
        vm.errorMessage = "";

        $http.get(elkModule)
        .then(function (response) {
            //Success
            vm.alertDisplay({
                title: "Get Successed",
                message: "number of data #" + response.data.length,
                status: true
            });
            angular.copy(response.data, vm.elkConfigs);
            vm.errorState = {}
        }, function (error) {
            //Failure
            vm.alertDisplay(error.data);
            vm.errorState = error;
            vm.errorMessage = "Failed to Load Data." + error;
        }
            ).finally(function () {
                vm.isBusy = false;
            });

        vm.alertDisplay = function (msg) {
            $alert({
                title: msg.title,
                content: msg.message,
                placement: 'bottom-right',
                container: 'body',
                //type: 'info',
                type: msg.status ? 'info' : 'danger',
                show: true,
                duration: 5
            });
        }
        //https://github.com/mgcrea/angular-strap/issues/14
        //https://github.com/mgcrea/angular-strap/issues/692
        //http://plnkr.co/edit/KnRMGw5Avz2MW3TnzuVT?p=preview
        //http://stackoverflow.com/questions/33526505/return-data-from-angular-strap-modal
        //{
        //    "id": 0,
        //    "serverUrl": "http://localhost:9200",
        //    "username": null,
        //    "password": null,
        //    "active": false,
        //    "isComplete": true
        //}
        vm.newElkConfig = {
            serverUrl: "http://localhost:9200",
            active: true
        };
        vm.showAddModal = function (config) {
            //angular.copy(vm.newElkConfig),
            var options = {
                elkConfig: config,
                submit: function (result) {
                    
                    debugger;
                    angular.copy(result, vm.elkConfigs);
                }
            }
            $modal(
                {
                    scope: $scope,
                    contentTemplate: '/views/config/partials/elkConfigForm.modal.tpl.html',
                    show: true,
                    controller: 'elkConfigFormController',
                    controllerAs: 'vm',
                    resolve: {
                        options: function () {
                            return options;
                        }
                    }
                });
        };

        vm.deleteItem = function (item) {
            vm.isBusy = true;
            //dialogs.confirm(header, msg, opts)
            var dlg = dialogs.confirm("Please Confirm delete",
                "Delete " + item.id
                + " <br/>Server:" + item.server);
            dlg.result.then(function (btn) {
                vm.errorState = {}
                //$scope.confirmed = 'You confirmed "Yes."';
                $http.delete(elkConfigModule + "/" + item.id)
                        .then(function (response) {
                            //Success
                            var index = vm.elkConfigs.indexOf(item);
                            vm.elkConfigs.splice(index, 1);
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
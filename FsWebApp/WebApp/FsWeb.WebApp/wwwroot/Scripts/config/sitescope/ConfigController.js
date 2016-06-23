
(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app-webAppConfig")
       .controller("sitescopeConfigController", sitescopeConfigController);

    function sitescopeConfigController($http, $uibModal, dialogs, $scope, $modal, $alert) {

        var vm = this;
        vm.sitescopeConfigs = [];
        var sitescopeModule = "/api/config/sitescope";
        vm.errorState = {}
        vm.errorMessage = "";

        $http.get(sitescopeModule)
        .then(function (response) {
            //Success
            vm.alertDisplay({
                title: "Get Successed",
                message: "number of data #" + response.data.length,
                status: true
            });
            angular.copy(response.data, vm.sitescopeConfigs);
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
        vm.newSitescope = {
            ageInMinute: 60,
            cacheDatabaseMinute: 3
        };
        vm.showAddModal = function () {
            //angular.copy(vm.newSitescope),
            var options = {
                sitescopeConfig: vm.newSitescope, 
                submit: function (result) {

                    debugger;
                    vm.sitescopeConfigs.push(result);
                    vm.newSitescope = {
                        ageInMinute: 60,
                        cacheDatabaseMinute: 3
                    };
                }
            }
            $modal(
                {
                    scope: $scope,
                    contentTemplate: '/views/webappConfig/partials/sitescopeForm.modal.tpl.html',
                    show: true,
                    controller: 'sitescopeFormController',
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
                $http.delete(sitescopeModule + "/" + item.id)
                        .then(function (response) {
                            //Success
                            var index = vm.sitescopeConfigs.indexOf(item);
                            vm.sitescopeConfigs.splice(index, 1);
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
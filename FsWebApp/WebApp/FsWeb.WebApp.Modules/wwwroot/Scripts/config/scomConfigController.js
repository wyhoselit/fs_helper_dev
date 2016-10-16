/// <reference path="../../Views/webappConfig/partials/scomFormTemplate.html" />
//webAppConfigController.js

(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app-webAppConfig")
       .controller("scomConfigController", scomConfigController);

    function scomConfigController($http, $uibModal, dialogs, $scope, $modal, $alert) {

        var vm = this;
        vm.ScomConfigs = [];
        var scomModule = "/api/config/scom";
        vm.errorState = {}
        vm.errorMessage = "";

        $http.get(scomModule)
        .then(function (response) {
            //Success
            vm.alertDisplay({
                title: "Get Successed",
                message: "number of data #" + response.data.length,
                status: true
            });
            angular.copy(response.data, vm.ScomConfigs);
            vm.errorState = {}
        }, function (error) {
            //Failure
            vm.alertDisplay(
                {
                    title: "Get Data Error: ",
                    message: error.data,
                    status: false
                }
                );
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

        vm.newScom = {
            cacheDatabaseMinute: 2
        };
        vm.showAddModal = function (scomConfig) {

            var options = {
                scomConfig: vm.newScom,
                submit: function (result) {

                    debugger;
                    vm.ScomConfigs.push(result);
                    vm.newScom = {
                        cacheDatabaseMinute: 2
                    };
                }
            }
            $modal(
                {
                    scope: $scope,
                    contentTemplate: '/views/webappConfig/partials/scomForm.modal.tpl.html',
                    show: true,
                    controller: 'scomFormController',
                    controllerAs: 'vm',
                    resolve: {
                        options: function () {
                            return options;
                        }
                    }
                });
        };

        //vm.addScom = function (newScom) {
            
        //    var modalInstance = $uibModal.open({
        //        templateUrl: '/views/webappConfig/partials/scomForm.html',
        //        controller: 'scomNewController',
        //        controllerAs: 'vm',
        //        backdrop: 'static',
        //        resolve: {
        //            newScom: function () {
        //                return newScom;
        //            }
        //        }
        //    });
        //    modalInstance.result.then(function (newScom) {
        //        if (newScom) {
        //            vm.ScomConfigs.push(newScom);
        //       }
        //    });
        //}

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
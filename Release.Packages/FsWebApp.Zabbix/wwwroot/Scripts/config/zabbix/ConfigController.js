
(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app")
       .controller("zabbixConfigController", zabbixConfigController);

    function zabbixConfigController($http, $uibModal, dialogs, $scope, $modal, $alert) {

        var vm = this;
        vm.zabbixConfigs = [];
        var zabbixModule = "/api/config/zabbix";
        vm.errorState = {}
        vm.errorMessage = "";

        $http.get(zabbixModule)
        .then(function (response) {
            //Success
            vm.alertDisplay({
                title: "Get Successed",
                message: "number of data #" + response.data.length,
                status: true
            });
            angular.copy(response.data, vm.zabbixConfigs);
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
        vm.newZabbix = {
            mysqlPort: 3306,
            cacheDatabaseMinute: 3
        };
        vm.showAddModal = function () {
            //angular.copy(vm.newZabbix),
            var options = {
                zabbixConfig: vm.newZabbix, 
                submit: function (result) {

                    debugger;
                    vm.zabbixConfigs.push(result);
                    vm.newZabbix = {
                        mysqlPort: 3306,
                        cacheDatabaseMinute: 3
                    };
                }
            }
            $modal(
                {
                    scope: $scope,
                    contentTemplate: '/views/webappConfig/partials/zabbixForm.modal.tpl.html',
                    show: true,
                    controller: 'zabbixFormController',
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
                + " <br/>Server:" + item.mysqlServer + ":" + item.mysqlPort
                + " <br/> Database:" + item.mysqlDatabase);
            dlg.result.then(function (btn) {
                vm.errorState = {}
                //$scope.confirmed = 'You confirmed "Yes."';
                $http.delete(zabbixModule + "/" + item.id)
                        .then(function (response) {
                            //Success
                            var index = vm.ZabbixConfigs.indexOf(item);
                            vm.ZabbixConfigs.splice(index, 1);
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
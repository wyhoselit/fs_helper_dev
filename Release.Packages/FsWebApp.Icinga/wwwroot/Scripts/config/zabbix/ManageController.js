(function () {
    "use strict";
    angular
        .module('app')
        .controller("zabbixManageController", zabbixManageController);

    function zabbixManageController($routeParams, $alert, $filter, $http, $scope, $q) {
        var vm = this;

        vm.id = $routeParams.id;
        vm.zabbixConnector = {};
        vm.zabbixFilters = [];
        vm.errorMessage = "";
        vm.optMessage = {};

        vm.isBusy = true;
        vm.knobOptions = {
            //size: 60,
            unit: "%",
            readOnly: true,
            trackWidth: 40,
            barwidth: 25,
            trackColor: '#656D7F',
            barColor: '#2CC185'
            //other options
        };

        vm.newFilter = {};

        vm.connectionStatus = {};

        var urlBase = "/api/config/zabbix/" + vm.id;
        //var urlFilter = urlBase + "/filters";
        vm.getConfig = $http.get(urlBase, { cache: false });
        //vm.getFilter = $http.get(urlBase + "/filters", { cache: false });
        $q.all([vm.getConfig
            //, vm.getFilter
        ])
            .then(function (responses) {
                //config
                angular.copy(responses[0].data, vm.zabbixConnector);
                //vm.CheckConnection();
                vm.SummaryData();
                //filter
                //if (responses[1]) {
                //    angular.forEach(responses[1].data, function (value, key) {
                //        value.filter = JSON.parse(value.filter);
                //        vm.itescopeFilters.push(value);
                //    });
                //}
                vm.alertDisplay({
                    title: "Get Data Successed.",
                    message:"",
                    status: true
                });
                
            }, function (errors) {
                //config

                vm.errorMessage = "Get Config Message: " + errors[0];
                //connection state

                //filter
                if (error[1]) {
                    vm.errorMessage += "\nFailed to load Zabbix Filter" + errors[1].message;
                }
            }

            )
            .finally(function () {
                vm.isBusy = false;
            });

        //vm.GetConfig = function () {
        //    vm.isBusy = true;
        //    $http.get(urlBase , { cache: false })
        //            .then(function (response) {
        //                //Success
        //                if (response.data) {
        //                    angular.copy(response.data, vm.scomConnector);
        //                    vm.SummaryData();
        //                }

        //            }, function (error) {
        //                //Failure
        //                vm.errorMessage = "Failed to Get Configuration." + error;
        //            }
        //                ).finally(function () {
        //                    vm.isBusy = false;
        //                });
        //}

        // vm.CheckConnection = function () {
        //     vm.isBusy = true;
        //     $http.get(urlBase+"/configtest", {cache: false})
        //             .then(function (response) {
        //                 //Success
        //                 angular.copy(response.data, vm.connectionStatus);
        //                 vm.connectionStatus.checktime = new Date();
        //                 //vm.GetConfig();
        //             }, function (error) {
        //                 //Failure
        //                 vm.errorMessage = "Failed to Check Connection." + error;
        //             }
        //                 ).finally(function () {
        //                     vm.isBusy = false;
        //                 });
        // }
        vm.SummaryData = function () {
            vm.zabbixConnector.numberOfPerformance = parseFloat(vm.zabbixConnector.numberOfPerformance);
            vm.zabbixConnector.numberOfStatus = parseFloat(vm.zabbixConnector.numberOfStatus);
            vm.totalNumberData = vm.zabbixConnector.numberOfPerformance + vm.zabbixConnector.numberOfStatus;
            console.log("Total: " + vm.totalNumberData)
            vm.statusPercent = $filter('number')((100 * vm.zabbixConnector.numberOfStatus / vm.totalNumberData), 0);
            console.log("Status: " + vm.statusPercent)
            vm.perfPercent = $filter('number')((100 * vm.zabbixConnector.numberOfPerformance / vm.totalNumberData), 0);
        }

        var url = "/api/config/zabbix";
        vm.updateZabbix = function () {
            vm.isBusy = true;
            vm.errorMessage = "";
            vm.optMessage = {}; //reset;
            console.log("Update Zabbix.");

            vm.zabbixConnector.numberOfRetry = 0;
            $http.post(url, vm.zabbixConnector)
                .then(function (response) {
                    //success
                    vm.message = response.data.message;
                    console.log("Update Zabbix." + response.data.message);
                    vm.zabbixConnector = response.data.data;
                    vm.optMessage = response.data;
                    vm.SummaryData();
                    //vm.CheckConnection();
                    //http://mgcrea.github.io/angular-strap/#/alerts
                    vm.alertDisplay({
                        title: "Update Data Successed.",
                        message: response.data.message,
                        status: true,
                        placement: "center",
                        duration: 15

                    });

                },
                function (error) {
                    //failure
                    console.log("Update Zabbix Error." + error.message);
                    vm.optMessage = error.data;
                    vm.alertDisplay({
                        title: "Update Data Error:",
                        message: error.data.message,
                        status: true,
                        placement: "center",
                        duration: 15
                    });
                })
                .finally(function () {
                    vm.isBusy = false;
                }
                );
        };

        vm.alertDisplay = function (msg) {
            $alert({
                title: msg.title,
                content: msg.message,
                placement: msg.placement ? msg.placement : 'bottom-right',
                container: 'body',
                //type: 'info',
                type: msg.status ? 'info' : 'danger',
                show: true,
                duration: msg.duration ? msg.duration : 5
            });
        }

        vm.addFunction = function () {
            vm.isBusy = true;
            $http.post(url, vm.newFilter)
              .then(function (response) {
                  if (response.status) {
                      var filterAdded = response.data.data;
                      vm.Filters.push(filterAdded);
                  }
                  // success
                  //_showMap(vm.stops);
                  vm.newFilter = {};
              }, function (err) {
                  // failure
                  vm.errorMessage = "Failed to add new Filter " + err.message;
              })
              .finally(function () {
                  vm.isBusy = false;
              });
        };

        vm.sortOptions = {
            //restrict move across columns. move only within column.
            /*accept: function (sourceItemHandleScope, destSortableScope) {
             return sourceItemHandleScope.itemScope.sortableScope.$id === destSortableScope.$id;
             },*/
            itemMoved: function (event) {
                event.source.itemScope.modelValue.status = event.dest.sortableScope.$parent.column.name;
            },
            orderChanged: function (event) {
            },
            containment: '#filter'
        };

        vm.addStateFilter = function (newFilter) {
            var modalInstance = $uibModal.open({
                templateUrl: '/views/webappConfig/partials/zabbixFilterForm.html',
                controller: 'zabbixNewFilterController',
                controllerAs: 'vm',
                backdrop: 'static',
                resolve: {
                    newFilter: function () {
                        return newFilter;
                    }
                }
            });
            modalInstance.result.then(function (newFilter) {
                if (newFilter) {
                    BoardManipulator.addCardToColumn(board, cardDetails.column, cardDetails.title, cardDetails.details);
                }
            });
        }
    }
})();
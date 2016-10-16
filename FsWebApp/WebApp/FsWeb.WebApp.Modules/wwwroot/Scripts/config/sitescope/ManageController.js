(function () {
    "use strict";
    angular
        .module('app-webAppConfig')
        .controller("sitescopeManageController", sitescopeManageController);

    function sitescopeManageController($routeParams, $filter, $http, $scope, $q) {
        var vm = this;

        vm.id = $routeParams.id;
        vm.sitescopeConnector = {};
        vm.sitescopeFilters = [];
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

        var urlBase = "/api/config/sitescope/" + vm.id;
        var urlFilter = urlBase + "/filters";
        vm.getConfig = $http.get(urlBase, { cache: false });
        vm.getFilter = $http.get(urlBase + "/filters", { cache: false });
        $q.all([vm.getConfig
            //, vm.getFilter
        ])
            .then(function (responses) {
                //config
                angular.copy(responses[0].data, vm.sitescopeConnector);
                //vm.CheckConnection();
                vm.SummaryData();
                //filter
                if (responses[1]) {
                    angular.forEach(responses[1].data, function (value, key) {
                        value.filter = JSON.parse(value.filter);
                        vm.itescopeFilters.push(value);
                    });
                }
            }, function (errors) {
                //config

                vm.errorMessage = "Get Config Message: " + errors[0];
                //connection state

                //filter
                if (error[1]) {
                    vm.errorMessage += "\nFailed to load Sitescope Filter" + errors[1].message;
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
            vm.sitescopeConnector.numberOfPerformance = parseFloat(vm.sitescopeConnector.numberOfPerformance);
            vm.sitescopeConnector.numberOfStatus = parseFloat(vm.sitescopeConnector.numberOfStatus);
            vm.totalNumberData = vm.sitescopeConnector.numberOfPerformance + vm.sitescopeConnector.numberOfStatus;
            console.log("Total: " + vm.totalNumberData)
            vm.statusPercent = $filter('number')((100 * vm.sitescopeConnector.numberOfStatus / vm.totalNumberData), 0);
            console.log("Status: " + vm.statusPercent)
            vm.perfPercent = $filter('number')((100 * vm.sitescopeConnector.numberOfPerformance / vm.totalNumberData), 0);
        }

        var url = "/api/config/sitescope";
        vm.updateSitescope = function () {
            vm.isBusy = true;
            vm.errorMessage = "";
            vm.optMessage = {}; //reset;
            console.log("Update Sitescope.");

            vm.sitescopeConnector.numberOfRetry = 0;
            $http.post(url, vm.sitescopeConnector)
                .then(function (response) {
                    //success
                    vm.message = response.data.message;
                    console.log("Update Sitescope." + response.data.message);
                    vm.sitescopeConnector = response.data.data;
                    vm.optMessage = response.data;
                    vm.SummaryData();
                    //vm.CheckConnection();
                    //http://mgcrea.github.io/angular-strap/#/alerts
                },
                function (error) {
                    //failure
                    console.log("Update Scom Error." + error.message);
                    vm.optMessage = error.data;
                })
                .finally(function () {
                    vm.isBusy = false;
                }
                );
        };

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
                templateUrl: '/views/webappConfig/partials/sitescopeFilterForm.html',
                controller: 'scomNewFilterController',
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
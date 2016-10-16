/// <reference path="../../Views/webappConfig/partials/nagiosFilterForm.html" />
// nagiosManageController.js

(function () {
    "use strict";
    angular
        .module('app-webAppConfig')
        .controller("nagiosManageController", nagiosManageController);

    function nagiosManageController($routeParams,$filter, $http, $scope, $uibModal, $q) {

        var vm = this;

        vm.id = $routeParams.id;
        vm.NagiosConnector = {};
        vm.nagiosFilters = [];
        vm.errorMessage = "";
        vm.isBusy = true;
        vm.optMessage = {};

        //http://ngmodules.org/modules/ng-knob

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

        var urlBase = "/api/config/nagios/" + vm.id;
        var urlFilter = "/api/config/nagios/" + vm.id + "/filters";
        vm.getConfig = $http.get(urlBase, {cache: false});
        vm.getFilter = $http.get(urlBase +"/filters", {cache: false});
        $q.all([vm.getConfig,vm.getFilter])
            .then( function(responses){
                //config
                angular.copy(responses[0].data, vm.NagiosConnector);
                vm.CheckConnection();
                vm.SummaryData();
                       
                //filter
                       angular.forEach(responses[1].data, function (value, key) {
                             value.filter = JSON.parse(value.filter);
                             vm.nagiosFilters.push(value);
                         });

            }, function(errors){
                //config
                
                vm.errorMessage = "Get Config Message: " + errors[0];
                //connection state
               
                //filter
                vm.errorMessage += "\nFailed to load Nagios Filter" + errors[1].message;
                
            }
            
            )
            .finally(function(){
                vm.isBusy = false;
            });

        vm.GetConfig = function () {
            vm.isBusy = true;
            $http.get(urlBase , { cache: false })
                    .then(function (response) {
                        //Success
                        if (response.data) {
                            angular.copy(response.data, vm.NagiosConnector);
                            vm.SummaryData();
                        }
                       
                    }, function (error) {
                        //Failure
                        vm.errorMessage = "Failed to Get Configuration." + error;
                    }
                        ).finally(function () {
                            vm.isBusy = false;
                        });
        }

        
        vm.CheckConnection = function () {
            vm.isBusy = true;
            $http.get(urlBase+"/configtest", {cache: false})
                    .then(function (response) {
                        //Success
                        angular.copy(response.data, vm.connectionStatus);
                        vm.connectionStatus.checktime = new Date();
                        vm.GetConfig();
                    }, function (error) {
                        //Failure
                        vm.errorMessage = "Failed to Check Connection." + error;
                    }
                        ).finally(function () {
                            vm.isBusy = false;
                        });
        }
       vm.SummaryData = function () {
           vm.NagiosConnector.numberOfPerformance = parseFloat(vm.NagiosConnector.numberOfPerformance);
           vm.NagiosConnector.numberOfStatus = parseFloat(vm.NagiosConnector.numberOfStatus);
           vm.totalNumberData = vm.NagiosConnector.numberOfPerformance + vm.NagiosConnector.numberOfStatus;
           console.log("Total: " + vm.totalNumberData)
           vm.statusPercent = $filter('number')(100 * vm.NagiosConnector.numberOfStatus / vm.totalNumberData, 0);
           console.log("Status: " + vm.statusPercent)
           vm.perfPercent = $filter('number')(100 * vm.NagiosConnector.numberOfPerformance / vm.totalNumberData, 0);
       }

       var url = "/api/config/nagios";
       vm.updateNagios = function () {
           vm.isBusy = true;
           vm.errorMessage = "";
           vm.optMessage = {}; //reset;
           console.log("Update Nagios.");
           vm.NagiosConnector.numberOfRetry = 0;
           $http.post(url, vm.NagiosConnector)
               .then(function (response) {
                   //success
                   vm.message = response.data.message;
                   console.log("Update Nagios." + response.data.message );
                   vm.NagiosConnector = response.data.data;
                   vm.optMessage = response.data;
                   vm.SummaryData();
                   
                   vm.CheckConnection();
               },
               function (error) {
                   //failure
                   //console.log("Update Nagios Error." + error.message);
                   vm.optMessage = error.data;
                   //vm.errorMessage = "Failed to Add new Nagios Connector." + error.message;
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
                templateUrl: '/views/webappConfig/partials/nagiosFilterForm.html',
                controller: 'nagiosNewFilterController',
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
/// <reference path="../../Views/webappConfig/partials/scomFilterForm.html" />
// scomManageController.js

(function () {
    "use strict";
    angular
        .module('app-webAppConfig')
        .controller("scomManageController", scomManageController);

    function scomManageController($routeParams, $http, $scope, $uibModal, $q) {

        var vm = this;

        vm.id = $routeParams.id;
        vm.ScomConnector = {};
        vm.scomFilters = [];
        vm.errorMessage = "";
        vm.isBusy = true;

        vm.newFilter = {};

        vm.connectionStatus = {};

        var urlBase = "/api/config/scom/" + vm.id;
        var urlFilter = "/api/config/scom/" + vm.id + "/filters";
        vm.getConfig = $http.get(urlBase, {cache: false});
        vm.getFilter = $http.get(urlBase +"/filters", {cache: false});
        $q.all([vm.getConfig,vm.getFilter])
            .then( function(responses){
                //config
                angular.copy(responses[0].data, vm.ScomConnector);
                //vm.CheckConnection();
                       vm.SummaryData();
                       
                //filter
                       angular.forEach(responses[1].data, function (value, key) {
                             value.filter = JSON.parse(value.filter);
                             vm.scomFilters.push(value);
                         });

            }, function(errors){
                //config
                
                vm.errorMessage = "Get Config Message: " + errors[0];
                //connection state
               
                //filter
                vm.errorMessage += "\nFailed to load Scom Filter" + errors[1].message;
                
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
                            angular.copy(response.data, vm.ScomConnector);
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
                        //vm.GetConfig();
                    }, function (error) {
                        //Failure
                        vm.errorMessage = "Failed to Check Connection." + error;
                    }
                        ).finally(function () {
                            vm.isBusy = false;
                        });
        }
       vm.SummaryData = function () {
           vm.ScomConnector.numberOfPerformance = parseFloat(vm.ScomConnector.numberOfPerformance);
           vm.ScomConnector.numberOfStatus = parseFloat(vm.ScomConnector.numberOfStatus);
           vm.totalNumberData = vm.ScomConnector.numberOfPerformance + vm.ScomConnector.numberOfStatus;
           console.log("Total: " + vm.totalNumberData)
           vm.statusPercent = 100 * vm.ScomConnector.numberOfStatus / vm.totalNumberData;
           console.log("Status: " + vm.statusPercent)
            vm.perfPercent = 100 * vm.ScomConnector.numberOfPerformance / vm.totalNumberData;
       }

       var url = "/api/config/scom";
       vm.updateScom = function () {
           vm.isBusy = true;
           vm.errorMessage = "";
           console.log("Update Scom.");


           $http.post(url, vm.ScomConnector)
               .then(function (response) {
                   //success
                   vm.message = response.data.message;
                   console.log("Update Scom." + response.data.message );
                   vm.ScomConnector = response.data.data;
                   vm.SummaryData();
                   //vm.CheckConnection();
               },
               function (error) {
                   //failure
                   console.log("Update Scom Error." + error.message);
                   vm.errorMessage = "Failed to Add new Scom Connector." + error.message;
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
                templateUrl: '/views/webappConfig/partials/scomFilterForm.html',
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
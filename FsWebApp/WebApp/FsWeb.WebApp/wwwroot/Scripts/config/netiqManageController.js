/// <reference path="../../Views/webappConfig/partials/netiqFilterForm.html" />
// netiqManageController.js

(function () {
    "use strict";
    angular
        .module('app-webAppConfig')
        .controller("netiqManageController", netiqManageController);

    function netiqManageController($routeParams, $filter, $alert, $http, $scope, $q) {

        var vm = this;
        
        vm.id = $routeParams.id;
        vm.netiqConnector = {};
        vm.netiqFilters = [];
        vm.errorMessage = "";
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

        vm.isBusy = true;

        vm.newFilter = {};

        vm.connectionStatus = {};

        var urlBase = "/api/config/netiq/" + vm.id;
        //var urlFilter = "/api/config/netiq/" + vm.id + "/filters";
        vm.getConfig = $http.get(urlBase, {cache: false});
        //vm.getFilter = $http.get(urlBase +"/filters", {cache: false});
        $q.all([vm.getConfig
            //, vm.getFilter
            ])
            .then( function(responses){
                //config
                angular.copy(responses[0].data, vm.netiqConnector);
                //vm.CheckConnection();
                vm.SummaryData();
                vm.alertDisplay({
                    title: "Get Data Successed.",
                    message: "",
                    status: true
                });
                ////filter
                //if (responses[1]) {
                //    angular.forEach(responses[1].data, function (value, key) {
                //        value.filter = JSON.parse(value.filter);
                //        vm.netiqFilters.push(value);
                //    });
                //}
                       

            }, function(errors){
                //config
                
                vm.errorMessage = "Get Config Message: " + errors[0];
                vm.alertDisplay({
                    title: "Get Config Message Error",
                    message: errors[0].message,
                    status: true
                });

                //connection state
               
                //filter
                if (error[1]) {
                    vm.errorMessage += "\nFailed to load Netiq Filter" + errors[1].message;

                }
                vm.alertDisplay({
                    title: "Get Config Error:",
                    message: errors[0],
                    status: false,

                });

                
            }
            
            )
            .finally(function(){
                vm.isBusy = false;
            });

        //vm.GetConfig = function () {
        //    vm.isBusy = true;
        //    $http.get(urlBase , { cache: false })
        //            .then(function (response) {
        //                //Success
        //                if (response.data) {
        //                    angular.copy(response.data, vm.netiqConnector);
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
           vm.netiqConnector.numberOfPerformance = parseFloat(vm.netiqConnector.numberOfPerformance);
           vm.netiqConnector.numberOfStatus = parseFloat(vm.netiqConnector.numberOfStatus);
           vm.totalNumberData = vm.netiqConnector.numberOfPerformance + vm.netiqConnector.numberOfStatus;
           try{
               console.log("Total: " + vm.totalNumberData)
               vm.statusPercent = $filter('number')((100 * vm.netiqConnector.numberOfStatus / vm.totalNumberData), 0);
               console.log("Status: " + vm.statusPercent)
               vm.perfPercent = $filter('number')((100 * vm.netiqConnector.numberOfPerformance / vm.totalNumberData), 0);
           }
           catch (err) {
               console.log(err);
           }
       }

       var url = "/api/config/netiq";
       vm.updateNetiq = function () {
           vm.isBusy = true;
           vm.errorMessage = "";
           vm.optMessage = {}; //reset;
           //reset 
           vm.netiqConnector.numberOfRetry = 0;

           $http.post(url, vm.netiqConnector)
               .then(function (response) {
                   //success
                   vm.message = response.data.message;
                   console.log("Update Netiq." + response.data.message );
                   vm.netiqConnector = response.data.data;
                   vm.optMessage = response.data;
                   vm.SummaryData();
                   vm.alertDisplay({
                       title: "Update Data Successed.",
                       message: response.data.message,
                       status: true,
                       placement: "center",
                       duration: 15

                   });

                   //vm.CheckConnection();
                   //http://mgcrea.github.io/angular-strap/#/alerts
               },
               function (error) {
                   //failure
                   console.log("Update Netiq Error." + error.data.message);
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
                templateUrl: '/views/webappConfig/partials/netiqFilterForm.html',
                controller: 'netiqNewFilterController',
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
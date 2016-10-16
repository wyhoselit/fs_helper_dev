(function () {
    'use strict';

    angular
        .module('app-webAppConfig')
        .controller('nagiosNewFilterController', AddNewNagiosFilterController);
    
    function AddNewNagiosFilterController($scope, $uibModalInstance, $http, newFilter) {
        var vm = this;
        vm.newFilter = newFilter;

        vm.errorMessage = "";
        vm.isBusy = true;

        vm.title = 'Add New Nagios Filter';

        //function initScope(scope) {
        //    scope.columnName = column.name;
        //    scope.column = column;
        //    scope.title = '';
        //    scope.details = '';
        //}

        
        //https://github.com/ghiden/angucomplete-alt

        vm.addNagiosFilter = function () {
            if (!$scope.addNagiosFilterForm.$valid) {
                return false;
            }
            console.log(vm.newFilter.filter);

            vm.isBusy = true;
            $http.post(url, vm.newFilter)
              .then(function (response) {
                  if (response.status) {
                      var filterAdded = response.data.data;

                      $uibModalInstance.close(filterAdded);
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

        vm.close = function () {
            $uibModalInstance.close();
        };

        //initScope($scope);
    }
})();

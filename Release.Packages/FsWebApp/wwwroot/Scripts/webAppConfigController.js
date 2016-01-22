//webAppConfigController.js

(function () {
    
    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app-webAppConfig")
        .controller("webAppConfigController", webAppConfigController);
    angular.module("app-webAppConfig")
        .controller("nagiosConfigController", nagiosConfigController);

    function nagiosConfigController($http) {
        var vm = this;
        vm.NagiosConfigs = [];
        vm.isBusy = true;

        vm.errorMessage = "";
        $http.get("/api/config/nagios")
        .then(function (response) {
            //Success
            angular.copy(response.data, vm.NagiosConfigs);
        }, function (error) {
            //Failure
            vm.errorMessage = "Failed to Load Data." + error;
        }
            ).finally(function () {
                //vm.isBusy = false;
            });
        //add Nagios
        vm.newNagios = {};

        //
        //
        //Password
        //CacheDatabaseMinute
        //CacheFolder
        vm.addNagios = function () {
            vm.isBusy = true;
            vm.errorMessage = "";
            $http.post("/api/config/nagios", vm.newNagios)
                .then(function (response) {
                    //success
                    vm.message = response.data.message;

                    vm.NagiosConfigs.push(response.data.data);
                    vm.newNagios = {}
                },
                function (error) {
                    //failure
                    vm.errorMessage = "Failed to Add Nagios Configuration. " + error;
                })
                .finally(function () {
                    vm.isBusy = false;
                }
                );
        };

    };

    function webAppConfigController($http) {
        var vm = this; //viewmodel

        vm.webAppConfig = {};
        vm.NagiosConfigs = [];
        vm.isBusy = true;
        vm.webAppConfigMessage = "";

        vm.errorMessage = "";
        //get,post,delete...
        $http.get("/api/config")
            .then(function (response){
                //Success

                angular.copy(response.data, vm.webAppConfig);
            }, function (error) {
                //Failure
                vm.errorMessage = "Failed to Load Data." + error;
            }
            ).finally(function () {
                //vm.isBusy = false;
            });


        //vm.ResetMessageTimer = function (delay) {
        //    window.setTimeout(function () {
        //        vm.webAppConfigMessage = ""
        //    },
        //        delay);
        //};
        vm.modifyConfig = function () {
            vm.isBusy = true;
            vm.errorMessage = ""; //reset errorMessage.
            vm.webAppConfigMessage = "";
            $http.put("/api/config", vm.webAppConfig)
                .then(function (response) {
                    //success
                    vm.webAppConfigMessage = response.data.message;

                    if (response.data.status) {
                        angular.copy(response.data.data, vm.webAppConfig);
                    }
                    
                    //vm.ResetMessageTimer(3000);
                },
                function (error) {
                    //failure
                    vm.errorMessage = "Failed to modify Configuration. ";
                    vm.errorMessage += error.data.message;
                    vm.errorMessage += error.data.exception;
                })
                .finally(function () {
                    vm.isBusy = false;
                }
                );
        };
    }


})();


(function () {
    
    angular.module('app-webAppConfig')
        .controller('ModalDemoCtrl', function ($scope, $uibModal, $log) {

        $scope.items = ['item1', 'item2', 'item3'];

        $scope.animationsEnabled = true;

        $scope.open = function (size) {

            var modalInstance = $uibModal.open({
                animation: $scope.animationsEnabled,
                templateUrl: 'myModalContent.html',
                controller: 'ModalInstanceCtrl',
                size: size,
                resolve: {
                    items: function () {
                        return $scope.items;
                    }
                }
            });

            modalInstance.result.then(function (selectedItem) {
                $scope.selected = selectedItem;
            }, function () {
                $log.info('Modal dismissed at: ' + new Date());
            });
        };

        $scope.toggleAnimation = function () {
            $scope.animationsEnabled = !$scope.animationsEnabled;
        };

    });

    // Please note that $modalInstance represents a modal window (instance) dependency.
    // It is not the same as the $uibModal service used above.

    angular.module('app-webAppConfig')
        .controller('ModalInstanceCtrl', function ($scope, $uibModalInstance, items) {

        $scope.items = items;
        $scope.selected = {
            item: $scope.items[0]
        };

        $scope.ok = function () {
            $uibModalInstance.close($scope.selected.item);
        };

        $scope.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        };
    });

})();
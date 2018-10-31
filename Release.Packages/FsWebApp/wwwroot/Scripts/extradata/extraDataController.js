(function () {
    'use strict';

    angular
        .module('app_extradata')
        .controller('extraDataController', extraDataController);


    function extraDataController($scope, $http, $modal, $alert, $timeout) {
        /* jshint validthis:true */
        var vm = this;
        vm.title = 'Extra Data Configuration';
        $scope.ApiSettings = [];
        var apiUrl = "/admin/extraData/connectorSettings";
        var saveUrl = "/admin/extraData/connectorSave";
        vm.errorState = {};
        vm.errorMessage = "";

        vm.ReloadDcmsSetting = function() {
            $http.get(apiUrl)
        .then(function (response) {
            //Success
            vm.alertDisplay({
                title: "Get Successed",
                message: "number of data #" + response.data.length,
                status: true
            });
            angular.copy(response.data, $scope.ApiSettings);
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
            });
            $timeout(function () {
                vm.ReloadDcmsSetting();
            }, 60000);
        }
        vm.ReloadDcmsSetting();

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
        
        $scope.saveExtraData = function (data, id) {
            
            //$scope.user not updated yet
            angular.extend(data, { id: id });
            vm.Saved = $http.post(saveUrl, data)
                                    .then(function (response) {
                                        //Success
                                        vm.alertDisplay({
                                            title: "Data Save",
                                            message: "Saved id: " + response.data.data.id,
                                            status: true
                                        });
                                        vm.errorState = {}
                                    }, function (error) {
                                        //Failure
                                        vm.alertDisplay(
                                            {
                                                title: "Save Data Error: ",
                                                message: error.data.message,
                                                status: false
                                            }
                                            );
                                        vm.errorState = error;
                                        vm.errorMessage = "Failed to Save Data." + error;
                                    }
                                    );

            return vm.Saved;
        };

        // remove user
        $scope.removeExtraData = function (item) {

            vm.errorState = {}
            //$scope.confirmed = 'You confirmed "Yes."';
            if(item.id) {
                $http.delete(saveUrl + "/" + item.id, JSON.stringify(item))
                    .then(function (response) {
                        //Success
                        var index = $scope.ApiSettings.indexOf(item);
                        $scope.ApiSettings.splice(index, 1);
                        vm.alertDisplay({
                            title: "Deleted",
                            message: "Deleted id: " + response.data.data.id,
                            status: true
                        });

                    }, function (error) {
                        //Failure
                        vm.errorState = error;
                        vm.alertDisplay(
                                            {
                                                title: "Failed to detle: ",
                                                message: error.data.message,
                                                status: false
                                            }
                                            );
                        vm.errorMessage = "Failed to Save Data." + error;

                    }
                    ).finally(function () {
                    });
            }
            else {
                $scope.ApiSettings.splice(index, 1);
            }

        };

        // add user
        $scope.addExtraData = function () {
            
            $scope.inserted = {
                config: '',
                active: true,
                cacheDataMinute: 30
            };
            $scope.ApiSettings.push($scope.inserted);
        };


    }
})();

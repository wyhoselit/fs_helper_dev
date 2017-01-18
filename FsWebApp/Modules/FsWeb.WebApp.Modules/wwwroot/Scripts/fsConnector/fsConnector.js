(function () {
    'use strict';

    angular
        .module('app.fsConnector')
        .controller('fsConnector', fsConnector);

    fsConnector.$inject = ['$location', '$http', '$timeout', '$scope','$alert'];

    function fsConnector($scope, $http, $timeout, $alert) {
        /* jshint validthis:true */
        var vm = this;
        
        vm.title = 'Foreshow Dashboard Configuration';
        vm.fsConnector = {};
        vm.fsCacheInfo = {};
        vm.optMessage = {};

        //http://vitalets.github.io/angular-xeditable/#editable-row
        //angular - xeditable
        var baseurl = "/api/fsconnector";
        vm.ReloadFsConnector = function () {
            $http.get(baseurl)
            .then(function (response) {
                //Success
                angular.copy(response.data, vm.fsConnector);

            }, function (error) {
                //Failure
                vm.errorMessage = "Failed to Load Data." + error;
                vm.alertDisplay({
                    title: "Get Data Error",
                    message: error.name + ": \"" + error.message + "\" occurred when get data.",
                    status: false
                });

            }
            ).finally(function () {
                $timeout(function () {
                    vm.ReloadFsConnector();
                }, 30000);
            });

        }

        vm.ReloadFsConnector();
            

        //reloadTimeout = $timeout(function () {
        //    vm.tableParams.reload();
        //}, 180000);
        vm.updateConfig = function () {
            //$http.post()
            vm.optMessage = {}; //reset;
            console.log("update Config.");

            $scope.myPromise = $http.post(baseurl, vm.fsdbConfig)
                                                            .then(function (response) {
                                                                //success
                                                                vm.optMessage = response.data;

                                                                vm.fsdbConfig = response.data.data;
                                                                vm.fsdbConfig.repocacheminute = parseInt(vm.fsdbConfig.repocacheminute, 10);
                                                                vm.fsdbConfig.autoupdateratesec = parseInt(vm.fsdbConfig.autoupdateratesec, 10);
                                                            },
                                                            function (error) {
                                                                vm.optMessage = error.data;
                                                            }
                                                            );

        }


        vm.alertDisplay = function (msg) {
            $alert({
                title: msg.title,
                content: msg.message,
                placement: "bottom-right ",
                container: "body",
                //type: 'info',
                type: msg.status ? "info" : "danger",
                templateUrl: "/views/templates/alert.tpl.html",
                show: true,
                duration: 5
            });
        };
        

        vm.cacheInfo = [];
        vm.cacheTotal = 0;
        var cacheInfoUrl = "/api/fsconnector/cachestatus";
        var cleanCacheUrl = "/api/fsconnector/cleancache";


        vm.ReloadCache = function () {


            $http.get(cacheInfoUrl)
            .then(function (response) {
                //Success
                angular.copy(response.data, vm.cacheInfo);
                vm.cacheTotal = vm.cacheInfo.length;

            }, function (error) {
                //Failure
                vm.alertDisplay(
                    {
                        title: "Get " + cacheInfoUrl + " Error: ",
                        message: error.data.message,
                        status: false
                    }
                );

                console.log("Failed to Load Data." + error);
            }
            ).finally(function () {

            });

            $timeout(function () {
                vm.ReloadCache();
            }, 60000);

        }
        vm.ReloadCache();

        vm.cleanCache = function () {
            $http.get(cleanCacheUrl)
            .then(function (response) {
                //Success
                angular.copy(response.data, vm.cacheInfo);
                vm.cacheTotal = vm.cacheInfo.length;

            }, function (error) {
                //Failure
                vm.alertDisplay(
                    {
                        title: "Get " + cleanCacheUrl + " Error: ",
                        message: error.data.message,
                        status: false
                    }
                );

                console.log("Failed to Load Data." + error);
            }
            ).finally(function () {

            });
        }
    }
})();

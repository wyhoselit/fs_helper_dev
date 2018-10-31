(function() {
    "use strict";

    angular
        .module("app_extradata")
        .controller("extraDataRepoConfig", extraDataRepoConfig);

    extraDataRepoConfig.$inject = ["$location", "$scope", "$http", "$alert", "$timeout"];

    function extraDataRepoConfig($location, $scope, $http, $alert, $timeout) {
        /* jshint validthis:true */
        var vm = this;
        vm.title = "Extra Data Repository Config";
        vm.repoConfig = {};
        var repoConfigUrl = "/admin/extraData/repoConfig";
        vm.cacheInfo = [];
        vm.cacheTotal = 0;
        var cacheInfoUrl = "/admin/extraData/cachestatus";
        var cleanCacheUrl = "/admin/extraData/cleancache";

        vm.alertDisplay = function(msg) {
            $alert({
                title: msg.title,
                content: msg.message,
                placement: "bottom-right",
                container: "body",
                //type: 'info',
                type: msg.status ? "info" : "danger",
                show: true,
                duration: 5
            });
        };
        $http.get(repoConfigUrl)
            .then(function(response) {
                    //Success
                    angular.copy(response.data, vm.repoConfig);
                    vm.repoConfig.cacheMinute = parseInt(vm.repoConfig.cacheMinute, 10);
                }, function(error) {
                    //Failure
                    vm.alertDisplay(
                        {
                            title: "Get " + repoConfigUrl + " Error: ",
                            message: error.data.message,
                            status: false
                        }
                    );

                    console.log("Failed to Load Data." + error);
                }
            ).finally(function() {

            });

        vm.ReloadCache = function() {


            $http.get(cacheInfoUrl)
                .then(function(response) {
                        //Success
                        angular.copy(response.data, vm.cacheInfo);
                        vm.cacheTotal = vm.cacheInfo.length;

                    }, function(error) {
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
                ).finally(function() {

                });

            $timeout(function() {
                vm.ReloadCache();
            }, 60000);

        };
        vm.ReloadCache();

        vm.cleanCache = function() {
            $http.get(cleanCacheUrl)
                .then(function(response) {
                        //Success
                        angular.copy(response.data, vm.cacheInfo);
                        vm.cacheTotal = vm.cacheInfo.length;

                    }, function(error) {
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
                ).finally(function() {

                });
        };
        vm.updateConfig = function() {
            //$http.post()
            vm.optMessage = {}; //reset;
            console.log("update Config.");

            $scope.myPromise = $http.post(repoConfigUrl, vm.repoConfig)
                .then(function(response) {
                        //success
                        vm.optMessage = response.data;


                        angular.copy(response.data.data, vm.repoConfig);
                        vm.alertDisplay({
                            title: "Update Successed",
                            message: "update Succeed.",
                            status: true
                        });

                        vm.repoConfig.cacheMinute = parseInt(vm.repoConfig.cacheMinute, 10);

                        vm.errorState = {};
                        vm.optMessage = {};
                    },
                    function(error) {
                        vm.alertDisplay(
                            {
                                title: "Get Data Error: ",
                                message: error.data.message,
                                status: false
                            }
                        );

                        vm.optMessage = error.data;
                    }
                );

        };
    }
})();
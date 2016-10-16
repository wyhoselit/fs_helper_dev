(function () {
    'use strict';

    angular
        .module('app_twm')
        .controller('twmRepoConfig', twmRepoConfig);

    twmRepoConfig.$inject = ['$location', '$scope', '$http',  '$alert'];

    function twmRepoConfig($location, $scope, $http, $alert) {
        /* jshint validthis:true */
        var vm = this;
        vm.title = 'TWM Repository Config';
        vm.repoConfig = {};
        var repoConfigUrl = "/twm/repoConfig";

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

        $scope.myPromise = $http.get(repoConfigUrl)
                            .then(function (response) {
                                //Success
                                angular.copy(response.data, vm.repoConfig);
                                vm.repoConfig.cacheminute = parseInt(vm.repoConfig.cacheminute, 10);
                            }, function (error) {
                                //Failure
                                vm.alertDisplay(
                                    {
                                        title: "Get Data Error: ",
                                        message: error.data.message,
                                        status: false
                                    }
                                    );

                                vm.errorMessage = "Failed to Load Data." + error;
                            }
                            ).finally(function () {
                            });

        vm.updateConfig = function () {
            //$http.post()
            vm.optMessage = {}; //reset;
            console.log("update Config.");

            $scope.myPromise = $http.post(repoConfigUrl, vm.repoConfig)
                                                            .then(function (response) {
                                                                //success
                                                                vm.optMessage = response.data;
                                                                

                                                                angular.copy(response.data.data, vm.repoConfig);
                                                                vm.alertDisplay({
                                                                    title: "Update Successed",
                                                                    message: "update Succeed." ,
                                                                    status: true
                                                                });

                                                                vm.repoConfig.cacheminute = parseInt(vm.repoConfig.cacheminute, 10);

                                                                vm.errorState = {}
                                                                vm.optMessage = {}
                                                            },
                                                            function (error) {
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

        }


    }
})();

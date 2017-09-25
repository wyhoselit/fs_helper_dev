(function () {
    'use strict';

    angular
        .module('app')
        .controller('fsdbController', fsdbController);

    //fsdbController.$inject = ['$location']; 

    //function fsdbController($location,$http) {
    function fsdbController($scope, $http) {
        /* jshint validthis:true */
        var vm = this;
        
        vm.title = 'Foreshow Dashboard Configuration';
        vm.fsdbConfig = {};
        vm.optMessage = {};

        //http://vitalets.github.io/angular-xeditable/#editable-row
        //angular - xeditable
        var baseurl = "/api/fsdashboard";
        $scope.myPromise = $http.get(baseurl)
            .then(function (response) {
            //Success
                angular.copy(response.data, vm.fsdbConfig);
                vm.fsdbConfig.repocacheminute = parseInt(vm.fsdbConfig.repocacheminute, 10);

                vm.fsdbConfig.autoupdatecache = (vm.fsdbConfig.autoupdatecache == "True") ? true : false;
                vm.fsdbConfig.usesqlitecache = (vm.fsdbConfig.usesqlitecache == "True") ? true : false;
                vm.fsdbConfig.autoupdateratesec = parseInt(vm.fsdbConfig.autoupdateratesec, 10);
        }, function (error) {
            //Failure
            vm.errorMessage = "Failed to Load Data." + error;
        }
            ).finally(function () {
            });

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

                                                                vm.fsdbConfig.autoupdatecache = (vm.fsdbConfig.autoupdatecache == "True") ? true : false;
                                                                vm.fsdbConfig.usesqlitecache = (vm.fsdbConfig.usesqlitecache == "True") ? true : false;
                                                            },
                                                            function (error) {
                                                                vm.optMessage = error.data;
                                                            }
                                                            );

        }
    }
})();

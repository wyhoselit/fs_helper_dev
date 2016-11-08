(function () {
    'use strict';

    angular
        .module('app.fsweb')
        .controller('fswebmenu', fswebmenu);

    fswebmenu.$inject = ['$location', '$http', '$timeout', '$scope','$alert'];

    function fswebmenu($scope, $http, $timeout,$alert) {
        /* jshint validthis:true */
        var vm = this;

        vm.fsMenu= []
        var baseUrl = "/api/config/sidemenus";
        $http.get(baseUrl)
            .then(function (response) {
                //Success
                angular.copy(response.data,vm.fsMenu);
                //console.log($scope.fsMenu);
            }, function (error) {
                //Failure
                vm.errorMessage = "Failed to Load Data." + error;
                vm.alertDisplay({
                    title: "Get Data Error",
                    message: error.name + ": \"" + error.message + "\" occurred when get data.",
                    status: false
                });

            });

        //vm.fsConnector = {};
        //vm.fsCacheInfo = {};
        //vm.optMessage = {};

        ////http://vitalets.github.io/angular-xeditable/#editable-row
        ////angular - xeditable
        //var baseurl = "/api/fsconnector";
        //vm.ReloadFsConnector = function () {
        //    $http.get(baseurl)
        //    .then(function (response) {
        //        //Success
        //        angular.copy(response.data, vm.fsConnector);

        //    }, function (error) {
        //        //Failure
        //        vm.errorMessage = "Failed to Load Data." + error;
        //        vm.alertDisplay({
        //            title: "Get Data Error",
        //            message: error.name + ": \"" + error.message + "\" occurred when get data.",
        //            status: false
        //        });

        //    }
        //    ).finally(function () {
        //        $timeout(function () {
        //            vm.ReloadFsConnector();
        //        }, 30000)
        //    });

        //}

        //vm.ReloadFsConnector();
            

        ////reloadTimeout = $timeout(function () {
        ////    vm.tableParams.reload();
        ////}, 180000);
        //vm.updateConfig = function () {
        //    //$http.post()
        //    vm.optMessage = {}; //reset;
        //    console.log("update Config.");

        //    $scope.myPromise = $http.post(baseurl, vm.fsdbConfig)
        //                                                    .then(function (response) {
        //                                                        //success
        //                                                        vm.optMessage = response.data;

        //                                                        vm.fsdbConfig = response.data.data;
        //                                                        vm.fsdbConfig.repocacheminute = parseInt(vm.fsdbConfig.repocacheminute, 10);
        //                                                        vm.fsdbConfig.autoupdateratesec = parseInt(vm.fsdbConfig.autoupdateratesec, 10);
        //                                                    },
        //                                                    function (error) {
        //                                                        vm.optMessage = error.data;
        //                                                    }
        //                                                    );

        //}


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
        

    }
})();

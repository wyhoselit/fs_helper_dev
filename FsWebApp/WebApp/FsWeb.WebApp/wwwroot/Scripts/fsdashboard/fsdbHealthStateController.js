(function () {
    'use strict';

    angular
        .module('app-fsDashboard')
        .controller('fsdbHealthStateController', fsdbHealthStateController);

    fsdbHealthStateController.$inject = ['$http', "NgTableParams", "apiService"];

    //function fsdbController($location,$http) {
    function fsdbHealthStateController($http, NgTableParams, apiService) {
        /* jshint validthis:true */
        var vm = this;
        
        vm.title = 'Foreshow Dashboard Configuration';
        vm.fsdbConfig = {};
        vm.optMessage = {};

        vm.tableParams = new NgTableParams({}, {
            getData: function (params) {
                return apiService.query({
                    page: params.page(),
                    pageSize: params.count(),

                    module: 'healthstate',
                }, function (data, headersGetter) {
                    //var headers = headersGetter(),
                    //  pages = headers['link'].split(', '),
                    //  totalPages = 1;

                    //// get total pages count
                    //angular.forEach(pages, function (page) {
                    //    var parts = page.split(' rel=');
                    //    if (parts[1] == '"last"') {
                    //        totalPages = parseInt(parts[0].match(/page=(\d+)/)[1], 10);
                    //    }
                    //    if (totalPages == 1 && parts[1] == '"prev"') { // if last page
                    //        totalPages = parseInt(parts[0].match(/page=(\d+)/)[1], 10) + 1;
                    //    }
                    //});
                    //params.total(totalPages * params.count());
                    return data;
                }).$promise;
            }
        });

    }//fsdb Controller
})();


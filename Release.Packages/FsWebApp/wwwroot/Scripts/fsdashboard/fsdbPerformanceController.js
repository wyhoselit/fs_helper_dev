(function () {
    'use strict';

    angular
        .module('app-fsDashboard')
        .controller('fsdbPerformanceController', fsdbPerformanceController);

    fsdbPerformanceController.$inject = ['$http', "NgTableParams", "apiService"];

    //function fsdbController($location,$http) {
    function fsdbPerformanceController($http, NgTableParams, apiService) {
        /* jshint validthis:true */
        var vm = this;

        vm.title = 'Foreshow Dashboard Performance Data';

        vm.optMessage = {};

        vm.Filter = {};
        vm.ApiConfig = {};

        //http://vitalets.github.io/angular-xeditable/#editable-row
        //angular - xeditable

        vm.tableParams = new NgTableParams({
            page: 1, count: 10
        }, {
            getData: ApiData
        });


        function ApiData(params) {
            console.log("call ApiData");
            return apiService.query({
                page: params.page(),
                pagesize: params.count(),
                module: 'performance',
                //username: 'esvit',
                //repo: 'ng-table'
                filter: vm.Filter,
                group: vm.Filter.group,
                host: vm.Filter.host,
                displayName: vm.Filter.displayName,
                monitorName: vm.Filter.monitorName,
                unit:vm.Filter.unit,
                //config: vm.ApiConfig,
                sort: vm.ApiConfig.sort,
            }, function (data, headersGetter) {

                //console.log(headersGetter());
                var pagination =
                     JSON.parse(headersGetter()['x-pagination']);

                var total = pagination.totalCount ? pagination.totalCount : params.count();

                //console.log(pagination);
                //console.log(pagination.totalCount);

                //var headers = headersGetter(),
                //                     pagination = headers['X-Pagination'],
                //                     totalPages = 1,
                //                     total =1;
                // var total = parseInt(pagination.totalCount, 10);
                //{"currentPage":1,"pageSize":10,"totalCount":985,"totalPages":99,"previousPageLink":"","nextPageLink":"%2fapi%2fperformance%3fpage%3d2%26per_page%3d1"}
                params.total(total);
                return data;
            }).$promise;
        };//ApiData;

        vm.updateConfig = function () {
            console.log("Update Config;");
            console.log(vm.Filter);
            vm.tableParams.reload();
        };
    }; //fsdbPerformanceController
})();



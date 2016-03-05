(function () {
    'use strict';

    angular
        .module('app-fsDashboard')
        .controller('fsdbPerformanceController', fsdbPerformanceController);

    fsdbPerformanceController.$inject = ['$http','$httpParamSerializer', "NgTableParams", "apiService"];

    //function fsdbController($location,$http) {
    function fsdbPerformanceController($http, $httpParamSerializer,NgTableParams, apiService) {
        /* jshint validthis:true */
        var vm = this;

        vm.title = 'Foreshow Dashboard Performance Data';

        vm.optMessage = {};
        vm.query = "";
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
            vm.ApiConfig.page = params.page();
            vm.ApiConfig.pagesize = params.count();

            return apiService.query({
                module: 'performance',
                //username: 'esvit',
                //repo: 'ng-table'
                query: unescape($httpParamSerializer(vm.Filter)),
                config: unescape($httpParamSerializer(vm.ApiConfig)),
                //group: vm.Filter.group,
                //host: vm.Filter.host,
                //displayName: vm.Filter.displayName,
                //monitorName: vm.Filter.monitorName,
                //unit:vm.Filter.unit,
                //config: vm.ApiConfig,
                //sort: vm.ApiConfig.sort,
            }, function (data, headersGetter) {
                //console.log(this);
                //vm.query = headersGetter()['x-pagination'];
                //console.log(headersGetter());

                //console.log(headersGetter());
                var pagination =
                     JSON.parse(headersGetter()['x-pagination']);

                var total = pagination.totalCount ? pagination.totalCount : params.count();

                vm.query = unescape(pagination.currentPageLink);
                params.total(total);
                return data;
            }).$promise
            ;
        };//ApiData;

        vm.updateConfig = function (params) {
            console.log("Update Config;");
            console.log(vm.Filter);
            

            vm.tableParams.reload();
        };
    }; //fsdbPerformanceController
})();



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
                    per_page: params.count(),

                    state: 'all',
                    username: 'esvit',
                    repo: 'ng-table'
                }, function (data, headersGetter) {
                    var headers = headersGetter(),
                      pages = headers['link'].split(', '),
                      totalPages = 1;

                    // get total pages count
                    angular.forEach(pages, function (page) {
                        var parts = page.split(' rel=');
                        if (parts[1] == '"last"') {
                            totalPages = parseInt(parts[0].match(/page=(\d+)/)[1], 10);
                        }
                        if (totalPages == 1 && parts[1] == '"prev"') { // if last page
                            totalPages = parseInt(parts[0].match(/page=(\d+)/)[1], 10) + 1;
                        }
                    });
                    params.total(totalPages * params.count());
                    return data;
                }).$promise;
            }
        });

    }//fsdb Controller
})();


(function () {
    "use strict";

    angular.module("app-fsDashboard")
        .factory("apiService", ["$resource", function ($resource) {
        return $resource("https://api.github.com/repos/:username/:repo/issues", {
            state: "open"
        }, {
            query: {
                method: "GET",
                isArray: true
            }
        });
    }]);
})();


(function () {
    "use strict";

angular.module("app-fsDashboard")
    .factory("ngTableSimpleList", dataFactory);

dataFactory.$inject = [];

function dataFactory() {
    //console.log("dataFactory.");

    return [{"id":1,"name":"Nissim","age":41,"money":454},{"id":2,"name":"Mariko","age":10,"money":-100},{"id":3,"name":"Mark","age":39,"money":291},{"id":4,"name":"Allen","age":85,"money":871},{"id":5,"name":"Dustin","age":10,"money":378},{"id":6,"name":"Macon","age":9,"money":128},{"id":7,"name":"Ezra","age":78,"money":11},{"id":8,"name":"Fiona","age":87,"money":285},{"id":9,"name":"Ira","age":7,"money":816},{"id":10,"name":"Barbara","age":46,"money":44},{"id":11,"name":"Lydia","age":56,"money":494},{"id":12,"name":"Carlos","age":80,"money":193}];
}
})();

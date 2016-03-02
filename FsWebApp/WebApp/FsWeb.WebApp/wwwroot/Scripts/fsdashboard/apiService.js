(function () {
    "use strict";
    //https://docs.angularjs.org/api/ngResource/service/$resource
    angular.module("app-fsDashboard")
        .factory("apiService", ["$resource", function ($resource) {            
            return $resource("/api/:module?:query&:config", {
                //Given a template /path/:verb and 
                //parameter {verb:'greet', salutation:'Hello'} 
                //results in URL /path/greet?salutation=Hello
            }, {
                query: {
                    method: "GET",
                isArray: true
            }
        });
    }]);
})();


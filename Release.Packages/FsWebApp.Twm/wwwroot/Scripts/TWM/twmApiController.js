(function () {
    'use strict';

    angular
        .module('app_twm')
        .controller('twmApiController', twmApiController);

    twmApiController.$inject = ['$location']; 

    function twmApiController($location) {
        /* jshint validthis:true */
        var vm = this;
        vm.title = 'twmApiController';

        activate();

        function activate() { }
    }
})();

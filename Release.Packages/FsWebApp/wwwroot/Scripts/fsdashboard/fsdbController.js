(function () {
    'use strict';

    angular
        .module('app-fsDashboard')
        .controller('fsdbController', fsdbController);

    //fsdbController.$inject = ['$location']; 

    //function fsdbController($location,$http) {
    function fsdbController( $http) {
        /* jshint validthis:true */
        var vm = this;
        vm.title = 'Foreshow Dashboard Configuration';

        //http://vitalets.github.io/angular-xeditable/#editable-row
        //angular - xeditable

        activate();

        function activate() { }
    }
})();

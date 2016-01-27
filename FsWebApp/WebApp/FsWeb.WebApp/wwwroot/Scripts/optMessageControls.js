/// <reference path="../Views/partials/OperationStatusMessage.html" />
(function() {
    'use strict';

    angular
        .module('optMessageControls',[])
        .directive('optMessage', optMessage);


    
    function optMessage() {
        return {
            scope: {
                opState: "=data",
                title: "@"
            },
            restrict: 'E',
            templateUrl: "/Views/partials/OperationStatusMessage.html"
        };
        

    }

})();
(function() {
    'use strict';

    angular
        .module('app-fsDashboard')
        .directive('appBindCompiledHtml', bindCompiledHtml);

    bindCompiledHtml.$inject = [];
    
    function bindCompiledHtml() {
        // Usage:
        //     <appBindCompiledHtml></appBindCompiledHtml>
        // Creates:
        // 
        var directive = {
            restrict: "A",
            controller: bindCompiledHtmlController
        };

        return directive;

    }
    bindCompiledHtmlController.$inject = ["$scope", "$element", "$attrs", "$compile"];
    function bindCompiledHtmlController($scope, $element, $attrs, $compile){
        $scope.$watch($attrs.appBindCompiledHtml, compileHtml);
    
        function compileHtml(html){
            debugger;
            var compiledElements = $compile(html)($scope);
            $element.append(compiledElements);
        }
    }
})();
(function () {
    'use strict';

    angular.module('app_twm', [
        // Angular modules 
        'ngRoute',
        "ngResource",
        'ngSanitize',
        'ui.bootstrap',
        'ngAnimate',

        // Custom modules 

        // 3rd Party Modules
         "xeditable", // https://vitalets.github.io/angular-xeditable/
         "mgcrea.ngStrap",
         "angular-loading-bar",

    ])
    .config(['$routeProvider', function ($routeProvider) {
        $routeProvider.when("/", {
            controller: "twmRepoConfig",
            controllerAs: "vm",
            templateUrl: "/Views/Twm/repoConfig.html"
        });
        $routeProvider.otherwise(
                    {
                        redirectTo: "/"
                    }
                    );
    }])
        .config([
            "cfpLoadingBarProvider", function (cfpLoadingBarProvider) {
                cfpLoadingBarProvider.parentSelector = "#loading-bar-container";
                cfpLoadingBarProvider.spinnerTemplate = "<div class=\"overlay\"><i class=\"fa fa-refresh fa-spin\"></i></div>";
            }
        ])
     .run(function (editableOptions) {
         editableOptions.theme = "bs3"; // bootstrap3 theme. Can be also 'bs2', 'default'
     }
        )
    .directive('ngConfirmClick', [
        //http://jsfiddle.net/NfPcH/645/
                function () {
                    return {
                        link: function (scope, element, attr) {
                            var msg = attr.ngConfirmClick || "Are you sure?";
                            var clickAction = attr.confirmedClick;
                            element.bind('click', function (event) {
                                if (window.confirm(msg)) {
                                    scope.$apply(clickAction)
                                }
                            });
                        }
                    };
                }]);

    ;
})();
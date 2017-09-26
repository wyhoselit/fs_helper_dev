(function() {
    "use strict";
    angular.module("app.fsweb", [
            // Angular modules
            "ngRoute",
            "ngResource",
            "ngSanitize",
            "ui.bootstrap",
            "ngAnimate",
            // Custom modules

            // 3rd Party Modules
            "ngTable",
            "anguFixedHeaderTable", // https://github.com/cornflourblue/angu-fixed-header-table
             "xeditable", // https://vitalets.github.io/angular-xeditable/
            'dialogs.main',
            'ui.knob',
            //'cgBusy', // https://github.com/cgross/angular-busy
            "mgcrea.ngStrap",
            "angular-loading-bar",
        ])
        .config([
            "$compileProvider", function($compileProvider) {
                $compileProvider.debugInfoEnabled(true); // testing issue #144
            }
        ])
        .config([
            "cfpLoadingBarProvider", function (cfpLoadingBarProvider) {
                cfpLoadingBarProvider.includeSpinner = true;
                cfpLoadingBarProvider.includeBar = true;
                cfpLoadingBarProvider.parentSelector = "#loading-bar-container";
                cfpLoadingBarProvider.spinnerTemplate = "<div class=\"overlay\"><i class=\"fa fa-refresh fa-spin\"></i></div>";
            }
        ])
    ;
    //var appfsweb = document.getElementById('appfsweb');

    //angular.element(document).ready(function () {
    //    angular.bootstrap(appfsweb, ['app.fsweb']);
    //});

})();
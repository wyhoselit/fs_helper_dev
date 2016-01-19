//webAppConfigController.js

(function () {

    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app-webAppConfig")
        .controller("webAppConfigController", webAppConfigController);

    function webAppConfigController() {
        var viewModel = this;
        viewModel.name = "Slowhand";
    }

})();

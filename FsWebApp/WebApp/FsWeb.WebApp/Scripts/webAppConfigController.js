//webAppConfigController.js

(function () {

    "use strict";
    //Getting the existing Module. Creating the Controller
    angular.module("app-webAppConfig")
        .controller("webAppConfigController", webAppConfigController);

    function webAppConfigController() {
        var viewModel = this;

        viewModel.trips = [
		{
		    name: "Test Trip",
		    created: new Date()
		},
		{
		    name: "World Trip",
		    created: new Date()
		}
        ];
    }

})();

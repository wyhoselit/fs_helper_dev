(function () {
    'use strict';

    angular
        .module('app-fsDashboard')
        .controller('fsdbPerformanceController', fsdbPerformanceController);

    fsdbPerformanceController.$inject = ['$http','$httpParamSerializer', "NgTableParams", "apiService"];

    //function fsdbController($location,$http) {
    function fsdbPerformanceController($http, $httpParamSerializer,NgTableParams, apiService) {
        /* jshint validthis:true */
        var vm = this;

        vm.title = 'Foreshow Dashboard Performance Data';

        vm.optMessage = {};
        vm.query = "";
        vm.Filter = {};
        vm.ApiConfig = {};

        //http://vitalets.github.io/angular-xeditable/#editable-row
        //angular - xeditable
        
        
        vm.tableParams = new NgTableParams({
            page: 1, count: 10
        }, {
            getData: ApiData
        });
        
        vm.cols = [
            { field: "group", title: "Group", show: true, getValue: renderedSelect, splitBy: ";" },
            { field: "hostAlias", title: "Host Alias", show: true, getValue: DirectValue },
            { field: "host", title: "Host", show: false, getValue: DirectValue },
            { field: "server", title: "Server", show: false, getValue: DirectValue },
            { field: "hostPath", title: "Host Path", show: false, getValue: DirectValue },
            { field: "objectName", title: "Object Name", show: true, getValue: DirectValue },
            { field: "displayName", title: "Display Name", show: true, getValue: DirectValue },
            { field: "alertStateColor", title: "Alert State", show: true, getValue: DirectValue },
            {
                field: "value", title: "Value", show: false, getValue: DirectValue
            },
            { field: "valueDisplay", title: "Value Display", show: true, 
                getValue: renderedValue},
            { field: "valueColor", title: "value Color", show: false, getValue: DirectValue },
            { field: "unit", title: "Unit", show: true, getValue: DirectValue },
            { field: "fullName", title: "Full Name", show: true, getValue: DirectValue },
            { field: "monitorName", title: "Monitor Name", show: true, getValue: DirectValue },
            { field: "ruleName", title: "Rule Name", show: false, getValue: DirectValue },
            { field: "serviceName", title: "Service Name", show: false, getValue: DirectValue },
            { field: "description", title: "Description", show: false, getValue: DirectValue },
            { field: "modificationTimeDisplay", title: "Modification Time Display", show: true, getValue: DirectValue },
            { field: "modificationTime", title: "Modification Time", show: false, getValue: DirectValue },
            { field: "owner", title: "Owner", show: false, getValue: DirectValue },
            { field: "location", title: "Location", show: false, getValue: DirectValue },
            { field: "sourceConnector", title: "Connector ID", show: false, getValue: DirectValue },
            { field: "inMaintenanceColor", title: "In Maintenance", show: false, getValue: DirectValue },
            { field: "isAvailableColor", title: "Is Available", show: false, getValue: DirectValue },
//"isHidden": true,
//"visibility": "Collapsed",
//"opacity": 0,
//"": "",
//"": "",
//"modificationTime": "0001-01-01T00:00:00.0000000+08:00",
//"ageInSecond": 63595708675.529945,
//"inMaintenance": false,
//"isAvailable": null,
//"alertState": -1,
//"alertStateDesc": null,
//"healthState": -1,
//"value": "-1",
//"rawData": "",
//"url": "",
        ]

        vm.move = move;
        
        //////////
        function DirectValue($scope, row) {
            var val = row[this.field] || '';
            return "<span>" + val + "<span>";
        }
        function renderedSelect($scope, row) {
            debugger;
            //console.log("RenderValue " + row.valueDisplay + row.valueColor);
            //var optionsplit = row[this.field].split(';');
            //console.log("optionsplit" + optionsplit);
            //return row[this.field].split(this.splitBy);
            //return "<input type='text' class='form-control input-sm' ng-model='row[col.field]' />";
            // | split(\";\")
            //ng-options='o for o in row[col.field]' 
            return "<select  ng-model='group'  ng-options='val for val in row[col.field] | split:\"" + this.splitBy + "\"' >"
                + "<option value='' ng-show='false'></option>"
                + " </select>";
            
        }
        function renderedValue($scope, row) {
            //console.log("RenderValue " + row.valueDisplay + row.valueColor);
            debugger;
            return "<nobr> "
                +"<span class='pull-right badge' style='background-color: "+ row.valueColor+"'>"
                +row.valueDisplay +"  </span> </nobr>";
         }

        function interpolatedValue($scope, row) {
            return this.interpolateExpr({
                item: row
            });
        }

        function move(column, currentIdx, value) {
            var newPosition = currentIdx + value;
            if (newPosition >= self.cols.length || newPosition < 0) {
                return;
            }
            vm.cols[currentIdx] = vm.cols[newPosition];
            vm.cols[newPosition] = column;
        }

        function ApiData(params) {
            console.log("call ApiData");
            vm.ApiConfig.page = params.page();
            vm.ApiConfig.pagesize = params.count();

            return apiService.query({
                module: 'performance',
                //username: 'esvit',
                //repo: 'ng-table'
                query: unescape($httpParamSerializer(vm.Filter)),
                config: unescape($httpParamSerializer(vm.ApiConfig)),
                //group: vm.Filter.group,
                //host: vm.Filter.host,
                //displayName: vm.Filter.displayName,
                //monitorName: vm.Filter.monitorName,
                //unit:vm.Filter.unit,
                //config: vm.ApiConfig,
                //sort: vm.ApiConfig.sort,
            }, function (data, headersGetter) {
                //console.log(this);
                //vm.query = headersGetter()['x-pagination'];
                //console.log(headersGetter());

                //console.log(headersGetter());
                var pagination =
                     JSON.parse(headersGetter()['x-pagination']);

                var total = pagination.totalCount ? pagination.totalCount : params.count();

                vm.query = unescape(pagination.currentPageLink);
                params.total(total);
                return data;
            }).$promise
            ;
        };//ApiData;

        vm.updateConfig = function (params) {
            console.log("Update Config;");
            console.log(vm.Filter);
            

            vm.tableParams.reload();
        };
    }; //fsdbPerformanceController
})();



(function() {
    "use strict";

    angular
        .module("app")
        .controller("fsdbHealthStateController", fsdbHealthStateController);

    fsdbHealthStateController.$inject = ["$window", "$http", "$filter", "$httpParamSerializer", "$httpParamSerializerJQLike", "$alert", "$timeout", "NgTableParams", "apiService", "$routeParams"];

    //function fsdbController($location,$http) {
    function fsdbHealthStateController($window, $http, $filter, $httpParamSerializer, $httpParamSerializerJQLike, $alert, $timeout, NgTableParams, apiService, $routeParams) {
        /* jshint validthis:true */
        var vm = this;
        vm.title = "Foreshow Dashboard Health State Data";
        vm.optMessage = {};
        vm.query = "";
        vm.Filter = {};
        vm.property = {};

        //console.log(vm.Filter);
        vm.ApiConfig = {};

        vm.loadProperty = function() {
            $http.get("/api/healthstate/property")
                .then(function(response) {
                        angular.copy(response.data, vm.property);
                        //console.log(vm.property)
                        vm.setFilter();
                        vm.setApiConfig();
                    }, function(err) {
                        vm.alertDisplay({
                            title: "Get Data Error",
                            message: err.name + ": \"" + err.message + "\" occurred when get data.",
                            status: false
                        });
                    }
                );
        };
        vm.loadProperty();
        vm.setFilter = function() {
            //console.log("Set Filter")
            vm.Filter = angular.copy($routeParams);

            angular.forEach(vm.property.requestConfig, function(value, key) {

                //console.log(key);
                if (vm.Filter.hasOwnProperty(key)) {
                    delete vm.Filter[key];
                    //console.log("delete " + key)
                }

            });
            //vm.query = $httpParamSerializerJQLike(vm.Filter);
            //console.log("Filter After delete: ");
            //console.log(vm.Filter);
            //console.log($httpParamSerializerJQLike(vm.Filter));
        };
        vm.setApiConfig = function() {
            //console.log("Set ApiConfig")
            vm.ApiConfig = angular.copy($routeParams);

            angular.forEach(vm.property.filter, function(value, key) {
                //console.log(key)
                //console.log(value.field);
                if (vm.ApiConfig.hasOwnProperty(key)) {
                    //delete vm.ApiConfig[value.field];
                    delete vm.ApiConfig[key];
                    //console.log("delete " + key)
                }
                //delete vm.ApiConfig[value.field];

                ////delete myObject["keyname"];
                //delete vm.ApiConfig.monitorName;
                //delete vm.ApiConfig.group;
            });

            //console.log("ApiConfig After delete: ");
            //console.log(vm.ApiConfig);

        };
        vm.GetSampleValue = function() {

        }; //console.log(vm.ApiConfig)
        vm.tableParams = new NgTableParams({
            page: 1,
            count: 10
        }, {
            getData: ApiData
        });
        //var array = [];
        //for (var key in $scope.data) {
        //    var test = {};
        //    test[key] = $scope.data[key];
        //    array.push(test);
        //}
        vm.cols = [
            { field: "row", title: "Row", show: true, getValue: DirectValue },
            { field: "widget", title: "Widget", show: true, getValue: renderedSelect, splitBy: ";" },
            { field: "group", title: "Group", show: false, getValue: renderedSelect, splitBy: ";" },
            { field: "topGroup", title: "Top Group", show: false, getValue: renderedSelect, splitBy: ";" },
            { field: "hostAlias", title: "Host Alias", show: true, getValue: DirectValue },
            { field: "host", title: "Host", show: vm.Filter.hasOwnProperty("host"), getValue: DirectValue },
            { field: "server", title: "Server", show: vm.Filter.hasOwnProperty("server"), getValue: DirectValue },
            { field: "hostPath", title: "Host Path", show: vm.Filter.hasOwnProperty("hostPath"), getValue: DirectValue },
            { field: "displayName", title: "Display Name", show: true, getValue: DirectValue },
            { field: "description", title: "Description", show: true, getValue: DirectValue },
            { field: "healthState", title: "Health State", show: true, getValue: renderedHealth },
            { field: "alertState", title: "Alert State", show: vm.Filter.hasOwnProperty("alertState"), getValue: renderedAlert },
            {
                field: "value",
                title: "Value",
                show: vm.Filter.hasOwnProperty("value"),
                getValue: DirectValue
            },
            //{
            //    field: "valueDisplay", title: "Value Display", show: false,
            //    getValue: renderedValue
            //},
            //{ field: "valueColor", title: "value Color", show: false, getValue: DirectValue },
            { field: "fullName", title: "Full Name", show: vm.Filter.hasOwnProperty("fullname"), getValue: DirectValue },
            { field: "monitorName", title: "Monitor Name", show: vm.Filter.hasOwnProperty("monitorName"), getValue: DirectValue },
            { field: "ruleName", title: "Rule Name", show: vm.Filter.hasOwnProperty("ruleName"), getValue: DirectValue },
            { field: "serviceName", title: "Service Name", show: vm.Filter.hasOwnProperty("serviceName"), getValue: DirectValue },
            { field: "rawData", title: "Raw Data", show: vm.Filter.hasOwnProperty("rawData"), getValue: renderTextBox },
            //{ field: "modificationTimeDisplay", title: "Modification Time Display", show: true, getValue: DirectValue },
            { field: "modificationTime", title: "Modification Time", show: true, getValue: DirectValue },
            { field: "updateTime", title: "Update Time", show: true, getValue: DirectValue },
            { field: "owner", title: "Owner", show: vm.Filter.hasOwnProperty("owner"), getValue: DirectValue },
            { field: "location", title: "Location", show: vm.Filter.hasOwnProperty("location"), getValue: DirectValue },
            { field: "sourceConnector", title: "Connector ID", show: vm.Filter.hasOwnProperty("sourceConnector"), getValue: DirectValue },
            { field: "inMaintenance", title: "In Maintenance", show: vm.Filter.hasOwnProperty("inMaintenance"), getValue: DirectValue },
            { field: "isAvailable", title: "Is Available", show: vm.Filter.hasOwnProperty("isAvailable"), getValue: DirectValue },
            { field: "url", title: "Url", show: vm.Filter.hasOwnProperty("url"), getValue: renderedUrl },
            { field: "fsKey", title: "Key", show: vm.Filter.hasOwnProperty("fsKey"), getValue: DirectValue },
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
//"url": "",
        ];
        vm.move = move;

////


        function idealTextColor(bgColor) {

            var nThreshold = 80; // 105;
            var components = getRGBComponents(bgColor);
            var bgDelta = (components.R * 0.299) + (components.G * 0.587) + (components.B * 0.114);

            return ((255 - bgDelta) < nThreshold) ? "#000000" : "#ffffff";
        }

        function getRGBComponents(color) {

            var r = color.substring(1, 3);
            var g = color.substring(3, 5);
            var b = color.substring(5, 7);

            return {
                R: parseInt(r, 16),
                G: parseInt(g, 16),
                B: parseInt(b, 16)
            };
        }

        function renderedUrl($scope, row) {
            //console.log("RenderValue " + row.valueDisplay + row.valueColor);
            //debugger;
            if (angular.isUndefined(row[this.field]) || row[this.field] == null)
                return "";

            return "<a href ='" + row[this.field] + "' target=_blank>Url</a>";
        }

        function DirectValue($scope, row) {

            var val = (angular.isUndefined(row[this.field]) || row[this.field] == null) ? "" : row[this.field];

            var color = row[this.field + "Color"];
            var display = row[this.field + "Display"];
            var tooltipEnable = true;
            if (!display) {
                display = val;
                tooltipEnable = false;
            }
            var pullright = "";
            if (!isNaN(val) && angular.isNumber(val)) {
                pullright = " pull-right ";
            }
            var cStyle = "";
            var cClass = "";

            if (color) {
                cClass = "badge";
                cStyle = "color:" + idealTextColor(color) + "; background-color: " + color;
            }

            var parsedDate = Date.parse(val);

            // You want to check again for !isNaN(parsedDate) here because Dates can be converted
            // to numbers, but a failed Date parse will not.
            if (isNaN(val) && !isNaN(parsedDate)) {
                try {
                    val = $filter("date")(val, "MM-dd-yyyy HH:mm");
                } catch (err) {
                    debugger;
                    console.log(err.name + ": \"" + err.message + "\" occurred when filter date.");
                }
            }

            var widthLimit = "";
            if (angular.isString(display) && display.length > 30) {
                widthLimit = " width: 230px";
            }

            cClass = " class='" + cClass + pullright + "'";


            cStyle = " style='overflow-x: auto;display: inline-block;white-space: nowrap; " + cStyle + widthLimit + "'";


            return "<span " + cClass + cStyle + " bs-tooltip data-placement='bottom-left' data-type='info'  data-title='" + val + "' bs-enabled='" + tooltipEnable + "'>" + display + "</span>";

        }


        function formatXml(xml) {
            var formatted = "";
            var reg = /(>)(<)(\/*)/g;
            xml = xml.replace(reg, "$1\r\n$2$3");
            var pad = 0;
            jQuery.each(xml.split("\r\n"), function(index, node) {
                var indent = 0;
                if (node.match(/.+<\/\w[^>]*>$/)) {
                    indent = 0;
                } else if (node.match(/^<\/\w/)) {
                    if (pad != 0) {
                        pad -= 1;
                    }
                } else if (node.match(/^<\w[^>]*[^\/]>.*$/)) {
                    indent = 1;
                } else {
                    indent = 0;
                }

                var padding = "";
                for (var i = 0; i < pad; i++) {
                    padding += "  ";
                }

                formatted += padding + node + "\r\n";
                pad += indent;
            });

            return formatted;
        }

        function renderTextBox($scope, row) {
            //debugger;
            //console.log("RenderValue " + row.valueDisplay + row.valueColor);
            if (!row[this.field]) return "";
            var xml_formatted = formatXml(row[this.field]);
            return "<span  data-placement='bottom-left' data-type='info'  bs-tooltip data-title='" + xml_formatted + "' bs-enabled='true'>RawData</span>";

            //return "<textbox class='prettyprint lang-xml'  ng-model='group'  >"
            //    + xml_formatted.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/ /g, '&nbsp;').replace(/\n/g, '<br />')
            //    + " </textbox>";
        }

        function renderedSelect($scope, row) {
            //debugger;
            //console.log("RenderValue " + row.valueDisplay + row.valueColor);
            if (!row[this.field]) return "";

            var optionsplit = row[this.field].split(";");
            //console.log("optionsplit" + optionsplit);
            //return row[this.field].split(this.splitBy);
            //return "<input type='text' class='form-control input-sm' ng-model='row[col.field]' />";
            // | split(\";\")
            //ng-options='o for o in row[col.field]'
            return "<select class='form-control'  ng-model='group'  "
                + "ng-options='val for val in row[col.field] | split:\"" + this.splitBy + "\"'  ng-init=\"group='" + optionsplit[0] + "'\" >"
                + "<option value='' ng-show='false'></option>"
                + " </select>";
        }

        function renderedValue($scope, row) {
            //console.log("RenderValue " + row.valueDisplay + row.valueColor);
            //debugger;
            //if (new RegExp("value", "i").test(this.field)) {
            return "<nobr> "
                + "<span class='pull-right badge' style='background-color: " + row.valueColor + "'>"
                + row.valueDisplay + "  </span> </nobr>";
            //}
            //var val = row[this.field] || '';
            //return "<span>" + val + "</span>";
        }

        function renderedAlert($scope, row) {
            //console.log("RenderValue " + row.valueDisplay + row.valueColor);
            //debugger;
            return "<span class='pull-right badge' data-placement='bottom-left' data-type='info'  bs-tooltip data-title='" + row.alertState + "' style='color: " + idealTextColor(row.alertStateColor) + "; background-color: " + row.alertStateColor + "'>"
                + row.alertStateDesc + "</span>";

            return "<span class='pull-right badge' data-placement='bottom-left' data-type='info'  bs-tooltip data-title='" + row.alertState + "' style='background-color: " + row.alertStateColor + "'>"
                + row.alertStateDesc + "  </span>";
        }

        function renderedHealth($scope, row) {
            //console.log("RenderValue " + row.valueDisplay + row.valueColor);
            //debugger;
            return "<span class='pull-right badge' data-placement='bottom-left' data-type='info'  bs-tooltip data-title='" + row.healthState + "' style='color: " + idealTextColor(row.healthStateColor) + "; background-color: " + row.healthStateColor + "'>"
                + row.healthStateDesc + "</span>";

            return "<span class='pull-right badge' data-placement='bottom-left' data-type='info'  bs-tooltip data-title='" + row.healthState + "' style='background-color: " + row.healthStateColor + "'>"
                + row.healthStateDesc + "  </span>";
        }

        function interpolatedValue($scope, row) {
            return this.interpolateExpr({
                item: row
            });
        }

        function move(column, currentIdx, value) {
            debugger;

            var newPosition = currentIdx + value;
            if (newPosition >= vm.cols.length || newPosition < 0) {
                return;
            }
            vm.cols[currentIdx] = vm.cols[newPosition];
            vm.cols[newPosition] = column;
        }


        vm.alertDisplay = function(msg) {


            $alert({
                title: msg.title,
                content: msg.message,
                placement: "bottom-right ",
                container: "body",
                //type: 'info',
                type: msg.status ? "info" : "danger",
                templateUrl: "/views/templates/alert.tpl.html",
                show: true,
                duration: 5
            });
        };
        var reloadTimeout = $timeout(function() {
        }, 180000);

        function ApiData(params) {
            //console.log("call ApiData");

            $timeout.cancel(reloadTimeout);
            //var busyWarning = $alert({
            //    title: 'Processing',
            //    content: '<i class="fa fa-refresh fa-spin"></i> Please Wait.....',
            //    placement: 'center callout',
            //    type: 'warning',
            //    templateUrl: '/views/templates/alert.tpl.html',
            //    show: true
            //});

            vm.ApiConfig.page = params.page();
            vm.ApiConfig.pagesize = params.count();
            //console.log("unescape($httpParamSerializer(vm.Filter)" + unescape($httpParamSerializer(vm.Filter)));
            //console.log("$httpParamSerializer(vm.Filter)" + $httpParamSerializer(vm.Filter));

            //console.log("escape($httpParamSerializer(vm.Filter)" + escape($httpParamSerializer(vm.Filter)));
            //console.log("$httpParamSerializerJQLike(vm.Filter)" + $httpParamSerializerJQLike(vm.Filter));
            //console.log("unescape($httpParamSerializerJQLike(vm.Filter)" + unescape($httpParamSerializerJQLike(vm.Filter)));
            //var strt = [];
            //for (var p in vm.Filter)
            //    strt.push(encodeURIComponent(p) + "=" + encodeURIComponent(vm.Filter[p]));
            //console.log(strt.join("&"));
            //send JSON object using GET method http://stackoverflow.com/questions/10948233/jquery-send-json-object-using-get-method
            //url: "/api/endpoint?parameters="+encodeURIComponent(JSON.stringify({"sort":"date"})),


            return apiService.query({
                module: "healthstate",
                query: $httpParamSerializerJQLike(vm.Filter),
                config: $httpParamSerializerJQLike(vm.ApiConfig),
            }, function(data, headersGetter) {
                try {

                    vm.isApiError = false;

                    var pagination =
                        JSON.parse(headersGetter()["x-pagination"]);

                    var total = pagination.totalCount ? pagination.totalCount : params.count();

                    vm.query = unescape(pagination.currentPageLink);
                    params.total(total);
                    vm.alertDisplay({
                        title: "Get Data Successed.",
                        message: "Total Number of data: " + total,
                        status: true
                    });

                    reloadTimeout = $timeout(function() {
                        vm.tableParams.reload();
                    }, 180000);

                } catch (err) {

                    vm.isApiError = true;
                    vm.alertDisplay({
                        title: "Get Data Error",
                        message: err.name + ": \"" + err.message + "\" occurred when get data.",
                        status: false
                    });

                    vm.tableParams.page(1);
                    debugger;
                    console.log(err.name + ": \"" + err.message + "\" occurred when get data.");
                }
                //console.log("call ApiData Done");
                //console.log(params.url());
                //busyWarning.hide();
                return data;
            }).$promise;;
        }; //ApiData;

        vm.updateConfig = function(params) {
            console.log("Update Config;");
            console.log(vm.Filter);

            vm.tableParams.page(1);

            vm.tableParams.reload();
        };
        vm.DefaultFields = ["Host", "HostPath", "FullName", "ExternalKey", "FsKey", "SourceConnector", "MonitorName"];
        vm.Fields = ["Host", "FullName"];
        // Toggle selection for a given fruit by name
        vm.toggleSelection = function toggleSelection(f) {
            var idx = vm.Fields.indexOf(f);

            // Is currently selected
            if (idx > -1) {
                vm.Fields.splice(idx, 1);
            }
            // Is newly selected
            else {
                vm.Fields.push(f);
            }
        };
        vm.saveExtraData = function(params) {
            console.log("saveExtraData");
            //https://stackoverflow.com/questions/18665850/build-query-string-from-parameters-object
            var extraUrl = "/extradata/healthstate.csv";
            var query = {};
            vm.ApiConfig.Fields = vm.Fields;
            console.log(vm.ApiConfig);

            angular.extend(query, vm.Filter, vm.ApiConfig);

            console.log($httpParamSerializerJQLike(query));
            console.log($httpParamSerializer(query));
            $window.open(extraUrl + "?" + $httpParamSerializer(query), "_extradata");
            return false;
        };
    }; //fsdb Controller
})();
FsConnectorConfigViewModel = function (data) {
    var self = this;
    ko.mapping.fromJS(data, {}, self);
}

FsConnectorConfigViewModelList = function (data) {
    var self = this;
    self.ConnectorList = ko.observable();
    ko.mapping.fromJS(data, {}, self.ConnectorList);
}

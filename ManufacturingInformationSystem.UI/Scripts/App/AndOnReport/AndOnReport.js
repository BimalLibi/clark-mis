/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.andonlocationmap = (function ($) {
    var overlay;
    var locationData = [];
    
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $('#toDate').detepicker();
        $('#fromDate').detepicker();
    },
    initUI = function () {
        fnAndOnReport();
    },
    fnAndOnReport = function () {
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        $.ajax({
            type: 'GET',
            url: '/AndonReport/GetAllReportData',
            data: { "fromDate": fromDate, "toDate": toDate },
            dataType: "html",
            success: function (data) {
                console.log(data)
            }
            
        })
        }
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.AndOnReport.onDocumentReady);

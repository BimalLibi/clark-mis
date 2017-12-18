/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.andonreport = (function ($) {
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $(document).find("#toDate").datepicker({
            format: applicationConfig.datePickerFormat,
            autoclose: true
        });
        $(document).find("#fromDate").datepicker({
            format: applicationConfig.datePickerFormat,
            autoclose: true
        });
    },
    initUI = function () {
        fnAndOnReport();
        $("#btnSearch").on("click", function (e) {
            e.preventDefault();
            fnAndOnReport();
        });
    },
    fnAndOnReport = function () {
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        $.ajax({
            type: 'GET',
            url: '/AndonReport/GetAllReportData',
            data: { "startDate": fromDate, "endDate": toDate },
            success: function (data) {
                $("#AndOnReportTable").html(data);
            }
        });
    }
    return {
        onDocumentReady: onDocumentReady
    };

}(jQuery));

jQuery(app.andonreport.onDocumentReady);

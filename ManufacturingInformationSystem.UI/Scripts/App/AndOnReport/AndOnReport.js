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
         $("#btnExport").on("click", function (e) {
            e.preventDefault();
            fnAndOnReportExport();
        });
        
    },
    fnAndOnReportExport = function () {
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        var issueLevelId = $("#andonissuelevel").val();
        window.location.href = "/AndonReport/ExportReportData?startDate=" + fromDate + "&endDate=" + toDate + "&issueLevelId=" + issueLevelId;
    },
    fnAndOnReport = function () {
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        var issueLevelId = $("#andonissuelevel").val();
        console.log(issueLevelId);
        $.ajax({
            type: 'GET',
            url: '/AndonReport/GetAllReportData',
            data: { "startDate": fromDate, "endDate": toDate, "issueLevelId": issueLevelId },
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

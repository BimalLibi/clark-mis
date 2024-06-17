/// <reference path="../../jquery-2.1.3.min.js" />

if (!window.app) {
    window.app = {};
}

window.app.QAFailedQuestionsReport = (function ($) {
    var onDocumentReady = function () {
        initEvent();
    };

    var initEvent = function () {
        $('#truckCatIds').select2({
            placeholder: "Select Category",
            width: "100%",
            minimumResultsForSearch: -1
        });

        $('#severity').select2({
            placeholder: "Select Severity",
            width: "100%",
            minimumResultsForSearch: -1
        });

        $(document).find("#toDate").datepicker({
            format: applicationConfig.datePickerFormat,
            autoclose: true
        });

        $(document).find("#fromDate").datepicker({
            format: applicationConfig.datePickerFormat,
            autoclose: true
        });

        $("#btnExport").on("click", function (e) {
            e.preventDefault();
            fnAndOnReportExport();
        });
    };

    var fnAndOnReportExport = function () {
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        var truckCatIds = $("#truckCatIds").val() ? $("#truckCatIds").val().join(',') : "";
        var severity = $("#severity").val() ? $("#severity").val().join(',') : "";
        window.location.href = "/QAFailedQuestionsReport/ExportQAFailedQuestionsReport?fromDate=" + fromDate + "&toDate=" + toDate + "&truckCatIds=" + truckCatIds + "&severity=" + severity;

        // Clear the fields after initiating the export
        /*clearFields();*/
    };

    var clearFields = function () {
        $('#fromDate').val('');
        $('#toDate').val('');
        $('#truckCatIds').val(null).trigger('change');
        $('#severity').val(null).trigger('change');
    };

    return {
        onDocumentReady: onDocumentReady
    };

}(jQuery));

jQuery(app.QAFailedQuestionsReport.onDocumentReady);

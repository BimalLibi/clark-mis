/// <reference path="../../jquery-2.1.3.min.js" />

if (!window.app) {
    window.app = {};
}

window.app.QAFailedQuestionsReport = (function ($) {
    let onDocumentReady = function () {
        initEvent();
    };

    let initEvent = function () {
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

    let fnAndOnReportExport = function () {
        let fromDate = $('#fromDate').val();
        let toDate = $('#toDate').val();
        if (!fromDate || !toDate) {
            alert("FromDate and ToDate are required.");
            return;
        }
        let truckCatIds = $("#truckCatIds").val() ? $("#truckCatIds").val().join(',') : "";
        let severity = $("#severity").val() ? $("#severity").val().join(',') : "";
        window.location.href = "/QAFailedQuestionsReport/ExportQAFailedQuestionsReport?fromDate=" + fromDate + "&toDate=" + toDate + "&truckCatIds=" + truckCatIds + "&severity=" + severity;
    };

    return {
        onDocumentReady: onDocumentReady
    };

}(jQuery));

jQuery(app.QAFailedQuestionsReport.onDocumentReady);

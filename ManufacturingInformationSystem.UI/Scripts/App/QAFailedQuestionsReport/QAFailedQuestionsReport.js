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
            placeholder: " Select Build Lines ",
            width: "100%",
            minimumResultsForSearch: -1
        });

        $('#severity').select2({
            placeholder: " Select Severity ",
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

        let truckCatIds = $("#truckCatIds").val() ? $("#truckCatIds").val().join(',') : "";
        let severity = $("#severity").val() ? $("#severity").val().join(',') : "";

        $.ajax({
            type: 'GET',
            url: '/QAFailedQuestionsReport/ExportQAFailedQuestionsReport',
            data: {
                fromDate: fromDate,
                toDate: toDate,
                truckCatIds: truckCatIds,
                severity: severity
            },
            success: function (response) {
                if (response.success == false) {
                    notification(response.message, "warning");
                }
                else {
                    window.location.href = '/QAFailedQuestionsReport/ExportQAFailedQuestionsReport?fromDate=' + fromDate + '&toDate=' + toDate + '&truckCatIds=' + truckCatIds + '&severity=' + severity;
                }
            },
            error: function () {
                alert("An error occurred while processing your request.");
            }
        });
    };
    notification = function (message, type) {
        if (type.toLowerCase() == "error") {
            $('#error-box .mb-content').empty();
            $('#error-box .mb-content').html(message);
            $('#error-box').addClass('open');
        } else if (type.toLowerCase() == "success") {
            $('#success-box .mb-content').empty();
            $('#success-box .mb-content').html(message);
            $('#success-box').addClass('open');
        } else if (type.toLowerCase() == "warning") {
            $('#warning-box-2 .mb-content').empty();
            $('#warning-box-2 .mb-content').html(message);
            $('#warning-box-2').addClass('open');
        } else if (type.toLowerCase() == "addsuccess") {
            $('#addsuccess-box .mb-content').empty();
            $('#addsuccess-box .mb-content').html(message);
            $('#addsuccess-box').addClass('open');

            $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
        }
    };

    return {
        onDocumentReady: onDocumentReady
    };

}(jQuery));

jQuery(app.QAFailedQuestionsReport.onDocumentReady);

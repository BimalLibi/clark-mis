/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.ProjectSheetCreate = (function ($) {
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {

    },
    initUI = function () {
        $(document).on('click', '.btn-submit', fnSave);
        $(document).on('click', '.btnCancel', function () {
            document.location.href = "/ProjectSheet";
        });
        $(document).find(".datepicker").datepicker({
            format: applicationConfig.datePickerFormat,
            autoclose: true
        });
        $(document).on('change', '#PlannedSetDate', fnSetPlannedOfflineDate);
    },
    fnSetPlannedOfflineDate = function (e) {
        e.preventDefault();
        var selectedPlannedDate = $(this).val();
        var plannedOfflineDate = new Date(selectedPlannedDate);
        plannedOfflineDate.setDate(plannedOfflineDate.getDate() + parseInt(numberOfDaysToAdd));
        if (plannedOfflineDate.getDay() == 6) {
            plannedOfflineDate.setDate(plannedOfflineDate.getDate() + 1);
        };
        if (plannedOfflineDate.getDay() == 0) {
            plannedOfflineDate.setDate(plannedOfflineDate.getDate() + 1);
        }
        var month = (plannedOfflineDate.getMonth() + 1) < 10 ? "0" + (plannedOfflineDate.getMonth() + 1) : plannedOfflineDate.getMonth() + 1;
        var day = plannedOfflineDate.getDate()<10?"0"+plannedOfflineDate.getDate():plannedOfflineDate.getDate();
        var year=plannedOfflineDate.getFullYear();
        $('#PlannedOfflineDate').val(month + "/" + day + "/" + year);
    },
    fnSave = function (e) {
        e.preventDefault();
        jQuery.ajaxSettings.traditional = false;
        var form = $("#frmProjectSheet");
        if (!form.valid()) {
            return;
        }

        $.ajax({
            type: 'POST',
            url: '/ProjectSheet/Save',
            //contentType: "application/json; charset=utf-8",
            data: form.serialize(), //JSON.stringify(model),
            //dataType: "json"
        }).done(function (response) {
            message = response.message;

            if (response.success) {
                successBox(message);
                setTimeout(function () {
                    $('#success-box').removeClass('open');
                    window.location.href = "/ProjectSheet/Index";
                }, 1000);
            }
            else {
                errorBox(message);
            }
            //buttonClass = response.success == true ? "btn-success" : "btn-danger";
            //swal({
            //    text: message,
            //    showCancelButton: false,
            //    confirmButtonClass: buttonClass,
            //    confirmButtonText: 'Ok',
            //    closeOnConfirm: response
            //}).then(function (isConfirm) {
            //    if (response.success) {

            //        window.location.href = "/ProjectSheet/Index";
            //    }
            //});
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
            //swal({
            //    text: message,
            //    showCancelButton: true,
            //    cancelButtonClass: 'btn-secondary waves-effect',
            //    confirmButtonClass: 'btn-danger waves-effect waves-light'
            //});
            return false;
        });
    },
        errorBox = function (message) {
            $('#error-box .mb-content').empty();
            $('#error-box .mb-content').html(message);
            $('#error-box').addClass('open');
        },
    successBox = function (message) {
        $('#success-box .mb-content').empty();
        $('#success-box .mb-content').html(message);
        $('#success-box').addClass('open');
    },
    warningBox = function (message, param) {
        $('#warning-box .mb-content').empty();
        $('#warning-box .mb-content').html(message);
        $('#warning-box').addClass('open');

        $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.ProjectSheetCreate.onDocumentReady);

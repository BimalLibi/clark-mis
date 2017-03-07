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
            beforeShowDay: $.datepicker.noWeekends,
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
            plannedOfflineDate.setDate(plannedOfflineDate.getDate() + 2);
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
            buttonClass = response.success == true ? "btn-success" : "btn-danger";
            swal({
                text: message,
                showCancelButton: false,
                confirmButtonClass: buttonClass,
                confirmButtonText: 'Ok',
                closeOnConfirm: response
            }).then(function (isConfirm) {
                if (response.success) {
                    window.location.href = "/ProjectSheet/Index";
                }
            });
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            swal({
                text: message,
                showCancelButton: true,
                cancelButtonClass: 'btn-secondary waves-effect',
                confirmButtonClass: 'btn-danger waves-effect waves-light'
            });
            return false;
        });
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.ProjectSheetCreate.onDocumentReady);

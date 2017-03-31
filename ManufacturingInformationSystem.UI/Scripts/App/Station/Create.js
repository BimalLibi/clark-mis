/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.StationCreate = (function ($) {
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $('#ProcessingStage').select2({
            placeholder: "Select a Main Station",
            width: "100%"
        });
    },
    initUI = function () {
        $(document).on('click', '.btn-submit', fnSave);
        $(document).on('click', '.btnCancel', function () {
            document.location.href = "/Station";
        });
        $("#success-box").find(".mb-control-close").on('click', function (e) {
            e.preventDefault();
            window.location.href = "/Station/Index";
        });
    },
    fnSave = function (e) {
        e.preventDefault();
        jQuery.ajaxSettings.traditional = false;

        var form = $("#StationForm");
        if (!form.valid()) {
            return;
        }
        var isActive = $('#active').prop('checked');
        $('#IsActive').val(isActive);
        $.ajax({
            type: 'POST',
            url: '/Station/Save',
            data: form.serialize()
        }).done(function (response) {
            message = response.message;
            if (response.success) {
                successBox(message);
                //setTimeout(function () {
                //    $('#success-box').removeClass('open');
                //    window.location.href = "/Station/Index";
                //}, 1000);
            } else {
                if (message.toLowerCase().indexOf("error") != -1) {
                    errorBox(message);
                } else {
                    $('#loadingDiv').hide();
                    warningBox(message);
                }
                //notification(message, "error");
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

            //    }
            //});
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
            //notification(message, 'error');
            //swal({
            //    text: message,
            //    showCancelButton: true,
            //    cancelButtonClass: 'btn-secondary waves-effect',
            //    confirmButtonClass: 'btn-danger waves-effect waves-light'
            //});
            return false;
        });
    },
    notification = function (message, type) {
        var notify = noty({
            text: message,
            layout: 'topCenter',
            type: type
        })

        notify.setTimeout(2000);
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
    warningBox = function (message) {
        $('#warning-box .mb-content').empty();
        $('#warning-box .mb-content').html(message);
        $('#warning-box').addClass('open');

        $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.StationCreate.onDocumentReady);

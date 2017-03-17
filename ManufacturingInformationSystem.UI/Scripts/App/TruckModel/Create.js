/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.truckModelCreate = (function ($) {
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {

    },
    initUI = function () {
        $(document).on('click', '.btn-submit', fnSave);
        $(document).on('click', '.btnCancel', function () {
            document.location.href = "/TruckModel";
        });
    },
    initValidation = function (frmDialog) {
        var form = frmDialog.find('div.modal-body').find("form");
        form.removeData('validator');
        form.removeData('unobtrusiveValidation');
    },
    fnSave = function (e) {
        e.preventDefault();
        jQuery.ajaxSettings.traditional = false;

        var isActive = $('#active').prop('checked');
        $('#IsActive').val(isActive);
        var form = $("#TruckModelForm");
        if (!form.valid()) {
            return;
        }

        $.ajax({
            type: 'POST',
            url: '/TruckModel/Save',
            //contentType: "application/json; charset=utf-8",
            data: form.serialize(), //JSON.stringify(model),
            //dataType: "json"
        }).done(function (response) {
            message = response.message;

            if (response.success) {
                successBox(message);
                setTimeout(function () {
                    $('#success-box').removeClass('open');
                    window.location.href = "/TruckModel/Index";
                }, 1000);
                //noty({
                //    text: message,
                //    layout: 'topCenter',
                //    buttons: [
                //            {
                //                addClass: 'btn btn-success btn-clean', text: 'Ok', onClick: function ($noty) {
                //                    $noty.close();
                //                    window.location.href = "/TruckModel/Index";
                //                }
                //            }
                //    ]
                //});
            } else {
                errorBox(message);
                //notification(message, "error");
            }

        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
            //notification(message, "error");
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

jQuery(app.truckModelCreate.onDocumentReady);

/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.AndOnStationBulbCreate = (function ($) {
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $('#BulbStation').select2({
            placeholder: "Select a Station",
            width: "100%"
        });
      
    },

    initUI = function () {
        $(document).on('click', '.btn-submit', fnSave);
        $(document).on('click', '.btnCancel', function () {
            document.location.href = "/AndOnStationBulb/Index";
        });
        $("#success-box").find(".mb-control-close").on('click', function (e) {
            e.preventDefault();
            document.location.href = "/AndOnStationBulb/Index";
        });
    },
    fnSave = function (e) {
        e.preventDefault();
        jQuery.ajaxSettings.traditional = false;

        var form = $("#AndOnStationBulbForm");
        if (!form.valid()) {
            return;
        }
        $.ajax({
            type: 'POST',
            url: '/AndOnStationBulb/Create',
            data: form.serialize()
        }).done(function (response) {
            message = response.message;
            if (response.success) {
                successBox(message);
            } else {
                if (message.toLowerCase().indexOf("error") != -1) {
                    errorBox(message);
                } else {
                    $('#loadingDiv').hide();
                    warningBox(message);
                    $("#warning-box").find(".btn-Ok").hide();
                }
                //notification(message, "error");
            }
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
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

        //$('#warning-box .btn-Ok').data("param", JSON.stringify(param));
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.AndOnStationBulbCreate.onDocumentReady);
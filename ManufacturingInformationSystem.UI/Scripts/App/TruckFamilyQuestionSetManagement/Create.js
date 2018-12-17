/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.TruckFamilyQuestionSetCreate = (function ($) {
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
            document.location.href = "/TruckFamilyQuestionSetManagement";
        });
        $("#success-box").find(".mb-control-close").on('click', function (e) {
            e.preventDefault();
            window.location.href = "/TruckFamilyQuestionSetManagement/Index";
        });
    },
    fnSave = function (e) {
        e.preventDefault();
        jQuery.ajaxSettings.traditional = false;

        var form = $("#TruckFamilyQuestionSetForm");
        if (!form.valid()) {
            return;
        }
        $.ajax({
            type: 'POST',
            url: '/TruckFamilyQuestionSetManagement/Save',
            data: form.serialize()
        }).done(function (response) {
            message = response.message;
            if (response.success) {
                notification(message, "success");
                //successBox(message);
                //setTimeout(function () {
                //    $('#success-box').removeClass('open');
                //    window.location.href = "/Station/Index";
                //}, 1000);
            } else {
                if (message.toLowerCase().indexOf("error") != -1) {
                    //errorBox(message);
                    notification(message, "error");
                } else {
                    $('#loadingDiv').hide();
                    //warningBox(message);
                    notification(message, "warning");
                }
                
            }
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
            return false;
        });
        },


       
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
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.TruckFamilyQuestionSetCreate.onDocumentReady);

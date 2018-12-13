/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.AdjustmentRootCauseCreate = (function ($) {
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
        initEvent = function () {
            
        
    },
        initUI = function () {           
        $(document).on('click', '.btn-submit', fnSave);
        $(document).on('click', '.btnCancel', function () {
            document.location.href = "/AdjustmentRootCause";
        });

        $("#success-box").find(".mb-control-close").on('click', function (e) {
            e.preventDefault();
            window.location.href = "/AdjustmentRootCause/Index";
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
        var form = $("#AdjustmentRootCauseForm");
        if (!form.valid()) {
            return;
        }

        $.ajax({
            type: 'POST',
            url: '/AdjustmentRootCause/Save',
            //contentType: "application/json; charset=utf-8",
            data: form.serialize(), //JSON.stringify(model),
            //dataType: "json"
        }).done(function (response) {
            message = response.message;

            if (response.success) {
                notification(message, "success");
                //setTimeout(function () {
                //    $('#success-box').removeClass('open');
                //    window.location.href = "/TruckModel/Index";
                //}, 1000);
            } else {
                if (message.toLowerCase().indexOf("error") != -1) {
                    notification(message, "error");
                } else {
                    $('#loadingDiv').hide();
                    notification(message, "warning");
                }
                
                //notification(message, "error");
            }

        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
            notification(message, "error");
            return false;
        });
    },

        warningBox = function (message, param) {
            $('#warning-box .mb-content').empty();
            $('#warning-box .mb-content').html(message);
            $('#warning-box').addClass('open');

            $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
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

              //  $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
            }
        };


    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.AdjustmentRootCauseCreate.onDocumentReady);

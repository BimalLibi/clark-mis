/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.StationCreate = (function ($) {
    var onDocumentReady = function () {
        initEvent();
        initUI();
        $('#pickListRow').hide();
    },
    initEvent = function () {
        $('#Category').select2({
            placeholder: "Select a Category",
            width: "100%"
        });
        $('#QuestionType').select2({
            placeholder: "Select a Question Type",
            width: "100%"
        });
        $('#Severity').select2({
            placeholder: "Select a Severity",
            width: "100%"
        });

        $('#PicklistType').select2({
            placeholder: "Select a Severity",
            width: "100%"
        });

        $("#QuestionType").change(function () {
            var pickList = this.value;
            //var firstDropVal = $('#pick option:selected').val();
            $('panel-body').add('#pickListRow');
            if (pickList === '697eae3c-efde-4b9e-8cea-391f177a1e9b') {
                $('#pickListRow').show();
            } else {
                $('#pickListRow').hide();
            }
        });
    },
    initUI = function () {
        $(document).on('click', '.btn-submit', fnSave);
        $(document).on('click', '.btnCancel', function () {
            window.location.href = "/TruckFamilyQuestionSetManagement";
        });
        $("#success-box").find(".mb-control-close").on('click', function (e) {
            e.preventDefault();
            document.location.href = "/TruckFamilyQuestionSetManagement/Index";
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
            url: '/TruckFamilyQuestionManagement/Save',
            data: form.serialize()
        }).done(function (response) {
            message = response.message;
            if (response.success) {
                notification(message, "success");
                //setTimeout(function () {
                //    $('#success-box').removeClass('open');
                //    window.location.href = "/Station/Index";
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

jQuery(app.StationCreate.onDocumentReady);

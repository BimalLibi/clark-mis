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

    },
    initUI = function () {
        $(document).on('click', '.btn-submit', fnSave);
        $(document).on('click', '.btnCancel', function () {
            document.location.href = "/Station";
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

            buttonClass = response.success == true ? "btn-success" : "btn-danger";
            swal({
                text: message,
                showCancelButton: false,
                confirmButtonClass: buttonClass,
                confirmButtonText: 'Ok',
                closeOnConfirm: response
            }).then(function (isConfirm) {
                if (response.success) {
                    window.location.href = "/Station/Index";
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

jQuery(app.StationCreate.onDocumentReady);

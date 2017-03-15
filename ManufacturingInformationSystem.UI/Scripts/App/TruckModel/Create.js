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

        //var isActive = $('#IsActive').prop('checked');
        //var model = {
        //    Id: $("#Id").val(),
        //    Name: $("#Name").val(),
        //    Caption: $("#Caption").val(),
        //    OrderCode: $("#OrderCode").val(),
        //    IsActive: isActive,
        //    AdditionalInfo: $("#AdditionalInfo").val()
        //};

        $.ajax({
            type: 'POST',
            url: '/TruckModel/Save',
            //contentType: "application/json; charset=utf-8",
            data: form.serialize(), //JSON.stringify(model),
            //dataType: "json"
        }).done(function (response) {
            message = response.message;

            if (response.success) {
                noty({
                    text: message,
                    layout: 'topCenter',
                    buttons: [
                            {
                                addClass: 'btn btn-success btn-clean', text: 'Ok', onClick: function ($noty) {
                                    $noty.close();
                                    window.location.href = "/TruckModel/Index";
                                }
                            }
                    ]
                });
            } else {
                notification(message, "error");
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
            //        window.location.href = "/TruckModel/Index";
            //    }
            //});
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            //swal({
            //    text: message,
            //    showCancelButton: true,
            //    cancelButtonClass: 'btn-secondary waves-effect',
            //    confirmButtonClass: 'btn-danger waves-effect waves-light'
            //});
            notification(message, "error");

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
        };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.truckModelCreate.onDocumentReady);

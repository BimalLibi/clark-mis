/// <reference path="../../jquery-2.1.1.min.js" />
if (!window.app) {
    window.app = {};
}

window.app.Scan = (function ($) {
    var typingTimer;                //timer identifier
    var doneTypingInterval = 200;  //time in ms, 2 second for example
    var $input = $('#projectBarcode');
    var steps = 'projectNumber';

    var onDocumentReady = function () {
        initUI();
        initEvent();
    },
    initEvent = function () {
        $(document).on('click', '.pad-action', submitScan);
    },
    initUI = function () {
        //on keyup, start the countdown
        $input.on('keyup', function (e) {
            if (e.keyCode == 13) {
                clearTimeout(typingTimer);
                typingTimer = setTimeout(doneTyping, doneTypingInterval);
            }
        });

        //on keydown, clear the countdown 
        $input.on('keydown', function () {
            clearTimeout(typingTimer);
        });
    },
    doneTyping = function () {
        if (steps == "projectNumber") {
            var projectBarcode = $('#projectBarcode').val();
            $.get('/Scan/CheckAppropriateProjectBarcode', { projectBarcode: projectBarcode }, function (response) {
                if (response.success) {
                    $(document).find('span [trigger-id="step1"]').hide();
                    $(document).find('span [trigger-id="step2"]').show();
                    $(document).find('span [trigger-id="step3"]').hide();

                    $(document).find('div [id="step1"]').hide();
                    $(document).find('div [id="step2"]').show();
                    $(document).find('div [id="step3"]').hide();
                    $input = $('#stationBarcode');
                    steps = 'stationBarcode';
                    initUI();
                } else {
                    var message = "Project Number doesn't exist.";
                    swal({
                        text: message,
                        showCancelButton: true,
                        cancelButtonClass: 'btn-secondary waves-effect',
                        confirmButtonClass: 'btn-danger waves-effect waves-light'
                    });
                    return false;
                }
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
        } else if (steps == 'stationBarcode') {
            var stationBarcode = $('#stationBarcode').val();
            var projectNumber = $('#projectBarcode').val();
            $.get('/Scan/CheckAppropriateBarCode', { barCode: stationBarcode, projectNumber: projectNumber }, function (response) {
                if (response.success) {
                    $(document).find('span [trigger-id="step1"]').hide();
                    $(document).find('span [trigger-id="step2"]').hide();
                    $(document).find('span [trigger-id="step3"]').show();

                    $(document).find('div [id="step1"]').hide();
                    $(document).find('div [id="step2"]').hide();
                    $(document).find('div [id="step3"]').show();
                    $input = $('#projectNumber');
                    steps = 'projectNumber';
                    $(document).trigger("attachKeyDownEvent");
                    initUI();
                } else {
                    var message = "Station Barcode doesn't exist.";
                    swal({
                        text: message,
                        showCancelButton: true,
                        cancelButtonClass: 'btn-secondary waves-effect',
                        confirmButtonClass: 'btn-danger waves-effect waves-light'
                    });
                    return false;
                }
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
        }
    },
    submitScan = function () {
        var stationBarcode = $('#stationBarcode').val();
        var projectNumber = $('#projectBarcode').val();
        var passCode = $('.number').val();

        if (stationBarcode == "" && projectNumber =="" && passCode =="") {
            return;
        }

        $.post('/Scan/SubmitScan', { barCode: stationBarcode, projectNumber: projectNumber, passCode: passCode }, function (response) {
            if (response.success) {
                message = "Record has been successfully saved";

                buttonClass = "btn-success";
                swal({
                    text: message,
                    showCancelButton: false,
                    confirmButtonClass: buttonClass,
                    confirmButtonText: 'Ok',
                    closeOnConfirm: response
                }).then(function (isConfirm) {
                    if (response.success) {
                        $(document).find('span [trigger-id="step1"]').show();
                        $(document).find('span [trigger-id="step2"]').hide();
                        $(document).find('span [trigger-id="step3"]').hide();

                        $(document).find('div [id="step1"]').show();
                        $(document).find('div [id="step2"]').hide();
                        $(document).find('div [id="step3"]').hide();
                        $('#projectNumber').val("");
                        $('#stationBarcode').val("");
                        $('.number').val("");
                        $input = $('#projectNumber');
                        steps = 'projectNumber';
                        $(document).trigger("detachKeyDownEvent");
                        initUI();
                    }
                });
            } else {
                var message = "Station Barcode doesn't exist.";
                swal({
                    text: message,
                    showCancelButton: true,
                    cancelButtonClass: 'btn-secondary waves-effect',
                    confirmButtonClass: 'btn-danger waves-effect waves-light'
                });
                return false;
            }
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

jQuery(app.Scan.onDocumentReady);

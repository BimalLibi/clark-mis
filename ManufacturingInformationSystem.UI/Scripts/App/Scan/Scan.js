/// <reference path="../../jquery-2.1.1.min.js" />
if (!window.app) {
    window.app = {};
}

window.app.Scan = (function ($) {
    var typingTimer;                //timer identifier
    var typingScreeningTimer;
    var doneTypingInterval = 200;  //time in ms, 2 second for example
    var screeningInterval = 30000;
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
            clearTimeout(typingScreeningTimer);
            if (e.keyCode == 13) {
                clearTimeout(typingScreeningTimer);
                clearTimeout(typingTimer);
                typingTimer = setTimeout(doneTyping, doneTypingInterval);
            }
        });
        $('#projectBarcode').focus();
        //on keydown, clear the countdown 
        $input.on('keydown', function () {
            clearTimeout(typingTimer);
            clearTimeout(typingScreeningTimer);
        });
    },
    doneTyping = function () {
        if (steps == "projectNumber") {
            var projectBarcode = $('#projectBarcode').val();
            $.get('/Scan/CheckAppropriateProjectBarcode', { projectBarcode: projectBarcode }, function (response) {
                if (response.success) {
                    $.get('/Scan/GetProjectDetails', { projectBarcode: projectBarcode }, function (data) {
                        $('.scan-details').html('');
                        $('.scan-details').html(data);

                        $(document).find("#stepH1").hide();
                        $(document).find("#stepH2").show();
                        $(document).find("#stepH3").hide();

                        $(document).find('div [id="step1"]').hide();
                        $(document).find('div [id="step2"]').show();
                        $(document).find('div [id="step3"]').hide();
                        $input = $('#stationBarcode');
                        steps = 'stationBarcode';
                        initUI();

                        $('#stationBarcode').focus();

                        pageIdleInterval();
                        clearTimeout(typingScreeningTimer);
                    }).fail(function (er) {
                        var message = "Error occurred. Query cannot be processed.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                        clearTimeout(typingScreeningTimer);
                        swal({
                            html: message,
                            //title: 'Please click anywhere in the screen to close the popup.',
                            timer: 9000,
                            showConfirmButton: false
                        }).then(function () {
                            clearTimeout(typingScreeningTimer);
                            return false;
                        });
                    });

                } else {
                    var message = "Project Barcode doesn't exist.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    clearTimeout(typingScreeningTimer);
                    swal({
                        html: message,
                        //title: 'Please click anywhere in the screen to close the popup.',
                        timer: 9000,
                        showConfirmButton: false
                    }).then(function () {
                        clearTimeout(typingScreeningTimer);
                        return false;
                    });
                }
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                clearTimeout(typingScreeningTimer);
                swal({
                    html: message,
                    timer: 9000,
                    showConfirmButton: false
                }).then(function () {
                    clearTimeout(typingScreeningTimer);
                    return false;
                });
            });
        } else if (steps == 'stationBarcode') {
            var stationBarcode = $('#stationBarcode').val();
            var projectNumber = $('#projectBarcode').val();
            $.get('/Scan/CheckAppropriateBarCode', { barCode: stationBarcode, projectNumber: projectNumber }, function (response) {
                if (response.success) {
                    $('.scanned-station').find('.detail-value').text("");
                    $('.scanned-station').find('.detail-value').text(response.stationName);

                    $(document).find("#stepH1").hide();
                    $(document).find("#stepH2").hide();
                    $(document).find("#stepH3").show();

                    $(document).find('div [id="step1"]').hide();
                    $(document).find('div [id="step2"]').hide();
                    $(document).find('div [id="step3"]').show();
                    $input = $('#projectNumber');
                    steps = 'projectNumber';
                    $(document).trigger("attachKeyDownEvent");
                    initUI();
                    $('.number').focus();

                    pageIdleInterval();

                    clearTimeout(typingScreeningTimer);
                } else {
                    var message = "Station Barcode doesn't exist.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    clearTimeout(typingScreeningTimer);
                    swal({
                        html: message,
                        timer: 9000,
                        showConfirmButton: false
                    }).then(function () {
                        clearTimeout(typingScreeningTimer);
                        return false;
                    });
                }
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                clearTimeout(typingScreeningTimer);
                swal({
                    html: message,
                    timer: 9000,
                    showConfirmButton: false
                }).then(function () {
                    clearTimeout(typingScreeningTimer);
                    return false;
                });
            });
        }
    },
    pageIdleInterval = function () {
        clearTimeout(typingScreeningTimer);
        typingScreeningTimer = setTimeout(function () {
            $(document).find("#stepH1").show();
            $(document).find("#stepH2").hide();
            $(document).find("#stepH3").hide();

            $(document).find('div [id="step1"]').show();
            $(document).find('div [id="step2"]').hide();
            $(document).find('div [id="step3"]').hide();
            $('#projectBarcode').val("");
            $('#stationBarcode').val("");
            $('.number').val("");
            $input = $('#projectNumber');
            steps = 'projectNumber';
            $(document).trigger("detachKeyDownEvent");
            initUI();
        }, screeningInterval);
    },
    submitScan = function () {
        var stationBarcode = $('#stationBarcode').val();
        var projectNumber = $('#projectBarcode').val();
        var passCode = $('.number').val();

        if (stationBarcode == "" && projectNumber == "" && passCode == "") {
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
                        $(document).find("#stepH1").show();
                        $(document).find("#stepH2").hide();
                        $(document).find("#stepH3").hide();

                        $(document).find('div [id="step1"]').show();
                        $(document).find('div [id="step2"]').hide();
                        $(document).find('div [id="step3"]').hide();
                        $('#projectBarcode').val("");
                        $('#stationBarcode').val("");
                        $('.number').val("");
                        $input = $('#projectNumber');
                        steps = 'projectNumber';
                        $(document).trigger("detachKeyDownEvent");
                        initUI();
                    }
                });
            } else {
                response.message += "<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";

                clearTimeout(typingScreeningTimer);
                swal({
                    html: response.message,
                    timer: 9000,
                    showConfirmButton: false
                }).then(function () {
                    clearTimeout(typingScreeningTimer);
                    return false;
                });
            }
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";

            clearTimeout(typingScreeningTimer);
            swal({
                html: message,
                timer: 9000,
                showConfirmButton: false
            }).then(function () {
                clearTimeout(typingScreeningTimer);
                return false;
            });
        });
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.Scan.onDocumentReady);

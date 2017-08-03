/// <reference path="../../jquery-2.1.1.min.js" />
if (!window.app) {
    window.app = {};
}

window.app.Scan = (function ($) {
    function getParameterByName(name, url) {
        if (!url) {
            url = window.location.href;
        }
        name = name.replace(/[\[\]]/g, "\\$&");
        var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
            results = regex.exec(url);
        if (!results) return null;
        if (!results[2]) return '';
        return decodeURIComponent(results[2].replace(/\+/g, " "));
    }

    var returnUrl = "/EngineerProcessSheetSnapshot?pageName=scan";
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
        pageIdleInterval();
        //on keyup, start the countdown
        $input.on('keyup', function (e) {
            pageIdleInterval();
            if (e.keyCode == 13) {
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
                    }).fail(function (er) {
                        var message = "Error occurred. Query cannot be processed.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                        clearTimeout(typingScreeningTimer);
                        swal({
                            html: message,
                            //title: 'Please click anywhere in the screen to close the popup.',
                            timer: 9000,
                            showConfirmButton: false
                        });
                        pageIdleInterval();
                    });

                } else {
                    var message = "Project Barcode doesn't exist.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    clearTimeout(typingScreeningTimer);
                    swal({
                        html: message,
                        //title: 'Please click anywhere in the screen to close the popup.',
                        timer: 9000,
                        showConfirmButton: false
                    });
                    pageIdleInterval();
                }
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                clearTimeout(typingScreeningTimer);
                swal({
                    html: message,
                    timer: 9000,
                    showConfirmButton: false
                });
                pageIdleInterval();
            });
        } else if (steps == 'stationBarcode') {
            var stationBarcode = $('#stationBarcode').val();
            var projectNumber = $('#projectBarcode').val();



            $.get('/Scan/CheckAppropriateBarCode', { barCode: stationBarcode, projectNumber: projectNumber }, function (response) {
                if (response.success) {
                    //$('.scanned-station').find('.detail-value').text("");
                    //$('.scanned-station').find('.detail-value').text(response.stationName);


                    $.ajax({
                        type: "Get",
                        url: "/Scan/CheckIfScanAtSameStation",
                        data: { stationBarcode: stationBarcode, projectBarcode: projectNumber }
                    }).done(function (response) {
                        if (response.success) {
                            $("#table-list tbody").append('<tr><div class="detail"><td><span class="label">Current Station:</span></td><td><span class="detail-value">' + response.stationName + '</span></td></div></tr><tr class="transparent-part"></tr>');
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
                        } else {
                            var _assembleyLine = stationBarcode.split('-')[0];
                            var message = "You cannot scan this project at " + _assembleyLine.toUpperCase() + " Line station.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                            //var message = "You cannot scan this project this project at this station.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                            clearTimeout(typingScreeningTimer);
                            swal({
                                html: message,
                                timer: 9000,
                                showConfirmButton: false
                            });
                            pageIdleInterval();

                            return;
                        }
                    }).fail(function (response) {
                        var message = "Error occurred. Query cannot be processed.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                        clearTimeout(typingScreeningTimer);
                        swal({
                            html: message,
                            timer: 9000,
                            showConfirmButton: false
                        });
                        pageIdleInterval();
                    });

              
                } else {
                    var message = "Station Barcode doesn't exist.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    clearTimeout(typingScreeningTimer);
                    swal({
                        html: message,
                        timer: 9000,
                        showConfirmButton: false
                    });
                    pageIdleInterval();
                }
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                clearTimeout(typingScreeningTimer);
                swal({
                    html: message,
                    timer: 9000,
                    showConfirmButton: false
                });
                pageIdleInterval();
            });
        }
    },

    pageIdleInterval = function () {

        clearTimeout(typingScreeningTimer);
        typingScreeningTimer = setTimeout(function () {
            if (getParameterByName("pause") == "1") {

            } else {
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

                window.location.href = returnUrl;
            }
        }, screeningInterval);
    },
   submitScan = function (e) {
       var stationBarcode = $('#stationBarcode').val();
       var projectNumber = $('#projectBarcode').val();
       var passCode = $('.number').val();
       var $this = $(this);
       $(document).off('click', '.pad-action');
       if (stationBarcode == "" && projectNumber == "" && passCode == "") {
           $(document).on('click', '.pad-action', submitScan);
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
                       window.location.href = returnUrl;
                   }
               });


           } else {
               response.message += "<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";

               clearTimeout(typingScreeningTimer);
               swal({
                   html: response.message,
                   timer: 9000,
                   showConfirmButton: false
               });
               pageIdleInterval();
           }

           $(document).on('click', '.pad-action', submitScan);
       }).fail(function (err) {
           $(document).on('click', '.pad-action', submitScan);
           var message = "Error occurred. Query cannot be processed.<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";

           clearTimeout(typingScreeningTimer);
           swal({
               html: message,
               timer: 9000,
               showConfirmButton: false
           });
           pageIdleInterval();
       });
   };
    return {
        onDocumentReady: onDocumentReady,
        pageIdleInterval: pageIdleInterval,
    };

}(jQuery));

jQuery(app.Scan.onDocumentReady);

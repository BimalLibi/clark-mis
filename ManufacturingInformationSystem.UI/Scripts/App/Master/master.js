/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.master = (function ($) {
    var onDocumentReady = function () {
        initEvent();
    },
    initEvent = function () {
        $(document).on('click', ".btn-on-off-bulb", fnOnOffBulb);
        $(document).on('click', "#btn-sync-bulb", fnSyncData);
     
    },
    fnSyncData = function (e) {
        e.preventDefault();
        swal({
            text: "Are you sure you want to synchronize the andon status",
            showCancelButton: true,
            confirmButtonClass: "btn-danger",
            confirmButtonText: 'Yes',
            cancelButtonText: 'No'
        }).then(function (isConfirm) {
            if (isConfirm) {
                $.ajax({
                    type: 'GET',
                    url: '/Master/SynchronizeBulb',
                    contentType: "application/json;charset=utf-8"
                }).done(function (response1) {
                    var response = response1.success;
                    if (response) {
                        swal({
                            text: "Successful",
                            showCancelButton: false,
                            confirmButtonClass: 'btn-danger waves-effect waves-light'
                        });
                    }
                    else {
                        swal({
                            text: "Unsuccessful",
                            showCancelButton: false,
                            cancelButtonClass: 'btn-secondary waves-effect',
                            confirmButtonClass: 'btn-danger waves-effect waves-light'
                        });
                    }
                });
            }
        });
    },
    fnOnOffBulb = function (e) {
        e.preventDefault();
        var isBulbOn = $('.btn-on-off-bulb').is(':checked');
        var textMessage = "Are you sure you want to turn on all bulbs?";
        if (!isBulbOn) {
            textMessage= "Are you sure you want to turn off all bulbs?";
        }
        swal({
            text: textMessage,
            showCancelButton: true,
            confirmButtonClass: "btn-danger",
            confirmButtonText: 'Yes',
            cancelButtonText: 'No'
        }).then(function (isConfirm) {
            if (isConfirm) {
                $.ajax({
                    type: 'POST',
                    url: '/Master/OnOffBulb',
                    data: JSON.stringify({ isBulbOn: isBulbOn }),
                    contentType: "application/json;charset=utf-8"
                }).done(function (response) {
                    if (response.success) {
                        $(this).addClass("active");
                        if (isBulbOn) {
                                swal({
                                    text: "All bulbs are turned on successfully",
                                    showCancelButton: false,
                                    confirmButtonClass: 'btn-danger waves-effect waves-light'
                                });
                        }
                        else {
                            swal({
                                text: "All bulbs are turned off successfully",
                                showCancelButton: false,
                                confirmButtonClass: 'btn-danger waves-effect waves-light'
                            });
                        }
                    }
                });
            }
        });
    },

    fnStartShift = function () {
        var isStartShift = $('.btn-start-end-shift').is(':checked');
        var textMessage = "Are you sure you want to Start the Shift?";
        if (!isStartShift)
        {
            "Are you sure you want to End the Shift?";
        }
        swal({
            text: textMessage,
            showCancelButton: true,
            confirmButtonClass: "btn-danger",
            confirmButtonText: 'Yes',
            cancelButtonText: 'No'
        }).then(function (isConfirm) {
            if (isConfirm) {
                $.ajax({
                    type: 'POST',
                    url: '/AndOn/StartEndShift',
                    data: JSON.stringify({ isStartShift: isStartShift }),
                    contentType: "application/json;charset=utf-8"
                }).done(function (response1) {
                    var response = response1.result;
                    if (response.Output) {
                        if (response.Output) {
                            if (isStartShift) {
                                $(this).addClass("active");
                                swal({
                                    text: "Shift started successfully",
                                    showCancelButton: false,
                                    confirmButtonClass: 'btn-danger waves-effect waves-light'
                                });
                            }
                            else {
                                $(this).removeClass("active");
                                swal({
                                    text: "Shift ended successfully",
                                    showCancelButton: false,
                                    confirmButtonClass: 'btn-danger waves-effect waves-light'
                                });
                            }
                        }
                    }
                    else {
                        swal({
                            text: response.Message,
                            showCancelButton: false,
                            cancelButtonClass: 'btn-secondary waves-effect',
                            confirmButtonClass: 'btn-danger waves-effect waves-light'
                        });
                    }
                });
            }
        });
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.master.onDocumentReady);

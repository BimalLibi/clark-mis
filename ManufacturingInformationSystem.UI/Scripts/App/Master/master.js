/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.master = (function ($) {
    var overlay;
    var locationData = [];
    var blinkLocation = [];
    var selectedCategory = "";
    var selectedIssueLevel = "";
  
   
    var onDocumentReady = function () {
       
        //initUI();

        initEvent();
    },
    initEvent = function () {
        //$(document).on('click', '.andon-btn', fnShowLocationMapToPopup);
      
        $(document).on('click', "#btnStart", fnStartShift);
        $(document).on('click', ".#btnStop", fnEndShift);
     
    },
    //initUI = function () {
       
    //    fnGetLocaionMap();
    //    loadLocationMapData();
    //},
    
    
    fnStartShift = function (e) {
        e.preventDefault();
        var isStartShift = true;
        //if ($(this).hasClass("active")) {
        //    isStartShift = false;
        //}
        var textMessage = "Are you sure you want to Start the Shift?";
        //if (!isStartShift)
        //{
        //    textMessage = "Are you sure you want to End the Shift?";
        //}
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
    },
    fnEndShift = function (e) {
        e.preventDefault();
        var isStartShift = false;
        //if ($(this).hasClass("active")) {
        //    isStartShift = false;
        //}
        var textMessage = "Are you sure you want to End the Shift?";
        //if (!isStartShift)
        //{
        //    textMessage = "Are you sure you want to End the Shift?";
        //}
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
            $('#warning-box .mb-content').empty();
            $('#warning-box .mb-content').html(message);
            $('#warning-box').addClass('open');
            $('#warning-box #btn-Ok');
        }
    };

    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.master.onDocumentReady);

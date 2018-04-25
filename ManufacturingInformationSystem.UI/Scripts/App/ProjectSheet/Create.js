/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.ProjectSheetCreate = (function ($) {
    var arrHolidayDate = [];
    var typingTimer;                //timer identifier
    var doneTypingInterval = 300;  //time in ms, 2 second for example
    var $input = $(document).find('#configNumberOfDays');

    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $.get('/ProjectSheet/GetHolidayList', function (response) {
            $.each(response, function (index, val) {
                arrHolidayDate.push(val);
            });
            //console.log(arrHolidayDate[0]);
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
            return false;
        });

        //on keyup, start the countdown
        $input.on('keyup', function (e) {
            clearTimeout(typingTimer);
            typingTimer = setTimeout(function () {
                numberOfDaysToAdd = $('#configNumberOfDays').val();

                if (!numberOfDaysToAdd) {
                    return;
                }

                //console.log("numberOfDaysToAdd: " + numberOfDaysToAdd);
                $.post('/ProjectSheet/UpdateConfigNumberOfDays', { day: !numberOfDaysToAdd ? 0 :numberOfDaysToAdd }, function (response) {
                    if (response.success) {
                        var selectedPlannedDate = $('#PlannedSetDate').val();
                        fnSetPlannedOfflineDate(selectedPlannedDate);
                    }
                    else {
                        errorBox(response.message);
                        //$('#configNumberOfDays').val(numberOfDaysToAdd);
                    }
                }).fail(function (err) {
                    var message = "Error occurred. Query cannot be processed.";
                    errorBox(message);
                    return false;
                });
            }, 300);
        });
        //on keydown, clear the countdown
        $input.on('keydown', function () {
            clearTimeout(typingTimer);
        });

        $(document).on('click', '.btn-submit', fnSave);
        $(document).on('click', '.btnCancel', function () {

            var page = getPageNumberOfPreviousPage();
            var url = "/ProjectSheet";
            if (page > 1) {
                url = "/ProjectSheet?pageNumber=" + parseInt(page);
            }
            window.location = url;
        });


        $(document).on('change', '#PlannedSetDate', function (e) {
            e.preventDefault();
            var selectedPlannedDate = $(this).val();
            fnSetPlannedOfflineDate(selectedPlannedDate);
        });
        $("#success-box").find(".mb-control-close").on('click', function (e) {
            e.preventDefault();
            var page = getPageNumberOfPreviousPage();
            var url = "/ProjectSheet";
            if (page > 1) {

                url = "/ProjectSheet?pageNumber=" + parseInt(page);
            }
            window.location = url;
        });

    },
    getPageNumberOfPreviousPage = function () {
        var page = 1;
        if (/[?&]pageNumber=/.test(location.search)) {
            page = parseInt(getParameterByName("pageNumber"));
        }

        if (page == undefined || page == "") {
            page = 1;
        }
        return page;
    },
    getParameterByName = function (name, url) {
        if (!url) url = window.location.href;
        name = name.toLowerCase().replace(/[\[\]]/g, "\\$&");
        var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url.toLowerCase());
        if (!results) return null;
        if (!results[2]) return '';
        return decodeURIComponent(results[2].replace(/\+/g, " "));
    },

    initUI = function () {


        $(document).find(".date").datepicker({
            format: applicationConfig.datePickerFormat,
            autoclose: true
        });

    },
    fnSetPlannedOfflineDate = function (selectedPlannedDate) {
        if (!selectedPlannedDate) {
            return;
        }

        var noOfDaysToAdd="";
        var truckModelCategoryName = $("#truckModelCategoryName").val();

        if (truckModelCategoryName === "hvline") {
            noOfDaysToAdd = $("#hvLineOfflineNumberOfDays").val();
        } else if (truckModelCategoryName === "lvline") {
            noOfDaysToAdd = $("#lvLineOfflineNumberOfDays").val();
        } else {
            noOfDaysToAdd = $("#cl3LineOfflineNumberOfDays").val();
        }

        if (!noOfDaysToAdd) {
            return;
        }
        var addedDays = noOfDaysToAdd;
        var plannedOfflineDate = new Date(selectedPlannedDate);

        /* plannedOfflineDate.setDate(plannedOfflineDate.getDate() + parseInt(numberOfDaysToAdd));
         if (plannedOfflineDate.getDay() == 6) {
             plannedOfflineDate.setDate(plannedOfflineDate.getDate() + 1);
             addedDays += 1;
         };
         if (plannedOfflineDate.getDay() == 0) {
             plannedOfflineDate.setDate(plannedOfflineDate.getDate() + 1);
             addedDays += 1;
         }*/

        for (var i = 1; i <= parseInt(noOfDaysToAdd); i++) {
            plannedOfflineDate.setDate(plannedOfflineDate.getDate() + 1);
            if (isThisDayHoliday(plannedOfflineDate)) {
                plannedOfflineDate.setDate(plannedOfflineDate.getDate() + 1);
            }

            if (plannedOfflineDate.getDay() == 6) {
                plannedOfflineDate.setDate(plannedOfflineDate.getDate() +1);
                    addedDays += 1;
            };
            if (plannedOfflineDate.getDay() == 0) {
                plannedOfflineDate.setDate(plannedOfflineDate.getDate() +1);
                    addedDays += 1;
            }
        }



        var month = (plannedOfflineDate.getMonth() + 1) < 10 ? "0" + (plannedOfflineDate.getMonth() + 1) : plannedOfflineDate.getMonth() + 1;
        var day = plannedOfflineDate.getDate() < 10 ? "0" + plannedOfflineDate.getDate() : plannedOfflineDate.getDate();
        var year = plannedOfflineDate.getFullYear();
        var offlineDate = month + "/" + day + "/" + year;

        //var _dd = parseInt(day);
        //$.each(arrHolidayDate[0], function (i, v) {
        //    if (v == offlineDate) {
        //        if (plannedOfflineDate.getDate() + 1 == 1) {
        //            _dd = 1;
        //            if (plannedOfflineDate.getMonth() + 2 == 1) {
        //                month = 1;
        //                year += 1;
        //            }
        //        } else {
        //            _dd += 1;
        //        }
        //    }

        //});

        //var newPlannedOfflineDate = new Date(month + "/" + _dd + "/" + year);

        $('#PlannedOfflineDate').datepicker("setDate", plannedOfflineDate);
        //$('#PlannedOfflineDate').val();

    },
    isThisDayHoliday = function (date) {
        var yes = false;
        $.each(arrHolidayDate[0], function (index, holiday) {
            var _hDay = new Date(holiday);
            if (_hDay-date==0) {
                yes = true;
                return false;
            }
        });
        return yes;
    },
    validatePlannedDate = function () {
        var plannedSetDate = new Date($('#PlannedSetDate').val());
        var offlineDate = new Date($('#PlannedOfflineDate').val());

        $.each(arrHolidayDate[0], function (i, v) {
            if (new Date(v) == plannedSetDate) {
                warningBox("Date selected for Planned Set date is a holiday. Please select another date.");
                return false;
            }

            if (new Date(v) == offlineDate) {
                warningBox("Date selected for Planned Offline date is a holiday. Please select another date.");
                return false;
            }

        });
        if (new Date($('#PlannedSetDate').val()) > new Date($('#PlannedOfflineDate').val())) {
            warningBox("Planned Offline date cannot be less than planned set date");
            return false;
        }

        if (new Date($('#PlannedSetDate').val()).getDay() == 6 || new Date($('#PlannedSetDate').val()).getDay() == 0) {
            warningBox("Date selected for Planned Set date is a holiday. Please select another date.");
            return false;
        };

        if (new Date($('#PlannedOfflineDate').val()).getDay() == 6 || new Date($('#PlannedOfflineDate').val()).getDay() == 0) {
            warningBox("Date selected for Planned Offline date is a holiday. Please select another date.");
            return false;
        }

        return true;
    },
    fnSave = function (e) {
        e.preventDefault();
        jQuery.ajaxSettings.traditional = false;
        var form = $("#frmProjectSheet");
        if (!form.valid()) {
            return;
        }

        if (!validatePlannedDate()) {
            return;
        };
        $.ajax({
            type: 'POST',
            url: '/ProjectSheet/Save',
            //contentType: "application/json; charset=utf-8",
            data: form.serialize(), //JSON.stringify(model),
            //dataType: "json"
        }).done(function (response) {
            var message = response.message;

            if (response.success) {
                successBox(message);
                //setTimeout(function () {
                //    $('#success-box').removeClass('open');
                //    window.location.href = "/ProjectSheet/Index";
                //}, 1000);
            }
            else {
                if (message.toLowerCase().indexOf("error") != -1) {
                    errorBox(message);
                } else {
                    $('#loadingDiv').hide();
                    warningBox(message);
                }
            }
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
            return false;
        });
    },
    errorBox = function (message) {
        $('#error-box .mb-content').empty();
        $('#error-box .mb-content').html(message);
        $('#error-box').addClass('open');
    },
    successBox = function (message) {
        $('#success-box .mb-content').empty();
        $('#success-box .mb-content').html(message);
        $('#success-box').addClass('open');
    },
    warningBox = function (message) {
        $('#warning-box-2 .mb-content').empty();
        $('#warning-box-2 .mb-content').html(message);
        $('#warning-box-2').addClass('open');

        //$('#warning-box .btn-Ok').data("param", JSON.stringify(param));
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.ProjectSheetCreate.onDocumentReady);

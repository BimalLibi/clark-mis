
window.app = window.app || {};
window.app.processSheetCTWTSchedule = window.app.processSheetCTWTSchedule || {};

window.app.processSheetCTWTSchedule = (function ($) {
    var targetElement = {};
    var projectSheetId = '';
    var overlay;
    var $passcode;
    var $passcodeOnly;
    var clickFrom = "";

    var init = function (paramElement) {
        targetElement = paramElement;
        $(document).find("#ChangePickListPopUp").hide();
        ajaxLoader();
        initEvent();
    }

    var initEvent = function () {
        $(document).on('click', '.lists li', fnCanOpenViewDetails);
        $(targetElement).on('click', '#back', fnBack);
        $("#passcode-overlay").on('click', '#back-passcode', fnBackPassCode);
        $(targetElement).on('click', '.stage-col', fnOpenPassCodePopUp);
        $(document).find("#ChangePickListPopUp").on('click', '.btn-close-picklist-modal', fnCloseChangePickListPopup);
        $(document).find("#ChangePickListPopUp").on('click', '.btn-picklist-change, .btn-undo-picklist-status', fnChangePickListStatus);

        $passcode = $(document).find('.passcode-wrapper #passcode');
        $passcodeOnly = $(document).find('.passcode-wrapper #passcodeOnly');

        $(window).on("app.processSheetCTWTSchedule.validatePasscode", function (e, args) {
            e.preventDefault();
            if (clickFrom == "picklist") {
                fnValidatePassCode(args.passcode, args.sender);
            } else if (clickFrom == "print") {
                fnValidatePassCodeForPrint(args.passcode);
            }
        });

        $passcode.keypress(function (e) {
            if (e.which === 13) {
                if (clickFrom == "picklist") {
                    fnValidatePassCode($passcode.val(), $passcode);
                }
            }
        });

        $(document).on('click', '#validate-passcode-mobile-view', function (e) {
            e.preventDefault();
            if (clickFrom == "picklist") {
                fnValidatePassCode($passcodeOnly.val(), $passcodeOnly);
            }
        });

        $passcodeOnly.keypress(function (e) {
            if (e.which === 13) {
                if (clickFrom == "picklist") {
                    fnValidatePassCode($passcodeOnly.val(), $passcodeOnly);
                }
            }
        });

        $(document).on('click', '.print-btn', fnOpenPassCodePopUp);
    }

    var ajaxLoader = function () {
        if ($('#loadingDiv').length == 0) {
            $('body').append($('<div id = "loadingDiv"><i class="fa fa-refresh fa-spin fa-3x fa-fw"></i><span class="sr-only">Loading...</span>'));
        }
        $('#loadingDiv').css("width", $('body').width());
        $('#loadingDiv').css("height", $('body').height());

        $('#loadingDiv').hide();  // hide it initially
        $(document).ajaxStart(function () {
            $('#loadingDiv').css("width", $('body').width());
            $('#loadingDiv').css("height", $('body').height());
            $('html, body').css({ 'overflow': 'hidden', 'height': '100%' });
            $('#loadingDiv').show();
        })
        $(document).ajaxStop(function () {
            $('#loadingDiv').hide();
            $('html, body').removeAttr('style');
        });
    };

    var fnProcessCTWTScheduleDetail = function (el) {
        $(targetElement).find('div .table-detail').html('');
        overlay = document.querySelector(targetElement);
        toggleOverlay();
        $('html, body').addClass('noScroll');
        $(targetElement).find('#projectSheetId').val(projectSheetId);
        $(targetElement).find('#projectSheetData').html($(el).children().find('span.project').html().trim());
        fnGetCTWTSchedulePicklist();
    }

    var fnCanOpenViewDetails = function (e) {
        e.preventDefault();
        projectSheetId = $(this).attr('data-id');
        if (projectSheetId == 'undefined' || !projectSheetId) {
            return;
        }
        var that = this;
        $.get('/processSheetCTWTSchedule/CanOpenViewDetails', { projectSheetId: projectSheetId }, function (response) {
            if (response.success) {
                if (response.data) {
                    fnProcessCTWTScheduleDetail(that);
                }
                else {                    
                    var message = "<span style='font-weight:bold'>OP</span> stage must be complete in order to view <span style='font-weight:bold'>CTWT</span> project details.</span>" +
                        "<br/ ><br /><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    swal({
                        html:  message,
                        timer: 10000,
                        width: 400,
                        showConfirmButton: false
                    });
                }
            }
            else {
                var message = response.message +
                    "<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                swal({
                    html: message,
                    timer: 10000,
                    width: 300,
                    showConfirmButton: false
                });
            }
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            swal({
                text: message,
                width: 300,
                showCancelButton: true,
                cancelButtonClass: 'btn-secondary waves-effect',
                confirmButtonClass: 'btn-danger waves-effect waves-light'
            });
            return false;
        });
    }

    var fnValidatePassCodeForPrint = function (passcodeArg) {
        var passcodeValue = passcodeArg;
        if (passcodeValue === "") {
            return;
        }
        $.post('/processSheetSubSchedule/ValidatePasscodeForPrint?passCode=' + passcodeValue)
            .done(function (response) {
                if (response.success) {
                    $('#passcode-overlay').removeClass("open");
                    $('#passcode-overlay').addClass("close");
                    overlay = document.querySelector(targetElement);
                    toggleOverlay();
                    window.open('/processSheetCTWTSchedule/WIPTraveler?projectSheetId=' + projectSheetId, '_blank');
                } else {
                    var message = response.message +
                        "<br/ ><br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    swal({
                        html: message,
                        timer: 10000,
                        width: 300,
                        showConfirmButton: false
                    });
                }
            });
    }

    var fnValidatePassCode = function (passcodeArg, $sender) {
        var passcodeValue = passcodeArg;
        if (passcodeValue === "") {
            return;
        }

        $.post('/EngineerProcessSheetSnapShot/ValidatePasscode?passCode=' + passcodeValue)
            .done(function (response) {
                if (response.success) {
                    $('#passcode-overlay').removeClass("open");
                    $('#passcode-overlay').addClass("close");
                    overlay = document.querySelector(targetElement);
                    toggleOverlay();
                    fnOpenChangePickListPopUp();
                } else {
                    var message = response.message +
                        "<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    swal({
                        html: message,
                        timer: 10000,
                        width: 300,
                        showConfirmButton: false
                    });
                }
            });
    };

    var fnGetCTWTSchedulePicklist = function () {
        $.get('/processSheetCTWTSchedule/GetCTWTSchedulePicklistViewByProject', { projectSheetId: projectSheetId }, function (response) {
            $(targetElement).find('div .table-detail').html(response);
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            swal({
                text: message,
                width: 300,
                showCancelButton: true,
                cancelButtonClass: 'btn-secondary waves-effect',
                confirmButtonClass: 'btn-danger waves-effect waves-light'
            });
            return false;
        });
    }

    var fnOpenPassCodePopUp = function (e) {
        e.preventDefault();

        $('#ctwtschedule-picklist').removeClass("open");
        $('#ctwtschedule-picklist').addClass("close");

        overlay = document.querySelector('#passcode-overlay');
        toggleOverlay();

        $('#passcode').val('');
        clickFrom = $(this).attr("data-from");
        if (clickFrom == "picklist") {
            var lineId = $(this).attr("data-id");
            var stageId = $(this).attr("data-stageid");
            var stageName = $(this).attr("data-stagename");
            var isCompleted = $(this).attr("data-iscompleted");

            var el = $(document).find("#ChangePickListPopUp");
            el.find("#hdnId").val(lineId);
            el.find("#hdnStageId").val(stageId);
            el.find("#hdnStageName").val(stageName);
            if (isCompleted === "True") {
                el.find(".btn-picklist-change").attr("disabled", "disabled");
                el.find(".btn-undo-picklist-status").removeAttr("disabled");
                el.find("#txtCurrentStatus").html("Current Status: <strong style='color: #4d9447; font-weight:800'>Completed</strong>");
            }
            else {
                el.find(".btn-undo-picklist-status").attr("disabled", "disabled");
                el.find(".btn-picklist-change").removeAttr("disabled");
                el.find("#txtCurrentStatus").html("Current Status: <strong style='color: #da0808; font-weight:800'>No Action</strong>");
            }
        }
    }

    var fnOpenChangePickListPopUp = function () {
        $(document).find("#ChangePickListPopUp").show();
    }

    var fnChangePickListStatus = function (e) {
        e.preventDefault();
        var isCompleted;

        if ($(this).hasClass('btn-picklist-change')) {
            isCompleted = true;
        }
        else if ($(this).hasClass('btn-undo-picklist-status')) {
            isCompleted = false;
        }
        var el = $(document).find("#ChangePickListPopUp");
        var lineId = el.find("#hdnId").val();
        var stageId = el.find("#hdnStageId").val();
        var stageName = el.find("#hdnStageName").val();
        var passCode = $passcode.val() || "";

        if (lineId == null || projectSheetId == null) {
            return;
        }

        var pickList = {};
        pickList.Id = lineId;
        pickList.IsCompleted = isCompleted;
        pickList.CTWTScheduleProcessingStageId = stageId;
        pickList.CTWTScheduleProcessingStageName = stageName;
        pickList.ProjectSheetId = projectSheetId;
        pickList.PassCode = passCode;

        $.post("/processSheetCTWTSchedule/ChangeCTWTSchedulePicklistStatus", pickList)
            .done(function (response) {
                if (response.success) {
                    fnGetCTWTSchedulePicklist();
                } else {
                    var message = response.message + "<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    swal({
                        html: message,
                        timer: 10000,
                        width: 300,
                        showConfirmButton: false
                    });
                }
            });

        el.hide();
    }

    var fnCloseChangePickListPopup = function (e) {
        e.preventDefault();
        $(document).find("#ChangePickListPopUp").hide();
    }

    var fnBack = function (e) {
        e.preventDefault();
        toggleOverlay();
        $('html, body').removeClass('noScroll');
    };

    var fnBackPassCode = function (e) {
        e.preventDefault();
        $('#passcode-overlay').removeClass("open");
        $('#passcode-overlay').addClass("close");
        overlay = document.querySelector(targetElement);
        toggleOverlay();
    };

    var transEndEventNames = {
        'WebkitTransition': 'webkitTransitionEnd',
        'MozTransition': 'transitionend',
        'OTransition': 'oTransitionEnd',
        'msTransition': 'MSTransitionEnd',
        'transition': 'transitionend'
    };

    var transEndEventName = transEndEventNames[Modernizr.prefixed('transition')];
    var support = { transitions: Modernizr.csstransitions };

    function toggleOverlay() {
        if (classie.has(overlay, 'open')) {
            classie.remove(overlay, 'open');
            classie.add(overlay, 'close');
            var onEndTransitionFn = function (ev) {
                if (support.transitions) {
                    if (ev.propertyName !== 'visibility') return;
                    this.removeEventListener(transEndEventName, onEndTransitionFn);
                }
                classie.remove(overlay, 'close');
            };
            if (support.transitions) {
                overlay.addEventListener(transEndEventName, onEndTransitionFn);
            }
            else {
                onEndTransitionFn();
            }
        }
        else if (!classie.has(overlay, 'close')) {
            classie.add(overlay, 'open');
        } else {
            classie.add(overlay, 'open');
        }
    }

    return {
        init: init
    }
})(jQuery);

var $j = jQuery;

$j(function () {

    var dials = $j(".passcode-dials ol li");
    var index;
    var number = $j(".passcode-keypad-wrapper #passcode");
    var passcodeLength = $j("#passcodeLength").val();
    var total;
    var $passcode = $(document).find('.passcode-wrapper #passcode');

    dials.click(function () {

        index = dials.index(this);
        if (index == 9) {
            number.val(number.val() + "*");

        } else if (index == 10) {
            number.val(number.val() + "0");

        } else if (index == 11) {
            number.val(number.val() + "#");

        } else if (index == 12) {
            number.val("");

        } else if (index == 13) {
            total = number.val();
            total = total.slice(0, -1);
            number.val("").val(total);

        } else if (index == 14) {//when done is click            
            $(window).trigger("app.processSheetCTWTSchedule.validatePasscode", [{
                passcode: $passcode.val(),
                sender: $passcode
            }]);

        } else {
            var value = index + 1;
            var dataLength = number.val().length;
            if (dataLength < parseInt(passcodeLength)) {
                number.val(number.val() + value);
            }
        }
    });
});

jQuery(app.processSheetCTWTSchedule.init("#ctwtschedule-picklist"));
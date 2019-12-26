
window.app = window.app || {};
window.app.processSheetMaterials = window.app.processSheetMaterials || {};

window.app.processSheetMaterials = (function ($) {
    var targetElement = {};
    var projectSheetId = '';
    var overlay;
    var $passcode;
    var $passcodeOnly;

    var init = function (paramElement) {
        targetElement = paramElement;
        $(document).find("#ChangePickListPopUp").hide();
        ajaxLoader();
        initEvent();
    }

    var initEvent = function () {
        $("#passcode-overlay").on('click', '#back-passcode', fnBackPassCode);
        $(targetElement).on('click', '.stage-kitted', fnOpenPassCodePopUp);
        $(targetElement).find("#ChangePickListPopUp").on('click', '.btn-close-picklist-modal', fnCloseChangePickListPopup);
        $(targetElement).find("#ChangePickListPopUp").on('click', '.btn-picklist-change, .btn-undo-picklist-status', fnChangeMaterialsStatus);

        $passcode = $(document).find('.passcode-wrapper #passcode');
        $passcodeOnly = $(document).find('.passcode-wrapper #passcodeOnly');

        $(window).on("app.processSheetMaterials.validatePasscode", function (e, args) {
            e.preventDefault();
            fnValidatePassCode(args.passcode, args.sender);
        });

        $passcode.keypress(function (e) {
            if (e.which === 13) {
                fnValidatePassCode($passcode.val(), $passcode);
            }
        });

        $(document).on('click', '#validate-passcode-mobile-view', function (e) {
            e.preventDefault();
            fnValidatePassCode($passcodeOnly.val(), $passcodeOnly);
        });

        $passcodeOnly.keypress(function (e) {
            if (e.which === 13) {
                fnValidatePassCode($passcodeOnly.val(), $passcodeOnly);
            }
        });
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
                    fnGetMaterialsStageStatus();
                } else {
                    var message = response.message +
                        "<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    swal({
                        html: message,
                        timer: 10000,
                        showConfirmButton: false
                    });
                }
            });
    };

    var fnOpenPassCodePopUp = function (e) {
        e.preventDefault();
        overlay = document.querySelector('#passcode-overlay');
        toggleOverlay();
      
        $('#passcode').val('');
        projectSheetId = $(this).parents('li:first').attr('data-id');
        var stageId = $(this).attr("data-stageid");
        var stageName = $(this).attr("data-stagename");
        var el = $(targetElement).find("#ChangePickListPopUp");
        el.find("#hdnStageId").val(stageId);
        el.find("#hdnStageName").val(stageName);
    }

    var fnGetMaterialsStageStatus = function () {
        var el = $(targetElement).find("#ChangePickListPopUp");
        var materialStageStatus = {};
        materialStageStatus.ProjectSheetId = projectSheetId;
        materialStageStatus.MaterialsProcessingStageId = el.find("#hdnStageId").val();

        $.post('/ProcessSheetMaterials/GetMaterialsStageStatus', materialStageStatus)
            .done(function (response) {
                if (response.success) {
                    $('#passcode-overlay').removeClass("open");
                    $('#passcode-overlay').addClass("close");
                    overlay = document.querySelector(targetElement);
                    toggleOverlay();
                    if (response.data) {
                        el.find("#hdnId").val(response.data.Id);
                        if (response.data.IsCompleted) {
                            el.find(".btn-picklist-change").attr("disabled", "disabled");
                            el.find(".btn-undo-picklist-status").removeAttr("disabled");
                            el.find("#txtCurrentStatus").html("Current Status: <strong style='color: #4d9447; font-weight:800'>Completed</strong>");
                        }
                        else {
                            el.find(".btn-undo-picklist-status").attr("disabled", "disabled");
                            el.find(".btn-picklist-change").removeAttr("disabled");
                            el.find("#txtCurrentStatus").html("Current Status: <strong style='color: #da0808; font-weight:800'>No Action</strong>");
                        }
                        fnOpenChangePickListPopUp();
                    } else {
                        var message = "Returned data is empty." +
                            "<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                        swal({
                            html: message,
                            timer: 10000,
                            showConfirmButton: false
                        });
                    }
                    
                } else {
                    var message = response.message +
                        "<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    swal({
                        html: message,
                        timer: 10000,
                        showConfirmButton: false
                    });
                }
            });
    }

    var fnOpenChangePickListPopUp = function () {
        $(document).find("#ChangePickListPopUp").show();
    }

    var fnChangeMaterialsStatus = function (e) {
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

        var materialStageStatus = {};
        materialStageStatus.Id = lineId;
        materialStageStatus.IsCompleted = isCompleted;
        materialStageStatus.MaterialsProcessingStageId = stageId;
        materialStageStatus.MaterialsProcessingStageName = stageName;
        materialStageStatus.ProjectSheetId = projectSheetId;
        materialStageStatus.PassCode = passCode;

        $.post("/ProcessSheetMaterials/ChangeMaterialsStageStatus", materialStageStatus)
            .done(function (response) {
                if (response.success) {
                    $(document).find("#ChangePickListPopUp").hide();
                } else {
                    var message = response.message + "<br/ ><br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    swal({
                        html: message,
                        timer: 10000,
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
            $(window).trigger("app.processSheetMaterials.validatePasscode", [{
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

jQuery(app.processSheetMaterials.init("#div-materials"));
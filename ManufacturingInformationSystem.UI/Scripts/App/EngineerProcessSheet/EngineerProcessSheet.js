/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.engineerProjectSheet = (function ($) {
    var onDocumentReady = function () {
        initEvent();
    },
    initEvent = function () {
        $(document).on('click', '.lists li', fnDetail);
        $(document).on('click', '#back', fnBack);
        $(document).on('click', '#detail-planned-goals .list-title', fnLoadData);
        $(document).on('click', '#refreshPickList', function (e) {
            e.preventDefault();
            var projectSheetId = $('#detail-planned-goals').find('#projectSheetId').val();
            var url = "/EngineerProcessSheetSnapShot/GetPickListByProjectSheet";
            fnGetData(url, projectSheetId);
        });
        $(document).on('click', '#refreshCBOM', function (e) {
            e.preventDefault();
            var projectSheetId = $('#detail-planned-goals').find('#projectSheetId').val();
            var url = "/EngineerProcessSheetSnapShot/GetCBOMByProjectSheet";
            fnGetData(url, projectSheetId);
        });
        $(document).on('click', '#refreshVariantOption', function (e) {
            e.preventDefault();
            var projectSheetId = $('#detail-planned-goals').find('#projectSheetId').val();
            var url = "/EngineerProcessSheetSnapShot/GetVariantOptionsByProjectSheet";
            fnGetData(url, projectSheetId);
        });
    },
    fnLoadData = function (e) {
        e.preventDefault();
        var detailOption = $(this).text();
        var projectSheetId = $('#detail-planned-goals').find('#projectSheetId').val();
        var url = "";

        if (detailOption == "Variant Option") {
            url = "/EngineerProcessSheetSnapShot/GetVariantOptionsByProjectSheet";
        } else if (detailOption == "CBOM") {
            url = "/EngineerProcessSheetSnapShot/GetCBOMByProjectSheet";
        } else if (detailOption == "Pick List") {
            url = "/EngineerProcessSheetSnapShot/GetPickListByProjectSheet";
        }

        fnGetData(url, projectSheetId);
    },
    fnGetData = function (url, projectSheetId) {
        $.get(url, { projectSheetId: projectSheetId }, function (response) {
            $(document).find('div .table-detail').html('');
            $(document).find('div .table-detail').html(response);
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
    },
    fnBack = function (e) {
        e.preventDefault();
        var nextPage = '.' + $(this).attr('data-url');
        var currentState = $(this).attr('state-for');

        if ($(this).attr('data-url') == "first-page") {
            //$(currentState).show();
            //$('#detail-planned-goals').hide();
            toggleOverlay();
        } else {

        }

    },
    fnDetail = function (e) {
        e.preventDefault();
        var projectNumber = $(this).find('span[data-id]').attr('data-id');
        var currentStateId = '#' + $(this).parent().attr('state-for');

        //$(currentStateId).hide();

        $(document).find('div .table-detail').html('');
        //$('#detail-planned-goals').show();
        toggleOverlay();
        $('#detail-planned-goals').find('#projectSheetId').val(projectNumber);
        $('#detail-planned-goals').find('#back').attr('state-for', currentStateId);
    };

    var
		overlay = document.querySelector('#detail-planned-goals');
    transEndEventNames = {
        'WebkitTransition': 'webkitTransitionEnd',
        'MozTransition': 'transitionend',
        'OTransition': 'oTransitionEnd',
        'msTransition': 'MSTransitionEnd',
        'transition': 'transitionend'
    },
    transEndEventName = transEndEventNames[Modernizr.prefixed('transition')],
    support = { transitions: Modernizr.csstransitions };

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
        }
    }

    return {
        onDocumentReady: onDocumentReady,
    };
}(jQuery));

jQuery(app.engineerProjectSheet.onDocumentReady);

/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.andonlocationmap = (function ($) {
    var overlay;
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $(document).on('click', '.andon-btn', fnGetLocaionMap);
        $(document).on('click', '.grid-circle', fnGetCategoryNColor);
    },
    initUI = function () {
    },
    fnGetLocaionMap = function () {
        overlay = document.querySelector('#andOnLocationMap');
        $.get('/AndOn/AndOnLocationMap', function (response) {
            $('#andOnLocationMap').html('');
            $('#andOnLocationMap').html(response);
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            //swal({
            //    text: message,
            //    showCancelButton: true,
            //    cancelButtonClass: 'btn-secondary waves-effect',
            //    confirmButtonClass: 'btn-danger waves-effect waves-light'
            //});
            return false;
        });
        toggleOverlay();
    },

    fnGetCategoryNColor = function () {
        overlay = document.querySelector('#andOnPopUp');
        $.get('/AndOn/GetCategoryAndColor', function (response) {
            $('#andOnPopUp').html('');
            $('#andOnPopUp').html(response);
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            //swal({
            //    text: message,
            //    showCancelButton: true,
            //    cancelButtonClass: 'btn-secondary waves-effect',
            //    confirmButtonClass: 'btn-danger waves-effect waves-light'
            //});
            return false;
        });
        toggleOverlay();
    },
    toggleOverlay = function() {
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

            $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
        }
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.andonlocationmap.onDocumentReady);

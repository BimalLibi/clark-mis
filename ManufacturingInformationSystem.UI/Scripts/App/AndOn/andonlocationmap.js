/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.andonlocationmap = (function ($) {
    var overlay;

    var selectedCategory = "";
    var selectedIssueLevel = "";
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $(document).on('click', '.andon-btn', fnGetLocaionMap);
        $(document).on('click', '.grid-circle', fnGetCategoryNColor);
        $(document).on('click', '#locationmap-back', fnBack);
        $(document).on('click', '.category-list', fnSelectCategory);
        $(document).on('click', '.issue-level', fnSelectIssueLevel);
        $(document).on('click', '.btn-confirm', fnConfirmReport);
    },
    initUI = function () {
    },
    fnSelectIssueLevel = function (e) {
        e.preventDefault();
        $(".issue-level").each(function (i, v) {
            $(v).removeClass("selected");
        });
        selectedIssueLevel = $(this).attr("id");
        $(this).addClass("selected");
    },
    fnSelectCategory = function (e) {
        e.preventDefault();
        $(".category-list").each(function (i, v) {
            $(v).removeClass("selected");
        });

        selectedCategory = $(this).attr("data-id");
        $(this).addClass("selected");
    },
    fnConfirmReport = function (e) {
        e.preventDefault();
        fnReportProblem();
        //notification("Are you sure?", "warning");
        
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
        //overlay = document.querySelector('#andOnPopUp');
        $.get('/AndOn/GetCategoryAndColor', function (response) {
            $('#andOnPopUp').html('');
            $('#andOnPopUp').html(response);

            $('#andOnPopUp').css("display","block");
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            return false;
        });
        //toggleOverlay();
    },
    fnReportProblem = function () {
        var model = {
            AndOnStationId: '9A33B763-3D4A-4F9D-9DE9-BE0888C23AAF',
            IssueLevelId: selectedIssueLevel,
            Comment: $("#frm-ChangeIssueLevel").find("#comment").val(),
            Category: selectedCategory
        };

        console.log(model);
        $.ajax({
            type: 'POST',
            url: '/AndOn/ReportAndOnIssue',
            data: JSON.stringify({ model: model }),
            contentType: "application/json;charset=utf-8"
        }).done(function (response) {
            //$(".division1 img").attr("src", response);
        });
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
    fnBack = function (e) {
        e.preventDefault();
        $('#andOnLocationMap').removeClass("open");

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

            $('#warning-box .btn-Ok');
        }
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.andonlocationmap.onDocumentReady);

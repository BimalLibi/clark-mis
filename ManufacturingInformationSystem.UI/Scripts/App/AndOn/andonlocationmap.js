/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.andonlocationmap = (function ($) {
    var overlay;
    var locationData = [];
    var selectedCategory = "";
    var selectedIssueLevel = "";
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $(document).on('click', '.andon-btn', fnShowLocationMapToPopup);
        $(document).on('click', '.grid-circle', fnGetCategoryNColor);
        $(document).on('click', '#locationmap-back', fnBack);
        $(document).on('click', '.category-list', fnSelectCategory);
        $(document).on('click', '.issue-level', fnSelectIssueLevel);
        $(document).on('click', '.btn-confirm', fnConfirmReport);
        $(document).on('click', "#frm-ChangeIssueLevel .btn-cancel", fnClosePopup);
        $(document).on('click', "#frm-ChangeIssueLevel .content-modal-close", fnClosePopup);
        $(document).on('click', ".btn-StartEnd-Shift", fnStartEndShift);
        
    },
    initUI = function () {
        fnGetLocaionMap();
        loadLocationMapData();
        setTimeout(function () {
        
        }, 3000);
    },
    fnClosePopup = function (e) {
        if (e != undefined)
        {
            e.preventDefault();
        }
        $('#andOnPopUp').css("display", "none");
        $("#andOnLocationMap").removeClass("modal-blur");
    },
    fnStartEndShift = function (e) {
        e.preventDefault();
        var isStartShift = true;
        if($(this).hasClass("active"))
        {
            isStartShift = false;
        }

        $.ajax({
            type: 'POST',
            url: '/AndOn/StartEndShift',
            data: JSON.stringify({ isStartShift: isStartShift }),
            contentType: "application/json;charset=utf-8"
        }).done(function (response) {
            if (response.Output) {
                if (response.Output)
                {
                    if(isStartShift)
                    {
                        $(this).addClass("active");
                    }
                    else
                    {
                        $(this).removeClass("active")
                    }
                }
                location.reload();
            }
            else {
                notification(response.Message, "error");
            }
        });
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
        //notification("Are you sure?", "warning");
        //$('#btn-Ok').click()
        //{
        //    console.log('save')
            fnReportProblem();
        //}
        

    },
    loadLocationMapData = function () {
        
        $.ajax({
            type: 'GET',
            url: '/AndOn/GetLocationMap'
        }).done(function (response) {
            locationData = response.aaData;
            console.log(locationData);
            var app = new Vue({
                el: '#app',
                data: {
                    message: 'Hello Vue!',
                    location: {
                        hv: locationData.filter(function (el) { return el.LocationName == 'hv'; })[0],
                        lv: locationData.filter(function (el) { return el.LocationName == 'lv'; })[0],
                        cl3: locationData.filter(function (el) { return el.LocationName == 'cl3'; })[0],
                        paint: locationData.filter(function (el) { return el.LocationName == 'paint'; })[0],
                        weld: locationData.filter(function (el) { return el.LocationName == 'weld'; })[0],
                        qa: locationData.filter(function (el) { return el.LocationName == 'qa'; })[0],
                        tupaint: locationData.filter(function (el) { return el.LocationName == 'T/UPaint'; })[0],
                        mod: locationData.filter(function (el) { return el.LocationName == 'mod'; })[0],
                    }
                }
            })
            Vue.component('station-item', {
                props: ['stationitem'],
                template: '<div class="low-volume"><div v-bind:class="grid-circle gradient-{{stationitem.Color}}"></div><p>{{stationitem.Code}}</p></div>'
            });

            //Vue.component('Countdown', {
            //    template: '#countdown-template',
            //    props: {
            //        date: {
            //            type: Number,
            //            coerce: str => Math.trunc(Date.parse(str) / 1000)
            //        }
            //    },
            //    data() {
            //        return {
            //            now: Math.trunc((new Date()).getTime() / 1000)
            //        }
            //    },
            //    ready() {
            //        window.setInterval(() => {
            //            this.now = Math.trunc((new Date()).getTime() / 1000);
            //        }, 1000);
            //    },
            //    computed: {
            //        seconds() {
            //            return (this.date - this.now) % 60;
            //        },
            //        minutes() {
            //            return Math.trunc((this.date - this.now) / 60) % 60;
            //        },
            //        hours() {
            //            return Math.trunc((this.date - this.now) / 60 / 60) % 24;
            //        },
            //        days() {
            //            return Math.trunc((this.date - this.now) / 60 / 60 / 24);
            //        }
            //    }
            //})

            //new Vue({
            //    el: '#timer',
            //})

            //Vue.filter('two_digits', function (value) {
            //    if (value.toString().length <= 1) {
            //        return "0" + value.toString();
            //    }
            //    return value.toString();
            //});
        });
    },
    fnShowLocationMapToPopup = function (e) {
        overlay = document.querySelector('#andOnLocationMap');
        toggleOverlay();
    },
    fnGetLocaionMap = function () {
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
    },

    fnGetCategoryNColor = function () {
        //overlay = document.querySelector('#andOnPopUp');
        var selectedStationId = $(this).attr("data-id");
        $.get('/AndOn/GetCategoryAndColor', function (response) {
            $('#andOnPopUp').html('');
            $('#andOnPopUp').html(response);
            $("#andOnPopUp #SelectedStation").val(selectedStationId);
            $('#andOnPopUp').css("display", "block");
            $("#andOnLocationMap").addClass("modal-blur");
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            return false;
        });
        //toggleOverlay();
    },
    fnReportProblem = function () {
        var model = {
            AndOnStationId: $("#SelectedStation").val(),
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
            if (response.Output) {
                $('#andOnPopUp').css("display", "none");
                $("#andOnLocationMap").removeClass("modal-blur");
            }
            else
            {
                alert(response.Message);
                notification(response.Message, "error");
            }
            //$(".division1 img").attr("src", response);
        });
    },
    toggleOverlay = function () {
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
        console.log('notification')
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

jQuery(app.andonlocationmap.onDocumentReady);

/// <reference path="../../jquery-2.1.1.min.js" />

//const { Console } = require("console");


if (!window.app) {
    window.app = {};
}

window.app.andonlocationmap = (function ($) {
    var overlay;
    var locationData = [];
    var blinkLocation = [];
    var selectedCategory = "";
    var selectedIssueLevel = "";
    var ticker = $.connection.andOnNotification;
    var forGreen = "";


    $.extend(ticker.client, {
        AandonColorChange: function (valueForSignalr) {
            try {
                if (valueForSignalr != null) {
                    try {
                        localStorage.setItem("ColorChangeInt:" + (new Date()).getTime(), JSON.stringify(valueForSignalr));
                    }
                    catch (err) {
                        console.log(err);
                    }
                    var test = locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0];
                    for (var i = 0; i < test.Station.length; i++) {

                        if (test.Station[i].AndOnStationId == valueForSignalr.StationId) {
                            locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].Color = valueForSignalr.Color;
                            locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].IssueCategory = valueForSignalr.IssueCategory;
                            //locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].Duration = valueForSignalr.Duration;
                            locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].ShowCategoryAndTimer = valueForSignalr.ShowCategoryAndTimer;
                            locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].IssueStartTime = convertToJSONDate(valueForSignalr.IssueStartTime);
                            locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].TimerDuration = 0;
                            //locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].FullCycleCount = valueForSignalr.FullCycleCount;
                        }
                    }
                    for (var i = 0; i < locationData.length; i++) {
                        if (locationData[i].LocationId == valueForSignalr.LocationId) {
                            locationData[i].Duration = valueForSignalr.Duration;
                            locationData[i].FullCycleCount = valueForSignalr.FullCycleCount;
                            locationData[i].FullCycleCountForLastIssueLevelRed = valueForSignalr.LastIssueLevelRedFullCycleCount;
                            locationData[i].DurationForLastIssueLevelRed = valueForSignalr.LastIssueLevelRedDuration;
                        }
                    }
                }
            }
            catch (err) {
                LogBroadCast(localStorage.getItem("connection-status"), "AandonColorChangeLog", JSON.stringify({ data: valueForSignalr }));
            }


            function convertToJSONDate(strDate) {
                //var dt = new Date(strDate);
                //var newDate = new Date(Date.UTC(dt.getFullYear(), dt.getMonth(), dt.getDate(), dt.getHours(), dt.getMinutes(), dt.getSeconds(), dt.getMilliseconds()));

                //var testvalue = newDate.getTime();
                GreenDate = new Date();
                forGreen = GreenDate.getTime();

                return '/Date(' + forGreen + ')/';
            }


        },
        EndShift: function (srEndShiftTime, srshiftStatus) {

            try {
                try {
                    localStorage.setItem("StartEndShift:" + (new Date()).getTime(), JSON.stringify(srEndShiftTime));
                }
                catch (err) {
                    console.log(err);
                }
                if (srshiftStatus) {
                    reloadLocationMapData(srEndShiftTime);
                }
                else {
                    for (var i = 0; i < locationData.length; i++) {
                        locationData[i].EndShiftTime = srEndShiftTime;
                    };
                }

                if (srshiftStatus == true) {
                    document.getElementById('btnStartStop').className = 'btn-volume  active  btn-StartEnd-Shift';
                }
                else {
                    document.getElementById('btnStartStop').className = 'btn-volume  btn-StartEnd-Shift';
                }
                // initUI();
            }
            catch (err) {
                LogBroadCast(localStorage.getItem("connection-status"), "NonUIEndShiftLog", JSON.stringify({ endshiftTime: srEndShiftTime, shiftStatus: srshiftStatus }));
            }



        },
        SynchronizeData: function (refreshData) {
            console.log("here:", refreshData);
            try {
                initUI();
            }
            catch (err) {
                LogBroadCast(localStorage.getItem("connection-status"), "SynchronizeData", JSON.stringify({ data: refreshData }));
            }
        }
    });
    $.connection.hub.logging = true;
    $.connection.hub.start();

    var setIntervalHub = 0;
    var tryingToReconnect = false;

    $.connection.hub.reconnecting(function () {
        tryingToReconnect = true;
        localStorage.setItem("connection-status", "reconnecting");
    });

    $.connection.hub.reconnected(function () {
        tryingToReconnect = false;

        //initUI();
        location.reload();
        var browserName = getBrowserName();
        LogBroadCast(localStorage.getItem("connection-status"), "AndonLocationMap", JSON.stringify({ machineName: machineName, browserName: browserName }));
    });

    $.connection.hub.disconnected(function () {
        localStorage.setItem("connection-status", "disconnected");
        if (tryingToReconnect) {
            //notifyUserOfDisconnect(); // Your function to notify user.
            console.log("disconnected AndonLocationMap");
            setTimeout(function () {
                reconnect();
            }, 10000);
        }
    });

    function reconnect() {
        // Start the connection
        $.connection.hub.logging = true;
        $.connection.hub.start()
            .then(function () {
                location.reload();
                //initUI();
            });

    }
    function getBrowserName() {
        if ((navigator.userAgent.indexOf("Opera") || navigator.userAgent.indexOf('OPR')) != -1) {
            return "Opera";
        }
        else if (navigator.userAgent.indexOf("Chrome") != -1) {
            return "Chrome";
        }
        else if (navigator.userAgent.indexOf("Safari") != -1) {
            return "Safari";
        }
        else if (navigator.userAgent.indexOf("Firefox") != -1) {
            return "Firefox";
        }
        else if ((navigator.userAgent.indexOf("MSIE") != -1) || (!!document.documentMode == true)) //IF IE > 10
        {
            return 'IE';
        }
        else {
            return 'unknown';
        }
    }

    function LogBroadCast(from, type, projectNumber) {
        $.ajax({
            type: "POST",
            url: "/LogBroadCast/AddLog",
            data: { from: from, type: type, project: projectNumber }
        });
    }
    var onDocumentReady = function () {
        //var html = "<h2 class='list-title' v-bind:class='blinkitem.Color'>{{blinktext}}</h2>";
        //Vue.component('blink-item', {
        //    props: ['blinkitem', 'blinktext'],
        //    template: html
        //});
        initUI();

        initEvent();
    },
        initEvent = function () {
            $(document).on('click', '.andon-btn', fnShowLocationMapToPopup);
            $(document).on('click', '.grid-circle', fnGetCategoryNColor);
            $(document).on('click', '#locationmap-back', fnBack);
            $(document).on('click', '.category-list', fnSelectCategory);
            $(document).on('click', '.issue-level', fnSelectIssueLevel);
            $(document).on('click', '.btn-confirm', fnConfirmReport);
            $(document).on('click', '.btn-respond', fnConfirmRespond);
            $(document).on('click', "#frm-ChangeIssueLevel .btn-cancel", fnClosePopup);
            $(document).on('click', "#issueModal .back-button", fnClosePopup);
            $(document).on('click', ".btn-StartEnd-Shift", fnStartEndShift);
            //$(document).on('click', "#andOnPopUp #comment", fnInitKeyboard);
            $(document).on('click', "#btn-ok", fnReportProblem);
            //$(document).on('click', "#btn-click", function () {
            //    //console.log(locationData.filter(function (el) { return el.LocationName == 'hv'; })[0].Station[0]);
            //    locationData.filter(function (el) { return el.LocationName == 'hv'; })[0].Station[0].Color = "gradient-green";
            //    //console.log(locationData.filter(function (el) { return el.LocationName == 'hv'; })[0].Station[0]);
            //});

        },
        initUI = function () {
            //fnGetDataForBlink();
            fnGetLocaionMap();
            loadLocationMapData();
        },
        reloadLocationMapData = function (endShift) {
            $.ajax({
                type: 'GET',
                url: '/AndOn/GetLocationMap'
            }).done(function (response) {
                var data = response.aaData;
                for (var i = 0; i < locationData.length; i++) {
                    var stations = locationData[i].Station;
                    for (var j = 0; j < stations.length; j++) {
                        console.log(stations[j].TimerDuration);
                        stations[j].IssueStartTime = data.filter(function (el) { return el.LocationName == locationData[i].LocationName; })[0].Station.filter(function (ell) { return ell.AndOnStationId == stations[j].AndOnStationId })[0].IssueStartTime;
                        stations[j].TimerDuration = data.filter(function (el) { return el.LocationName == locationData[i].LocationName; })[0].Station.filter(function (ell) { return ell.AndOnStationId == stations[j].AndOnStationId })[0].TimerDuration;
                    }
                }
                for (var i = 0; i < locationData.length; i++) {
                    locationData[i].EndShiftTime = endShift;
                    locationData[i].Duration = data.filter(function (el) { return el.LocationName == locationData[i].LocationName; })[0].Duration;
                    locationData[i].FullCycleCount = data.filter(function (el) { return el.LocationName == locationData[i].LocationName; })[0].FullCycleCount;
                    locationData[i].FullCycleCountForLastIssueLevelRed = data.filter(function (el) { return el.LocationName == locationData[i].LocationName; })[0].FullCycleCountForLastIssueLevelRed;
                    locationData[i].DurationForLastIssueLevelRed = data.filter(function (el) { return el.LocationName == locationData[i].LocationName; })[0].DurationForLastIssueLevelRed;
                }
            });
        },
        fnClosePopup = function (e) {
            if (e != undefined) {
                e.preventDefault();
            }
            $('#andOnPopUp').css("display", "none");
            $("#andOnLocationMap").removeClass("modal-blur");
            selectedIssueLevel = "";
            selectedCategory = "";
        },
        fnStartEndShift = function (e) {
            e.preventDefault();
            var isStartShift = true;
            if ($(this).hasClass("active")) {
                isStartShift = false;
            }
            var textMessage = "Are you sure you want to Start the Shift?";
            if (!isStartShift) {
                textMessage = "Are you sure you want to End the Shift?";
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
            selectedCategory = $(this).attr("data-id");
            $(".category-list").each(function (i, v) {
                if ($(v).attr("data-id") == selectedCategory) {
                    if ($(v).hasClass("selected")) {
                        $(v).removeClass("selected");                        
                    }
                    else {
                        $(v).addClass("selected");
                    }
                }
                else {
                    $(v).removeClass("selected");
                }
            });


        },
        fnConfirmReport = function (e) {
            e.preventDefault();
            var selectedIssueName = "";
            $(".issue-level").each(function (i, v) {
                if ($(v).hasClass("selected")) {
                    selectedIssueName = $(v).attr("data-name");
                }
            });

            var textMessage = "Are you sure you want to report this issue?";
            if (selectedIssueName == "green") {
                textMessage = "Are you sure you want close this issue?";
            }
            swal({
                text: textMessage,
                showCancelButton: true,
                confirmButtonClass: "btn-danger",
                confirmButtonText: 'Yes',
                cancelButtonText: 'No'
            }).then(function (isConfirm) {
                if (isConfirm) {
                    fnReportProblem();
                }
            });
        },
        fnConfirmRespond = function (e) {
            e.preventDefault();
            var textMessage = "Are you sure you want to respond this issue?";
            swal({
                text: textMessage,
                showCancelButton: true,
                confirmButtonClass: "btn-danger",
                confirmButtonText: 'Yes',
                cancelButtonText: 'No'
            }).then(function (isConfirm) {
                if (isConfirm) {
                    fnRespondProblem();
                }
            });
        },
        //loadLocationMapData = function () {
        //    $.ajax({
        //        type: 'GET',
        //        url: '/AndOn/GetLocationMap'
        //    }).done(function (response) {

        //        var data = response.aaData;

        //    });
        //},

        loadLocationMapData = function () {
            $.ajax({
                type: 'GET',
                url: '/AndOn/GetLocationMap'
            }).done(function (response) {

                locationData = response.aaData;
                //if (check.length > 0) {
                //    locationData = check;
                //}
                //console.log(locationData);
                var html = "<div><div class='grid-circle'  v-cloak v-bind:class='stationitem.Color' v-bind:data-id='stationitem.AndOnStationId' v-bind:data-name='stationitem.StationCode'>";
                html += "<span v-if='stationitem.ShowCategoryAndTimer'  v-cloak><timer v-bind:timer='stationitem.IssueStartTime' v-bind:endshifttime='endshifttime' v-bind:timerDiff='stationitem.TimerDuration'></timer></span><span v-if='stationitem.ShowCategoryAndTimer'  v-cloak>{{stationitem.IssueCategory}}</span>";
                html += "</div><p v-if='stationitem.ShowStationName'  v-cloak>{{stationitem.StationCode}}</p></div>";


                Vue.component('station-item', {
                    props: ['stationitem', 'endshifttime'],
                    template: html,
                    components: {
                        'timer': {
                            props: ['timer', 'endshifttime', 'timerDiff'],
                            template: '<span>{{this.timeValue}}</span>',
                            watch: {
                                endshifttime: function (newVal, oldVal) { // watch it
                                    //console.log('Prop changed: ', newVal, ' | was: ', oldVal)
                                    if (newVal != null) {
                                        window.clearInterval(this.intervalId);
                                        //document.getElementById('btnStartStop').className = 'btn-volume  btn-StartEnd-Shift';
                                    }
                                    else {
                                        this.StartTime();
                                        //document.getElementById('btnStartStop').className = 'btn-volume  active  btn-StartEnd-Shift';
                                    }



                                }
                            },
                            data: function () {

                                return {
                                    timeValue: '',
                                    intervalId: '',
                                }
                            },
                            mounted: function () {

                                this.StartTime()

                                console.log(location.weld.Station, "Location Weild")
                            },
                            //data: {
                            //    //time:this.getTime(),
                            //    //timevalues: this.dateValueObject.timeValue

                            //},
                            methods: {
                                StartTime: function () {


                                    var issueTime = new Date(parseInt(this.timer.replace('/Date(', ''))).getTime();
                                    var timediff = this.timerDiff;
                                    var time = issueTime + timediff;
                                    var endshifttime = this.endshifttime;
                                    if (endshifttime == undefined || endshifttime == null) {
                                        this.intervalId = setInterval(function () {
                                            newDate = new Date();

                                            newStamp = newDate.getTime();
                                            //if (newStamp > time)
                                            // {
                                            //    var diff = Math.round((newStamp - time) / 1000);
                                            //}
                                            //else
                                            //{

                                            //    diff = Math.round((newStamp - forGreen) / 1000);
                                            //}
                                            var diff = Math.round((newStamp - time) / 1000);
                                            var h = Math.floor(diff / (60 * 60));
                                            if (h < 10) {
                                                h = '0' + h;
                                            }
                                            diff = diff - (h * 60 * 60);
                                            var m = Math.floor(diff / (60));
                                            if (m < 10) {
                                                m = '0' + m;
                                            }
                                            diff = diff - (m * 60);
                                            var s = diff;
                                            if (s < 10) {
                                                s = '0' + s
                                            }

                                            this.timeValue = h + ":" + m + ":" + s;
                                        }.bind(this), 1000);
                                    }
                                    else {
                                        var endtimeStamp = new Date(parseInt(this.endshifttime.replace('/Date(', ''))).getTime();
                                        //console.log("Issue Time", time);
                                        //console.log("End Time", endtimeStamp);
                                        var diff = Math.round((endtimeStamp - time) / 1000);
                                        var h = Math.floor(diff / (60 * 60));
                                        if (h < 10) {
                                            h = '0' + h;
                                        }
                                        diff = diff - (h * 60 * 60);
                                        var m = Math.floor(diff / (60));
                                        if (m < 10) {
                                            m = '0' + m;
                                        }
                                        diff = diff - (m * 60);
                                        var s = diff;
                                        if (s < 10) {
                                            s = '0' + s
                                        }

                                        this.timeValue = h + ":" + m + ":" + s;
                                    }
                                    //console.log(this.endshifttime);

                                    return this.timeValue;
                                }
                            }

                        }
                    }
                });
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
                            material: locationData.filter(function (el) { return el.LocationName == 'material'; })[0],
                            mainPaintLine: locationData.filter(function (el) { return el.LocationName == 'main paint line' })[0],
                            ctwtPaint: locationData.filter(function (el) { return el.LocationName == 'ctwt paint' })[0],
                            supplierQuality: locationData.filter(function (el) { return el.LocationName == 'supplier quality' })[0],
                            receiving: locationData.filter(function (el) { return el.LocationName == 'receiving' })[0],
                            dock: locationData.filter(function (el) { return el.LocationName == 'dock' })[0],
                            truckInspection: locationData.filter(function (el) { return el.LocationName == 'truck inspection' })[0]

                        }
                    }
                })
            });
        },
        fnShowLocationMapToPopup = function (e) {
            overlay = document.querySelector('#andOnLocationMap');
            toggleOverlay();
            debugger;
            console.log("andOnLocationMap------->", overlay);
            $('html, body').css('overflow', 'hidden');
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
            $('html, body').css('overflow', 'hidden');
            var selectedStationId = $(this).attr("data-id");
            var selectedStationName = $(this).attr("data-name");
            $.get('/AndOn/GetCategoryAndColor/' + selectedStationId, function (response) {
                $('#andOnPopUp').html('');               
                $('#andOnPopUp').html(response);
                $("#andOnPopUp #SelectedStation").val(selectedStationId);
                $("#andOnPopUp #SelectedStationName").html(selectedStationName);
                $('#andOnPopUp').css("display", "block");
                $("#andOnLocationMap").addClass("modal-blur");
                $('#comment').keyboard();
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                return false;
            });
            //toggleOverlay();
        },
        fnReportProblem = function () {
            var selectedIssue = "";
            var selectedIssueName = "";
            var selectedCat = "";
            var selectedCatName = "";
            $(".issue-level").each(function (i, v) {
                if ($(v).hasClass("selected")) {
                    selectedIssue = $(v).attr("id");
                    selectedIssueName = $(v).attr("data-name");
                }
            });

            $(".category-list").each(function (i, v) {
                if ($(v).hasClass("selected")) {
                    selectedCat = $(v).attr("data-id");
                    selectedCatName = $(v).attr("data-name");
                }
            });

            //if ((selectedIssueName == "yellow" || selectedIssueName == "red") && selectedCatName == "") {
            //    $(".category-list").each(function (i, v) {
            //        if ($(v).attr("data-name") == "prod") {
            //            $(v).addClass("selected");
            //            selectedCat = $(v).attr("data-id");
            //        }
            //    });
            //}
            var model = {
                AndOnStationId: $("#SelectedStation").val(),
                IssueLevelId: selectedIssue,
                Comment: $("#frm-ChangeIssueLevel").find("#comment").val(),
                Category: selectedCat
            };
            $.ajax({
                type: 'POST',
                url: '/AndOn/ReportAndOnIssue',
                data: JSON.stringify({ model: model }),
                contentType: "application/json;charset=utf-8"
            }).done(function (response) {
                var result = response.result;
                if (result.Output) {
                    selectedIssueLevel = "";
                    selectedCategory = "";
                    $('#andOnPopUp').css("display", "none");
                    $("#andOnLocationMap").removeClass("modal-blur");
                    var textMessage = "Issue reported successfully";
                    if (selectedIssueName == "green") {
                        textMessage = "Issue closed successfully";
                    }
                    swal({
                        text: textMessage,
                        showCancelButton: false,
                        confirmButtonClass: 'btn-danger waves-effect waves-light'
                    });
                }
                else {
                    swal({
                        text: result.Message,
                        showCancelButton: true,
                        cancelButtonClass: 'btn-secondary waves-effect',
                        confirmButtonClass: 'btn-danger waves-effect waves-light'
                    });
                }
                //$(".division1 img").attr("src", response);
            });
        },
        fnRespondProblem = function () {
            var selectedIssue = "";
            var selectedIssueName = "";
            var selectedCat = "";
            var selectedCatName = "";

            var model = {
                AndOnStationId: $("#SelectedStation").val()
            };
            $.ajax({
                type: 'GET',
                url: '/AndOn/RespondAndOnIssue?andOnStationId=' + model.AndOnStationId,
                contentType: "application/json;charset=utf-8"
            }).done(function (response) {
                var result = response.result;
                if (result.Output) {
                    selectedIssueLevel = "";
                    selectedCategory = "";
                    $('#andOnPopUp').css("display", "none");
                    $("#andOnLocationMap").removeClass("modal-blur");
                    var textMessage = "Issue responded successfully";

                    swal({
                        text: textMessage,
                        showCancelButton: false,
                        confirmButtonClass: 'btn-danger waves-effect waves-light'
                    });
                }
                else {
                    swal({
                        text: result.Message,
                        showCancelButton: true,
                        cancelButtonClass: 'btn-secondary waves-effect',
                        confirmButtonClass: 'btn-danger waves-effect waves-light'
                    });
                }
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
        fnGetDataForBlink = function () {
            $.ajax({
                type: 'GET',
                url: '/AndOn/GetColorForBlink'
            }).done(function (response) {
                blinkLocation = response.aaData;
                //console.log(blinkLocation);
                var app1 = new Vue({
                    el: '#test',
                    data: {
                        message: 'Hello Vue!',
                        blinkData: {
                            hv: blinkLocation.filter(function (el) { return el.Location == 'High Volume'; })[0],
                            lv: blinkLocation.filter(function (el) { return el.Location == 'Low Volume'; })[0],
                            cl3: blinkLocation.filter(function (el) { return el.Location == 'Class 3'; })[0]
                        }
                    }
                })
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

jQuery(app.andonlocationmap.onDocumentReady);

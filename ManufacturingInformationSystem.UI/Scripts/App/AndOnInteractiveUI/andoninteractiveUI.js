/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.andoninteractiveUI = (function ($) {
    var overlay;
    var locationData = [];
    //var blinkLocation = [];
    //var selectedCategory = "";
    //var selectedIssueLevel = "";
    var ticker = $.connection.andOnNotification;
    var forGreen = "";
    var audioUrl = $("#AudioURL").val();
    var audioStationDownUrl = $("#AudioStationDownURL").val();
    var audioLineDownUrl = $("#AudioLineDownURL").val();
    $.extend(ticker.client, {
        AandonColorChange: function (valueForSignalr) {
            try {
                if (valueForSignalr != null) {
                    try {
                       // localStorage.setItem("ColorChange:" + (new Date()).getTime(), JSON.stringify(valueForSignalr));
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
                            //locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].FullCycleCount = valueForSignalr.FullCycleCount;
                            locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].TimerDuration = 0;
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
                LogBroadCast(localStorage.getItem("connection-status"), "NonUIAandonColorChangeLog", JSON.stringify({ srValue: valueForSignalr }));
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
        SynchronizeData: function(refreshData)
        {
            try {
                location.reload();
            }
            catch (err) {
                LogBroadCast(localStorage.getItem("connection-status"), "SynchronizeData", JSON.stringify({ data: refreshData }));
            }
        },
        //EndShiftTimeInteractiveUI: function (isStartShift) {

        //    //console.log(isStartShift);

        //    var isStartStop = isStartShift;
        //    location.reload();

        //}

        EndShift: function (srEndShiftTime, srshiftStatus) {

            ////console.log(srEndShiftTime);
            try {
                try {
                    //localStorage.setItem("StartEndShift:" + (new Date()).getTime(), JSON.stringify(srEndShiftTime));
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
                    document.getElementById('btnStartStop').className = 'btn-volume  active  btn-StartEnd-Shift non-ui';
                }
                else {
                    document.getElementById('btnStartStop').className = 'btn-volume  btn-StartEnd-Shift non-ui';
                }
               // initUI();
            }
            catch (err) {
                LogBroadCast(localStorage.getItem("connection-status"), "NonUIEndShiftLog", JSON.stringify({ endshiftTime: srEndShiftTime, shiftStatus: srshiftStatus }));
            }
           

            //if(srshiftStatus==true)
            //{
            //    document.getElementById('btnStartStop').className = 'btn-volume  active  btn-StartEnd-Shift';
            //}
            //else
            //{
            //    document.getElementById('btnStartStop').className = 'btn-volume  btn-StartEnd-Shift';
            //}

            ////console.log(locationData);

        },

        SoundStatus: function (isactive, alertLevel) {

            if (isactive) {

                loadAudioFile(alertLevel);
            }

        }

    });
    $.connection.hub.logging = true;
    $.connection.hub.start();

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
        LogBroadCast(localStorage.getItem("connection-status"), "AndonLocationMapInteractiveUI", JSON.stringify({ machineName: machineName, browserName: browserName }));
    });

    $.connection.hub.disconnected(function () {
        localStorage.setItem("connection-status", "disconnected");
        if (tryingToReconnect) {
            //notifyUserOfDisconnect(); // Your function to notify user.
            console.log("disconnected AndonLocationMapInteractiveUI");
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
                //initUI();
                location.reload();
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
    function LogBroadCast(from, type,projectNumber) {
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

        //initEvent();
    },


    initUI = function () {
        console.log("init ui called");
        loadLocationMapData();
        //fnGetLocaionMap();
        //setInterval(function () {
        //    fnCheckActiveStatus();
        //}, 300000);
    },
    //fnCheckActiveStatus = function () {
    //    $.ajax({
    //        type: 'GET',
    //        url: '/AndOnInteractiveUI/GetCheckActiveStationStatus'
    //    }).done(function (response) {
    //        if (response.data) {
    //            loadAudioFile();
    //        }
    //    });
    //},
    loadAudioFile = function (alertLevel) {
        var obj = document.createElement("audio");
        if (alertLevel == "LineDown") {
            obj.src = audioLineDownUrl;
        } else {
            obj.src = audioStationDownUrl;
        }
        obj.volume = 0.10;
        obj.autoPlay = false;
        obj.preLoad = true;

        obj.play();
        //$(".playSound").on("click tap", function () {
        //});
    },
     reloadLocationMapData = function (endShift) {
         $.ajax({
             type: 'GET',
             url: '/AndOn/GetLocationMap'
         }).done(function (response) {
             var data = response.aaData;
             for (var i = 0; i < locationData.length; i++) {
                 var stations = locationData[i].Station;
                 for (var j = 0; j < stations.length; j++)
                 {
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
             console.log(locationData);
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
                     }
                 }
             })
         });
     },
    //loadLocationMapData = function () {
    //    $.ajax({
    //        type: 'GET',
    //        url: '/AndOn/GetLocationMap'
    //    }).done(function (response) {

    //        locationData = response.aaData;
    //        var html = "<div><div class='grid-circle' v-bind:class='stationitem.Color' v-bind:data-id='stationitem.AndOnStationId' v-bind:data-name='stationitem.StationCode'>";
    //        html += "<span v-if='stationitem.ShowCategoryAndTimer'><timer v-bind:timer='stationitem.IssueStartTime' v-bind:endshifttime='endshifttime'></timer></span><span v-if='stationitem.ShowCategoryAndTimer'>{{stationitem.IssueCategory}}</span>";
    //        html += "</div><p v-if='stationitem.ShowStationName'>{{stationitem.StationCode}}</p></div>";


    //        Vue.component('station-item', {
    //            props: ['stationitem', 'endshifttime'],
    //            template: html,
    //            components: {
    //               'timer': {
    //                   props: ['timer', 'endshifttime'],
    //                   template: '<span>{{timeValue}}</span>',
    //                   data: function () {
    //                       var dateValueObject = {

    //                           timeValue: moment().format("hh:mm:ss A")


    //                       };

    //                       var time = new Date(parseInt(this.timer.replace('/Date(', ''))).getTime();
    //                       var endshifttime = this.endshifttime;
    //                       if (endshifttime == undefined) {
    //                           setInterval(function () {
    //                               newDate = new Date();

    //                               newStamp = newDate.getTime();
    //                               var diff = Math.round((newStamp - time) / 1000);
    //                               var h = Math.floor(diff / (60 * 60));
    //                               if (h < 10) {
    //                                   h = '0' + h;
    //                               }
    //                               diff = diff - (h * 60 * 60);
    //                               var m = Math.floor(diff / (60));
    //                               if (m < 10) {
    //                                   m = '0' + m;
    //                               }
    //                               diff = diff - (m * 60);
    //                               var s = diff;
    //                               if (s < 10) {
    //                                   s = '0' + s
    //                               }

    //                               dateValueObject.timeValue = h + ":" + m + ":" + s;
    //                           }, 1000);
    //                       }
    //                       else {
    //                           var endtimeStamp = new Date(parseInt(this.endshifttime.replace('/Date(', ''))).getTime();
    //                           //console.log("Issue Time", time);
    //                           //console.log("End Time", endtimeStamp);
    //                           var diff = Math.round((endtimeStamp - time) / 1000);
    //                           var h = Math.floor(diff / (60 * 60));
    //                           if (h < 10) {
    //                               h = '0' + h;
    //                           }
    //                           diff = diff - (h * 60 * 60);
    //                           var m = Math.floor(diff / (60));
    //                           if (m < 10) {
    //                               m = '0' + m;
    //                           }
    //                           diff = diff - (m * 60);
    //                           var s = diff;
    //                           if (s < 10) {
    //                               s = '0' + s
    //                           }

    //                           dateValueObject.timeValue = h + ":" + m + ":" + s;
    //                       }
    //                       //console.log(this.endshifttime);

    //                       return dateValueObject;
    //                   }
    //               }
    //            }
    //        });
    //        var app = new Vue({
    //            el: '#app',
    //            data: {
    //                message: 'Hello Vue!',
    //                location: {
    //                    hv: locationData.filter(function (el) { return el.LocationName == 'hv'; })[0],
    //                    lv: locationData.filter(function (el) { return el.LocationName == 'lv'; })[0],
    //                    cl3: locationData.filter(function (el) { return el.LocationName == 'cl3'; })[0],
    //                    paint: locationData.filter(function (el) { return el.LocationName == 'paint'; })[0],
    //                    weld: locationData.filter(function (el) { return el.LocationName == 'weld'; })[0],
    //                    qa: locationData.filter(function (el) { return el.LocationName == 'qa'; })[0],
    //                    tupaint: locationData.filter(function (el) { return el.LocationName == 'T/UPaint'; })[0],
    //                    mod: locationData.filter(function (el) { return el.LocationName == 'mod'; })[0],
    //                }
    //            }
    //        })
    //    });
    //},
    fnGetLocaionMap = function () {
        $.get('/AndOn/AndOnLocationMap', function (response) {
            $('#andOnLocationMap').html('');
            $('#andOnLocationMap').html(response);
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            return false;
        });
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.andoninteractiveUI.onDocumentReady);

/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.andoninteractiveUI = (function ($) {
    var overlay;
    var locationData = [];
    var blinkLocation = [];
    var selectedCategory = "";
    var selectedIssueLevel = "";
    var ticker = $.connection.andOnNotification;
    var forGreen = "";
   
    $.extend(ticker.client, {
        AandonColorForIneractiveUI: function (valueForSignalr) {
            console.log(valueForSignalr)
            //loadLocationMapData();
            //console.log("Before:" + locationData);
            
            var test = locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0];
            for (var i = 0; i < test.Station.length; i++) {
                
                if (test.Station[i].AndOnStationId == valueForSignalr.StationId) {
                    locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].Color = valueForSignalr.Color;
                    locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].IssueCategory = valueForSignalr.IssueCategory;
                    //locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].Duration = valueForSignalr.Duration;
                    locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].ShowCategoryAndTimer = valueForSignalr.ShowCategoryAndTimer;
                    locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].IssueStartTime =convertToJSONDate( valueForSignalr.IssueStartTime);
                    //locationData.filter(function (el) { return el.LocationName == valueForSignalr.LocationName; })[0].Station[i].FullCycleCount = valueForSignalr.FullCycleCount;
                }
            }

            function convertToJSONDate(strDate) {
                //var dt = new Date(strDate);
                //var newDate = new Date(Date.UTC(dt.getFullYear(), dt.getMonth(), dt.getDate(), dt.getHours(), dt.getMinutes(), dt.getSeconds(), dt.getMilliseconds()));
                
                //var testvalue = newDate.getTime();
                GreenDate = new Date();
                forGreen = GreenDate.getTime();
                
                return '/Date(' + forGreen + ')/';
            }
            for (var i = 0; i < locationData.length; i++) {
                if (locationData[i].LocationId == valueForSignalr.LocationId)
                {
                    locationData[i].Duration = valueForSignalr.Duration;
                    locationData[i].FullCycleCount = valueForSignalr.FullCycleCount;
                }
                

            }
            console.log(locationData)
            console.log("Lo:" + locationData)
        },
        EndShiftTimeInteractiveUI: function (srEndShiftTime) {
           
            console.log(srEndShiftTime);
            
            //for(var i=0;i<locationData.length;i++) 
            //{
            //    locationData[i].EndShiftTime = srEndShiftTime;
                
            //}
            

            initUI();
            //$(document).on('click', ".btn-StartEnd-Shift", fnStartEndShift);
            //check = locationData;
            //loadLocationMapData(check);
            console.log(locationData);
            console.log("sr"+locationData);
        }

    });
    $.connection.hub.logging = true;
    $.connection.hub.start();
    function reconnect() {
        // Start the connection
        $.connection.hub.logging = true;
        $.connection.hub.start()
            .then(function () {
                //loadLocationMapData();
                _refresRunRate();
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
        //fnGetDataForBlink();
        //fnStartEndShift();
        fnGetLocaionMap();
        loadLocationMapData();
    },
 
 //fnStartEndShift = function () {
    
    
 //    swal({
 //        text: textMessage,
 //        showCancelButton: true,
 //        confirmButtonClass: "btn-danger",
 //        confirmButtonText: 'Yes',
 //        cancelButtonText: 'No'
 //    }).then(function (isConfirm) {
 //        if (isConfirm) {
 //            $.ajax({
 //                type: 'POST',
 //                url: '/AndOn/StartEndShift',
 //                data: JSON.stringify({ isStartShift: isStartShift }),
 //                contentType: "application/json;charset=utf-8"
 //            }).done(function (response1) {
 //                var response = response1.result;
 //                if (response.Output) {
 //                    if (response.Output) {
 //                        if (isStartShift) {
 //                            $(this).addClass("active");
 //                            swal({
 //                                text: "Shift started successfully",
 //                                showCancelButton: false,
 //                                confirmButtonClass: 'btn-danger waves-effect waves-light'
 //                            });
 //                        }
 //                        else {
 //                            $(this).removeClass("active");
 //                            swal({
 //                                text: "Shift ended successfully",
 //                                showCancelButton: false,
 //                                confirmButtonClass: 'btn-danger waves-effect waves-light'
 //                            });
 //                        }
 //                    }
 //                }
 //                else {
 //                    swal({
 //                        text: response.Message,
 //                        showCancelButton: false,
 //                        cancelButtonClass: 'btn-secondary waves-effect',
 //                        confirmButtonClass: 'btn-danger waves-effect waves-light'
 //                    });
 //                }
 //            });
 //        }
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
            console.log(locationData);
            var html = "<div><div class='grid-circle' v-bind:class='stationitem.Color' v-bind:data-id='stationitem.AndOnStationId' v-bind:data-name='stationitem.StationCode'>";
            html += "<span v-if='stationitem.ShowCategoryAndTimer'><timer v-bind:timer='stationitem.IssueStartTime' v-bind:endshifttime='endshifttime'></timer></span><span v-if='stationitem.ShowCategoryAndTimer'>{{stationitem.IssueCategory}}</span>";
            html += "</div><p v-if='stationitem.ShowStationName'>{{stationitem.StationCode}}</p></div>";

          
            Vue.component('station-item', {
                props: ['stationitem', 'endshifttime'],
                template: html,
                components: {
                   'timer': {
                       props: ['timer', 'endshifttime'],
                       template: '<span>{{timeValue}}{{test}}</span>',
                       data: function () {
                           var dateValueObject = {

                               timeValue: moment().format("hh:mm:ss A"),
                               test: this.endshifttime

                           };

                           var time = new Date(parseInt(this.timer.replace('/Date(', ''))).getTime();
                           var endshifttime = this.endshifttime;
                           if (endshifttime == undefined || endshifttime == null) {
                               setInterval(function () {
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

                                   dateValueObject.timeValue = h + ":" + m + ":" + s;
                               }, 1000);
                           }
                           else {
                               var endtimeStamp = new Date(parseInt(this.endshifttime.replace('/Date(', ''))).getTime();
                               console.log("Issue Time", time);
                               console.log("End Time", endtimeStamp);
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

                               dateValueObject.timeValue = h + ":" + m + ":" + s;
                           }
                           console.log(this.endshifttime);

                           return dateValueObject;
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
                    }
                }
            })
        });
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

jQuery(app.andoninteractiveUI.onDocumentReady);

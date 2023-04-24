"use strict";
(function () {
    var touchScrollStep = 1;
    var SCREEN_PAUSE_DURATION = 5000,
        PAGE_TRANSITION_DURATION = 2000,
        PROJECT_ITEM_ANIMATION_DURATION = 300,
        PERCENTAGE_ANIMATION_DURATION = 3000;
    var setGoals = [];//;loadSetGoals();
    var offlineGoals = [];//; loadOfflineGoals();
    var configs = {};
    var processStages = [];
    var colorBlink = [];
    var pageSize = 6;
    var pageIndex = 1;
    var totalPages = 1;
    var blinkColor = [];
    var pageIndexOffline = 1;
    var totalPagesOffline = 1;
    var setGoalsApp, offlineGoalsApp;

    var ticker = $.connection.messageNotification;

    $.extend(ticker.client, {
        broadcastStationChangeEvent: function (plannedSetGoals, plannedOfflineGoals, mthOfflineGoals) {
            //console.log("broadcast interative");
            setGoals.mergeUniqueByProperty(plannedSetGoals, 'projectNumber');
            offlineGoals.mergeUniqueByProperty(plannedOfflineGoals, 'projectNumber');

            setGoals.forEach(function (item) {
                for (var cnt = 0; cnt < 7; cnt++) {
                    item.stations[cnt].isPending = resolveIsPending(item.stations[cnt].name, item.stations, item.showX);
                }
            });

            offlineGoals.forEach(function (item) {
                for (var cnt = 0; cnt < 7; cnt++) {
                    item.stations[cnt].isPending = resolveIsPending(item.stations[cnt].name, item.stations, item.showX);
                }
            });

            //monthGoals = loadMonthGoals(mthOfflineGoals);
            renderSetGoalsElement();
            renderOfflineGoalsElement();
            var browserName = getBrowserName();

            //From            "Type"            "project"
            LogBroadCast("project scanned", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, plannedSet: plannedSetGoals, plannedOffline: plannedOfflineGoals, mth: mthOfflineGoals }));
            //LogBroadCast("project scanned", "Interactive UI", JSON.stringify({ plannedSet: plannedSetGoals, plannedOffline: plannedOfflineGoals, mth: mthOfflineGoals }));
        }//
        ,
        broadcastProjectUnScheduled: function (stationName, projectNumber, mthOfflineGoals) {
            //console.log("broadcast unscheduled interative");
            if (stationName == "Set Station") {
                setGoals.removeByProperty('projectNumber', projectNumber);
            }
            if (stationName == "Offline Station") {
                offlineGoals.removeByProperty('projectNumber', projectNumber);
            }

            var browserName = getBrowserName();
            LogBroadCast("project scheduled/unscheduled", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, projectNumber: projectNumber }));
            //LogBroadCast("project scheduled/unscheduled", "Interactive UI");
            //monthGoals = loadMonthGoals(mthOfflineGoals);
        },
        broadcastProjectScheduled: function (plannedSetGoals, plannedOfflineGoals, mthOfflineGoals) {
            setGoals.mergeUniqueByProperty(plannedSetGoals, 'projectNumber');
            offlineGoals.mergeUniqueByProperty(plannedOfflineGoals, 'projectNumber');

            setGoals.forEach(function (item) {
                for (var cnt = 0; cnt < 7; cnt++) {
                    item.stations[cnt].isPending = resolveIsPending(item.stations[cnt].name, item.stations, item.showX);
                }
            });

            offlineGoals.forEach(function (item) {
                for (var cnt = 0; cnt < 7; cnt++) {
                    item.stations[cnt].isPending = resolveIsPending(item.stations[cnt].name, item.stations, item.showX);
                }
            });

            renderSetGoalsElement();
            renderOfflineGoalsElement();
            var browserName = getBrowserName();

            LogBroadCast("project scheduled/unscheduled", "Interactive UI", JSON.stringify({
                machineName: machineName, browserName: browserName, plannedSet: plannedSetGoals, plannedOffline: plannedOfflineGoals, mth: mthOfflineGoals
            }));
        },
        BlinkColor: function (valueForSignalr) {
            for (var i = 0; i < colorBlink.length; i++) {

                for (var j = 0; j < valueForSignalr.length; j++) {
                    if (colorBlink[i].LocationId == valueForSignalr[j].LocationId) {
                        // colorBlink.filter(function (el) { return el.LocationId == valueForSignalr.LocationId; })[0].Color = valueForSignalr.Color;
                        colorBlink[i].Color = valueForSignalr[j].Color;

                    }
                }
            }
            //loadAllGoals();
            ////console.log(colorBlink);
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
        loadAllGoals();
        setGoalsApp.$options.methods.refreshRunRate(setGoalsApp);
        offlineGoalsApp.$options.methods.refreshRunRate(offlineGoalsApp);
        var browserName = getBrowserName();
        LogBroadCast(localStorage.getItem("connection-status"), "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName }));
    });

    $.connection.hub.disconnected(function () {
        localStorage.setItem("connection-status", "disconnected");
        if (tryingToReconnect) {
            //notifyUserOfDisconnect(); // Your function to notify user.
            //console.log("disconnected interactive");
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
                loadAllGoals();
                setGoalsApp.$options.methods.refreshRunRate(setGoalsApp);
                offlineGoalsApp.$options.methods.refreshRunRate(offlineGoalsApp);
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


    var color = "status-orange"
    $(document).on('click', '#test', function (e) {
        e.preventDefault();
        if (color == "status-orange") {
            color = "status-red";
        } else {
            color = "status-orange"
        }

        //alert('a');
        var objForTest = {
            classLine: "class3line",
            currentStation: "Completion Station",
            model: "HWX30",
            name: "class3line",
            plannedDate: "05/22/2017",
            projectNumber: "137003",
            sequenceNumber: 5,
            stations: [{ color: "status-green", name: "Set Station", orderNumber: 100, status: "NoAction" },
            { color: color, name: "Offline Station", orderNumber: 200, status: "NoAction" },
            { color: "", name: "QA Station", orderNumber: 300, status: "NoAction" },
            { color: "", name: "Completion Station", orderNumber: 400, status: "NoAction" }
            ]
        };

        setGoals.mergeUniqueByProperty([objForTest], 'projectNumber');
        offlineGoals.mergeUniqueByProperty([objForTest], 'projectNumber');

        renderSetGoalsElement();
        renderOfflineGoalsElement();

    });

    function LogBroadCast(from, type, projectNumber) {
        $.ajax({
            type: "POST",
            url: "/LogBroadCast/AddLog",
            data: { from: from, type: type, project: projectNumber }
        });
    }

    $(window).resize(function () {
        //console.log('resize');
        var windowWidth = $(window).width();
        $('.list-container').slimScroll({ destroy: true });

        var _height = '314px';
        if (windowWidth >= 1400) {
            _height = "405px"
        }
        if (windowWidth >= 1600) {
            _height = "500px"
        }
        if (windowWidth >= 1920) {
            _height = "546px"
        }
        setTimeout(function () {
            $('.list-container').slimScroll({
                size: '14px',
                width: '100%',
                //color: '#ffffff',
                height: _height,
                alwaysVisible: true,
                touchScrollStep: touchScrollStep
            });
        })
    });

    //$(document).on('click', '#changeStation',function (e) {
    //    e.preventDefault();
    //    var id = '#' + $(this).attr('current-station');
    //    if ($(this).attr('current-station') == "planned-offline-goals") {
    //        $(id).hide();
    //        $('#planned-set-goals').show();
    //    } else {
    //        $(id).hide();
    //        $('#planned-offline-goals').show();
    //    }


    //});

    $(document).on('click', "#btn-click", function () {

        colorBlink[1].Color = "blinkRed";
        //console.log(colorBlink[1].Color);
    });
    var loadAllGoals = function () {
        return $.when(
            getPlannedSetGoals(),
            getPlannedOfflineGoals(),
            GetAllProcessStage(),
            GetConfigurations(),
            getColorForBlink()
        ).then(function (setGoalsResp, offlineGoalsResp, processStageResp, configsResp, colorBlinkLoc) {
            if (setGoalsResp[0].success) {
                setGoals.mergeUniqueByProperty(setGoalsResp[0].data, 'projectNumber');
            }
            if (offlineGoalsResp[0].success) {
                offlineGoals.mergeUniqueByProperty(offlineGoalsResp[0].data, 'projectNumber');
            }

            configs = configsResp[0].data;
            processStages = processStageResp[0].data;
            colorBlink = colorBlinkLoc[0].aaData;
            //console.log(colorBlink);
            var windowWidth = $(window).width();
            var _height = '314px';
            if (windowWidth >= 1400) {
                _height = "405px"
            }
            if (windowWidth >= 1600) {
                _height = "500px"
            }
            if (windowWidth >= 1920) {
                _height = "546px"
            }
            setTimeout(function () {
                $('.list-container').slimScroll({
                    size: '14px',
                    width: '100%',
                    //color: '#ffffff',
                    height: _height,
                    alwaysVisible: true,
                    touchScrollStep: touchScrollStep
                });
            })
        });
    }

    var organize = function (xs, key) {
        return xs.reduce(function (rv, x) {
            (rv[x[key]] = rv[x[key]] || []).push(x);
            return rv;
        }, {});
    }

    var dateValueObject = {
        dateValue: moment().format("MMM DD, YYYY").toUpperCase(),
        timeValue: moment().format("hh:mm:ss A"),
        currentMonth: moment().format("MMMM").toUpperCase()
    };
    var todayDay = dateValueObject.dateValue;
    setInterval(function () {
        dateValueObject.dateValue = moment().format("MMM DD, YYYY").toUpperCase();
        dateValueObject.timeValue = moment().format("hh:mm:ss A");
        dateValueObject.currentMonth = moment().format("MMMM").toUpperCase();
        /*if (todayDay != dateValueObject.dateValue) {
            location.reload();
        } else {
            todayDay = dateValueObject.dateValue;
        }*/
    }, 1000);

    function resolveIsPending(stationName, stations, showX) {

        switch (stationName) {
            case 'Set Station':
                var isPending = true;
                for (var index = 0; index < stations.length; index++) {
                    if (stations[index]["status"] !== "NoAction") {
                        isPending = false;
                    }
                    if (stations[index]["name"] === "Set Station" && stations[index]["status"] === "Problem") {
                        isPending = true;
                        break;
                    }                  
                }
                return isPending;
                break;
            case 'Offline Station':
                var isPending = false;
                for (var index = 0; index < stations.length; index++) {
                    if (stations[index]["name"] === "Set Station" && stations[index]["status"] === "InProcess") {
                        isPending = true;
                        break;
                    }
                    if (stations[index]["name"] === "Offline Station" && stations[index]["status"] === "Problem") {
                        isPending = true;
                        break;
                    }   
                    //console.log("isPendingOfflineStation", stations[index]["isPending"]);
                }
                return isPending;
                break;

            case 'QA Station':
                var isPending = false;
                for (var index = 0; index < stations.length; index++) {
                    if (stations[index]["name"] === "Offline Station" && stations[index]["status"] === "InProcess") {
                        isPending = true;
                        break;
                    }

                    if (stations[index]["name"] === "QA Station" && stations[index]["status"] === "Problem") {
                        isPending = true;
                        break;
                    }   
                }
                return isPending;
                break;

            case 'Adjustment Station':
                var isPending = false;
                for (var index = 0; index < stations.length; index++) {
                    // INSP Orange
                    if (stations[index]["name"] === "QA Station" && stations[index]["status"] === "InProcess") {
                        isPending = true;
                        break;
                    }

                    // showX and ADJ Orange
                    //if (showX && stations[index]["name"] === "Adjustment Station" && stations[index]["status"] === "InProcess") {
                    //    isPending = true;
                    //    break;
                    //}

                    if (showX) {
                        isPending = true;
                        break;
                    }

                    if (stations[index]["name"] === "Adjustment Station" && stations[index]["status"] === "Problem") {
                        isPending = true;
                        break;
                    }   

                }
                return isPending;
                break;

            case 'ReCheck Station':
                var isPending = false;
                for (var index = 0; index < stations.length; index++) {
                    if (stations[index]["name"] === "Adjustment Station" && stations[index]["status"] === "InProcess") {
                        isPending = true;
                        break;
                    }
                    if (stations[index]["name"] === "ReCheck Station" && stations[index]["status"] === "Problem") {
                        isPending = true;
                        break;
                    }   
                }
                return isPending;
                break;

            case 'Paint Inspection Station':
                var isPending = false;
                for (var index = 0; index < stations.length; index++) {
                    if (stations[index]["name"] === "ReCheck Station" && stations[index]["status"] === "InProcess") {
                        isPending = true;
                        break;
                    }
                    if (stations[index]["name"] === "Paint Inspection Station" && stations[index]["status"] === "Problem") {
                        isPending = true;
                        break;
                    }   
                }
                return isPending;
                break;

            case 'Completion Station':
                var isPending = false;
                for (var index = 0; index < stations.length; index++) {
                    if (stations[index]["name"] === "Paint Inspection Station" && stations[index]["status"] === "InProcess") {
                        isPending = true;
                        break;
                    }
                    if (stations[index]["name"] === "Completion Station" && stations[index]["status"] === "Problem") {
                        isPending = true;
                        break;
                    }   
                }
                return isPending;
                break;

            default:
                break;
        }

        //return isPending;
    }

    Vue.component('project-stations', {
        props: ['projectitem'],
        template:
            `<span class="status-group">
                <span v-for="station in projectitem.stations" v-bind:class="station.color">
                    <span v-if="station.name===\'Offline Station\'">
                        <i v-if= "projectitem.zeroDefectTruck" class = "fa fa-check"></i>
                    </span>
                    <span v-else-if="station.name===\'Adjustment Station\'">
                        <i v-if="projectitem.showX" class = "fa fa-times"> </i>
                    </span>
                    <span v-else-if="station.name===\'ReCheck Station\'" >
                        <span v-if= "projectitem.returnToAdjustCount">{{projectitem.returnToAdjustCount}}</span>
                    </span>
                   
                     <span v-else-if="station.name === 'Completion Station' && projectitem.hasCheckAtFinal">
                         <i class = "fa fa-times"> </i>
                    </span>
                </span>
        </span>`,


  


    });

    Vue.component('project-item', {
        props: ['projectitem'],
        template: '<div><input type="hidden" /><span class="eco" v-if="projectitem.isECO">E</span><span class="sequence-number">{{projectitem.sequenceNumber}}</span><span :class="lateproject">{{ projectitem.model }}-{{ projectitem.projectNumber}}</span><project-stations v-bind:projectitem="projectitem"></project-stations></div>',
        computed: {
            lateproject: function () {
                return {
                    lateProject: this.projectitem.isProjectPastPromiseDate || this.projectitem.isProjectCritical
                }
            }
        }
    });

    Vue.component('clock', {
        props: ['clock'],
        template:
            '<span><span class="date">{{dateValue}}</span><span class="time">{{timeValue}}</span></span>',
        data: function () {
            return dateValueObject;
        }
    });

    Vue.component('current-month', {
        props: ['currentmonth'],
        template:
            '<span>{{currentMonth}}</span>',
        data: function () {
            return dateValueObject;
        }
    });

    Vue.component('blink-item', {
        props: ['blinkitem'],
        template: '<h2 class="list-title" v-bind:class="blinkitem.Color">High Volume Line</h2>'
    });

    /* function refreshAt(hours, minutes, seconds) {
         var now = new Date();
         var then = new Date();
         if (now.getHours() < 12) {
             if (now.getHours() > hours ||
                (now.getHours() == hours && now.getMinutes() > minutes) ||
                 now.getHours() == hours && now.getMinutes() == minutes && now.getSeconds() >= seconds) {
                 then.setDate(now.getDate() + 1);
             }
             then.setHours(hours);
             then.setMinutes(minutes);
             then.setSeconds(seconds);
 
             var timeout = (then.getTime() - now.getTime());
             setTimeout(function () {
                 window.location.reload(true);
             }, timeout);
         }
     }
 
     refreshAt(1, 0, 0);
     refreshAt(6, 0, 0);*/

    setInterval(function () {
        var now = new Date();
        if (now.getHours() < 12) {
            if ((now.getHours() == 1 && now.getMinutes() == 0 && now.getSeconds() == 0)
                //|| (now.getHours() == 2 && now.getMinutes() == 35 && now.getSeconds() == 0)
            ) {
                var timeOut = (Math.floor(Math.random() * 60) + 1) * 60 * 1000;
                setTimeout(function () {
                    window.location.reload(true);
                    $.ajax({
                        type: 'POST',
                        url: '/LogBroadCast/AddRefreshLog',
                        data: { type: "interactive ui", timeout: timeOut }
                    });
                }, timeOut
                )

            }
        }
    }, 1000);

    function createVueInstance(el, goalsSource, station, blinkColor) {
        //console.log("gs" + goalsSource);
        goalsSource.forEach(function (item) {
            for (var cnt = 0; cnt < 7; cnt++) {
                item.stations[cnt].isPending = resolveIsPending(item.stations[cnt].name, item.stations, item.showX);
            }
        });

        console.log("Goalsourcelog", goalsSource);


        var app = new Vue({
            el: el,
            data: {
                selectedStation: null,
                plannedGoals: {
                    hvlineDataSource: [],
                    lvlineDataSource: [],
                    class3lineDataSource: []
                },
                goals: goalsSource,
                bColor: colorBlink,
                achievedGoals: {
                    hvline: {
                        total: CalculateTotalGoals("hvline", station),
                        achieved: goalsSource.filter(function (el) { return el["classLine"] === "hvline" && el["currentStation"] === "Completed"; }).length,
                        remaining: goalsSource.filter(function (el) { return el["classLine"] === "hvline"; }).length - goalsSource.filter(function (el) { return el["classLine"] === "hvline" && el["currentStation"] === "Completed"; }).length,
                        runrate: CalculateRunRate(CalculateTotalGoals("hvline", station)),
                        actual: CalulateAchievedGoals("hvline", station),
                    },
                    lvline: {
                        total: CalculateTotalGoals("lvline", station),
                        achieved: goalsSource.filter(function (el) { return el["classLine"] === "lvline" && el["currentStation"] === "Completed"; }).length,
                        remaining: goalsSource.filter(function (el) { return el["classLine"] === "lvline"; }).length - goalsSource.filter(function (el) { return el["classLine"] === "lvline" && el["currentStation"] === "Completed"; }).length,
                        runrate: CalculateRunRate(CalculateTotalGoals("lvline", station)),
                        actual: CalulateAchievedGoals("lvline", station),
                    },
                    class3line: {
                        total: CalculateTotalGoals("class3line", station),
                        achieved: goalsSource.filter(function (el) { return el["classLine"] === "class3line" && el["currentStation"] === "Completed"; }).length,
                        remaining: goalsSource.filter(function (el) { return el["classLine"] === "class3line"; }).length - goalsSource.filter(function (el) { return el["classLine"] === "class3line" && el["currentStation"] === "Completed"; }).length,
                        runrate: CalculateRunRate(CalculateTotalGoals("class3line", station)),
                        actual: CalulateAchievedGoals("class3line", station),
                    }
                },
                animatedhvlineAchievedPercent: 0,
                animatedlvlineAchievedPercent: 0,
                animatedclass3lineAchievedPercent: 0
            },
            computed: {
                hvlineAchievedPercent: function () {
                    if (this.achievedGoals.hvline.total == 0) {
                        return 0;
                    } else {
                        return parseInt(this.achievedGoals.hvline.achieved * 100 / this.achievedGoals.hvline.total);
                    }
                },
                lvlineAchievedPercent: function () {
                    if (this.achievedGoals.lvline.total == 0) {
                        return 0;
                    } else {
                        return parseInt(this.achievedGoals.lvline.achieved * 100 / this.achievedGoals.lvline.total);
                    }
                },
                class3lineAchievedPercent: function () {
                    if (this.achievedGoals.class3line.total == 0) {
                        return 0;
                    } else {
                        return parseInt(this.achievedGoals.class3line.achieved * 100 / this.achievedGoals.class3line.total);
                    }
                },
                hvlineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["classLine"] == "hvline";
                    });
                    var self = this
                    var station = self.selectedStation;

                    //$('#pageTitle').fadeOut();

                    if (station == "set") {
                        //this.classList.add("active");
                        var originalText = document.getElementById("pageTitle").innerHTML = "Daily Production Status";
                        if (originalText == "Daily Production Status") {
                            document.getElementById("pageTitle").innerHTML = "Pending Set Trucks"
                        } else {
                            document.getElementById("pageTitle").innerHTML = "Daily Production Status"
                        }
                    }

                    else if (station == "offline") {

                        var originalText = document.getElementById("pageTitle").innerHTML = "Daily Production Status";
                        if (originalText == "Daily Production Status") {
                            document.getElementById("pageTitle").innerHTML = "Pending Offline Trucks"
                        } else {
                            document.getElementById("pageTitle").innerHTML = "Daily Production Status"
                        }
                    }

                    else if (station == "insp") {
                        var originalText = document.getElementById("pageTitle").innerHTML = "Daily Production Status";;
                        if (originalText = "Daily Production Status") {
                            document.getElementById("pageTitle").innerHTML = "Pending Inspection Trucks"
                        } else {
                            document.getElementById("pageTitle").innerHTML = "Daily Production Status"
                        }
                    }

                    else if (station == "adj") {
                        var originalText = document.getElementById("pageTitle").innerHTML = "Daily Production Status";;
                        if (originalText == "Daily Production Status") {
                            document.getElementById("pageTitle").innerHTML = "Pending Adjustment Trucks"
                        } else {
                            document.getElementById("pageTitle").innerHTML = "Daily Production Status"
                        }
                    }
                    else if (station == "rec") {
                        var originalText = document.getElementById("pageTitle").innerHTML = "Daily Production Status";;
                        if (originalText == "Daily Production Status") {
                            document.getElementById("pageTitle").innerHTML = "Pending Re-Check Trucks"
                        } else {
                            document.getElementById("pageTitle").innerHTML = "Daily Production Status"
                        }
                    }
                    else if (station == "bu") {
                        var originalText = document.getElementById("pageTitle").innerHTML = "Daily Production Status";;
                        if (originalText == "Daily Production Status") {
                            document.getElementById("pageTitle").innerHTML = "Pending Button Up Trucks"
                        } else {
                            document.getElementById("pageTitle").innerHTML = "Daily Production Status"
                        }
                    }

                    else if (station == "comp") {
                        var originalText = document.getElementById("pageTitle").innerHTML = "Daily Production Status";
                        if (originalText == "Daily Production Status") {
                            document.getElementById("pageTitle").innerHTML = "Pending Completion Trucks"
                        } else {
                            document.getElementById("pageTitle").innerHTML = "Daily Production Status"
                        }
                    }
                    else {
                        document.getElementById("pageTitle").innerHTML = "Daily Production Status"
                    }

                    //$('#pageTitle').fadeIn();

                    // TODO apply this.selectedStation
                    arr = arr.filter(function (el) {

                        if (self.selectedStation) {
                            if (self.selectedStation == "set") {

                                return el.stations[0].isPending;
                            }
                            else if (self.selectedStation == "offline") {
                                return el.stations[1].isPending;
                            }
                            else if (self.selectedStation == "insp") {
                                return el.stations[2].isPending;
                            }
                            else if (self.selectedStation == "adj") {

                                return el.stations[3].isPending;
                            }
                            else if (self.selectedStation == "rec") {
                                return el.stations[4].isPending;
                            }
                            else if (self.selectedStation == "bu") {
                                return el.stations[5].isPending;
                            }
                            else if (self.selectedStation == "comp") {
                                return el.stations[6].isPending;
                            }
                        } else {
                            return true;
                        }
                    });

                    arr = AddDummyDataToArr(arr.sortBy('sequenceNumber', 0, parseInt));//.sortBy('plannedDate', 1));
                    return arr;
                },

                blink: function () {

                    var arr = this.bColor.filter(function (el) {
                        return el;
                    });


                    arr = AddDummyDataToArr(arr.sortBy('sequenceNumber', 0, parseInt));//.sortBy('plannedDate', 1));
                    //console.log("arr"+arr);
                    //console.log(arr);
                    return arr;
                },
                lvlineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["classLine"] == "lvline";
                    });
                    var self = this
                    // TODO apply this.selectedStation
                    arr = arr.filter(function (el) {
                        console.log("elementlvline===>", el);
                        if (self.selectedStation) {
                            if (self.selectedStation == "set") {
                                return el.stations[0].isPending;
                            }
                            else if (self.selectedStation == "offline") {
                                return el.stations[1].isPending;
                            }
                            else if (self.selectedStation == "insp") {
                                return el.stations[2].isPending;
                            }
                            else if (self.selectedStation == "adj") {
                                return el.stations[3].isPending
                            }
                            else if (self.selectedStation == "rec") {
                                return el.stations[4].isPending;
                            }
                            else if (self.selectedStation == "bu") {
                                return el.stations[5].isPending;
                            }
                            else if (self.selectedStation == "comp") {
                                return el.stations[6].isPending;
                            }
                        } else {
                            return true;
                        }
                    });

                    return AddDummyDataToArr(arr.sortBy('sequenceNumber', 0, parseInt));//.sortBy('plannedDate', 1));
                },
                class3lineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["classLine"] == "class3line";
                    });

                    var self = this
                    // TODO apply this.selectedStation
                    arr = arr.filter(function (el) {
                        console.log("elementclass3line===>", el);
                        if (self.selectedStation) {
                            if (self.selectedStation == "set") {

                                return el.stations[0].isPending;
                            }
                            else if (self.selectedStation == "offline") {
                                return el.stations[1].isPending;
                            }
                            else if (self.selectedStation == "insp") {
                                return el.stations[2].isPending;
                            }
                            else if (self.selectedStation == "adj") {

                                return el.stations[3].isPending
                            }
                            else if (self.selectedStation == "rec") {
                                return el.stations[4].isPending;
                            }
                            else if (self.selectedStation == "bu") {
                                return el.stations[5].isPending;
                            }
                            else if (self.selectedStation == "comp") {
                                return el.stations[6].isPending;
                            }
                        } else {
                            return true;
                        }
                    });
                    return AddDummyDataToArr(arr.sortBy('sequenceNumber', 0, parseInt));//.sortBy('plannedDate', 1));
                },
                hvlineVariance: function () {
                    return parseInt(this.achievedGoals.hvline.actual * 100 / this.achievedGoals.hvline.runrate);
                },
                lvlineVariance: function () {
                    return parseInt(this.achievedGoals.lvline.actual * 100 / this.achievedGoals.lvline.runrate);
                },
                class3lineVariance: function () {
                    return parseInt(this.achievedGoals.class3line.actual * 100 / this.achievedGoals.class3line.runrate);
                }
            },
            methods: {
                organize: organize,
                refreshRunRate: function (_obj) {

                    //console.log(_obj)
                    _obj.achievedGoals.hvline.runrate = CalculateRunRate(CalculateTotalGoals("hvline", station));
                    _obj.achievedGoals.lvline.runrate = CalculateRunRate(CalculateTotalGoals("lvline", station));
                    _obj.achievedGoals.class3line.runrate = CalculateRunRate(CalculateTotalGoals("class3line", station));
                    return;
                },
                handleStationFilter: function (stationIdentifier, event) {
                    $('#pageTitle').hide();
                    if (this.selectedStation == stationIdentifier) {
                        this.selectedStation = null;
                    } else {
                        this.selectedStation = stationIdentifier;
                    }
                    $('#pageTitle').fadeIn(1000);
                    return;
                }
            },
            watch: {
                goals: function (val) {
                    this.achievedGoals.hvline.total = CalculateTotalGoals("hvline", station);
                    this.achievedGoals.hvline.achieved = val.filter(function (el) { return el["classLine"] === "hvline" && el["currentStation"] === "Completed"; }).length
                    this.achievedGoals.hvline.remaining = this.achievedGoals.hvline.total - this.achievedGoals.hvline.achieved;
                    this.achievedGoals.hvline.runrate = CalculateRunRate(CalculateTotalGoals("hvline", station));
                    this.achievedGoals.hvline.actual = CalulateAchievedGoals("hvline", station);

                    this.achievedGoals.lvline.total = CalculateTotalGoals("lvline", station);
                    this.achievedGoals.lvline.achieved = val.filter(function (el) { return el["classLine"] === "lvline" && el["currentStation"] === "Completed"; }).length
                    this.achievedGoals.lvline.remaining = this.achievedGoals.lvline.total - this.achievedGoals.lvline.achieved;
                    this.achievedGoals.lvline.runrate = CalculateRunRate(CalculateTotalGoals("lvline", station));
                    this.achievedGoals.lvline.actual = CalulateAchievedGoals("lvline", station);

                    this.achievedGoals.class3line.total = CalculateTotalGoals("class3line", station);
                    this.achievedGoals.class3line.achieved = val.filter(function (el) { return el["classLine"] === "class3line" && el["currentStation"] === "Completed"; }).length
                    this.achievedGoals.class3line.remaining = this.achievedGoals.class3line.total - this.achievedGoals.class3line.achieved;
                    this.achievedGoals.class3line.runrate = CalculateRunRate(CalculateTotalGoals("class3line", station));
                    this.achievedGoals.class3line.actual = CalulateAchievedGoals("class3line", station);
                },
                hvlineAchievedPercent: function (newValue, oldValue) {
                    animateGoalPercent(newValue, oldValue, this, "animatedhvlineAchievedPercent", 500);
                },
                lvlineAchievedPercent: function (newValue, oldValue) {
                    animateGoalPercent(newValue, oldValue, this, "animatedlvlineAchievedPercent", 500);
                },
                class3lineAchievedPercent: function (newValue, oldValue) {
                    animateGoalPercent(newValue, oldValue, this, "animatedclass3lineAchievedPercent", 500);
                }
            },
            mounted() {
                console.log(this.goals, "Goals")
            }
        });

        return app;
    }

    //var app = new Vue({
    //    el: '#planned-offline-goals',
    //    data: {
    //        message: 'Hello Vue!',
    //        blinkColor: {
    //            hv: colorBlink.filter(function (el) { return el.Location == 'High Volume'; })[0],
    //            lv: colorBlink.filter(function (el) { return el.Location == 'Low Volume'; })[0],
    //            cl3: colorBlink.filter(function (el) { return el.Location == 'Class 3'; })[0]

    //        }
    //    }
    //})

    function getColorForBlink() {
        return $.ajax({//Planned SET GOALS
            type: "GET",
            url: "/AndOn/GetColorForBlink"
        });
    };
    function AddDummyDataToArr(arr) {
        var pageSize = 11;
        if (arr.length < 11) {
            var maxDummyData = pageSize - arr.length;
            for (var i = 0; i < maxDummyData; i++) {
                arr.push({
                    name: "",
                    classLine: "",
                    projectNumber: "",
                    model: '',
                    currentStation: "",
                    sequenceNumber: '',
                    index: Math.floor(i / 2),
                    plannedDate: '',
                    needsAnimation: 0,
                    stations: [
                        {
                            name: 'Set Station',
                            status: 'NoAction',
                            color: '',
                            orderNumber: 1,
                            isPending: 'true'
                        },
                        {
                            name: 'Offline Station',
                            status: 'NoAction',
                            color: '',
                            orderNumber: 2,
                            isPending: ''
                        },
                        {
                            name: 'QA Station',
                            status: 'NoAction',
                            color: '',
                            orderNumber: 3,
                            isPending: ''
                        },
                        {
                            name: 'Adjustment Station',
                            status: 'NoAction',
                            color: '',
                            orderNumber: 4,
                            isPending: ''
                        },
                        {
                            name: 'Recheck Station',
                            status: 'NoAction',
                            color: '',
                            orderNumber: 5,
                            isPending: ''
                        },
                        {
                            name: 'Paint Inspection Station',
                            status: 'NoAction',
                            color: '',
                            orderNumber: 6,
                            isPending: ''
                        },
                        {
                            name: 'Completion Station',
                            status: 'NoAction',
                            color: '',
                            orderNumber: 7,
                            isPending: ''
                        }
                    ]
                })
            }
        }
        return arr;
    }
    function animateGoalPercent(newValue, oldValue, vm, animatedProperty, animationDuration) {
        var animationFrame;
        function animate(time) {
            TWEEN.update(time);
            animationFrame = requestAnimationFrame(animate);
        }
        new TWEEN.Tween({ tweeningNumber: oldValue })
            .easing(TWEEN.Easing.Quadratic.Out)
            .to({ tweeningNumber: newValue }, animationDuration)
            .onUpdate(function () {
                vm[animatedProperty] = this.tweeningNumber.toFixed(0);
            })
            .onComplete(function () {
                cancelAnimationFrame(animationFrame);
            })
            .start()
        animationFrame = requestAnimationFrame(animate);
    }

    function getPlannedSetGoals() {
        return $.ajax({//Planned SET GOALS
            type: "GET",
            url: "/ProcessSheetSnapShot/GetPlannedSetGoals"
        });
    };
    function getPlannedOfflineGoals() {
        return $.ajax({ //Planned Offline GOALS
            type: "GET",
            url: "/ProcessSheetSnapShot/GetPlannedOfflineGoals"
        });
    };

    function GetAllProcessStage() {
        return $.ajax({//Planned SET GOALS
            type: "GET",
            url: "/ProcessSheetSnapShot/GetAllProcessStage"
        });
    };
    function GetConfigurations() {
        return $.ajax({//Planned SET GOALS
            type: "GET",
            url: "/ProcessSheetSnapShot/GetConfigurations"
        });
    };

    function CalculateRunRate(dailyGoals) {//all time are in hours
        var dailyHours = configs.DailyHours;
        var minPerTruck = parseFloat(dailyHours / dailyGoals);
        var shiftStartTime = configs.ShiftStartTime;
        var shiftEndTime = parseFloat(shiftStartTime) + parseFloat(dailyHours) + parseFloat(configs.LunchPeriod);

        var today = new Date();

        var min = today.getMinutes() / 60;
        var sec = today.getSeconds() / (60 * 60);
        var currentTime = today.getHours() + min + sec;

        var lunchHours = configs.LunchPeriod;
        var allowLunchHours = parseFloat(currentTime) > parseFloat(configs.AllowLunchPeriodHrs) ? lunchHours : 0;
        if (currentTime > shiftEndTime) {
            currentTime = shiftEndTime;
        }
        var timeHourElapsed = (parseFloat(currentTime) - parseFloat(shiftStartTime)) - parseFloat(allowLunchHours);
        var runRate = currentTime > parseFloat(shiftStartTime) ? Math.floor(parseFloat(timeHourElapsed) / parseFloat(minPerTruck)) : 0;

        return runRate;

    };

    function CalculateTotalGoals(assemblyline, station) {
        var totalGoals = 0;
        var setStationSeqNumber = 0;
        processStages.filter(function (el) {
            return el.Name == "Set Station";
        })[0].SequenceNumber;//

        var arr = [];
        if (station == "Set Station") {

            setStationSeqNumber = processStages.filter(function (el) {
                return el.Name == "Set Station";
            })[0].SequenceNumber;//

            arr = setGoals;
        }
        else if (station == "Offline Station") {
            setStationSeqNumber = processStages.filter(function (el) {
                return el.Name == "Offline Station";
            })[0].SequenceNumber;//
            arr = offlineGoals;
        }

        arr.filter(function (el) {
            if (el["classLine"] === assemblyline) {
                if (station == "Set Station") {
                    if (el.actualSetDate == null) {
                        totalGoals++;
                    } else if (el.isDisplayed && el.actualSetDate != null) {
                        if (el.actualSetDate == getFormattedDate(new Date())) {
                            totalGoals++;
                        }
                    }
                } else {
                    if (el.actualSetDate == null) {
                        totalGoals++;
                    } else if (el.isDisplayed && el.actualSetDate != null) {
                        if (el.actualSetDate == getFormattedDate(new Date())) {
                            totalGoals++;
                        }
                    }
                }
                /*var currentStation = processStages.filter(function (i) {
                    if (i.Name == el["currentStation"]) {
                        var currentStationSeqNumber = i.SequenceNumber;
                        if (currentStationSeqNumber >= setStationSeqNumber) {
                            //if(el.)
                            achievedGoals++;
                        }

                    }
                });*/
            }
        });
        return totalGoals;
    }
    function CalulateAchievedGoals(assemblyline, station) {
        var achievedGoals = 0;
        var setStationSeqNumber = 0;
        processStages.filter(function (el) {
            return el.Name == "Set Station";
        })[0].SequenceNumber;//

        var arr = [];
        if (station == "Set Station") {

            setStationSeqNumber = processStages.filter(function (el) {
                return el.Name == "Set Station";
            })[0].SequenceNumber;//

            arr = setGoals;
        }
        else if (station == "Offline Station") {
            setStationSeqNumber = processStages.filter(function (el) {
                return el.Name == "Offline Station";
            })[0].SequenceNumber;//
            arr = offlineGoals;
        }

        arr.filter(function (el) {
            if (el["classLine"] === assemblyline) {
                if (station == "Set Station") {
                    if (el.isDisplayed && el.actualSetDate != null) {

                        if (el.actualSetDate == getFormattedDate(new Date())) {
                            achievedGoals++;
                        }
                    }
                } else {
                    if (el.isDisplayed && el.actualOfflineDate != null) {
                        if (el.actualOfflineDate == getFormattedDate(new Date())) {
                            achievedGoals++;
                        }
                    }
                }
                /*var currentStation = processStages.filter(function (i) {
                    if (i.Name == el["currentStation"]) {
                        var currentStationSeqNumber = i.SequenceNumber;
                        if (currentStationSeqNumber >= setStationSeqNumber) {
                            //if(el.)
                            achievedGoals++;
                        }

                    }
                });*/
            }
        });
        return achievedGoals;
    }

    function getFormattedDate(date) {
        var year = date.getFullYear();

        var month = (1 + date.getMonth()).toString();
        month = month.length > 1 ? month : '0' + month;

        var day = date.getDate().toString();
        day = day.length > 1 ? day : '0' + day;

        return month + '/' + day + '/' + year;
    }

    function renderSetGoalsElement() {
        var startIndex = pageSize * (pageIndex - 1);
        var endIndex = startIndex + pageSize - 1;
        var setGoalsLocal = setGoals.sortBy('sequenceNumber', 0, parseInt);//.sortBy('plannedDate', 1);
        totalPages = setGoalsLocal.filter(function (el) { return el["classLine"] === "hvline" }).length;

        if (setGoalsLocal.filter(function (el) { return el["classLine"] === "lvline" }).length > totalPages) {
            totalPages = setGoalsLocal.filter(function (el) { return el["classLine"] === "lvline" }).length;
        }

        if (setGoalsLocal.filter(function (el) { return el["classLine"] === "class3line" }).length > totalPages) {
            totalPages = setGoalsLocal.filter(function (el) { return el["classLine"] === "class3line" }).length;
        }

        if (totalPages % pageSize == 0) {
            totalPages = totalPages / pageSize;
        } else {
            totalPages = parseInt(totalPages / pageSize) + 1;
        }

        var setGoalsLineWise = [];
        setGoalsLineWise.push({
            lineName: "hvline",
            items: setGoalsLocal.filter(function (el) { return el["classLine"] === "hvline" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });

        setGoalsLineWise.push({
            lineName: "lvline",
            items: setGoalsLocal.filter(function (el) { return el["classLine"] === "lvline" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });

        setGoalsLineWise.push({
            lineName: "class3line",
            items: setGoalsLocal.filter(function (el) { return el["classLine"] === "class3line" }).filter(function (e, i) {

                return i >= startIndex && i <= endIndex;
            })
        });



        $(setGoalsLineWise).each(function (index, val) {
            if (val.items.length > 0) {

                //$("#set-goal ." + val.lineName + " ul").empty();
                var linePropertyName = val.lineName + "DataSource";
                var iLength = val.items.length;
                var pageEvenOrOdd = (pageIndex + 1) % 2;
                // var setGoal = setGoals.sortBy('sequenceNumber', 0, parseInt);                
                for (var j = 0; j < iLength; j++) {
                    var i = 0;
                    if (pageEvenOrOdd != 0) {
                        i = j * 2;
                    } else {
                        i = j * 2 + 1;
                    }
                    setGoalsApp.plannedGoals[linePropertyName][i].name = val.items[j].name;
                    setGoalsApp.plannedGoals[linePropertyName][i].classLine = val.items[j].classLine;
                    setGoalsApp.plannedGoals[linePropertyName][i].projectNumber = val.items[j].projectNumber;
                    setGoalsApp.plannedGoals[linePropertyName][i].model = val.items[j].model;
                    setGoalsApp.plannedGoals[linePropertyName][i].sequenceNumber = val.items[j].sequenceNumber;
                    setGoalsApp.plannedGoals[linePropertyName][i].plannedDate = val.items[j].plannedDate;
                    setGoalsApp.plannedGoals[linePropertyName][i].currentStation = val.items[j].currentStation;
                    setGoalsApp.plannedGoals[linePropertyName][i].needsAnimation = 1;

                    for (var cnt = 0; cnt < 7; cnt++) {
                        setGoalsApp.plannedGoals[linePropertyName][i].stations[cnt].color = val.items[j].stations[cnt].color;
                        // setGoalsApp.plannedGoals[linePropertyName][i].stations[cnt].isPending = resolveIsPending(val.items[j].stations[cnt].name, val.items[j].stations);
                    }


                    //setGoalsApp.plannedGoals[linePropertyName][i].stations[0].color = val.items[j].stations[0].color;
                    //setGoalsApp.plannedGoals[linePropertyName][i].stations[1].color = val.items[j].stations[1].color;
                    //setGoalsApp.plannedGoals[linePropertyName][i].stations[2].color = val.items[j].stations[2].color;
                    //setGoalsApp.plannedGoals[linePropertyName][i].stations[3].color = val.items[j].stations[3].color;
                    //setGoalsApp.plannedGoals[linePropertyName][i].stations[4].color = val.items[j].stations[4].color;
                    //setGoalsApp.plannedGoals[linePropertyName][i].stations[5].color = val.items[j].stations[5].color;
                }
                console.log(setGoalsApp, "setGoalsApp");
            }
            //$(val.items).each(function (ii, vv) {
            //    $("#set-goal ." + val.lineName + " ul").append("<li style='display:none;'>" + vv.projectNumber + "</li>");
            //})
        });


    }

    function renderOfflineGoalsElement() {
        var startIndex = pageSize * (pageIndexOffline - 1);
        var endIndex = startIndex + pageSize - 1;
        var setGoalsLocal = offlineGoals.sortBy('sequenceNumber', 0, parseInt);//.sortBy('plannedDate', 1);
        totalPagesOffline = setGoalsLocal.filter(function (el) { return el["classLine"] === "hvline" }).length;

        if (setGoalsLocal.filter(function (el) { return el["classLine"] === "lvline" }).length > totalPagesOffline) {
            totalPagesOffline = setGoalsLocal.filter(function (el) { return el["classLine"] === "lvline" }).length;
        }

        if (setGoalsLocal.filter(function (el) { return el["classLine"] === "class3line" }).length > totalPagesOffline) {
            totalPagesOffline = setGoalsLocal.filter(function (el) { return el["classLine"] === "class3line" }).length;
        }

        if (totalPagesOffline % pageSize == 0) {
            totalPagesOffline = totalPagesOffline / pageSize;
        } else {
            totalPagesOffline = parseInt(totalPagesOffline / pageSize) + 1;
        }

        var setGoalsLineWise = [];
        setGoalsLineWise.push({
            lineName: "hvline",
            items: setGoalsLocal.filter(function (el) { return el["classLine"] === "hvline" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });

        setGoalsLineWise.push({
            lineName: "lvline",
            items: setGoalsLocal.filter(function (el) { return el["classLine"] === "lvline" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });

        setGoalsLineWise.push({
            lineName: "class3line",
            items: setGoalsLocal.filter(function (el) { return el["classLine"] === "class3line" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });
    }

    function initializeLineDataSource(setGoalsApp, pageSize) {

        setGoalsApp.plannedGoals.hvlineDataSource = [];
        setGoalsApp.plannedGoals.lvlineDataSource = [];
        setGoalsApp.plannedGoals.class3lineDataSource = [];
        for (var i = 0; i < pageSize * 2; i++) {
            setGoalsApp.plannedGoals.hvlineDataSource.push({
                name: "",
                classLine: "",
                projectNumber: "",
                model: '',
                sequenceNumber: '',
                index: Math.floor(i / 2),
                plannedDate: '',
                needsAnimation: 0,
                stations: [
                    {
                        name: 'Set Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 1,
                        isPending: ''
                    },
                    {
                        name: 'Offline Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 2,
                        isPending: ''
                    },
                    {
                        name: 'QA Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 3,
                        isPending: ''
                    },
                    {
                        name: 'Adjustment Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 4,
                        isPending: ''
                    },
                    {
                        name: 'ReCheck Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 5,
                        isPending: ''
                    },
                    {
                        name: 'Paint Inspection Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 6,
                        isPending: ''
                    },
                    {
                        name: 'Completion Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 7,
                        isPending: ''
                    }
                ]
            });

            setGoalsApp.plannedGoals.lvlineDataSource.push({
                name: "",
                classLine: "",
                projectNumber: "",
                model: '',
                sequenceNumber: '',
                index: Math.floor(i / 2),
                plannedDate: '',
                needsAnimation: 0,
                stations: [
                    {
                        name: 'Set Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 1,
                        isPending: ''
                    },
                    {
                        name: 'Offline Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 2,
                        isPending: ''
                    },
                    {
                        name: 'QA Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 3,
                        isPending: ''
                    },
                    {
                        name: 'Adjustment Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 4,
                        isPending: ''
                    },
                    {
                        name: 'ReCheck Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 5,
                        isPending: ''
                    },
                    {
                        name: 'Paint Inspection Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 6,
                        isPending: ''
                    },
                    {
                        name: 'Completion Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 7,
                        isPending: ''
                    }
                ]
            });

            setGoalsApp.plannedGoals.class3lineDataSource.push({
                name: "",
                classLine: "",
                projectNumber: "",
                model: '',
                sequenceNumber: '',
                index: Math.floor(i / 2),
                plannedDate: '',
                needsAnimation: 0,
                stations: [
                    {
                        name: 'Set Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 1,
                        isPending: ''
                    },
                    {
                        name: 'Offline Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 2,
                        isPending: ''
                    },
                    {
                        name: 'QA Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 3,
                        isPending: ''
                    },
                    {
                        name: 'Adjustment Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 4,
                        isPending: ''
                    },
                    {
                        name: 'ReCheck Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 5,
                        isPending: ''
                    },
                    {
                        name: 'Paint Inspection Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 6,
                        isPending: ''
                    },
                    {
                        name: 'Completion Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 7,
                        isPending: ''
                    }
                ]
            });
        }
    }


    $(function () {
        loadAllGoals().then(function () {
            setGoalsApp = createVueInstance("#planned-set-goals", setGoals.sortBy('sequenceNumber', 0, parseInt), "Set Station", colorBlink);
            console.log("SetGooals", setGoals.sortBy('sequenceNumber', 0, parseInt));
            offlineGoalsApp = createVueInstance("#planned-offline-goals", offlineGoals.sortBy('sequenceNumber', 0, parseInt), "Offline Station", colorBlink);


            initializeLineDataSource(setGoalsApp, pageSize);
            initializeLineDataSource(offlineGoalsApp, pageSize);

            setInterval(function () {
                setGoalsApp.$options.methods.refreshRunRate(setGoalsApp);
                offlineGoalsApp.$options.methods.refreshRunRate(offlineGoalsApp);
            }, _intervalTime);
            $("#planned-set-goals").velocity("transition.fadeIn", {
                duration: PAGE_TRANSITION_DURATION
            });
        });
    });
}());
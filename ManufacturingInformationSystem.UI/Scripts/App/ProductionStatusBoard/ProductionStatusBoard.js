"use strict";
(function () {
    var setGoals = [];//;loadSetGoals();
    var offlineGoals = [];//; loadOfflineGoals();
    var configs = {};
    var processStages = [];

    var setGoalsApp, offlineGoalsApp;

    var hvtaktTimeMTHTarget, hvtaktTimeYesterday, hvtaktTimeAveMTD;
    var hvthisMonthOffGoal, hvthisMonthRunRate, hvthisMonthMTDActual;
    var hvlineStopDailyGoal, hvlineStopYesterday, hvlineStopAveMTD;

    var lvtaktTimeMTHTarget, lvtaktTimeYesterday, lvtaktTimeAveMTD;
    var lvthisMonthOffGoal, lvthisMonthRunRate, lvthisMonthMTDActual;
    var lvlineStopDailyGoal, lvlineStopYesterday, lvlineStopAveMTD;

    var ticker = $.connection.messageNotification;

    $.extend(ticker.client, {
        SynchronizeData: function (refreshData) {
            console.log("here:", refreshData);
            try {
                window.location.reload(true);
            }
            catch (err) {
                LogBroadCast(localStorage.getItem("connection-status"), "SynchronizeData", JSON.stringify({ data: refreshData }));
            }
        }
        //broadcastStationChangeEvent: function (plannedSetGoals, plannedOfflineGoals, mthOfflineGoals) {
        //    setGoals.mergeUniqueByProperty(plannedSetGoals, 'projectNumber');
        //    offlineGoals.mergeUniqueByProperty(plannedOfflineGoals, 'projectNumber');

        //    renderSetGoalsElement();
        //    renderOfflineGoalsElement();
        //    var browserName = getBrowserName();

        //    //From            "Type"            "project"
        //    LogBroadCast("project scanned", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, plannedSet: plannedSetGoals, plannedOffline: plannedOfflineGoals, mth: mthOfflineGoals }));
        //}//
        //,
        //broadcastProjectUnScheduled: function (stationName, projectNumber, mthOfflineGoals) {
        //    if (stationName == "Set Station") {
        //        setGoals.removeByProperty('projectNumber', projectNumber);
        //    }
        //    if (stationName == "Offline Station") {
        //        offlineGoals.removeByProperty('projectNumber', projectNumber);
        //    }

        //    var browserName = getBrowserName();
        //    LogBroadCast("project scheduled/unscheduled", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, projectNumber: projectNumber }));
        //},
        //broadcastProjectScheduled: function (plannedSetGoals, plannedOfflineGoals, mthOfflineGoals) {
        //    setGoals.mergeUniqueByProperty(plannedSetGoals, 'projectNumber');
        //    offlineGoals.mergeUniqueByProperty(plannedOfflineGoals, 'projectNumber');

        //    renderSetGoalsElement();
        //    renderOfflineGoalsElement();
        //    var browserName = getBrowserName();

        //    LogBroadCast("project scheduled/unscheduled", "Interactive UI", JSON.stringify({
        //        machineName: machineName, browserName: browserName, plannedSet: plannedSetGoals, plannedOffline: plannedOfflineGoals, mth: mthOfflineGoals
        //    }));
        //}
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


    $(document).on('click', '#test', function (e) {
        e.preventDefault();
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
    });



    var loadAllGoals = function () {
        return $.when(
            getPlannedOfflineGoals(),
            GetAllProcessStage(),
            GetConfigurations(),

            GetTaktTimeAverageMtd(),
            GetTaktTimeMTHTarget(),
            GetTaktTimeYesterday(),

            GetThisMonthGoal(),
            GetThisMonthRunRate(),
            GetThisMonthMTDActual(),

            GetLineStopDailyGoal(),
            GetLineStopYesterday(),
            GetLineStopAveMTD()
        ).then(function (offlineGoalsResp, processStageResp, configsResp, getTaktTimeAverageMtd, getTaktTimeMTHTarget, getTaktTimeYesterday,
            getThisMonthGoal,
            getThisMonthRunRate,
            getThisMonthMTDActual,

            getLineStopDailyGoal,
            getLineStopYesterday,
            getLineStopAveMTD
        ) {
            if (offlineGoalsResp[0].success) {
                offlineGoals.mergeUniqueByProperty(offlineGoalsResp[0].data, 'projectNumber');
            }
            if (getTaktTimeAverageMtd[0].success) {
                hvtaktTimeAveMTD = getTaktTimeAverageMtd[0].data.hvline;
                lvtaktTimeAveMTD = getTaktTimeAverageMtd[0].data.lvline;
            }
            if (getTaktTimeMTHTarget[0].success) {
                hvtaktTimeMTHTarget = getTaktTimeMTHTarget[0].data.hvline;
                lvtaktTimeMTHTarget = getTaktTimeMTHTarget[0].data.lvline;
            }
            if (getTaktTimeYesterday[0].success) {
                hvtaktTimeYesterday = getTaktTimeYesterday[0].data.hvline;
                lvtaktTimeYesterday = getTaktTimeYesterday[0].data.lvline;
            }

            if (getThisMonthGoal[0].success) {
                hvthisMonthOffGoal = getThisMonthGoal[0].data.hvline;
                lvthisMonthOffGoal = getThisMonthGoal[0].data.lvline;
            }
            if (getThisMonthRunRate[0].success) {
                hvthisMonthRunRate = getThisMonthRunRate[0].data.hvline;
                lvthisMonthRunRate = getThisMonthRunRate[0].data.lvline;
            }
            if (getThisMonthMTDActual[0].success) {
                hvthisMonthMTDActual = getThisMonthMTDActual[0].data.hvline;
                lvthisMonthMTDActual = getThisMonthMTDActual[0].data.lvline;
            }

            if (getLineStopDailyGoal[0].success) {
                hvlineStopDailyGoal = getLineStopDailyGoal[0].data.hvline;
                lvlineStopDailyGoal = getLineStopDailyGoal[0].data.lvline;
            }
            if (getLineStopYesterday[0].success) {
                hvlineStopYesterday = getLineStopYesterday[0].data.hvline;
                lvlineStopYesterday = getLineStopYesterday[0].data.lvline;
            }
            if (getLineStopAveMTD[0].success) {
                hvlineStopAveMTD = getLineStopAveMTD[0].data.hvline;
                lvlineStopAveMTD = getLineStopAveMTD[0].data.lvline;
            }

            configs = configsResp[0].data;
            processStages = processStageResp[0].data;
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
    }, 1000);

    setInterval(function () {
        var now = new Date();
        if (now.getHours() < 12) {
            if ((now.getHours() == 1 && now.getMinutes() == 0 && now.getSeconds() == 0)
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

    function createVueInstance(el, goalsSource, station) {
        var app = new Vue({
            el: el,
            data: {
                plannedGoals: {
                    hvlineDataSource: [],
                    lvlineDataSource: [],
                    class3lineDataSource: []
                },
                goals: goalsSource,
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
                taktTime: {
                    hvline: {
                        mthTarget: hvtaktTimeMTHTarget,   
                        yesterday: hvtaktTimeYesterday,   
                        averageMtd: hvtaktTimeAveMTD      
                    },
                    lvline: {
                        mthTarget: lvtaktTimeMTHTarget,
                        yesterday: lvtaktTimeYesterday,
                        averageMtd: lvtaktTimeAveMTD
                    },
                    class3line: {
                        mthTarget: 0,   
                        yesterday: 0,   
                        averageMtd: 0   
                    }
                },
                thisMonthAchievedGoals: {
                    hvline: {
                        offGoal: hvthisMonthOffGoal,           
                        runRate: hvthisMonthRunRate,           
                        MTDActual: hvthisMonthMTDActual        
                    },
                    lvline: {
                        offGoal: lvthisMonthOffGoal,
                        runRate: lvthisMonthRunRate,
                        MTDActual: lvthisMonthMTDActual
                    },
                    class3line: {
                        offGoal: 0,
                        runRate: 0,
                        MTDActual: 0
                    }
                },
                lineStop: {
                    hvline: {
                        dailyGoal: hvlineStopDailyGoal,
                        yesterday: hvlineStopYesterday,
                        aveMTD: hvlineStopAveMTD
                    },
                    lvline: {
                        dailyGoal: lvlineStopDailyGoal,
                        yesterday: lvlineStopYesterday,
                        aveMTD: lvlineStopAveMTD
                    },
                    class3line: {
                        dailyGoal: 0,
                        yesterday: 0,
                        aveMTD: 0
                    }
                }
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

                    arr = AddDummyDataToArr(arr.sortBy('sequenceNumber', 0, parseInt));//.sortBy('plannedDate', 1));
                    return arr;
                },
                lvlineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["classLine"] == "lvline";
                    });
                    return AddDummyDataToArr(arr.sortBy('sequenceNumber', 0, parseInt));//.sortBy('plannedDate', 1));
                },
                class3lineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["classLine"] == "class3line";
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
                    _obj.achievedGoals.hvline.runrate = CalculateRunRate(CalculateTotalGoals("hvline", station));
                    _obj.achievedGoals.lvline.runrate = CalculateRunRate(CalculateTotalGoals("lvline", station));
                    _obj.achievedGoals.class3line.runrate = CalculateRunRate(CalculateTotalGoals("class3line", station));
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
                }

            }
        });

        return app;
    }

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

    function GetTaktTimeMTHTarget(assemblyline) {
        return $.ajax({
            type: "GET",
            url: "/ProductionStatusBoard/GetTaktTimeMTHTarget"
        });
    }
    function GetTaktTimeYesterday(assemblyline) {
        return $.ajax({
            type: "GET",
            url: "/ProductionStatusBoard/GetTaktTimeYesterday"
        });
    }
    function GetTaktTimeAverageMtd(assemblyline) {
        return $.ajax({
            type: "GET",
            url: "/ProductionStatusBoard/GetTaktTimeAverageMtd"
        });
    }

    function GetThisMonthGoal(assemblyline) {
        return $.ajax({
            type: "GET",
            url: "/ProductionStatusBoard/GetThisMonthGoal"
        });
    }
    function GetThisMonthRunRate(assemblyline) {
        return $.ajax({
            type: "GET",
            url: "/ProductionStatusBoard/GetThisMonthRunRate"
        });
    }
    function GetThisMonthMTDActual(assemblyline) {
        return $.ajax({
            type: "GET",
            url: "/ProductionStatusBoard/GetThisMonthMTDActual"
        });
    }

    function GetLineStopDailyGoal(assemblyline) {
        return $.ajax({
            type: "GET",
            url: "/ProductionStatusBoard/GetLineStopDailyGoal"
        });
    }
    function GetLineStopYesterday(assemblyline) {
        return $.ajax({
            type: "GET",
            url: "/ProductionStatusBoard/GetLineStopYesterday"
        });
    }
    function GetLineStopAveMTD(assemblyline) {
        return $.ajax({
            type: "GET",
            url: "/ProductionStatusBoard/GetLineStopAveMTD"
        });
    }

    $(function () {
        loadAllGoals().then(function () {
            offlineGoalsApp = createVueInstance("#app", offlineGoals.sortBy('sequenceNumber', 0, parseInt), "Offline Station");

            setInterval(function () {
                setGoalsApp.$options.methods.refreshRunRate(setGoalsApp);
                offlineGoalsApp.$options.methods.refreshRunRate(offlineGoalsApp);
            }, 180000);
        });
    });
}());



















///// <reference path="../../jquery-2.1.1.min.js" />


//if (!window.app) {
//    window.app = {};
//}

//window.app.ProductionStatusBoard = (function ($) {
//    var line = $("#Line").val();
//    var ticker = $.connection.productionStatusBoardNotification;
//    $.extend(ticker.client, {
//        SyncronizeData: function (refreshData) {
//            console.log("here:", refreshData);
//            try {
//                initUI();
//            }
//            catch (err) {
//                LogBroadCast(localStorage.getItem("connection-status"), "SyncronizeData", JSON.stringify({ data: refreshData }));
//            }
//        }
//    });

//    $.connection.hub.logging = true;
//    $.connection.hub.start();

//    var setIntervalHub = 0;
//    var tryingToReconnect = false;

//    $.connection.hub.reconnecting(function () {
//        tryingToReconnect = true;
//        localStorage.setItem("connection-status", "reconnecting");
//    });

//    $.connection.hub.reconnected(function () {
//        tryingToReconnect = false;

//        //initUI();
//        location.reload();
//        var browserName = getBrowserName();
//        LogBroadCast(localStorage.getItem("connection-status"), "ProductionStatusBoard", JSON.stringify({ machineName: machineName, browserName: browserName }));
//    });

//    $.connection.hub.disconnected(function () {
//        localStorage.setItem("connection-status", "disconnected");
//        if (tryingToReconnect) {
//            //notifyUserOfDisconnect(); // Your function to notify user.
//            console.log("disconnected ProductionStatusBoard");
//            setTimeout(function () {
//                reconnect();
//            }, 10000);
//        }
//    });

//    function reconnect() {
//        // Start the connection
//        $.connection.hub.logging = true;
//        $.connection.hub.start()
//            .then(function () {
//                location.reload();
//                //initUI();
//            });

//    }
//    function getBrowserName() {
//        if ((navigator.userAgent.indexOf("Opera") || navigator.userAgent.indexOf('OPR')) != -1) {
//            return "Opera";
//        }
//        else if (navigator.userAgent.indexOf("Chrome") != -1) {
//            return "Chrome";
//        }
//        else if (navigator.userAgent.indexOf("Safari") != -1) {
//            return "Safari";
//        }
//        else if (navigator.userAgent.indexOf("Firefox") != -1) {
//            return "Firefox";
//        }
//        else if ((navigator.userAgent.indexOf("MSIE") != -1) || (!!document.documentMode == true)) //IF IE > 10
//        {
//            return 'IE';
//        }
//        else {
//            return 'unknown';
//        }
//    }

//    function LogBroadCast(from, type, projectNumber) {
//        $.ajax({
//            type: "POST",
//            url: "/LogBroadCast/AddLog",
//            data: { from: from, type: type, project: projectNumber }
//        });
//    }

//    var onDocumentReady = function () {
//        initUI();
//        initEvent();
//    },
//        initEvent = function () {
//        },
//        initUI = function () {
//            getLineOperationControlData();
//        },
//        getLineOperationControlData = function () {
//            $.when(getTodayGoal(line), getMonthGoal(line), getTaktTime(line), getLineStop(line))
//                .done(function (d1, d2, d3, d4) {
//                    console.log(d3[0].Data);
//                    var app = new Vue({
//                        el: '#app',
//                        data: function () {
//                            return {
//                                todayGoal: '',
//                                todayRunRate: '',
//                                todayActual: '',
//                                thisMonthGoal: '',
//                                thisMonthRunRate: '',
//                                thisMonthActual: '',
//                                taktTimeMthTarget: '',
//                                taktTimeYesterday: '',
//                                taktTimeAveMTD: '',
//                                lineStopDailyGoal: '',
//                                lineStopYesterday: '',
//                                lineStopAveMTD: ''
//                            };
//                        },
//                        methods: {
//                            updateData: function () {
//                                this.todayGoal = d1[0].Data.Goal;
//                                this.todayRunRate = d1[0].Data.RunRate;
//                                this.todayActual = d1[0].Data.Actual;
//                                this.thisMonthGoal = d2[0].Data.Goal;
//                                this.thisMonthRunRate = d2[0].Data.RunRate;
//                                this.thisMonthActual = d2[0].Data.MTDActual;
//                                this.taktTimeMthTarget = d3[0].Data.MthTarget;
//                                this.taktTimeYesterday = d3[0].Data.Yesterday;
//                                this.taktTimeAveMTD = d3[0].Data.AveMTD;
//                                this.lineStopDailyGoal = d4[0].Data.DailyGoal;
//                                this.lineStopYesterday = d4[0].Data.Yesterday;
//                                this.lineStopAveMTD = d4[0].Data.AveMT;
//                            }
//                        },
//                        mounted: function () {
//                            this.updateData();
//                        },
//                        watch: {
//                            'taktTimeMthTarget': function (val) {
//                                console.log("watch new value: ", val);
//                            },
//                            'taktTimeYesterday': function (val) {
//                                console.log("watch new value: ", val);
//                            },
//                            'taktTimeAveMTD': function (val) {
//                                console.log("watch new value: ", val);
//                            }
//                        }    
//                    });
//                    console.log(app);
//                });
//        },
//        getTodayGoal = function (line) {
//            return $.ajax({
//                type: 'GET',
//                url: '/ProductionStatusBoard/TodayGoal',
//                data: {line: line },
//                contentType: "application/json;charset=utf-8",
//            });
//        },
//        getMonthGoal = function (line) {
//            return $.ajax({
//                type: 'GET',
//                url: '/ProductionStatusBoard/MonthGoal',
//                data: { line: line },
//                contentType: "application/json;charset=utf-8",
//            });
//        },
//        getTaktTime = function (line) {
//            return $.ajax({
//                type: 'GET',
//                url: '/ProductionStatusBoard/TaktTime',
//                data: { line: line },
//                contentType: "application/json;charset=utf-8",
//            });
//        },
//        getLineStop = function (line) {
//            return $.ajax({
//                type: 'GET',
//                url: '/ProductionStatusBoard/LineStop',
//                data: { line: line },
//                contentType: "application/json;charset=utf-8",
//            });
//        };

//    return {
//        onDocumentReady: onDocumentReady,
//    };

//}(jQuery));

//jQuery(app.ProductionStatusBoard.onDocumentReady);

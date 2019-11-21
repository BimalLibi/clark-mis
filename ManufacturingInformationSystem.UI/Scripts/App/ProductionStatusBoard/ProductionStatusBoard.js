/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.ProductionStatusBoard = (function ($) {
    var line = $("#Line").val();
    var ticker = $.connection.productionStatusBoardNotification;
    $.extend(ticker.client, {
        SyncronizeData: function (refreshData) {
            console.log("here:", refreshData);
            try {
                initUI();
            }
            catch (err) {
                LogBroadCast(localStorage.getItem("connection-status"), "SyncronizeData", JSON.stringify({ data: refreshData }));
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
        LogBroadCast(localStorage.getItem("connection-status"), "ProductionStatusBoard", JSON.stringify({ machineName: machineName, browserName: browserName }));
    });

    $.connection.hub.disconnected(function () {
        localStorage.setItem("connection-status", "disconnected");
        if (tryingToReconnect) {
            //notifyUserOfDisconnect(); // Your function to notify user.
            console.log("disconnected ProductionStatusBoard");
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
        initUI();
        initEvent();
    },
        initEvent = function () {
        },
        initUI = function () {
            getLineOperationControlData();
        },
        getLineOperationControlData = function () {
            $.when(getTodayGoal(line), getMonthGoal(line), getTaktTime(line), getLineStop(line))
                .done(function (d1, d2, d3, d4) {
                    console.log(d3[0].Data);
                    var app = new Vue({
                        el: '#app',
                        data: function () {
                            return {
                                todayGoal: '',
                                todayRunRate: '',
                                todayActual: '',
                                thisMonthGoal: '',
                                thisMonthRunRate: '',
                                thisMonthActual: '',
                                taktTimeMthTarget: '',
                                taktTimeYesterday: '',
                                taktTimeAveMTD: '',
                                lineStopDailyGoal: '',
                                lineStopYesterday: '',
                                lineStopAveMTD: ''
                            };
                        },
                        methods: {
                            updateData: function () {
                                this.todayGoal = d1[0].Data.Goal;
                                this.todayRunRate = d1[0].Data.RunRate;
                                this.todayActual = d1[0].Data.Actual;
                                this.thisMonthGoal = d2[0].Data.Goal;
                                this.thisMonthRunRate = d2[0].Data.RunRate;
                                this.thisMonthActual = d2[0].Data.MTDActual;
                                this.taktTimeMthTarget = d3[0].Data.MthTarget;
                                this.taktTimeYesterday = d3[0].Data.Yesterday;
                                this.taktTimeAveMTD = d3[0].Data.AveMTD;
                                this.lineStopDailyGoal = d4[0].Data.DailyGoal;
                                this.lineStopYesterday = d4[0].Data.Yesterday;
                                this.lineStopAveMTD = d4[0].Data.AveMT;
                            }
                        },
                        mounted: function () {
                            this.updateData();
                        },
                        watch: {
                            'taktTimeMthTarget': function (val) {
                                console.log("watch new value: ", val);
                            },
                            'taktTimeYesterday': function (val) {
                                console.log("watch new value: ", val);
                            },
                            'taktTimeAveMTD': function (val) {
                                console.log("watch new value: ", val);
                            }
                        }    
                    });
                    console.log(app);
                });
        },
        getTodayGoal = function (line) {
            return $.ajax({
                type: 'GET',
                url: '/ProductionStatusBoard/TodayGoal',
                data: {line: line },
                contentType: "application/json;charset=utf-8",
            });
        },
        getMonthGoal = function (line) {
            return $.ajax({
                type: 'GET',
                url: '/ProductionStatusBoard/MonthGoal',
                data: { line: line },
                contentType: "application/json;charset=utf-8",
            });
        },
        getTaktTime = function (line) {
            return $.ajax({
                type: 'GET',
                url: '/ProductionStatusBoard/TaktTime',
                data: { line: line },
                contentType: "application/json;charset=utf-8",
            });
        },
        getLineStop = function (line) {
            return $.ajax({
                type: 'GET',
                url: '/ProductionStatusBoard/LineStop',
                data: { line: line },
                contentType: "application/json;charset=utf-8",
            });
        };

    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.ProductionStatusBoard.onDocumentReady);

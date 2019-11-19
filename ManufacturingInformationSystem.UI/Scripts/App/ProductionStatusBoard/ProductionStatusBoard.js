/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.ProductionStatusBoard = (function ($) {
    var line = $("#Line").val();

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
                    var app = new Vue({
                        el: '#app',
                        data: {
                            message: 'Hello Vue!',
                            lineOperationControlData: {
                                todayGoal: d1[0].Data.Goal,
                                todayRunRate: d1[0].Data.RunRate,
                                todayActual: d1[0].Data.Actual,
                                thisMonthGoal: d2[0].Data.Goal,
                                thisMonthRunRate: d2[0].Data.RunRate,
                                thisMonthActual: d2[0].Data.MTDActual,
                                taktTimeMthTarget: d3[0].Data.MthTarget,
                                taktTimeYesterday: d3[0].Data.Yesterday,
                                taktTimeAveMTD: d3[0].Data.AveMTD,
                                lineStopDailyGoal: d4[0].Data.DailyGoal,
                                lineStopYesterday: d4[0].Data.Yesterday,
                                lineStopAveMTD: d4[0].Data.AveMTD
                            }
                        }
                    });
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

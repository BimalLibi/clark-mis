"use strict";

(function () {
    var touchScrollStep = 1;
    var PAGE_TRANSITION_DURATION = 2000;
    var setCTWTSchedules = [];
    var pageSize = 6;
    var pageIndex = 1;
    var totalPages = 1;
    var setCTWTSchedulesApp;
    var ticker = $.connection.messageNotification;

    $.extend(ticker.client, {
        broadcastCTWTSchedulePicklistChangeEvent: function (ctwtScheduleList) {
            setCTWTSchedules.mergeUniqueByProperty(ctwtScheduleList, 'ProjectNumber');
            renderSetCTWTSchedulesElement();
            var browserName = getBrowserName();
            LogBroadCast("ctwtschedule list changed", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, ctwtScheduleSet: ctwtScheduleList }));
        },

        broadcastRemoveCTWTScheduleEvent: function (projectNumber) {
            setCTWTSchedules.removeByProperty('ProjectNumber', projectNumber);
            var browserName = getBrowserName();
            LogBroadCast("ctwtschedule-projectnumber removed", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, projectNumber: projectNumber }));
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
        loadAllCTWTSchedules();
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
                loadAllCTWTSchedules();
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

    $(window).resize(function () {
        //console.log('resize');
        var windowWidth = $(window).width();
        $('.list-container').slimScroll({ destroy: true });

        var _height = '450px';
        if (windowWidth >= 1400) {
            _height = "505px"
        }
        if (windowWidth >= 1600) {
            _height = "600px"
        }
        if (windowWidth >= 1920) {
            _height = "750px"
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

    var loadAllCTWTSchedules = function () {
        return $.when(
            getCTWTSchedules()
        ).then(function (setCTWTSchedulesResp) {
            if (setCTWTSchedulesResp.success) {
                setCTWTSchedules.mergeUniqueByProperty(setCTWTSchedulesResp.data, 'ProjectNumber');
            }

            var windowWidth = $(window).width();
            var _height = '450px';
            if (windowWidth >= 1400) {
                _height = "505px"
            }
            if (windowWidth >= 1600) {
                _height = "600px"
            }
            if (windowWidth >= 1920) {
                _height = "750px"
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

    Vue.component('project-stages', {
        props: ['projectstages'],
        template:
            '<span class="status-group"><span v-for="stage in stages" v-bind:class="stage.Color"></span></span>',
        computed: {
            stages: function () {
                return this.projectstages.sortBy('OrderNumber', 1, parseInt);
            }
        }
    });

    Vue.component('project-item', {
        props: ['projectitem'],
        template: '<div><span class="sequence-number">{{projectitem.SequenceNumber}}</span><span class="project">{{ projectitem.Model }}-{{ projectitem.ProjectNumber}}</span><project-stages v-bind:projectstages="projectitem.Stages"></project-stages></div>',
    });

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

    function createVueInstance(el, ctwtSchedulesSource) {
        var app = new Vue({
            el: el,
            data: {
                ctwtSchedules: {
                    hvlineDataSource: []
                },
                goals: ctwtSchedulesSource
            },
            computed: {
                hvlineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["ClassLine"] == "hvline";
                    });

                    arr = AddDummyDataToArr(arr.sortBy('SequenceNumber', 1, parseInt));
                    return arr;
                }
            },
            methods: {
                organize: organize
            }
        });

        return app;
    }

    function AddDummyDataToArr(arr) {
        var pageSize = 15;
        if (arr.length < 15) {
            var maxDummyData = pageSize - arr.length;
            for (var i = 0; i < maxDummyData; i++) {
                arr.push({
                    ProjectSheetId: "",
                    Name: "",
                    ClassLine: "",
                    ProjectNumber: "",
                    Model: '',
                    SequenceNumber: '',
                    Index: Math.floor(i / 2),
                    NeedsAnimation: 0,
                    Stages: [
                        {
                            Id: '',
                            Name: 'Other Components Painted',
                            Status: 'NoAction',
                            Color: '',
                            OrderNumber: 1
                        },
                        {
                            Id: '',
                            Name: 'Counterweight Painted',
                            Status: 'NoAction',
                            Color: '',
                            OrderNumber: 2
                        },
                        {
                            Id: '',
                            Name: 'Set Station',
                            Status: 'NoAction',
                            Color: '',
                            OrderNumber: 3
                        }
                    ]
                })
            }
        }
        return arr;
    }

    function getCTWTSchedules() {
        return $.ajax({//CTWT-Schedules list
            type: "GET",
            url: "/ProcessSheetCTWTSchedule/getCTWTSchedules"
        });
    };

    function renderSetCTWTSchedulesElement() {
        var startIndex = pageSize * (pageIndex - 1);
        var endIndex = startIndex + pageSize - 1;
        var setGoalsLocal = setCTWTSchedules.sortBy('SequenceNumber', 0, parseInt);
        totalPages = setGoalsLocal.filter(function (el) { return el["ClassLine"] === "hvline" }).length;

        if (totalPages % pageSize == 0) {
            totalPages = totalPages / pageSize;
        } else {
            totalPages = parseInt(totalPages / pageSize) + 1;
        }

        var setCTWTSchedulesLineWise = [];
        setCTWTSchedulesLineWise.push({
            lineName: "hvline",
            items: setGoalsLocal.filter(function (el) { return el["ClassLine"] === "hvline" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });

        $(setCTWTSchedulesLineWise).each(function (index, val) {
            if (val.items.length > 0) {
                var linePropertyName = val.lineName + "DataSource";
                var iLength = val.items.length;
                var pageEvenOrOdd = (pageIndex + 1) % 2;
                for (var j = 0; j < iLength; j++) {
                    var i = 0;
                    if (pageEvenOrOdd != 0) {
                        i = j * 2;
                    } else {
                        i = j * 2 + 1;
                    }

                    setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].ProjectSheetId = val.items[j].ProjectSheetId;
                    setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].Name = val.items[j].Name;
                    setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].ClassLine = val.items[j].ClassLine;
                    setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].ProjectNumber = val.items[j].ProjectNumber;
                    setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].Model = val.items[j].Model;
                    setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].SequenceNumber = val.items[j].SequenceNumber;
                    setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].NeedsAnimation = 1;

                    for (var cnt = 0; cnt < val.items[j].Stages.length; cnt++) {
                        setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].Stages[cnt].Id = val.items[j].Stages[cnt].Id;
                        setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].Stages[cnt].Name = val.items[j].Stages[cnt].Name;
                        setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].Stages[cnt].Status = val.items[j].Stages[cnt].Status;
                        setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].Stages[cnt].Color = val.items[j].Stages[cnt].Color;
                        setCTWTSchedulesApp.ctwtSchedules[linePropertyName][i].Stages[cnt].OrderNumber = val.items[j].Stages[cnt].OrderNumber;
                    }
                }
            }
        });
    }

    function initializeLineDataSource(setCTWTSchedulesApp, pageSize) {
        setCTWTSchedulesApp.ctwtSchedules.hvlineDataSource = [];
        for (var i = 0; i < pageSize * 2; i++) {
            setCTWTSchedulesApp.ctwtSchedules.hvlineDataSource.push({
                ProjectSheetId: "",
                Name: "",
                ClassLine: "",
                ProjectNumber: "",
                Model: '',
                SequenceNumber: '',
                Index: Math.floor(i / 2),
                NeedsAnimation: 0,
                Stages: [
                    {
                        Id: '',
                        Name: 'Other Components Painted',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 1
                    },
                    {
                        Id: '',
                        Name: 'Counterweight Painted',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 2
                    },
                    {
                        Id: '',
                        Name: 'Set Station',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 3
                    }
                ]
            });
        }
    }


    $(function () {
        loadAllCTWTSchedules().then(function () {
            setCTWTSchedulesApp = createVueInstance("#ctwt-schedules", setCTWTSchedules.sortBy('SequenceNumber', 1, parseInt));

            initializeLineDataSource(setCTWTSchedulesApp, pageSize);

            $("#ctwt-schedules").velocity("transition.fadeIn", {
                duration: PAGE_TRANSITION_DURATION
            });
        });
    });
}());

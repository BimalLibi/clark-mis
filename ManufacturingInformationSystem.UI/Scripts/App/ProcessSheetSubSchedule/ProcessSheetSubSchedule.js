"use strict";

(function () {
    var touchScrollStep = 1;
    var PAGE_TRANSITION_DURATION = 2000;
    var setSubSchedules = [];
    var pageSize = 6;
    var pageIndex = 1;
    var totalPages = 1;
    var setSubSchedulesApp;
    var ticker = $.connection.messageNotification;

    $.extend(ticker.client, {
        broadcastSubSchedulePicklistChangeEvent: function (subScheduleList) {
            setSubSchedules.mergeUniqueByProperty(subScheduleList, 'ProjectNumber');
            renderSetSubSchedulesElement();
            var browserName = getBrowserName();
            LogBroadCast("subschedule list scanned", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, subScheduleSet: subScheduleList}));
        },

        broadcastRemoveSubScheduleEvent: function (projectNumber) {
            setSubSchedules.removeByProperty('ProjectNumber', projectNumber);  
            var browserName = getBrowserName();
            LogBroadCast("subschedule-projectnumber removed", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, projectNumber: projectNumber }));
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
        loadAllSubSchedules();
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
                loadAllSubSchedules();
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

    var loadAllSubSchedules = function () {
        return $.when(
            getSubSchedules()
        ).then(function (setSubSchedulesResp) {
            if (setSubSchedulesResp.success) {
                setSubSchedules.mergeUniqueByProperty(setSubSchedulesResp.data, 'ProjectNumber');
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

    function createVueInstance(el, subSchedulesSource) {
        var app = new Vue({
            el: el,
            data: {
                subSchedules: {
                    hvlineDataSource: [],
                    lvlineDataSource: [],
                    class3lineDataSource: []
                },
                goals: subSchedulesSource
            },
            computed: {
                hvlineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["ClassLine"] == "hvline";
                    });

                    arr = AddDummyDataToArr(arr.sortBy('SequenceNumber', 1, parseInt));
                    return arr;
                },
                lvlineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["ClassLine"] == "lvline";
                    });
                    return AddDummyDataToArr(arr.sortBy('SequenceNumber', 1, parseInt));
                },
                class3lineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["ClassLine"] == "class3line";
                    });
                    return AddDummyDataToArr(arr.sortBy('SequenceNumber', 1, parseInt));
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
                            Name: 'Weld',
                            Status: 'NoAction',
                            Color: '',
                            OrderNumber: 1
                        },
                        {
                            Id: '',
                            Name: 'Paint',
                            Status: 'NoAction',
                            Color: '',
                            OrderNumber: 2
                        }
                    ]
                })
            }
        }
        return arr;
    }

    function getSubSchedules() {
        return $.ajax({//Sub-Schedules list
            type: "GET",
            url: "/ProcessSheetSubSchedule/GetSubSchedules"
        });
    };

    function renderSetSubSchedulesElement() {
        var startIndex = pageSize * (pageIndex - 1);
        var endIndex = startIndex + pageSize - 1;
        var setGoalsLocal = setSubSchedules.sortBy('SequenceNumber', 0, parseInt);
        totalPages = setGoalsLocal.filter(function (el) { return el["ClassLine"] === "hvline" }).length;

        if (setGoalsLocal.filter(function (el) { return el["ClassLine"] === "lvline" }).length > totalPages) {
            totalPages = setGoalsLocal.filter(function (el) { return el["ClassLine"] === "lvline" }).length;
        }

        if (setGoalsLocal.filter(function (el) { return el["ClassLine"] === "class3line" }).length > totalPages) {
            totalPages = setGoalsLocal.filter(function (el) { return el["ClassLine"] === "class3line" }).length;
        }

        if (totalPages % pageSize == 0) {
            totalPages = totalPages / pageSize;
        } else {
            totalPages = parseInt(totalPages / pageSize) + 1;
        }

        var setSubSchedulesLineWise = [];
        setSubSchedulesLineWise.push({
            lineName: "hvline",
            items: setGoalsLocal.filter(function (el) { return el["ClassLine"] === "hvline" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });

        setSubSchedulesLineWise.push({
            lineName: "lvline",
            items: setGoalsLocal.filter(function (el) { return el["ClassLine"] === "lvline" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });

        setSubSchedulesLineWise.push({
            lineName: "class3line",
            items: setGoalsLocal.filter(function (el) { return el["ClassLine"] === "class3line" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });


        $(setSubSchedulesLineWise).each(function (index, val) {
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

                    setSubSchedulesApp.subSchedules[linePropertyName][i].ProjectSheetId = val.items[j].ProjectSheetId;
                    setSubSchedulesApp.subSchedules[linePropertyName][i].Name = val.items[j].Name;
                    setSubSchedulesApp.subSchedules[linePropertyName][i].ClassLine = val.items[j].ClassLine;
                    setSubSchedulesApp.subSchedules[linePropertyName][i].ProjectNumber = val.items[j].ProjectNumber;
                    setSubSchedulesApp.subSchedules[linePropertyName][i].Model = val.items[j].Model;
                    setSubSchedulesApp.subSchedules[linePropertyName][i].SequenceNumber = val.items[j].SequenceNumber;
                    setSubSchedulesApp.subSchedules[linePropertyName][i].NeedsAnimation = 1;

                    for (var cnt = 0; cnt < val.items[j].Stages.length; cnt++) {
                        setSubSchedulesApp.subSchedules[linePropertyName][i].Stages[cnt].Id = val.items[j].Stages[cnt].Id;
                        setSubSchedulesApp.subSchedules[linePropertyName][i].Stages[cnt].Name = val.items[j].Stages[cnt].Name;
                        setSubSchedulesApp.subSchedules[linePropertyName][i].Stages[cnt].Status = val.items[j].Stages[cnt].Status;
                        setSubSchedulesApp.subSchedules[linePropertyName][i].Stages[cnt].Color = val.items[j].Stages[cnt].Color;
                        setSubSchedulesApp.subSchedules[linePropertyName][i].Stages[cnt].OrderNumber = val.items[j].Stages[cnt].OrderNumber;
                    }
                }
            }
        });
    }

    function initializeLineDataSource(setSubSchedulesApp, pageSize) {
        setSubSchedulesApp.subSchedules.hvlineDataSource = [];
        setSubSchedulesApp.subSchedules.lvlineDataSource = [];
        setSubSchedulesApp.subSchedules.class3lineDataSource = [];
        for (var i = 0; i < pageSize * 2; i++) {
            setSubSchedulesApp.subSchedules.hvlineDataSource.push({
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
                        Name: 'Weld',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 1
                    },
                    {
                        Id: '',
                        Name: 'Paint',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 2
                    }
                ]
            });

            setSubSchedulesApp.subSchedules.lvlineDataSource.push({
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
                        Name: 'Weld',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 1
                    },
                    {
                        Id: '',
                        Name: 'Paint',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 2
                    }
                ]
            });

            setSubSchedulesApp.subSchedules.class3lineDataSource.push({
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
                        Name: 'Weld',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 1
                    },
                    {
                        Id: '',
                        Name: 'Paint',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 2
                    }
                ]
            });
        }
    }


    $(function () {
        loadAllSubSchedules().then(function () {
            setSubSchedulesApp = createVueInstance("#sub-schedules", setSubSchedules.sortBy('SequenceNumber', 1, parseInt));

            initializeLineDataSource(setSubSchedulesApp, pageSize);

            $("#sub-schedules").velocity("transition.fadeIn", {
                duration: PAGE_TRANSITION_DURATION
            });
        });
    });
}());

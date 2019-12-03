"use strict";

(function () {
    var touchScrollStep = 1;
    var SCREEN_PAUSE_DURATION = 5000,
        PAGE_TRANSITION_DURATION = 2000,
        PROJECT_ITEM_ANIMATION_DURATION = 300,
        PERCENTAGE_ANIMATION_DURATION = 3000;
    var setSubSchedules = [];
    var colorBlink = [];
    var pageSize = 6;
    var pageIndex = 1;
    var totalPages = 1;
    var blinkColor = [];
    var setSubSchedulesApp;
    var ticker = $.connection.messageNotification;

    $.extend(ticker.client, {
        broadcastStationChangeEvent: function (plannedSetGoals) {
            setSubSchedules.mergeUniqueByProperty(plannedSetGoals, 'ProjectNumber');
            renderSetGoalsElement();
            //var browserName = getBrowserName();
            //LogBroadCast("project scanned", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, plannedSet: plannedSetGoals, plannedOffline: plannedOfflineGoals, mth: mthOfflineGoals }));
        },
       
        BlinkColor: function (valueForSignalr) {
            for (var i = 0; i < colorBlink.length; i++) {

                for (var j = 0; j < valueForSignalr.length; j++) {
                    if (colorBlink[i].LocationId == valueForSignalr[j].LocationId) {
                        colorBlink[i].Color = valueForSignalr[j].Color;
                    }
                }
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

    var loadAllSubSchedules = function () {
        return $.when(
            getSubSchedules(),
            getColorForBlink()
        ).then(function (setSubSchedulesResp, colorBlinkLoc) {
            if (setSubSchedulesResp[0].success) {
                setSubSchedules.mergeUniqueByProperty(setSubSchedulesResp[0].data, 'ProjectNumber');
            }
            debugger;
            colorBlink = colorBlinkLoc[0].aaData;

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

    setInterval(function () {
        dateValueObject.dateValue = moment().format("MMM DD, YYYY").toUpperCase();
        dateValueObject.timeValue = moment().format("hh:mm:ss A");
        dateValueObject.currentMonth = moment().format("MMMM").toUpperCase();
    }, 1000);

    Vue.component('project-stages', {
        props: ['projectstages'],
        template:
            '<span class="status-group"><span v-for="stage in projectstages" v-bind:class="stage.Color"></span></span>'
    });

    Vue.component('project-item', {
        props: ['projectitem'],
        template: '<div><span class="sequence-number">{{projectitem.SequenceNumber}}</span><span>{{ projectitem.Model }}-{{ projectitem.ProjectNumber}}</span><project-stages v-bind:projectstages="projectitem.Stages"></project-stages></div>',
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

    function createVueInstance(el, subSchedulesSource, station, blinkColor) {
        var app = new Vue({
            el: el,
            data: {
                subSchedules: {
                    hvlineDataSource: [],
                    lvlineDataSource: [],
                    class3lineDataSource: []
                },
                goals: subSchedulesSource,
                bColor: colorBlink
            },
            computed: {
                hvlineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["ClassLine"] == "hvline";
                    });

                    arr = AddDummyDataToArr(arr.sortBy('SequenceNumber', 1, parseInt));
                    return arr;
                },

                blink: function () {

                    var arr = this.bColor.filter(function (el) {
                        return el;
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
            },
            watch: {

            }
        });

        return app;
    }

    function getColorForBlink() {
        return $.ajax({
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

    function getSubSchedules() {
        return $.ajax({//Sub-Schedules list
            type: "GET",
            url: "/ProcessSheetSubSchedule/GetSubSchedules"
        });
    };
    
    function renderSetGoalsElement() {
        var startIndex = pageSize * (pageIndex - 1);
        var endIndex = startIndex + pageSize - 1;
        var setGoalsLocal = setSubSchedules.sortBy('SequenceNumber', 0, parseInt);//.sortBy('plannedDate', 1);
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

        var setGoalsLineWise = [];
        setGoalsLineWise.push({
            lineName: "hvline",
            items: setGoalsLocal.filter(function (el) { return el["ClassLine"] === "hvline" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });

        setGoalsLineWise.push({
            lineName: "lvline",
            items: setGoalsLocal.filter(function (el) { return el["ClassLine"] === "lvline" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });

        setGoalsLineWise.push({
            lineName: "class3line",
            items: setGoalsLocal.filter(function (el) { return el["ClassLine"] === "class3line" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });


        $(setGoalsLineWise).each(function (index, val) {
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
                    setSubSchedulesApp.subSchedules[linePropertyName][i].Name = val.items[j].Name;
                    setSubSchedulesApp.subSchedules[linePropertyName][i].ClassLine = val.items[j].ClassLine;
                    setSubSchedulesApp.subSchedules[linePropertyName][i].ProjectNumber = val.items[j].ProjectNumber;
                    setSubSchedulesApp.subSchedules[linePropertyName][i].Model = val.items[j].Model;
                    setSubSchedulesApp.subSchedules[linePropertyName][i].SequenceNumber = val.items[j].SequenceNumber;
                    setSubSchedulesApp.subSchedules[linePropertyName][i].NeedsAnimation = 1;

                    for (var cnt = 0; cnt < 6; cnt++) {
                        setSubSchedulesApp.subSchedules[linePropertyName][i].Stages[cnt].Color = val.items[j].Stages[cnt].Color;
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
            setSubSchedulesApp = createVueInstance("#sub-schedules", setSubSchedules.sortBy('SequenceNumber', 1, parseInt), "Set Stages", colorBlink);
            debugger;
            initializeLineDataSource(setSubSchedulesApp, pageSize);

            $("#sub-schedules").velocity("transition.fadeIn", {
                duration: PAGE_TRANSITION_DURATION
            });
        });
    });
}());

"use strict";
(function () {
    function getParameterByName(name, url) {
        if (!url) {
            url = window.location.href;
        }
        name = name.replace(/[\[\]]/g, "\\$&");
        var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
            results = regex.exec(url);
        if (!results) return null;
        if (!results[2]) return '';
        return decodeURIComponent(results[2].replace(/\+/g, " "));
    }

    var SCREEN_PAUSE_DURATION = 8000,
    PAGE_TRANSITION_DURATION = 5000,
    PROJECT_ITEM_ANIMATION_DURATION = 300,
    PERCENTAGE_ANIMATION_DURATION = 3000;
    var setGoals = [];//;loadSetGoals();
    var offlineGoals = [];//; loadOfflineGoals();
    var monthGoals = {};//; loadMonthGoals();
    var configs = {};
    var processStages = [];
    var offlineHvLineTotalsApp, offlineLvLineTotalsApp, offlineClass3LineTotalsApp, setGoalsApp, setHvLineTotalsApp, setLvLineTotalsApp, setClass3LineTotalsApp;

    //start:SignalR 

    var ticker = $.connection.messageNotification;
    $.extend(ticker.client, {
        broadcastStationChangeEvent: function (plannedSetGoals, plannedOfflineGoals, mthOfflineGoals) {
            console.log("broadcast");
            setGoals.mergeUniqueByProperty(plannedSetGoals, 'projectNumber');
            offlineGoals.mergeUniqueByProperty(plannedOfflineGoals, 'projectNumber');

            monthGoals = loadMonthGoals(mthOfflineGoals);
            var browserName = getBrowserName();
            LogBroadCast("project scanned", "Non-Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, plannedSet: plannedSetGoals, plannedOffline: plannedOfflineGoals, mth: mthOfflineGoals }));
           // LogBroadCast("project scanned", "Non-Interactive UI", JSON.stringify({ plannedSet: plannedSetGoals, plannedOffline: plannedOfflineGoals, mth: mthOfflineGoals }));
        }//
        ,
        broadcastProjectUnScheduled: function (stationName, projectNumber, mthOfflineGoals) {
            console.log("broadcast unscheduled");
            if (stationName == "Set Station") {
                setGoals.removeByProperty('projectNumber', projectNumber);
            }
            if (stationName == "Offline Station") {
                offlineGoals.removeByProperty('projectNumber', projectNumber);
            }
            monthGoals = loadMonthGoals(mthOfflineGoals);
            var browserName = getBrowserName();
            LogBroadCast("project scheduled/unscheduled", "Non-Interactive UI",JSON.stringify({machineName:machineName,browserName:browserName,projectNumber:projectNumber}));
           // LogBroadCast("project scheduled/unscheduled", "Non-Interactive UI",projectNumber);
        }
    });
    $.connection.hub.logging = true;
    $.connection.hub.start();

    function reconnect() {
        // Start the connection
        $.connection.hub.logging = true;
        $.connection.hub.start()
            .then(function () {
                loadAllGoals();
                _refresRunRate();
            });
    }

    var color="status-orange"
    $(document).on('fire', function (e) {
        e.preventDefault();
        if (color == "status-orange") {
            color = "status-red";
        }

        //alert('a');
        var objForTest = {
            classLine: "hvline",
            currentStation: "Offline Station",
            model: "ECX25",
            name: "hvline",
            plannedDate: "/Date(1490638500000)/",
            projectNumber: "208303",
            sequenceNumber: 15,
            isECO: false,
            isProjectCritical: false,
            isProjectPastPromiseDate: false,
            stations: [{ color: "status-green", name: "Set Station", orderNumber: 100, status: "NoAction" },
                { color: color, name: "Offline Station", orderNumber: 200, status: "NoAction" },
                { color: "status-red", name: "QA Station", orderNumber: 300, status: "NoAction" },
                { color: "status-red", name: "Completion Station", orderNumber: 400, status: "NoAction" }
            ]
        };

        setGoals.mergeUniqueByProperty([objForTest], 'projectNumber');
        offlineGoals.mergeUniqueByProperty([objForTest], 'projectNumber');
        console.log(offlineGoals);
    });

    function LogBroadCast(from, type,projectNumber) {
        $.ajax({
            type: "POST",
            url: "/LogBroadCast/AddLog",
            data: { from: from, type: type,project:projectNumber }
        });
    }
    

    var loadAllGoals = function () {
        return $.when(
                        getPlannedSetGoals(),
                        getPlannedOfflineGoals(), //PLANNED GOALS FOR SET AND PLANNED  ARE SAME ACHIVED GOALS ARE CALCULATED ON CLIENT SIDE SO ONLY ONE REQUEST
                        //getMonthlySetGoals(),
                        getMonthlyOfflineGoals(),
                        GetAllProcessStage(),
                        GetConfigurations()
                    ).then(function (setGoalsResp, offlineGoalsResp/*, monthlySetGoalsResp*/, monthlyOfflineGoalsResp, processStageResp, configsResp) {
                        if (setGoalsResp[0].success) {
                            setGoals.mergeUniqueByProperty(setGoalsResp[0].data, 'projectNumber');
                        }
                        if (offlineGoalsResp[0].success) {
                            offlineGoals.mergeUniqueByProperty(offlineGoalsResp[0].data, 'projectNumber');
                        }

                        if (/*monthlySetGoalsResp[0].success &&*/ monthlyOfflineGoalsResp[0].success) {
                            monthGoals = loadMonthGoals(monthlyOfflineGoalsResp[0].data
                                //, monthlyOfflineGoalsResp[0].data
                                );
                        }

                        configs = configsResp[0].data;
                        processStages = processStageResp[0].data;


                    });
    }

    var tryingToReconnect = false;

    $.connection.hub.reconnecting(function () {
        tryingToReconnect = true;
        localStorage.setItem("connection-status", "reconnecting");
    });

    $.connection.hub.reconnected(function () {
        $.connection.hub.logging=true;
        tryingToReconnect = false;
        //call all Three goals related to fucntion
        loadAllGoals();
        _refresRunRate();
        LogBroadCast(localStorage.getItem("connection-status"), "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName }));

    });

    $.connection.hub.disconnected(function () {
        localStorage.setItem("connection-status", "disconnected");
        if (tryingToReconnect) {
            //notifyUserOfDisconnect(); // Your function to notify user.
            console.log("disconnected");
            setTimeout(function () {
                reconnect();
            }, 10000);
        }
    });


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


    //End:SignalR

    //$(document).on('click', '#test', function (e) {
    //    e.preventDefault();

    //    loadAllGoals();
    //});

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

    refreshAt(6, 0, 0);
    refreshAt(6, 5, 0);*/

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
                        data: { type: "non interactive ui", timeout: timeOut }
                    });
                }, timeOut
                )

            }
        }
    }, 1000);
    

    function loadSetGoals(data) {
        var setGoals = [];
        setGoals = data;

        //for (var i = 0; i < data.length; i++) {

        //setGoals.push(data[i]);
        //setGoals.push({
        //    name: "HV Line",
        //    classLine: "hvline",
        //    projectNumber: "13700" + i,
        //    model: 'TMX12',
        //    sequenceNumber: i,
        //    plannedDate: 1,
        //    currentStation: i % 3 == 0 ? "Completed" : "Set",
        //    stations: [
        //        {
        //            name: 'Set Station',
        //            status: 'InProcess',
        //            color: 'status-green',
        //            orderNumber: 1
        //        },
        //        {
        //            name: 'Offline Station',
        //            status: 'NoAction',
        //            color: i % 3 == 0 ? 'status-orange' : '',
        //            orderNumber: 2
        //        },
        //        {
        //            name: 'QA Station',
        //            status: 'NoAction',
        //            color: i % 2 == 0 ? 'status-red' : '',
        //            orderNumber: 3
        //        },
        //        {
        //            name: 'Completion Station',
        //            status: 'NoAction',
        //            color: '',
        //            orderNumber: 4
        //        }
        //    ]
        //});
        //}

        /* for (var i = 0; i <= 14; i++) {
             setGoals.push({
                 name: "LV Line",
                 classLine: "lvline",
                 projectNumber: "120656" + i,
                 model: 'NPX12',
                 sequenceNumber: i,
                 plannedDate: 1,
                 currentStation: i % 3 == 0 ? "Completed" : "Set",
                 stations: [
                     {
                         name: 'Set Station',
                         status: 'InProcess',
                         color: 'status-green',
                         orderNumber: 1
                     },
                     {
                         name: 'Offline Station',
                         status: 'NoAction',
                         color: '',
                         orderNumber: 2
                     },
                     {
                         name: 'QA Station',
                         status: 'NoAction',
                         color: '',
                         orderNumber: 3
                     },
                     {
                         name: 'Completion Station',
                         status: 'NoAction',
                         color: '',
                         orderNumber: 4
                     }
                 ]
             });
         }
 
         for (var i = 0; i <= 5; i++) {
             setGoals.push({
                 name: "Class3 Line",
                 classLine: "class3line",
                 projectNumber: "120656" + i,
                 model: 'ECX12',
                 sequenceNumber: i,
                 plannedDate: 1,
                 currentStation: i % 3 == 0 ? "Completed" : "Set",
                 stations: [
                     {
                         name: 'Set Station',
                         status: 'InProcess',
                         color: 'status-green',
                         orderNumber: 1
                     },
                     {
                         name: 'Offline Station',
                         status: 'NoAction',
                         color: '',
                         orderNumber: 2
                     },
                     {
                         name: 'QA Station',
                         status: 'NoAction',
                         color: '',
                         orderNumber: 3
                     },
                     {
                         name: 'Completion Station',
                         status: 'NoAction',
                         color: '',
                         orderNumber: 4
                     }
                 ]
             });
         }*/

        return setGoals;
    }

    function loadOfflineGoals(data) {
        var setGoals = [];
        setGoals = data;
        //for (var i = 0; i <= data.length; i++) {
        //    setGoals.push(data[i]);

        //setGoals.push({
        //    name: "HV Line",
        //    classLine: "hvline",
        //    projectNumber: "13700" + i,
        //    model: 'TMX12',
        //    sequenceNumber: i,
        //    plannedDate: 1,
        //    currentStation: i % 3 == 0 ? "Completed" : "Set",
        //    stations: [
        //        {
        //            name: 'Set Station',
        //            status: 'InProcess',
        //            color: 'status-green',
        //            orderNumber: 1
        //        },
        //        {
        //            name: 'Offline Station',
        //            status: 'NoAction',
        //            color: i % 3 == 0 ? 'status-orange' : '',
        //            orderNumber: 2
        //        },
        //        {
        //            name: 'QA Station',
        //            status: 'NoAction',
        //            color: i % 2 == 0 ? 'status-red' : '',
        //            orderNumber: 3
        //        },
        //        {
        //            name: 'Completion Station',
        //            status: 'NoAction',
        //            color: '',
        //            orderNumber: 4
        //        }
        //    ]
        //});
        //}

        /*for (var i = 0; i <= 14; i++) {
            setGoals.push({
                name: "LV Line",
                classLine: "lvline",
                projectNumber: "120656" + i,
                model: 'NPX12',
                sequenceNumber: i,
                plannedDate: 1,
                currentStation: i % 3 == 0 ? "Completed" : "Set",
                stations: [
                    {
                        name: 'Set Station',
                        status: 'InProcess',
                        color: 'status-green',
                        orderNumber: 1
                    },
                    {
                        name: 'Offline Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 2
                    },
                    {
                        name: 'QA Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 3
                    },
                    {
                        name: 'Completion Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 4
                    }
                ]
            });
        }

        for (var i = 0; i <= 5; i++) {
            setGoals.push({
                name: "Class3 Line",
                classLine: "class3line",
                projectNumber: "120656" + i,
                model: 'ECX12',
                sequenceNumber: i,
                plannedDate: 1,
                currentStation: i % 3 == 0 ? "Completed" : "Set",
                stations: [
                    {
                        name: 'Set Station',
                        status: 'InProcess',
                        color: 'status-green',
                        orderNumber: 1
                    },
                    {
                        name: 'Offline Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 2
                    },
                    {
                        name: 'QA Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 3
                    },
                    {
                        name: 'Completion Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 4
                    }
                ]
            });
        }*/

        return setGoals;
    }

    function loadMonthGoals(/*setData,*/offlineData) {
        var monthGoals = {
            //plannedSet: setData

            //[
            //{
            //    className: "hvline",
            //    planned: 30,
            //    completed: 20,
            //    left: 10
            //},
            //{
            //    className: "lvline",
            //    planned: 20,
            //    completed: 10,
            //    left: 10
            //},
            //{
            //    className: "class3line",
            //    planned: 40,
            //    completed: 25,
            //    left: 15
            //}
            //]
            //,
            plannedOffline: offlineData
            //    [
            //    {
            //        className: "hvline",
            //        planned: 30,
            //        completed: 20,
            //        left: 10
            //    },
            //    {
            //        className: "lvline",
            //        planned: 20,
            //        completed: 10,
            //        left: 10
            //    },
            //    {
            //        className: "class3line",
            //        planned: 40,
            //        completed: 25,
            //        left: 15
            //    }
            //]
        }
        return monthGoals;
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
       /* if (todayDay != dateValueObject.dateValue) {
            location.reload();
        } else {
            todayDay = dateValueObject.dateValue;
        }*/
    }, 1000);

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
                              <span v-if="projectitem.returnToAdjustCount">{{projectitem.returnToAdjustCount}}
                         </span>
                     </span>
                     <span v-else-if="station.name === 'Completion Station' && projectitem.hasCheckAtFinal">
                         <i class = "fa fa-times"> </i>
                    </span>
                 </span>
            </span>`,    
      
    });

    Vue.component('project-item', {
        props: ['projectitem'],
        template: '<div v-bind:t="projectitem.needsAnimation"><input type="hidden" v-bind:value="projectitem.needsAnimation" /><span class="eco" v-if="projectitem.isECO">E</span><span class="sequence-number">{{projectitem.sequenceNumber}}</span><span :class="lateproject">{{ projectitem.model }}-{{ projectitem.projectNumber}}</span><project-stations v-bind:projectitem="projectitem"></project-stations></div>',
        mounted() {
            console.log("ProjectsItem===>", this.projectitem)
        },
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
                        total: CalculateTotalGoals("hvline", station),//productionGoals
                        achieved: goalsSource.filter(function (el) { return el["classLine"] === "hvline" && el["currentStation"] === "Closed Station"; }).length,
                        remaining: goalsSource.filter(function (el) { return el["classLine"] === "hvline"; }).length - goalsSource.filter(function (el) { return el["classLine"] === "hvline" && el["currentStation"] === "Closed Station"; }).length,
                        runrate: CalculateRunRate(CalculateTotalGoals("hvline", station)),
                        actual: CalculateAchievedGoals("hvline", station),
                    },
                    lvline: {
                        total: CalculateTotalGoals("lvline", station),
                        achieved: goalsSource.filter(function (el) { return el["classLine"] === "lvline" && el["currentStation"] === "Closed Station"; }).length,
                        remaining: goalsSource.filter(function (el) { return el["classLine"] === "lvline"; }).length - goalsSource.filter(function (el) { return el["classLine"] === "lvline" && el["currentStation"] === "Closed Station"; }).length,
                        runrate: CalculateRunRate(CalculateTotalGoals("lvline", station)),
                        actual: CalculateAchievedGoals("lvline", station),
                    },
                    class3line: {
                        total: CalculateTotalGoals("class3line", station),
                        achieved: goalsSource.filter(function (el) { return el["classLine"] === "class3line" && el["currentStation"] === "Closed Station"; }).length,
                        remaining: goalsSource.filter(function (el) { return el["classLine"] === "class3line"; }).length - goalsSource.filter(function (el) { return el["classLine"] === "class3line" && el["currentStation"] === "Closed Station"; }).length,
                        runrate: CalculateRunRate(CalculateTotalGoals("class3line", station)),
                        actual: CalculateAchievedGoals("class3line", station),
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
             
                    console.log(this.achieviedGoals)
                    _obj.achievedGoals.hvline.runrate = CalculateRunRate(CalculateTotalGoals("hvline", station));
                    _obj.achievedGoals.lvline.runrate = CalculateRunRate(CalculateTotalGoals("lvline", station));
                    _obj.achievedGoals.class3line.runrate = CalculateRunRate(CalculateTotalGoals("class3line", station));
                    return;
                }
            },
            watch: {
                goals: function (val) {
                    this.achievedGoals.hvline.total = CalculateTotalGoals("hvline", station);
                    this.achievedGoals.hvline.achieved = val.filter(function (el) { return el["classLine"] === "hvline" && el["currentStation"] === "Closed Station"; }).length
                    this.achievedGoals.hvline.remaining = this.achievedGoals.hvline.total - this.achievedGoals.hvline.achieved;
                    this.achievedGoals.hvline.runrate = CalculateRunRate(CalculateTotalGoals("hvline", station));
                    this.achievedGoals.hvline.actual = CalculateAchievedGoals("hvline", station);

                    this.achievedGoals.lvline.total = CalculateTotalGoals("lvline", station);
                    this.achievedGoals.lvline.achieved = val.filter(function (el) { return el["classLine"] === "lvline" && el["currentStation"] === "Closed Station"; }).length
                    this.achievedGoals.lvline.remaining = this.achievedGoals.lvline.total - this.achievedGoals.lvline.achieved;
                    this.achievedGoals.lvline.runrate = CalculateRunRate(CalculateTotalGoals("lvline", station));
                    this.achievedGoals.lvline.actual = CalculateAchievedGoals("lvline", station);

                    this.achievedGoals.class3line.total = CalculateTotalGoals("class3line", station);
                    this.achievedGoals.class3line.achieved = val.filter(function (el) { return el["classLine"] === "class3line" && el["currentStation"] === "Closed Station"; }).length
                    this.achievedGoals.class3line.remaining = this.achievedGoals.class3line.total - this.achievedGoals.class3line.achieved;
                    this.achievedGoals.class3line.runrate = CalculateRunRate(CalculateTotalGoals("class3line", station));
                    this.achievedGoals.class3line.actual = CalculateAchievedGoals("class3line", station);
                }
            }
        });

        return app;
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
                isECO: false,
                isProjectCritical: false,
                isProjectPastPromiseDate: false,
                index: Math.floor(i / 2),
                plannedDate: '',
                needsAnimation: 0,
                stations: [
                    {
                        name: 'Set Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 1
                    },
                    {
                        name: 'Offline Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 2
                    },
                    {
                        name: 'QA Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 3
                    },
                    {
                        name: 'Adjustment Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 4
                    },
                    {
                        name: 'ReCheck Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 5
                    },
                    {
                        name: 'Paint Inspection Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 6
                    },
                    {
                        name: 'Completion Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 7
                    }
                ],
                repairCount: '',
                zeroDefectTruck: '',
                returnToAdjustCount: '',
                showX: '',
                hasCheckAtFinal:''
            });

            setGoalsApp.plannedGoals.lvlineDataSource.push({
                name: "",
                classLine: "",
                projectNumber: "",
                model: '',
                sequenceNumber: '',
                isECO: false,
                isProjectCritical: false,
                isProjectPastPromiseDate: false,
                index: Math.floor(i / 2),
                plannedDate: '',
                needsAnimation: 0,
                stations: [
                    {
                        name: 'Set Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 1
                    },
                    {
                        name: 'Offline Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 2
                    },
                    {
                        name: 'QA Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 3
                    },
                    {
                        name: 'Adjustment Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 4
                    },
                    {
                        name: 'ReCheck Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 5
                    },
                    {
                        name: 'Paint Inspection Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 6
                    },
                    {
                        name: 'Completion Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 7
                    }
                ],
                repairCount: '',
                zeroDefectTruck: '',
                returnToAdjustCount: '',
                showX: '',
                hasCheckAtFinal:''

            });

            setGoalsApp.plannedGoals.class3lineDataSource.push({
                name: "",
                classLine: "",
                projectNumber: "",
                model: '',
                sequenceNumber: '',
                isECO: false,
                isProjectCritical: false,
                isProjectPastPromiseDate: false,
                index: Math.floor(i / 2),
                plannedDate: '',
                needsAnimation: 0,
                stations: [
                    {
                        name: 'Set Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 1
                    },
                    {
                        name: 'Offline Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 2
                    },
                    {
                        name: 'QA Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 3
                    },
                    {
                        name: 'Adjustment Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 4
                    },

                    {
                        name: 'ReCheck Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 5
                    },
                    {
                        name: 'Paint Inspection Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 6
                    },
                    {
                        name: 'Completion Station',
                        status: 'NoAction',
                        color: '',
                        orderNumber: 7
                    }
                ],
                repairCount: '',
                zeroDefectTruck: '',
                returnToAdjustCount: '',
                showX: '',
                hasCheckAtFinal:''

            });
        }
    }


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
        var minPerTruck = parseFloat(dailyHours/dailyGoals);
        var shiftStartTime = configs.ShiftStartTime;
        var shiftEndTime = parseFloat(shiftStartTime) + parseFloat(dailyHours) + parseFloat(configs.LunchPeriod);

        var today = new Date();

        var min = today.getMinutes()/60;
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

    function CalculateAchievedGoals(assemblyline, station) {
        var achievedGoals = 0;
        var setStationSeqNumber = 0;
            processStages.filter(function (el) {
            return el.Name == "Set Station";
        })[0].SequenceNumber;//

        var arr = [];
        if (station == "Set Station") {

            setStationSeqNumber =processStages.filter(function (el) {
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
                /*var currentStation = processStages.filter(function (i) {
                    if (i.Name == el["currentStation"]) {
                        var currentStationSeqNumber = i.SequenceNumber;
                        if (currentStationSeqNumber >= setStationSeqNumber) {
                            achievedGoals++;
                        }

                    }
                });*/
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
                /*var currentStation = processStages.filter(function (i) {
                    if (i.Name == el["currentStation"]) {
                        var currentStationSeqNumber = i.SequenceNumber;
                        if (currentStationSeqNumber >= setStationSeqNumber) {
                            achievedGoals++;
                        }

                    }
                });*/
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
                    } else if (el.isDisplayed && el.actualOfflineDate != null) {
                        if (el.actualOfflineDate == getFormattedDate(new Date())) {
                            totalGoals++;
                        }
                    }
                }
            }
        });
        return totalGoals;
    }


    function getFormattedDate(date) {
        var year = date.getFullYear();

        var month = (1 + date.getMonth()).toString();
        month = month.length > 1 ? month : '0' + month;

        var day = date.getDate().toString();
        day = day.length > 1 ? day : '0' + day;

        return month + '/' + day + '/' + year;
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

    function getMonthlySetGoals() {
        return $.ajax({ //Planned MonthlySETGOALS
            type: "GET",
            url: "/ProcessSheetSnapShot/GetMonthlySetGoals"
        });
    };

    function getMonthlyOfflineGoals() {
        return $.ajax({ //Planned MonthlyOfflineGOALS
            type: "GET",
            url: "/ProcessSheetSnapShot/GetMonthlyOfflineGoals"
        });
    };



    $(function () {
        var pageSize = 6;
        var pageIndex = 1;
        var totalPages = 1;

        var pageIndexOffline = 1;
        var totalPagesOffline = 1;

        loadAllGoals().then(function () {
            new Vue({
                el: "#planned-set-goals-clock"
            });

            offlineHvLineTotalsApp = createVueInstance("#offline-hvline-totals", offlineGoals, "Offline Station");
            initializeLineDataSource(offlineHvLineTotalsApp, pageSize);

            offlineLvLineTotalsApp = createVueInstance("#offline-lvline-totals", offlineGoals, "Offline Station");
            initializeLineDataSource(offlineLvLineTotalsApp, pageSize);

            offlineClass3LineTotalsApp = createVueInstance("#offline-class3line-totals", offlineGoals, "Offline Station");
            initializeLineDataSource(offlineClass3LineTotalsApp, pageSize);

            setGoalsApp = createVueInstance("#planned-set-goals-projects", setGoals, "Set Station");
            initializeLineDataSource(setGoalsApp, pageSize);

            setHvLineTotalsApp = createVueInstance("#set-hvline-totals", setGoals, "Set Station");
            initializeLineDataSource(setHvLineTotalsApp, pageSize);

            setLvLineTotalsApp = createVueInstance("#set-lvline-totals", setGoals, "Set Station");
            initializeLineDataSource(setLvLineTotalsApp, pageSize);

            setClass3LineTotalsApp = createVueInstance("#set-class3line-totals", setGoals, "Set Station");
            initializeLineDataSource(setClass3LineTotalsApp, pageSize);

            setInterval(function () {
                offlineHvLineTotalsApp.$options.methods.refreshRunRate(offlineHvLineTotalsApp);
                offlineLvLineTotalsApp.$options.methods.refreshRunRate(offlineLvLineTotalsApp);
                offlineClass3LineTotalsApp.$options.methods.refreshRunRate(offlineClass3LineTotalsApp);

                setHvLineTotalsApp.$options.methods.refreshRunRate(setHvLineTotalsApp);
                setLvLineTotalsApp.$options.methods.refreshRunRate(setLvLineTotalsApp);
                setClass3LineTotalsApp.$options.methods.refreshRunRate(setClass3LineTotalsApp);
            }, _intervalTime);
            
            var monthGoalsApp = new Vue({
                el: "#monthly-goals",
                data: {
                    monthGoals: monthGoals
                },
                computed: {
                    hvLineOfflinePlanned: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "hvline";
                        })[0].planned;
                    },
                    hvLineOfflineCompleted: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "hvline";
                        })[0].completed;
                    },
                    hvLineOfflineLeft: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "hvline";
                        })[0].left;
                    },
                    productionGoalHV: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "hvline";
                        })[0].productionGoal;
                    },
                    MTDPlanHV: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "hvline";
                        })[0].MTDPlan;
                    },
                    MTDActualHV: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "hvline";
                        })[0].MTDActual;
                    },
                    VarianceToPlanHV: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "hvline";
                        })[0].VarianceToPlan;
                    },
                    lvLineOfflinePlanned: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "lvline";
                        })[0].planned;
                    },
                    lvLineOfflineCompleted: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "lvline";
                        })[0].completed;
                    },
                    lvLineOfflineLeft: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "lvline";
                        })[0].left;
                    },
                    productionGoalLV: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "lvline";
                        })[0].productionGoal;
                    },
                    MTDPlanLV: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "lvline";
                        })[0].MTDPlan;
                    },
                    MTDActualLV: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "lvline";
                        })[0].MTDActual;
                    },
                    VarianceToPlanLV: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "lvline";
                        })[0].VarianceToPlan;
                    }
                    ,
                    class3LineOfflinePlanned: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "class3line";
                        })[0].planned;
                    },
                    class3LineOfflineCompleted: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "class3line";
                        })[0].completed;
                    },
                    class3LineOfflineLeft: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "class3line";
                        })[0].left;
                    },
                    productionGoalclass3: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "class3line";
                        })[0].productionGoal;
                    },
                    MTDPlanclass3: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "class3line";
                        })[0].MTDPlan;
                    },
                    MTDActualclass3: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "class3line";
                        })[0].MTDActual;
                    },
                    VarianceToPlanclass3: function () {
                        return this.monthGoals.plannedOffline.filter(function (el) {
                            return el["className"] === "class3line";
                        })[0].VarianceToPlan;
                    }
                }
            });

            function _refresRunRate() {
                offlineHvLineTotalsApp.$options.methods.refreshRunRate(offlineHvLineTotalsApp);
                offlineLvLineTotalsApp.$options.methods.refreshRunRate(offlineLvLineTotalsApp);
                offlineClass3LineTotalsApp.$options.methods.refreshRunRate(offlineClass3LineTotalsApp);

                setHvLineTotalsApp.$options.methods.refreshRunRate(setHvLineTotalsApp);
                setLvLineTotalsApp.$options.methods.refreshRunRate(setLvLineTotalsApp);
                setClass3LineTotalsApp.$options.methods.refreshRunRate(setClass3LineTotalsApp);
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
                            setGoalsApp.plannedGoals[linePropertyName][i].isECO = val.items[j].isECO;
                            setGoalsApp.plannedGoals[linePropertyName][i].isProjectCritical = val.items[j].isProjectCritical;
                            setGoalsApp.plannedGoals[linePropertyName][i].isProjectPastPromiseDate = val.items[j].isProjectPastPromiseDate;
                            setGoalsApp.plannedGoals[linePropertyName][i].plannedDate = val.items[j].plannedDate;
                            setGoalsApp.plannedGoals[linePropertyName][i].zeroDefectTruck = val.items[j].zeroDefectTruck;
                            setGoalsApp.plannedGoals[linePropertyName][i].repairCount = val.items[j].repairCount;
                            setGoalsApp.plannedGoals[linePropertyName][i].showX = val.items[j].showX;
                            setGoalsApp.plannedGoals[linePropertyName][i].returnToAdjustCount = val.items[j].returnToAdjustCount;
                            setGoalsApp.plannedGoals[linePropertyName][i].hasCheckAtFinal = val.items[j].hasCheckAtFinal;
                            setGoalsApp.plannedGoals[linePropertyName][i].needsAnimation = 1;

                            for (var cnt = 0; cnt < 7; cnt++) {
                                setGoalsApp.plannedGoals[linePropertyName][i].stations[cnt].color = val.items[j].stations[cnt].color;
                            }

                            //setGoalsApp.plannedGoals[linePropertyName][i].stations[0].color = val.items[j].stations[0].color;
                            //setGoalsApp.plannedGoals[linePropertyName][i].stations[1].color = val.items[j].stations[1].color;
                            //setGoalsApp.plannedGoals[linePropertyName][i].stations[2].color = val.items[j].stations[2].color;
                            //setGoalsApp.plannedGoals[linePropertyName][i].stations[3].color = val.items[j].stations[3].color;
                            //setGoalsApp.plannedGoals[linePropertyName][i].stations[4].color = val.items[j].stations[4].color;
                            //setGoalsApp.plannedGoals[linePropertyName][i].stations[5].color = val.items[j].stations[5].color;
                        }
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

            function renderMonthGoalsElement() {

            }


            function runSetGoalAnimation() {
                renderSetGoalsElement();
                if (pageIndex > Math.ceil(totalPages / 2)) {
                    if (getParameterByName("pause") == "1") {
                        
                    } else {
                        initOfflineGoalAnimation();
                    }
                    return;
                }
                setTimeout(function () {
                    var setGoalAnimationSequence = [];

                    $("#planned-set-goals .listing-wrapper").each(function (index, val) {
                        var lineSequence = [];
                        $(val).find("ul>li>div.card").each(function (ii, vv) {
                            if ($(vv).find("input[type=hidden][value=1]").val() == 1) {
                                $(vv).find("input[type=hidden][value=1]").val(0);
                                lineSequence.push({ elements: vv, properties: { rotateX: "+=180" }, options: { duration: PROJECT_ITEM_ANIMATION_DURATION } });
                            }
                        });

                        setGoalAnimationSequence.push({
                            sequence: lineSequence,
                            itemCount: lineSequence.length
                        });
                    });

                    var sortedSetGoalAnimationSequence = setGoalAnimationSequence.sortBy("itemCount", 0);
                    if (sortedSetGoalAnimationSequence.length > 0 && sortedSetGoalAnimationSequence[0].itemCount > 0) {
                        //sortedSetGoalAnimationSequence[0].sequence[sortedSetGoalAnimationSequence[0].sequence.length - 1].options.complete = runSetGoalAnimation;
                        sortedSetGoalAnimationSequence[0].sequence.push(
                            { elements: $("#planned-set-goals"), properties: { opacity: 1 }, options: { delay: SCREEN_PAUSE_DURATION, complete: runSetGoalAnimation } }
                        );
                        $(setGoalAnimationSequence).each(function (index, val) {
                            if (val.sequence.length > 0) {
                                $.Velocity.RunSequence(val.sequence);
                            }
                        });
                    } else {
                        $("#planned-set-goals").velocity({
                            properties: {
                                opacity: 1
                            },
                            options: {
                                delay: SCREEN_PAUSE_DURATION,
                                complete: runSetGoalAnimation
                            }
                        });
                    }
                });
                pageIndex++;
            }

            function runOfflineGoalAnimation() {
                renderOfflineGoalsElement();
                renderSetGoalsElement();
                if (pageIndex == Math.ceil(totalPages / 2) + 1) {
                    if (getParameterByName("pause") == "2") {
                    } else {
                        $("#offline-hvline-totals,#offline-lvline-totals,#offline-class3line-totals").velocity({
                            properties: {
                                opacity: 1
                            },
                            options: {
                                delay: SCREEN_PAUSE_DURATION * Math.max(Math.ceil(totalPages / 2), 1),
                                complete: initMonthGoalAnimation
                            }
                        });
                    }
                }
                if (pageIndex <= totalPages) {
                    setTimeout(function () {
                        var setGoalAnimationSequence = [];

                        $("#planned-set-goals .listing-wrapper").each(function (index, val) {
                            var lineSequence = [];
                            $(val).find("ul>li>div.card").each(function (ii, vv) {
                                if ($(vv).find("input[type=hidden][value=1]").val() == 1) {
                                    $(vv).find("input[type=hidden][value=1]").val(0);
                                    lineSequence.push({ elements: vv, properties: { rotateX: "+=180" }, options: { duration: PROJECT_ITEM_ANIMATION_DURATION } });
                                }
                            });

                            setGoalAnimationSequence.push({
                                sequence: lineSequence,
                                itemCount: lineSequence.length
                            });
                        });

                        var sortedSetGoalAnimationSequence = setGoalAnimationSequence.sortBy("itemCount", 0);
                        if (sortedSetGoalAnimationSequence.length > 0 && sortedSetGoalAnimationSequence[0].itemCount > 0) {
                            //sortedSetGoalAnimationSequence[0].sequence[sortedSetGoalAnimationSequence[0].sequence.length - 1].options.complete = runSetGoalAnimation;
                            sortedSetGoalAnimationSequence[0].sequence.push(
                                { elements: $("#planned-set-goals"), properties: { opacity: 1 }, options: { delay: SCREEN_PAUSE_DURATION, complete: runOfflineGoalAnimation } }
                            );
                            $(setGoalAnimationSequence).each(function (index, val) {
                                if (val.sequence.length > 0) {
                                    $.Velocity.RunSequence(val.sequence);
                                }
                            });
                        } else {
                            $("#planned-set-goals").velocity({
                                properties: {
                                    opacity: 1
                                },
                                options: {
                                    delay: SCREEN_PAUSE_DURATION,
                                    complete: runOfflineGoalAnimation
                                }
                            });
                        }
                    });
                    pageIndex++;
                }
            }

            function runMonthGoalAnimation() {
                if (getParameterByName("pause") == "3") {
                } else {
                    $("#monthly-goals")
                        .velocity({ opacity: 1 }, { delay: SCREEN_PAUSE_DURATION })
                        .velocity({ opacity: 1 }, { delay: SCREEN_PAUSE_DURATION, complete: initSetGoalAnimation });
                }
            }


            function initSetGoalAnimation() {
                initializeLineDataSource(setGoalsApp, pageSize);

                initializeLineDataSource(setHvLineTotalsApp, pageSize);
                initializeLineDataSource(setLvLineTotalsApp, pageSize);
                initializeLineDataSource(setClass3LineTotalsApp, pageSize);

                pageIndex = 1;

                $("#monthly-goals").velocity("transition.slideRightBigOut", {
                    duration: PAGE_TRANSITION_DURATION,
                    complete: function () {
                        resetMonthGoalAnimation();
                        $("#planned-set-goals").velocity("transition.slideLeftBigIn", {
                            duration: PAGE_TRANSITION_DURATION,
                            complete: function () {
                                animationGoalsBackground("set");
                                runSetGoalAnimation();
                            }
                        });
                    }
                });
                

                //animationSetGoalsBackground();
            }

            function initOfflineGoalAnimation() {
                initializeLineDataSource(offlineHvLineTotalsApp, pageSize);
                initializeLineDataSource(offlineLvLineTotalsApp, pageSize);
                initializeLineDataSource(offlineClass3LineTotalsApp, pageSize);
                pageIndexOffline = 1;

                //$("#planned-set-goals").velocity("transition.fadeOut", {
                //    duration: PAGE_TRANSITION_DURATION,
                //    complete: function () {
                //resetSetGoalAnimation();
                        $("#offline-hvline-totals,#offline-lvline-totals,#offline-class3line-totals").velocity({
                            "translateY": "-30.5vh"
                        }, {
                            easing: "easeOutQuint",
                            duration: PAGE_TRANSITION_DURATION,
                            complete: function () {
                                animationGoalsBackground("offline");
                                runOfflineGoalAnimation();
                                $("#set-hvline-totals,#set-lvline-totals,#set-class3line-totals").velocity({
                                    "opacity": 0
                                });
                            }
                        });
                //    }
                //});
            }

            function initMonthGoalAnimation() {
                $("#planned-set-goals").velocity("transition.slideLeftBigOut", {
                    duration: PAGE_TRANSITION_DURATION,
                    complete: function () {
                        resetSetGoalAnimation();
                        resetOfflineGoalAnimation();
                        $("#monthly-goals").velocity("transition.slideRightBigIn", {
                            duration: PAGE_TRANSITION_DURATION,
                            complete: function () {
                                runMonthGoalAnimation();
                            }
                        });
                    }
                });                
            }


            function resetSetGoalAnimation() {
                initializeLineDataSource(setGoalsApp, pageSize);

                initializeLineDataSource(setHvLineTotalsApp, pageSize);
                initializeLineDataSource(setLvLineTotalsApp, pageSize);
                initializeLineDataSource(setClass3LineTotalsApp, pageSize);

                $("#planned-set-goals div.card").velocity({ rotateX: 0 });

                setGoalsApp.animatedhvlineAchievedPercent = 0;
                setGoalsApp.animatedlvlineAchievedPercent = 0;
                setGoalsApp.animatedclass3lineAchievedPercent = 0;

                setHvLineTotalsApp.animatedhvlineAchievedPercent = 0;
                setHvLineTotalsApp.animatedlvlineAchievedPercent = 0;
                setHvLineTotalsApp.animatedclass3lineAchievedPercent = 0;

                setLvLineTotalsApp.animatedhvlineAchievedPercent = 0;
                setLvLineTotalsApp.animatedlvlineAchievedPercent = 0;
                setLvLineTotalsApp.animatedclass3lineAchievedPercent = 0;

                setClass3LineTotalsApp.animatedhvlineAchievedPercent = 0;
                setClass3LineTotalsApp.animatedlvlineAchievedPercent = 0;
                setClass3LineTotalsApp.animatedclass3lineAchievedPercent = 0;
            }

            function resetOfflineGoalAnimation() {
                $("#offline-hvline-totals,#offline-lvline-totals,#offline-class3line-totals").velocity({
                    "translateY":"0vh"
                });

                $("#set-hvline-totals,#set-lvline-totals,#set-class3line-totals").velocity({
                    "opacity" : 1
                });

                initializeLineDataSource(offlineHvLineTotalsApp, pageSize);
                initializeLineDataSource(offlineLvLineTotalsApp, pageSize);
                initializeLineDataSource(offlineClass3LineTotalsApp, pageSize);
                
                offlineHvLineTotalsApp.animatedhvlineAchievedPercent = 0;
                offlineHvLineTotalsApp.animatedlvlineAchievedPercent = 0;
                offlineHvLineTotalsApp.animatedclass3lineAchievedPercent = 0;

                offlineLvLineTotalsApp.animatedhvlineAchievedPercent = 0;
                offlineLvLineTotalsApp.animatedlvlineAchievedPercent = 0;
                offlineLvLineTotalsApp.animatedclass3lineAchievedPercent = 0;

                offlineClass3LineTotalsApp.animatedhvlineAchievedPercent = 0;
                offlineClass3LineTotalsApp.animatedlvlineAchievedPercent = 0;
                offlineClass3LineTotalsApp.animatedclass3lineAchievedPercent = 0;
            }

            function resetMonthGoalAnimation() {

            }


            //function animationGoalsBackground(goalType) {
            //    var position;
            //    var target;
            //    var tween, tweenBack;
            //    init();
            //    animate();
            //    function init() {
                    
            //        target = $("#planned-set-goals .bg-wrapper");
            //        if (goalType == "set") {
            //            position = { x: -40 };
            //            tween = new TWEEN.Tween(position)
            //                .to({ x: 80 }, SCREEN_PAUSE_DURATION)
            //                //.delay(10000)
            //                .easing(TWEEN.Easing.Elastic.InOut)
            //                .onUpdate(update);
            //            tween.start();
            //        }

            //        if (goalType == "offline") {
            //            position = { x: 80 };
            //            tweenBack = new TWEEN.Tween(position)
            //                .to({ x: -40 }, SCREEN_PAUSE_DURATION)
            //                .easing(TWEEN.Easing.Elastic.InOut)
            //                .onUpdate(update);
            //            tweenBack.start();
            //        }                    
            //    }
            //    function animate(time) {
            //        requestAnimationFrame(animate);
            //        TWEEN.update(time);
            //    }
            //    function update() {
            //        target.css("transform", "translateX(" + position.x + "vw)");
            //    }
            //}

            function animationGoalsBackground(goalType) {
                var target = $("#planned-set-goals .bg-wrapper");
                if (goalType == "set") {
                    target.addClass("animate");
                }

                if (goalType == "offline") {
                    target.removeClass("animate");
                }
            }
            initSetGoalAnimation();
        });
    })
}());
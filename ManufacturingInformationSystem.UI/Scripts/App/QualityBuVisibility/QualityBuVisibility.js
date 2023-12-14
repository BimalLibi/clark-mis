"use strict";



//const forEach = require("core-js/fn/array/for-each");

(function () {
    var touchScrollStep = 1;
    var PAGE_TRANSITION_DURATION = 2000;
    var qualitybuvisible = [];
    var pageSize = 6;
    var pageIndex = 1;
    var totalPages = 1;
    var qualitybuvisibilityApp;
    var ticker = $.connection.messageNotification;

    //$.extend(ticker.client, {
    //    broadcastMaterialsChangeEvent: function (qualityBUVisibleList) {
    //        qualitybuvisible.mergeUniqueByProperty(qualityBUVisibleList, 'ProjectNumber');
    //        renderQualityBuVisibilityElement();
    //        var browserName = getBrowserName();
    //        LogBroadCast("materials list changed", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, qualityBUVisibleList: qualityBUVisibleList }));
    //    },

    //    broadcastRemoveMaterialsEvent: function (projectNumber) {
    //        qualitybuvisible.removeByProperty('ProjectNumber', projectNumber);
    //        var browserName = getBrowserName();
    //        LogBroadCast("materials-projectnumber removed", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, projectNumber: projectNumber }));
    //    }
    //});

    //$.connection.hub.logging = true;
    //$.connection.hub.start();

    //var tryingToReconnect = false;

    //$.connection.hub.reconnecting(function () {
    //    tryingToReconnect = true;
    //    localStorage.setItem("connection-status", "reconnecting");
    //});

    //$.connection.hub.reconnected(function () {
    //    tryingToReconnect = false;
    //    loadAllDatas();
    //    var browserName = getBrowserName();
    //    LogBroadCast(localStorage.getItem("connection-status"), "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName }));
    //});

    //$.connection.hub.disconnected(function () {
    //    localStorage.setItem("connection-status", "disconnected");
    //    if (tryingToReconnect) {
    //        setTimeout(function () {
    //            reconnect();
    //        }, 10000);
    //    }
    //});

    //function reconnect() {
    //    // Start the connection
    //    $.connection.hub.logging = true;
    //    $.connection.hub.start()
    //        .then(function () {
    //            loadAllDatas();
    //        });
    //}

    //function getBrowserName() {
    //    if ((navigator.userAgent.indexOf("Opera") || navigator.userAgent.indexOf('OPR')) != -1) {
    //        return "Opera";
    //    }
    //    else if (navigator.userAgent.indexOf("Chrome") != -1) {
    //        return "Chrome";
    //    }
    //    else if (navigator.userAgent.indexOf("Safari") != -1) {
    //        return "Safari";
    //    }
    //    else if (navigator.userAgent.indexOf("Firefox") != -1) {
    //        return "Firefox";
    //    }
    //    else if ((navigator.userAgent.indexOf("MSIE") != -1) || (!!document.documentMode == true)) //IF IE > 10
    //    {
    //        return 'IE';
    //    }
    //    else {
    //        return 'unknown';
    //    }
    //}

    //function LogBroadCast(from, type, projectNumber) {
    //    $.ajax({
    //        type: "POST",
    //        url: "/LogBroadCast/AddLog",
    //        data: { from: from, type: type, project: projectNumber }
    //    });
    //}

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

    var loadAllDatas = function () {
        return $.when(
            GetOfflineCompletedStations()
        ).then(function (setOfflineCompletedStationsResp) {
          
            console.log(setOfflineCompletedStationsResp, "OfflineCompletedStations")
            if (setOfflineCompletedStationsResp.success) {
        
                qualitybuvisible.mergeUniqueByProperty(setOfflineCompletedStationsResp.data, 'ProjectNumber');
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
        props: ['projectstages', 'projectitem'],
        template:
            '<span class="status-group"><span v-for="stage in stations" v-bind:class="[stage.color, getClassName(stage)]" v-bind:data-stageid="stage.Id" v-bind:data-stagename="stage.Name"><fake-container v-if="stage.name===\'Adjustment Station\'"><i v-if="projectitem.ShowX" class="fa fa-times"></i></fake-container></span></span>',

        computed: {
            stations: function () {
                debugger;
                return this.projectstages;//.sortBy('OrderNumber', 1, parseInt);
            }
        },
        //mounted() {
        //    console.log("projectStage", this.projectstages);
        //},
        methods: {
            getClassName: function (stage) {
                debugger;
                return stage.Name;
            }
        }
    });

    Vue.component('project-item', {
        props: ['projectitem'],
        template: '<div><span class="sequence-number">{{projectitem.SequenceNumber}}</span><span class="project">{{ projectitem.Model }}-{{ projectitem.ProjectNumber}}</span><project-stages v-bind:projectitem="projectitem" v-bind:projectstages="setStages(projectitem)"></project-stages></div>',
        methods: {
            setStages: function (projectItem) {
                debugger;
                // console.log("projectItem==>", projectItem)
                var stations = projectItem.Stations;
                return stations;

            },

            mounted() {
                console.log("projectItem====>", projectItem);
            }

        }
    });
    Vue.component('first-inspection', {
        props: ['inspection'],
        template: '<span class="firstFunctionInspection" style="color:red">({{GetTotalInspection(inspection)}})</span>',
        methods: {
            GetTotalInspection: function (inspection) {
                let count = 0;
                for (var i = 0; i < inspection.length; i++) {
                    if (inspection[i].ProjectNumber != "") {
                        count ++;
                    }
                    
                }
                return count;
            }
        }
    });
    Vue.component('re-check', {
        props: ['inspection'],
        template: '<span class="recheckInspection" style="color:red">({{GetTotalRecheck(inspection)}})</span>',
        methods: {
            GetTotalRecheck: function (inspection) {
                let count = 0;
                for (var i = 0; i < inspection.length; i++) {
                    if (inspection[i].ProjectNumber != "") {
                        count++;
                    }

                }
                return count;
            }
        }
    });
    Vue.component('last-inspection', {
        props: ['inspection'],
        template: '<span class= "finalInspection" style="color:red" > ({{ GetTotalFinalInspection(inspection) }})</span >',
        methods: {
            GetTotalFinalInspection: function (inspection) {
                let count = 0;
                for (var i = 0; i < inspection.length; i++) {
                    if (inspection[i].ProjectNumber != "") {
                        count++;
                    }

                }
                return count;
            }
        }

    })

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

    function createVueInstance(el, qualitybuvisibilitySource) {
        var app = new Vue({
            el: el,
            data: {
                qualitybuvisibilityInfo: {
                    firstfunctionalInspectionDataSource: [],
                    recheckInspectionDataSource: [],
                    finalInspectionDataSource: []
                },
                goals: qualitybuvisibilitySource
            },
            computed: {
                firstfunctionalInspection: function () {
                
                 
                    var arr = this.goals.filter(function (el) {
                    

                        for (var index = 0; index < el.Stations.length; index++) {
                         
                           
                            //if ((el.Stations[index]["name"] === "Offline Station" && el.Stations[index]["status"] !== "Problem") && (el.Stations[index]["name"] !== "QA Station" && el.Stations[index]["status"] !== "Problem")
                            //    && (el.processStageName !== "Adjustment Station" && el.Stations[index]["status"] !== "Problem") && (el.processStageName !== "QA Station" && el.Stations[index]["status"] !== "Problem")) {
                            //    return el["CurrentStation"] === "Offline Station"
                            //}

                            if ((el.Stations[index]["name"] === "Offline Station" && el.Stations[index]["status"] === "InProcess")) {
                                return true;
                            }
                            if ((el.Stations[index]["name"] === "Offline Station" && el.Stations[index]["status"] === "Problem")) {
                                return false;
                            }
                            if ((el.Stations[index]["name"] === "Set Station" && el.Stations[index]["status"] === "Problem")) {
                                return false;
                            }
                            if ((el.Stations[index]["name"] === "Set Station" && el.Stations[index]["status"] === "InProcess")) {
                                return false;
                            }

                            //if ((el.Stations[index]["name"] === "QA Station" && el.Stations[index]["status"] === "Problem")) {
                            //    return true;
                            //}
                            //if ((el.Stations[index]["name"] === "QA Station" && el.Stations[index]["status"] === "NoAction")) {
                            //    return true;
                            //}
                            //if ((el.Stations[index]["name"] === "QA Station" && el.Stations[index]["status"] === "Problem")) {
                            //    return false;
                            //}
                            //if ((el.Stations[index]["name"] === "QA Station" && el.Stations[index]["status"] === "InProcess")) {
                            //    return false;
                            //}
                            //if ((el.Stations[index]["name"] === "QA Station" && el.Stations[index]["status"] === "Problem")) {
                            //    return false;
                            //}
                            //if ((el.Stations[index]["name"] === "QA Station" && el.Stations[index]["status"] === "Problem")) {
                            //    debugger;
                            //    return false;
                            //}
                            if ((el.Stations[index]["name"] === "Adjustment Station" && el.Stations[index]["status"] === "Problem")) {
                                return false;
                            }
                          
                            if ((el.Stations[index]["name"] === "ReCheck Station" && el.Stations[index]["status"] === "Problem")) {
                                return false;
                            }
                            if ((el.Stations[index]["name"] === "Paint Inspection Station" && el.Stations[index]["status"] === "Problem")) {
                                return false;
                            }
                            //if ((el.Stations[index]["name"] === "Completion Station" && el.Stations[index]["status"] === "NoAction")) {
                            //    return true;
                            //}
                           
                        }
                    });


                    arr = AddDummyDataToArr(arr.sortBy('LastScannedDate', 0, parseInt));
                    console.log("FirstFunctionalInspection", arr);
                    return arr;

                },
                recheckInspection: function () {
                    var arr = this.goals.filter(function (el) {
                     

                        for (var index = 0; index < el.Stations.length; index++) {
                            
                           
                            //if ((el.Stations[index]["name"] === "Adjustment Station" && el.Stations[index]["status"] !== "Problem")
                            //        && (el.Stations[index]["name"] === "Adjustment Station" && !el.ShowX && el.Stations[index]["status"] === "InProcess")
                            //        && (el.processStageName !== "QA Station" && el.Stations[index]["status"] !== "Problem")
                            //        && (el.processStageName !== "ReCheck Station" && el.Stations[index]["status"] !== "Problem")
                            //        && (el.processStageName !== "Set Station" && el.Stations[index]["status"] !== "Problem")
                            //    && (el.processStageName !== "Offline Station" && el.Stations[index]["status"] !== "Problem")                                
                            //) { 
                            //    return el["CurrentStation"] === "Adjustment Station"
                            //}

                            if (
                                (el.Stations[index]["name"] === "Adjustment Station" && el.Stations[index]["status"] === "InProcess")
                            ) {
                                return true;
                            }
                            if ((el.Stations[index]["name"] === "ReCheck Station" && el.Stations[index]["status"] === "Problem")) {
                               
                                return false;
                            }
                            //if ((el.Stations[index]["name"] === "ReCheck Station" && el.Stations[index]["status"] === "Problem")) {
                            //    return false;
                            //}
                        }
                    });


                    return AddDummyDataToArr(arr.sortBy('LastScannedDate', 0, parseInt));
                },
                finalInspection: function () {
                    var arr = this.goals.filter(function (el) {
                        /*return el["CurrentStation"] === "Paint Inspection Station";*/

                        for (var index = 0; index < el.Stations.length; index++) {
                            //if ((el.Stations[index]["name"] === "Paint Inspection Station" && el.Stations[index]["status"] !== "Problem")) {
                            //   return el["CurrentStation"] === "Paint Inspection Station";
                            //}

                            if ((el.Stations[index]["name"] === "Paint Inspection Station" && el.Stations[index]["status"] === "InProcess")) {
                                return true;
                            }
                            if ((el.Stations[index]["name"] === "Paint Inspection Station" && el.Stations[index]["status"] === "Problem")) {
                                return false;
                            }

                            //if ((el.Stations[index]["name"] === "Completion Station" && el.Stations[index]["status"] === "Problem")) {
                            //    return true;
                            //}
                        }

                    });


                    return AddDummyDataToArr(arr.sortBy('LastScannedDate', 0, parseInt));
                }
            },
            methods: {
                organize: organize
            }
           
        });
        console.log("app", app);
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
                    LastScannedDate: '',
                    Index: Math.floor(i / 2),
                    NeedsAnimation: 0,
                    Stages: [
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
                            name: 'Recheck Station',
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
                    ShowX: false
                })
            }
        }
        return arr;
    }

    function GetOfflineCompletedStations() {
        return $.ajax({//Materials list
            type: "GET",
            url: "/QualityBuVisibility/GetOfflineCompletedStations"
        });
    };

    function renderQualityBuVisibilityElement() {
        var startIndex = pageSize * (pageIndex - 1);
        var endIndex = startIndex + pageSize - 1;
        var setGoalsLocal = qualitybuvisible.sortBy('LastScannedDate', 0, parseInt);
        totalPages = setGoalsLocal.length;

        if (setGoalsLocal.filter(function (el) { return el }).length > totalPages) {
            totalPages = setGoalsLocal.filter(function (el) { return el }).length;
        }



        if (totalPages % pageSize == 0) {
            totalPages = totalPages / pageSize;
        } else {
            totalPages = parseInt(totalPages / pageSize) + 1;
        }




        $(setQualityBuVisibility).each(function (index, val) {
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

                    qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].ShowX = val.items[j].ShowX;
                    qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].ProjectSheetId = val.items[j].ProjectSheetId;
                    qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].Name = val.items[j].Name;
                    qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].ClassLine = val.items[j].ClassLine;
                    qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].ProjectNumber = val.items[j].ProjectNumber;
                    qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].Model = val.items[j].Model;
                    qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].SequenceNumber = val.items[j].SequenceNumber;
                    qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].LastScannedDate = val.items[j].LastScannedDate;
                    qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].NeedsAnimation = 1;

                    for (var cnt = 0; cnt < val.items[j].Stations.length; cnt++) {
                        qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].Stations[cnt].Id = val.items[j].Stations[cnt].Id;
                        qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].Stations[cnt].Name = val.items[j].Stations[cnt].Name;
                        qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].Stations[cnt].Status = val.items[j].Stations[cnt].Status;
                        qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].Stations[cnt].Color = val.items[j].Stations[cnt].Color;
                        qualitybuvisibilityApp.qualitybuvisibilityInfo[linePropertyName][i].Stations[cnt].OrderNumber = val.items[j].Stations[cnt].OrderNumber;
                    }
                }
            }
        });
    }

    function initializeInspectionDataSource(qualitybuvisibilityApp, pageSize) {
        qualitybuvisibilityApp.qualitybuvisibilityInfo.firstfunctionalInspectionDataSource = [];
        qualitybuvisibilityApp.qualitybuvisibilityInfo.recheckInspectionDataSource = [];
        // qualitybuvisibilityApp.qualitybuvisibilityInfo.finalInspectionDataSource = [];
        for (var i = 0; i < pageSize * 2; i++) {
            qualitybuvisibilityApp.qualitybuvisibilityInfo.firstfunctionalInspectionDataSource.push({
                ShowX: false,
                ProjectSheetId: "",
                Name: "",
                ClassLine: "",
                ProjectNumber: "",
                Model: '',
                SequenceNumber: '',
                LastScannedDate: '',
                Index: Math.floor(i / 2),
                NeedsAnimation: 0,
                Stations: [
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
                        name: 'Recheck Station',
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
                ]
            });

            qualitybuvisibilityApp.qualitybuvisibilityInfo.recheckInspectionDataSource.push({
                ShowX: false,
                ProjectSheetId: "",
                Name: "",
                ClassLine: "",
                ProjectNumber: "",
                Model: '',
                SequenceNumber: '',
                LastScannedDate: '',
                Index: Math.floor(i / 2),
                NeedsAnimation: 0,
                Stations: [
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
                        name: 'Recheck Station',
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
                ]
            });

            qualitybuvisibilityApp.qualitybuvisibilityInfo.finalInspectionDataSource.push({
                ShowX: false,
                ProjectSheetId: "",
                Name: "",
                ClassLine: "",
                ProjectNumber: "",
                Model: '',
                SequenceNumber: '',
                LastScannedDate: '',
                Index: Math.floor(i / 2),
                NeedsAnimation: 0,
                Stations: [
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
                        name: 'Recheck Station',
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
                ]
            });
        }
    }


    $(function () {

        loadAllDatas().then(function () {
            qualitybuvisibilityApp = createVueInstance("#qualitybuvisibility-list", qualitybuvisible.sortBy('LastScannedDate', 0, parseInt));

            console.log("qualitybuvisibilityApp");
            initializeInspectionDataSource(qualitybuvisibilityApp, pageSize);

            $("#qualitybuvisibility-list").velocity("transition.fadeIn", {
                duration: PAGE_TRANSITION_DURATION
            });
        });
    });
}());

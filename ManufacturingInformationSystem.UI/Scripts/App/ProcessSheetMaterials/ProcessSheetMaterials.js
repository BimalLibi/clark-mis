"use strict";

(function () {
    var touchScrollStep = 1;
    var PAGE_TRANSITION_DURATION = 2000;
    var materials = [];
    var pageSize = 6;
    var pageIndex = 1;
    var totalPages = 1;
    var materialsApp;
    var ticker = $.connection.messageNotification;

    $.extend(ticker.client, {
        broadcastMaterialsChangeEvent: function (materialList) {
            materials.mergeUniqueByProperty(materialList, 'ProjectNumber');
            renderSetMaterialsElement();
            var browserName = getBrowserName();
            LogBroadCast("materials list changed", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, materialsSet: materialList}));
        },

        broadcastRemoveMaterialsEvent: function (projectSheetIdList) {
            projectSheetIdList.forEach(function (projectSheetId) {
                materials.removeByProperty('ProjectSheetId', projectSheetId); 
            });
            var browserName = getBrowserName();
            LogBroadCast("materials-projectnumber removed", "Interactive UI", JSON.stringify({ machineName: machineName, browserName: browserName, projectSheetIdSet: projectSheetIdList }));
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
        loadAllMaterials();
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
                loadAllMaterials();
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

    var loadAllMaterials = function () {
        return $.when(
            getMaterials()
        ).then(function (setMaterialsResp) {
            if (setMaterialsResp.success) {
                materials.mergeUniqueByProperty(setMaterialsResp.data, 'ProjectNumber');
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
            '<span class="status-group"><span v-for="stage in stages" v-bind:class="[stage.Color, getClassName(stage)]" v-bind:data-stageid="stage.Id" v-bind:data-stagename="stage.Name"></span></span>',
        computed: {
            stages: function () {
                return this.projectstages.sortBy('OrderNumber', 1, parseInt);
            }
        },
        methods: {
            getClassName: function (stage) {
                return stage.Name.trim().toUpperCase() === "KITTED" && stage.Id !== '' ? "stage-kitted" : "";
            }
        }
    });

    Vue.component('project-item', {
        props: ['projectitem'],
        template: '<div><span class="sequence-number">{{projectitem.SequenceNumber}}</span><span class="project">{{ projectitem.Model }}-{{ projectitem.ProjectNumber}}</span><project-stages v-bind:projectstages="setStages(projectitem)"></project-stages></div>',
        methods: {
            setStages: function (projectItem) {
                if (projectItem.ClassLine.trim().toLowerCase() === "hvline") {
                    return projectItem.Stages;
                }
                else {
                    var stages = projectItem.Stages.filter(function (stage) {
                        return stage.Name !== "CP";
                    });
                    return stages;
                }
            }
        }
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

    function createVueInstance(el, materialsSource) {
        var app = new Vue({
            el: el,
            data: {
                materialsInfo: {
                    hvlineDataSource: [],
                    lvlineDataSource: [],
                    class3lineDataSource: []
                },
                goals: materialsSource
            },
            computed: {
                hvlineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["ClassLine"] == "hvline";
                    });

                    arr = AddDummyDataToArr(arr.sortBy('SequenceNumber', 0, parseInt), 'hvline');
                    return arr;
                },
                lvlineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["ClassLine"] == "lvline";
                    });
                    return AddDummyDataToArr(arr.sortBy('SequenceNumber', 0, parseInt), 'lvline');
                },
                class3lineGoals: function () {
                    var arr = this.goals.filter(function (el) {
                        return el["ClassLine"] == "class3line";
                    });
                    return AddDummyDataToArr(arr.sortBy('SequenceNumber', 0, parseInt), 'class3line');
                }
            },
            methods: {
                organize: organize
            }
        });

        return app;
    }
    
    function AddDummyDataToArr(arr, ClassLine) {
        var pageSize = 15;
        if (arr.length < 15) {
            var maxDummyData = pageSize - arr.length;
            for (var i = 0; i < maxDummyData; i++) {
                arr.push({
                    ProjectSheetId: "",
                    Name: "",
                    ClassLine: ClassLine,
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
                        },
                        {
                            Id: '',
                            Name: 'CP',
                            Status: 'NoAction',
                            Color: '',
                            OrderNumber: 3
                        },
                        {
                            Id: '',
                            Name: 'Kitted',
                            Status: 'NoAction',
                            Color: '',
                            OrderNumber: 4
                        },
                        {
                            Id: '',
                            Name: 'Set',
                            Status: 'NoAction',
                            Color: '',
                            OrderNumber: 5
                        }
                    ]
                })
            }
        }
        return arr;
    }

    function getMaterials() {
        return $.ajax({//Materials list
            type: "GET",
            url: "/ProcessSheetMaterials/GetMaterials"
        });
    };

    function renderSetMaterialsElement() {
        var startIndex = pageSize * (pageIndex - 1);
        var endIndex = startIndex + pageSize - 1;
        var setGoalsLocal = materials.sortBy('SequenceNumber', 0, parseInt);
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

        var setMaterialsLineWise = [];
        setMaterialsLineWise.push({
            lineName: "hvline",
            items: setGoalsLocal.filter(function (el) { return el["ClassLine"] === "hvline" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });

        setMaterialsLineWise.push({
            lineName: "lvline",
            items: setGoalsLocal.filter(function (el) { return el["ClassLine"] === "lvline" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });

        setMaterialsLineWise.push({
            lineName: "class3line",
            items: setGoalsLocal.filter(function (el) { return el["ClassLine"] === "class3line" }).filter(function (e, i) {
                return i >= startIndex && i <= endIndex;
            })
        });


        $(setMaterialsLineWise).each(function (index, val) {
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

                    materialsApp.materialsInfo[linePropertyName][i].ProjectSheetId = val.items[j].ProjectSheetId;
                    materialsApp.materialsInfo[linePropertyName][i].Name = val.items[j].Name;
                    materialsApp.materialsInfo[linePropertyName][i].ClassLine = val.items[j].ClassLine;
                    materialsApp.materialsInfo[linePropertyName][i].ProjectNumber = val.items[j].ProjectNumber;
                    materialsApp.materialsInfo[linePropertyName][i].Model = val.items[j].Model;
                    materialsApp.materialsInfo[linePropertyName][i].SequenceNumber = val.items[j].SequenceNumber;
                    materialsApp.materialsInfo[linePropertyName][i].NeedsAnimation = 1;

                    for (var cnt = 0; cnt < val.items[j].Stages.length; cnt++) {
                        materialsApp.materialsInfo[linePropertyName][i].Stages[cnt].Id = val.items[j].Stages[cnt].Id;
                        materialsApp.materialsInfo[linePropertyName][i].Stages[cnt].Name = val.items[j].Stages[cnt].Name;
                        materialsApp.materialsInfo[linePropertyName][i].Stages[cnt].Status = val.items[j].Stages[cnt].Status;
                        materialsApp.materialsInfo[linePropertyName][i].Stages[cnt].Color = val.items[j].Stages[cnt].Color;
                        materialsApp.materialsInfo[linePropertyName][i].Stages[cnt].OrderNumber = val.items[j].Stages[cnt].OrderNumber;
                    }
                }
            }
        });
    }

    function initializeLineDataSource(materialsApp, pageSize) {
        materialsApp.materialsInfo.hvlineDataSource = [];
        materialsApp.materialsInfo.lvlineDataSource = [];
        materialsApp.materialsInfo.class3lineDataSource = [];
        for (var i = 0; i < pageSize * 2; i++) {
            materialsApp.materialsInfo.hvlineDataSource.push({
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
                    },
                    {
                        Id: '',
                        Name: 'CP',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 3
                    },
                    {
                        Id: '',
                        Name: 'Kitted',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 4
                    },
                    {
                        Id: '',
                        Name: 'Set',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 5
                    }
                ]
            });

            materialsApp.materialsInfo.lvlineDataSource.push({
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
                    },
                    {
                        Id: '',
                        Name: 'Kitted',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 3
                    },
                    {
                        Id: '',
                        Name: 'Set',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 4
                    }
                ]
            });

            materialsApp.materialsInfo.class3lineDataSource.push({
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
                    },
                    {
                        Id: '',
                        Name: 'Kitted',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 3
                    },
                    {
                        Id: '',
                        Name: 'Set',
                        Status: 'NoAction',
                        Color: '',
                        OrderNumber: 4
                    }
                ]
            });
        }
    }


    $(function () {
        loadAllMaterials().then(function () {
            materialsApp = createVueInstance("#materials-list", materials.sortBy('SequenceNumber', 0, parseInt));

            initializeLineDataSource(materialsApp, pageSize);

            $("#materials-list").velocity("transition.fadeIn", {
                duration: PAGE_TRANSITION_DURATION
            });
        });
    });
}());

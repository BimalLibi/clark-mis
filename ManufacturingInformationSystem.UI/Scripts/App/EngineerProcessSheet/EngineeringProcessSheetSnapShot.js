"use strict";
(function () {
    var SCREEN_PAUSE_DURATION = 5000,
    PAGE_TRANSITION_DURATION = 2000,
    PROJECT_ITEM_ANIMATION_DURATION = 300,
    PERCENTAGE_ANIMATION_DURATION = 3000;
    var setGoals = [];//;loadSetGoals();
    var offlineGoals = [];//; loadOfflineGoals();

    var loadAllGoals = function () {
        return $.when(
                        getPlannedSetGoals(),
                        getPlannedOfflineGoals()
                    ).then(function (setGoalsResp, offlineGoalsResp) {
                        if (setGoalsResp[0].success) {
                            setGoals.mergeUniqueByProperty(setGoalsResp[0].data, 'projectNumber');
                        }
                        if (offlineGoalsResp[0].success) {
                            offlineGoals.mergeUniqueByProperty(offlineGoalsResp[0].data, 'projectNumber');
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

    setInterval(function () {
        dateValueObject.dateValue = moment().format("MMM DD, YYYY").toUpperCase();
        dateValueObject.timeValue = moment().format("hh:mm:ss A");
        dateValueObject.currentMonth = moment().format("MMMM").toUpperCase();
    }, 1000);

    Vue.component('project-stations', {
        props: ['projectstations'],
        template:
            '<span class="status-group"><span v-for="station in projectstations" v-bind:class="station.color"></span></span>'
    });

    Vue.component('project-item', {
        props: ['projectitem'],
        template: '<div><input type="hidden" /><span class="sequence-number">{{projectitem.sequenceNumber}}</span>-<span>{{ projectitem.model }}-{{ projectitem.projectNumber}}</span><project-stations v-bind:projectstations="projectitem.stations"></project-stations></div>'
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

    function createVueInstance(el, goalsSource) {
        var app = new Vue({
            el: el,
            data: {
                goals: goalsSource,
                achievedGoals: {
                    hvline: {
                        total: goalsSource.filter(function (el) { return el["classLine"] === "hvline"; }).length,
                        achieved: goalsSource.filter(function (el) { return el["classLine"] === "hvline" && el["currentStation"] === "Completed"; }).length,
                        remaining: goalsSource.filter(function (el) { return el["classLine"] === "hvline"; }).length - goalsSource.filter(function (el) { return el["classLine"] === "hvline" && el["currentStation"] === "Completed"; }).length
                    },
                    lvline: {
                        total: goalsSource.filter(function (el) { return el["classLine"] === "lvline"; }).length,
                        achieved: goalsSource.filter(function (el) { return el["classLine"] === "lvline" && el["currentStation"] === "Completed"; }).length,
                        remaining: goalsSource.filter(function (el) { return el["classLine"] === "lvline"; }).length - goalsSource.filter(function (el) { return el["classLine"] === "lvline" && el["currentStation"] === "Completed"; }).length
                    },
                    class3line: {
                        total: goalsSource.filter(function (el) { return el["classLine"] === "class3line"; }).length,
                        achieved: goalsSource.filter(function (el) { return el["classLine"] === "class3line" && el["currentStation"] === "Completed"; }).length,
                        remaining: goalsSource.filter(function (el) { return el["classLine"] === "class3line"; }).length - goalsSource.filter(function (el) { return el["classLine"] === "class3line" && el["currentStation"] === "Completed"; }).length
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
                    return this.goals.filter(function (el) {
                        return el["classLine"] == "hvline";
                    });
                },
                lvlineGoals: function () {
                    return this.goals.filter(function (el) {
                        return el["classLine"] == "lvline";
                    });
                },
                class3lineGoals: function () {
                    return this.goals.filter(function (el) {
                        return el["classLine"] == "class3line";
                    });
                }
            },
            methods: {
                organize: organize
            },
            watch: {
                goals: function (val) {
                    this.achievedGoals.hvline.total = val.filter(function (el) { return el["classLine"] === "hvline"; }).length;
                    this.achievedGoals.hvline.achieved = val.filter(function (el) { return el["classLine"] === "hvline" && el["currentStation"] === "Completed"; }).length
                    this.achievedGoals.hvline.remaining = this.achievedGoals.hvline.total - this.achievedGoals.hvline.achieved;

                    this.achievedGoals.lvline.total = val.filter(function (el) { return el["classLine"] === "lvline"; }).length;
                    this.achievedGoals.lvline.achieved = val.filter(function (el) { return el["classLine"] === "lvline" && el["currentStation"] === "Completed"; }).length
                    this.achievedGoals.lvline.remaining = this.achievedGoals.lvline.total - this.achievedGoals.lvline.achieved;

                    this.achievedGoals.class3line.total = val.filter(function (el) { return el["classLine"] === "class3line"; }).length;
                    this.achievedGoals.class3line.achieved = val.filter(function (el) { return el["classLine"] === "class3line" && el["currentStation"] === "Completed"; }).length
                    this.achievedGoals.class3line.remaining = this.achievedGoals.class3line.total - this.achievedGoals.class3line.achieved;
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





    $(function () {

        loadAllGoals().then(function () {
            var setGoalsApp = createVueInstance("#planned-set-goals", setGoals);
            var offlineGoalsApp = createVueInstance("#planned-offline-goals", offlineGoals);

            $("#planned-set-goals").velocity("transition.fadeIn", {
                duration: PAGE_TRANSITION_DURATION
            });
        });
    });
}());
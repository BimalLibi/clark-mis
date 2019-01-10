window.app.qualityModule = (function ($) {
    var projectSheetQualityModuleId$ = $('#quality-ProjectSheetQualityModuleId');
    var projectNumber$ = $('#quality-ProjectNumber');
    var projectSheetId$ = $('#quality-ProjectSheetId');
    var qualityModuleId$ = $('#quality-QualityModuleId');
    var qualityModuleName$ = $('#quality-QualityModuleName');

    var btnContainer$ = $('.form-btn-wrap');

    var loggedInUser;

    var qualityModule$ = $('#qualityModuleApp');

    // Stores the Response Object from API
    var model = {};
    var qualityModuleTitle = '';

    var detailPlannedGoals$ = $('#detail-planned-goals');

    var setHeaders = function () {
        if (loggedInUser) {
            $.ajaxSetup({
                beforeSend: function (xhr) {
                    xhr.setRequestHeader('Content-Type', 'application/json');
                    xhr.setRequestHeader('userid', loggedInUser.userId);
                    xhr.setRequestHeader('username', loggedInUser.username);
                    xhr.setRequestHeader('dataType', 'json');
                }
            });
        }

    };

    var getPromise = function (url) {
        setHeaders();
        var $d = $.Deferred();
        $.get(url)
            .done(function (response) {
                $d.resolve(response);
            })
            .fail(function (error) {
                $d.reject(error);
            });
        return $d.promise();
    };

    var postPromise = function (url, model) {
        setHeaders();
        var $d = $.Deferred();
        $.post(url, model)
            .done(function (response) {
                $d.resolve(response);
            })
            .fail(function (error) {
                $d.reject(error);
            });
        return $d.promise();
    };

    var successBox = function (message) {
        $('#success-box .mb-content').empty();
        $('#success-box .mb-content').html(message);
        $('#success-box').addClass('open');
    };

    var errorBox = function (message) {
        $('#error-box .mb-content').empty();
        $('#error-box .mb-content').html(message);
        $('#error-box').addClass('open');
    };

    var fnGetProjectNumber = function () {
        return detailPlannedGoals$.find('#projectSheetId').val();
    };

    var fnGetQualityModuleId = function () {
        var qualityModuleId = '';

        var qualityModule1IsActive = detailPlannedGoals$.find('.quality1').hasClass('active');
        var qualityModule2IsActive = detailPlannedGoals$.find('.quality2').hasClass('active');

        if (qualityModule1IsActive) {
            qualityModuleId = $('#quality-module-1-id').val();
            qualityModuleTitle = 'Quality 1';
        } else if (qualityModule2IsActive) {
            qualityModuleId = $('#quality-module-2-id').val();
            qualityModuleTitle = 'Quality 2';
        }

        return qualityModuleId;
    };

    var getQualityModuleQuestions = function () {
        var qualityModuleId = fnGetQualityModuleId();
        var projectNumber = fnGetProjectNumber();

        var url = '/QualityModuleWorkflow/GetProjectSheetQualityModuleQuestions?projectNumber=' + projectNumber + '&qualityModuleId=' + qualityModuleId;
        getPromise(url)
            .then(function (res) {
                if (res.success) {
                    model = res;
                }
                createVueComponents();
                createVueInstance();
            })
            .fail(function (err) {
                console.log(err);
            });
    };

    var onLoggedIn = function (e, args) {
        //$("#passcode").val("");
        //$('#passcode-overlay').removeClass("open");
        //$('#detail-planned-goals').removeClass("close");
        //$('#detail-planned-goals').addClass("open");
        //overlay = document.querySelector('#detail-planned-goals');

        loggedInUser = {
            name: args.name,
            username: args.username,
            userId: args.userId,
            modules: args.modules.slice(0)
        };

        //getQualityModuleQuestions();

        //$('#loggedInUser').text(args.name);
        //$('#loggedInLbl').show();
        //$('#btnLogin').hide();
        //$('#btnLogOut').show();
        //$('#detail-planned-goals').find('#back').attr('data-url', "loggedin-page");
        //$('#loggedInUser').show();
    };

    var fnStartQualityInspection = function (e) {
        e.preventDefault();

        var qualityModuleId = fnGetQualityModuleId();
        var projectNumber = fnGetProjectNumber();

        var url = '/QualityModuleWorkflow/StartProjectSheetQualityProcess';
        var entity = {
            ProjectNumber: projectNumber,
            QualityModuleId: qualityModuleId
        };
        postPromise(url, JSON.stringify(entity))
            .then(function (res) {
                if (res.success) {
                    successBox('Quality Inspection Started Successsfully');
                    model = res;
                } else {
                    console.log(res.message);
                }
                // Vuew is not updated after successful Start
                getQualityModuleQuestions();
            })
            .fail(function (err) {
                if (!loggedInUser) {
                    errorBox('User should be logged in');
                }
                console.log(err);
            });
    };

    var getQuestionsCount = function (entity) {
        return entity.length || 0;
    };

    var getCorrectAnswersCount = function (entity) {
        return entity.filter(x => x.QualityInspectorId && !x.HadIssue).length || 0;
    };

    var getIssuesCount = function (entity) {
        return entity.filter(x => x.HadIssue && !x.IsFixed).length || 0;
    };

    var getResolvedIssuesCount = function (entity) {
        return entity.filter(x => x.HadIssue && x.IsFixed).length || 0;
    };

    var fnSave = function (obj) {
        debugger;
        var data = {
            ProjectSheetQualityModuleDetailId: obj.ProjectSheetQualityModuleDetailId,
            QualityCheckResultId: obj.QualityCheckResultId,
            PicklistIds: this.PicklistIds,
            EnteredValue: obj.inputvalue,
            Comment: obj.comment
        };
        var url = '/QualityModuleWorkflow/RecordAnswer';
        postPromise(url, JSON.stringify(data))
            .then(function (res) {
                model = res;
            })
            .fail(function (err) {
                console.log('Error has occurred');
            });
    };

    var createVueComponents = function () {
        // Not Used At the Moment
        Vue.component('quality-summary-item', {
            props: ['itemCount'],
            template: `
                <div class="quality-success">
                    <label>data1</label>
                    <div class="badge">{{itemCount}}</div>
                </div>
            `
        });

        Vue.component('pass-fail-question-type', {
            props: [],
            template: `
                <div>
                    <button class="btn btn-green">
                        <span> <img src="/Content/img/dashboard-icons/ico-tick.png" /> </span>
                        Pass
                    </button>
                    <button class="btn btn-red">
                        <span> <img src="/Content/img/dashboard-icons/ico-cancel.png" /> </span>
                        Fail
                    </button>
                </div>
            `,
            data: function () {
                return {
                    selected: false
                };
            },
            method: {

            }
        });

        Vue.component('quality-module-question-type', {
            props: ['questiontype', "enteredvalue"],
            template: `
                <div>
                    <div v-show="questiontype == 'Input Value with Range'" :key="questiontype">
                        <input type="text" class="form-control" v-model="enteredvalue" v-on:change="onInputChange"/>
                    </div>

                    <div v-show="questiontype == 'Pass / Fail'" :key="questiontype">
                        <pass-fail-question-type></pass-fail-question-type>
                    </div>

                    <div v-show="questiontype == 'Pass / Fail with Input Box'" :key="questiontype">
                        <pass-fail-question-type></pass-fail-question-type>
                        <input type="number" class="form-control" v-model="enteredvalue" />
                    </div>

                    <div v-show="questiontype == 'Pass / Fail - Pick Multiple'" :key="questiontype">
                        <pass-fail-question-type></pass-fail-question-type>
                        <!-- Need to show multi select dropdown -->
                    </div>
                </div>
            `,
            methods: {
                onInputChange: function (event) {
                    this.$emit('onInputChange', event.target.value);
                }
            },
            watch: {
                questiontype: function () {
                    var test = this.questiontype;
                    debugger;
                }
            }
        });

        Vue.component('quality-module-question', {
            props: ['question', "index", "maxindex"],
            template: `
                <div class="grid-body">
                    <label>{{question.Question}}</label>

                    <quality-module-question-type 
                        :questiontype="question.QuestionType" 
                        :question="question"
                        :enteredvalue="question.EnteredValue"
                        v-on:onInputChange="onInputChange">
                    </quality-module-question-type>

                    <textarea class="form-control" placeholder="Type Comment Here" v-model="comment"></textarea>

                    <div class="form-btn-wrap" >
                        <button class="btn btn-grey btn-prev"
                            :disabled="index === 0"
                            v-on:click="previousQuestion">
                            <img src="/Content/img/dashboard-icons/ico-left-arrow.png"  />
                        </button>

                        <button type="submit" class="btn btn-blue" v-on:click.prevent="submit">
                            Submit
                        </button>

                        <button class="btn btn-grey" 
                            :disabled="index+1 === maxindex"
                            v-on:click="nextQuestion">
                            <img src="/Content/img/dashboard-icons/ico-left-arrow.png" />
                        </button>
                    </div>
                </div>
            `,
            data: function () {
                return {
                    ProjectSheetQualityModuleDetailId: this.question.Id,
                    QualityCheckResultId: this.question.QualityCheckResultId,
                    inputvalue: this.question.EnteredValue,
                    comment: this.question.Comment,
                    PicklistIds: this.question.PicklistIds
                };
            },
            methods: {
                onInputChange: function (param) {
                    this.inputValue = param;
                },
                submit: function (event) {
                    console.log('Submit');
                    var data = {
                        ProjectSheetQualityModuleDetailId: this.ProjectSheetQualityModuleDetailId,
                        QualityCheckResultId: this.QualityCheckResultId,
                        inputvalue: this.inputValue,
                        comment: this.comment,
                        PicklistIds: this.PicklistIds
                    };
                    //save(JSON.stringify(data));
                    fnSave(data);
                    //this.$emit('onsave', JSON.stringify(data));
                },
                nextQuestion: function (event) {
                    console.log('Next Question');
                    //debugger;
                    //this.index = this.index + 1;
                    //if (this.index >= this.maxindex) {
                    //    index = this.maxindex - 1;
                    //}
                    //this.$emit('onchangequestion', this.index);
                },
                previousQuestion: function (event) {
                    console.log('Previous Question');
                    //this.index = this.index - 1;
                    //if (this.index <= 0) {
                    //    this.index = 0;
                    //}
                    //this.$emit('onchangequestion', this.index);
                }
            }
        });
    };

    var createVueInstance = function () {
        var app = new Vue({
            el: '#qualityModuleApp',
            data: {
                foo: 'Vue Test Success',
                projectSheetQualityModule: {
                    // Quality Summary Counts 
                    questionsCount: getQuestionsCount((model.data && model.data.ProjectSheetQualityModuleDetailDTOs) || []),
                    correctAnswerCount: getCorrectAnswersCount((model.data && model.data.ProjectSheetQualityModuleDetailDTOs) || []),
                    issueCount: getIssuesCount((model.data && model.data.ProjectSheetQualityModuleDetailDTOs) || []),
                    resolvedIssueCount: getResolvedIssuesCount((model.data && model.data.ProjectSheetQualityModuleDetailDTOs) || []),

                    // Quality Module Questions
                    displayedQuestionIndex: 1,
                    questions: model.data && model.data.ProjectSheetQualityModuleDetailDTOs,
                    hasQualityModuleStarted: model.hasQualityModuleStarted,
                    qualityModuleTitle: qualityModuleTitle
                }
            },
            computed: {
                //questions: projectSheetQualityModule.questions.map(function (item) {

                //})                
            },
            methods: {
                onQuestionTypeChange: function (event) {
                    this.displayedQuestionIndex = +event.target.value;
                },
                //startQualityInspection: function (event) {
                //    debugger;
                //    fnStartQualityInspection(event);
                //}
                onInputChange: function (param) {
                    this.inputValue = param;
                },
                changequestion: function (index) {
                    debugger;
                },

                save: function (obj) {
                    //var data = obj;
                    debugger;
                }
            },
            watch: {
            },
            components: {
            }
        });

        return app;
    };

    var initEvent = function () {
        $(window).off('app.engineerProjectSheet.loggedIn', onLoggedIn);
        $(window).on('app.engineerProjectSheet.loggedIn', onLoggedIn);
        btnContainer$.find('.btn-blue').on
            ('click', function () {
                getQualityModuleQuestions();
            });

        // Start Quality Inspection
        $(document).off('click', '#btn-start-quality-inspection');
        $(document).on('click', '#btn-start-quality-inspection', fnStartQualityInspection);
    };

    var initUI = function () {
        getQualityModuleQuestions();
    };

    var onDocumentReady = function () {
        //createVueComponents();
        //createVueInstance();
        initEvent();
        initUI();
    };

    //$(function () {

    //    loadAllGoals().then(function () {
    //        setGoalsApp = createVueInstance("#planned-set-goals", setGoals.sortBy('sequenceNumber', 0, parseInt), "Set Station", colorBlink);
    //        offlineGoalsApp = createVueInstance("#planned-offline-goals", offlineGoals.sortBy('sequenceNumber', 0, parseInt), "Offline Station", colorBlink);


    //        initializeLineDataSource(setGoalsApp, pageSize);
    //        initializeLineDataSource(offlineGoalsApp, pageSize);

    //        setInterval(function () {
    //            setGoalsApp.$options.methods.refreshRunRate(setGoalsApp);
    //            offlineGoalsApp.$options.methods.refreshRunRate(offlineGoalsApp);
    //        }, _intervalTime);
    //        $("#planned-set-goals").velocity("transition.fadeIn", {
    //            duration: PAGE_TRANSITION_DURATION
    //        });
    //    });
    //});

    return {
        onDocumentReady: onDocumentReady
    };
}(jQuery));

jQuery(app.qualityModule.onDocumentReady);
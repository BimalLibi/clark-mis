window.app.qualityModule = (function ($) {
    var vm; // Variable to store Vue Instance

    var qualityModuleApp$ = $('#quality-module-app');

    // Stores the Response Object from API
    var model = {};
    var qualityModuleTitle = '';

    var detailPlannedGoals$ = $('#detail-planned-goals');

    // Set Headers for AJAX Request
    var setHeaders = function () {
        if (vm.isuserloggedin) {
            $.ajaxSetup({
                beforeSend: function (xhr) {
                    xhr.setRequestHeader('Content-Type', 'application/json');
                    xhr.setRequestHeader('userid', vm.user.userId);
                    xhr.setRequestHeader('username', vm.user.username);
                    xhr.setRequestHeader('dataType', 'json');
                }
            });
        }

    };

    // Common method for AJAX GET Request 
    // Returns Promise
    var getRequest = function (url) {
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

    // Common method for AJAX POST Request 
    // Returns Promise
    var postRequest = function (url, model) {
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

    var fnGetQualityCheckResultOptions = function () {
        var url = '/QualityCheckResult/GetQualityCheckResults';
        getRequest(url)
            .then(function (response) {
                vm.qualitycheckresultoptions = response.data.map(function (item) {
                    return item;
                });
            })
            .fail(function (error) {
                console.log('Error Retrieving Quality Check Result Options');
            });
    };

    // Returns ProjectNumber From UI
    var fnGetProjectNumber = function () {
        return detailPlannedGoals$.find('#projectSheetId').val();
    };

    // Retrieve the QualityModuleId From UI 
    var fnGetQualityModuleId = function () {
        var qualityModuleId = '';

        var qualityModule1IsActive = detailPlannedGoals$.find('.quality1').hasClass('active');
        var qualityModule2IsActive = detailPlannedGoals$.find('.quality2').hasClass('active');

        if (qualityModule1IsActive) {
            qualityModuleId = $('#quality-module-1-id').val();
            qualityModuleTitle = 'Quality Module1';
        } else if (qualityModule2IsActive) {
            qualityModuleId = $('#quality-module-2-id').val();
            qualityModuleTitle = 'Quality Module2';
        }

        return qualityModuleId;
    };

    var fnGetQuestionsCount = function (entity) {
        return entity.length || 0;
    };

    var fnGetCorrectAnswersCount = function (entity) {
        return entity.filter(x => x.QualityInspectorId && !x.HadIssue).length || 0;
    };

    var fnGetIssuesCount = function (entity) {
        return entity.filter(x => x.HadIssue && !x.IsFixed).length || 0;
    };

    var fnGetResolvedIssuesCount = function (entity) {
        return entity.filter(x => x.HadIssue && x.IsFixed).length || 0;
    };

    var fnUpdateVueProps = function (model) {
        if (!model.data.QuestionTypeId) {
            var projectInfo = {
                projectsheetid: model.data.ProjectSheetId,
                projectnumber: model.data.ProjectNumber
            };

            vm.projectinfo = Object.assign({}, vm.projectinfo, projectInfo);

            var qualityModuleInfo = {
                hasqualitymodulestarted: model.hasQualityModuleStarted || vm.qualitymoduleinfo.hasqualitymodulestarted,
                projectsheetqualitymoduledetailid: '',
                qualitymoduleid: model.data.QualityModuleId,
                qualitymodulename: model.data.QualityModuleName,
                finalapproveddate: model.data.FinalApprovalDoneDateTime,
                finalapprovedby: model.data.FinalApprovalDoneBy
            };

            vm.qualitymoduleinfo = Object.assign({}, vm.qualitymoduleinfo, qualityModuleInfo);

            vm.questions = Object.assign([], vm.questions, model.data.ProjectSheetQualityModuleDetailDTOs);
        } else {
            // Model is for the Record Answer 
            vm.questions = vm.questions.map(function (item) {
                if (item.Id === model.data.Id) {
                    item = Object.assign({}, item, model.data);
                }
                return item;
            });
        }
        

        var summaryInfo = {
            questionsCount: fnGetQuestionsCount(vm.questions),
            correctAnswersCount: fnGetCorrectAnswersCount(vm.questions),
            issuesCount: fnGetIssuesCount(vm.questions),
            resolvedIssuesCount: fnGetResolvedIssuesCount(vm.questions)
        };

        vm.summaryinfo = Object.assign([], vm.summaryinfo, summaryInfo);
    };

    var fnGetQualityModuleQuestions = function () {
        var qualityModuleId = fnGetQualityModuleId();
        var projectNumber = fnGetProjectNumber();

        var url = '/QualityModuleWorkflow/GetProjectSheetQualityModuleQuestions?projectNumber=' + projectNumber + '&qualityModuleId=' + qualityModuleId;
        getRequest(url)
            .then(function (res) {
                if (res.success) {
                    fnUpdateVueProps(res);
                }
            })
            .fail(function (err) {
                console.log(err);
            });
    };

    // Set user info in the Vue instance
    var onLogin = function (e, res) {
        if (res.success) {
            vm.isuserloggedin = true;
            var userInfo = {
                name: res.name,
                userId: res.userId,
                username: res.username,
                modules: res.modules
            };
            vm.user = Object.assign({}, vm.user, userInfo);
        }
    };

    // Reset the user info in Vue instance
    var onLogOut = function (e) {
        vm.isuserloggedin = false;
        vm.user = Object.assign({}, vm.user, {
            name: '',
            userId: '',
            username: '',
            modules: ''
        });
    };

    var initEvent = function () {
        // Listen for QA User Login
        $(window).on('app.engineerProjectSheet.loggedIn', onLogin);

        // Listen for QA User Logout
        $(window).on('app.engineerProjectSheet.onLogOut', onLogOut);
    };

    var initUI = function () {
        var qualityModuleId = fnGetQualityModuleId();
        
        createVueComponents();
        createVueInstance();
        fnGetQualityModuleQuestions();
        fnGetQualityCheckResultOptions();

        // Popup Keyboard Test
        //qualityModuleApp$.find('#keyboard').keyboard();
    };

    // Vue Part Starts
    var createVueComponents = function () {
        // Not Used Now
        Vue.component('quality-module-container', {
            props: ['isuserloggedin', 'user'],
            template: `
                <div class="row table-group quality-module table-group" id="quality-module">
                    <div class="col-xs-12 col-sm-12">
                        <div class="grid-left fixed-height flex-grid">
                        </div>
                    </div>
                </div>
            `
        });

        Vue.component('quality-module-summary', {
            props: ['summaryinfo', 'questionsCount', 'correctAnswersCount', 'issuesCount', 'resolvedIssuesCount'],
            template: `
                <div class="grid-well quality-summary">
                    <div class="quality-success">
                        <label>Total Questions</label>
                        <div class="badge" v-cloak>{{ summaryinfo.questionsCount }}</div>
                    </div>
                    <div class="quality-success">
                        <label>Answered</label>
                        <div class="badge" v-cloak>{{ summaryinfo.correctAnswersCount }}</div>
                    </div>
                    <div class="quality-primary">
                        <label>Issues Found</label>
                        <div class="badge" v-cloak>{{ summaryinfo.issuesCount }}</div>
                    </div>
                    <div class="quality-primary">
                        <label>Issues Resolved</label>
                        <div class="badge" v-cloak>{{ summaryinfo.resolvedIssuesCount }}</div>
                    </div>
                </div>
            `

        });

        // Not Used Now
        Vue.component('summary-item', {
            template: `
        `,

        });

        Vue.component('quality-module-question', {
            props: ['question', "index", "maxindex", 'isuserloggedin', 'qualitycheckresultoptions'],
            template: `
                <div class="grid-body">
                    <label>{{question.Question}}</label>

                    <quality-module-question-type 
                        :isuserloggedin="isuserloggedin"
                        :questiontype="question.QuestionType" 
                        :enteredvalue="enteredvalue"
                        :qualitycheckresultid="qualitycheckresultid"
                        :qualitycheckresultoptions="qualitycheckresultoptions"
                        v-on:onInputChange="onInputChange"
                        v-on:onPassFailChange="onPassFailChange">
                    </quality-module-question-type>

                    <textarea class="form-control" placeholder="Type Comment Here" 
                        :disabled="!isuserloggedin" 
                        v-model="comment">
                    </textarea>

                    <div class="form-btn-wrap" >
                        <button class="btn btn-grey btn-prev"
                            :disabled="index === 0"
                            v-on:click="previousQuestion">
                            <img src="/Content/img/dashboard-icons/ico-left-arrow.png"  />
                        </button>

                        <button type="submit" class="btn btn-blue" 
                            :disabled="!isuserloggedin" 
                            v-on:click.prevent="submit" >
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
                    projectsheetqualitymoduledetailid: this.question.Id,
                    qualitycheckresultid: this.question.QualityCheckResultId,
                    enteredvalue: this.question.EnteredValue,
                    comment: this.question.Comment,
                    picklistids: this.question.PicklistIds
                };
            },
            methods: {
                onInputChange: function (param) {
                    this.enteredvalue = param;
                },
                onPassFailChange: function (qualitycheckresultid) {
                    this.qualitycheckresultid = qualitycheckresultid;
                },
                submit: function (event) {
                    console.log('Submit');
                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        QualityCheckResultId: this.qualitycheckresultid,
                        PicklistIds: this.picklistids,
                        EnteredValue: this.enteredvalue,
                        Comment: this.comment
                    };
                    this.$emit('onsave', entity);
                },
                nextQuestion: function (event) {
                    this.index = this.index + 1;
                    if (this.index >= this.maxindex) {
                        this.index = this.maxindex - 1;
                    }
                    this.$emit('onchangequestion', this.index + 1);
                },
                previousQuestion: function (event) {
                    this.$emit('onchangequestion', this.index);
                }
            }
        });

        Vue.component('quality-module-question-type', {
            props: ['questiontype', "enteredvalue", "isuserloggedin", "qualitycheckresultoptions", "qualitycheckresultid"],
            template: `
                <div>
                    <div v-if="questiontype == 'Input Value with Range'" :key="questiontype">
                        <input type="text" class="form-control" id="keyboard" 
                            v-model="enteredvalue" :disabled="!isuserloggedin" 
                            v-on:change="onInputChange" />
                    </div>

                    <div v-if="questiontype == 'Pass / Fail'" :key="questiontype" v-cloak>
                        <pass-fail-question-type 
                            :isuserloggedin="isuserloggedin"
                            :qualitycheckresultoptions="qualitycheckresultoptions"
                            :qualitycheckresultid="qualitycheckresultid"
                            v-on:onPassFailChange="onPassFailChange">
                        </pass-fail-question-type>
                    </div>

                    <div v-if="questiontype == 'Pass / Fail with Input Box'" :key="questiontype">
                        <pass-fail-question-type 
                            :isuserloggedin="isuserloggedin"
                            :qualitycheckresultoptions="qualitycheckresultoptions"
                            :qualitycheckresultid="qualitycheckresultid"
                            v-on:onPassFailChange="onPassFailChange">
                        </pass-fail-question-type>
                        <input type="number" class="form-control" 
                            :disabled="!isuserloggedin" 
                            v-model="enteredvalue" 
                            v-on:change="onInputChange" />
                    </div>

                    <div v-if="questiontype == 'Pass / Fail - Pick Multiple'" :key="questiontype">
                        <pass-fail-question-type 
                            :isuserloggedin="isuserloggedin"
                            :qualitycheckresultoptions="qualitycheckresultoptions"
                            :qualitycheckresultid="qualitycheckresultid"
                            v-on:onPassFailChange="onPassFailChange">
                        </pass-fail-question-type>
                        <!-- Need to show multi select dropdown -->
                    </div>
                </div>
            `,
            methods: {
                onInputChange: function (event) {
                    this.$emit('onInputChange', event.target.value);
                },
                onPassFailChange: function (qualitycheckresultid) {
                    this.$emit('onPassFailChange', qualitycheckresultid);
                }
            }
        });

        Vue.component('pass-fail-question-type', {
            props: ['qualitycheckresultoptions', 'qualitycheckresultid', 'isuserloggedin'],
            template: `
                <div>
                    <div v-for="item in qualitycheckresultoptions" :key="item.Id">
                        <button class="btn" v-on:click="onPassFailChange" 
                            :value="item.Id"
                            :disabled="!isuserloggedin">
                            {{ item.Name }}
                        </button>
                    </div>
                </div>
            `,
            methods: {
                onPassFailChange: function (event) {
                    this.qualitycheckresultid = event.currentTarget.value;
                    this.$emit('onPassFailChange', this.qualitycheckresultid);
                }
            }
        });
    };

    var createVueInstance = function () {
        vm = new Vue({
            el: '#quality-module-app',
            data: {
                isuserloggedin: false,
                user: {
                    name: '',
                    username: '',
                    userId: '',
                    modules: []
                },
                projectinfo: {
                    projectsheetid: '',
                    projectnumber: ''
                },
                qualitymoduleinfo: {
                    hasqualitymodulestarted: false,
                    projectsheetqualitymoduledetailid: '',
                    qualitymoduleid: '',
                    qualitymodulename: qualityModuleTitle,
                    finalapproveddate: '',
                    finalapprovedby: ''
                },
                qualitycheckresultoptions: [],
                questions: [],
                summaryinfo: {
                    questionsCount: 0,
                    correctAnswersCount: 0,
                    issuesCount: 0,
                    resolvedIssuesCount: 0
                },
                currentquestionindex: 1
            },
            computed: {
                questionsCount: function () {
                    return 1;
                },
                correctAnswersCount: function () {
                    return 2;
                },
                issuesCount: function () {
                    return 3;
                },
                resolvedIssuesCount: function () {
                    return 4;
                }
            },
            methods: {
                startqualityinspection: function (event) {
                    var qualityModuleId = fnGetQualityModuleId();
                    var projectNumber = fnGetProjectNumber();

                    var url = '/QualityModuleWorkflow/StartProjectSheetQualityProcess';
                    var entity = {
                        ProjectNumber: projectNumber,
                        QualityModuleId: qualityModuleId
                    };
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                fnUpdateVueProps(res);
                            } else {
                                console.log(res.message);
                            }
                        })
                        .fail(function (err) {
                            console.log(err);
                        });
                },
                onQuestionTypeChange: function (event) {
                    this.currentquestionindex = +event.target.value;
                },
                changequestion: function (index) {
                    this.currentquestionindex = index;
                },
                save: function (entity) {
                    var url = '/QualityModuleWorkflow/RecordAnswer';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            fnUpdateVueProps(res);
                        })
                        .fail(function (err) {
                            console.log('Error has occurred');
                        });
                }
            }
        });
    };

    var onDocumentReady = function () {
        initEvent();
        initUI();
    };

    return {
        onDocumentReady: onDocumentReady
    };
}(jQuery));

jQuery(app.qualityModule.onDocumentReady);
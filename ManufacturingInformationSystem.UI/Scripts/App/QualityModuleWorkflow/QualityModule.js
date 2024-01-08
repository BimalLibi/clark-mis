window.app.qualityModule = (function ($) {
    var vm; // Variable to store Vue Instance
    var validImageExtensions = ['jpg', 'jpeg', 'png'];

    var questionType = {
        inputValueWithRange: 'Input Value with Range',
        passFail: 'Pass / Fail',
        passFailWithInput: 'Pass / Fail with Input Box',
        passFailPickMultiple: 'Pass / Fail - Pick Multiple'
    };

    var qualityModuleApp$ = $('#quality-module-app');

    // Stores the Response Object from API
    var model = {};
    // Determine the current Quality Menu in Detail
    var qualityMenu$ = '';
    var qualityModuleTitle = '';

    var detailPlannedGoals$ = $('#detail-planned-goals');

    toastr.options = {
        "closeButton": true,
        "debug": false,
        "newestOnTop": true,
        "progressBar": false,
        //'positionClass': 'toast-top-full-width',
        //"positionClass": "toast-bottom-right",
        "positionClass": "toast-bottom-full-width",
        "preventDuplicates": true,
        "onclick": null,
        "showDuration": "300",
        "hideDuration": "1000",
        "timeOut": "1000",
        "extendedTimeOut": "1000",
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut"
    };

    var showToast = function (message, type) {
        if (type === 'error') {
            showAlertToast(message);
        } else if (type === 'success') {
            showSuccessToast(message);
        } else if (type === 'warn') {
            showWarnToast(message);
        }
    };
    var showAlertToast = function (message) {
        toastr.error(message);
    };

    var showWarnToast = function (message) {
        toastr.warning(message);
    };

    var showSuccessToast = function (message) {
        toastr.success(message);
    };

    var swalAlert = function (message) {
        swal({
            type: 'error',
            text: message,
            timer: 3000,
            showConfirmButton: false
        });
    };

    // Set Headers for AJAX Request
    var setHeaders = function () {
        //var loggedinuser = app.engineerProjectSheet.();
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
                var message = 'Error Retrieving Quality Check Result Options';
                swalAlert(message);
            });
    };

    var fnGetPicklistOptions = function () {
        var url = '/QualityModuleWorkflow/GetAllPickList';
        getRequest(url)
            .then(function (response) {
                vm.picklistoptions = response.data.map(function (item) {
                    return item;
                });
            })
            .fail(function (error) {
                var message = 'Error Retrieving Picklist';
                swalAlert(message);
            });
    };

    var fnGetAdjustmentRootCauseOptions = function () {
        var url = '/AdjustmentRootCause/GetAdjustmentRootCauses';
        getRequest(url)
            .then(function (response) {
                vm.adjustmentrootcauses = response.data.map(function (item) {
                    return item;
                });
            })
            .fail(function (error) {
                var message = 'Error Retrieving Adjustment Root Causes Options';
                swalAlert(message);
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
            qualityMenu$ = detailPlannedGoals$.find('.quality1');
            qualityModuleTitle = 'QA Offline';
        } else if (qualityModule2IsActive) {
            qualityModuleId = $('#quality-module-2-id').val();
            qualityMenu$ = detailPlannedGoals$.find('.quality2');
            qualityModuleTitle = 'QA Final';
        }

        return qualityModuleId;
    };

    var fnGetQualityInspectionStatus = function () {
        var url = '/QualityModuleWorkflow/GetQualityStatus?projectNumber=' + fnGetProjectNumber() + '&qualityModuleId=' + fnGetQualityModuleId();
        getRequest(url)
            .then(function (res) {
                $(window).trigger('app.qualityModule.getQualityInspectionStatus', { status: res.data.Status, selector$: qualityMenu$ });
            })
            .fail(function (err) {
                console.log('Error Retrieving Quality Status');
            });
    };

    var fnGetReturnToAdjustStatus = function () {
        var url = '/QualityModuleWorkflow/GetReturnToAdjustStatus?projectNumber=' + fnGetProjectNumber() + '&qualityModuleId=' + fnGetQualityModuleId();
        getRequest(url)
            .then(function (res) {
                vm.returnToAdjustStatus = Object.assign({}, vm.returnToAdjustStatus, res.data);
            })
            .fail(function (err) {
                console.log('Error Retrieving Return To Adjust Status');
            });
    };



    var fnUpdateVueProps = function (model) {
       

        if (!model.data.QuestionTypeId) {
            // When model.data is an array of questions
            var projectInfo = {
                projectsheetid: model.data.ProjectSheetId,
                projectnumber: model.data.ProjectNumber
            };

            vm.projectinfo = Object.assign({}, vm.projectinfo, projectInfo);

            vm.questions = model.data.ProjectSheetQualityModuleDetailDTOs.map(function (item) {
              
                return item;
            }).sort(function (a, b) {
                return a.SequenceNumber - b.SequenceNumber;
            });

            var qualityModuleInfo = {
                hasqualitymodulestarted: model.hasQualityModuleStarted || vm.qualitymoduleinfo.hasqualitymodulestarted,
                projectsheetqualitymoduleid: model.data.Id,
                //projectsheetqualitymoduledetailid: vm.questions[vm.currentquestionindex - 1].Id,
                projectsheetqualitymoduledetailid: '',
                qualitymoduleid: model.data.QualityModuleId,
                qualitymodulename: model.data.QualityModuleName,
                finalapproveddate: model.data.FinalApprovalDoneDateTime,
                finalapprovedby: model.data.FinalApprovalDoneBy
            };

            vm.qualitymoduleinfo = Object.assign({}, vm.qualitymoduleinfo, qualityModuleInfo);
           
            //vm.questions = vm.questions.length + 1;
        } else {
            //Model is for the Record Answer 
            vm.questions = vm.questions.map(function (item) {
                if (item.Id === model.data.Id) {
                    item = Object.assign({}, item, model.data);
                }
                return item;
            });
        }

        fnGetQualityInspectionStatus();
        fnGetQualityModuleQuestions_SearchSection();
        fnGetReturnToAdjustStatus();

        vm.navigatetoapprovecase = false;
    };

  
    //var renderSearchQuestions = function (list) {
    //    let htmlList = '';

    //    for (var i = 0; i < list.length; i++) {
    //        htmlList += `<option value="${list[i].Question}" />`;
    //    }
    //    $('#searchQuestionsDataList').html(htmlList);
    //}


    var fnGetQualityModuleQuestions = function () {
        var qualityModuleId = fnGetQualityModuleId();
        var projectNumber = fnGetProjectNumber();

        var url = '/QualityModuleWorkflow/GetProjectSheetQualityModuleQuestions?projectNumber=' + projectNumber + '&qualityModuleId=' + qualityModuleId;
        getRequest(url)
            .then(function (res) {
                console.log("VM.Question", res)
                if (res.success) {
                    fnUpdateVueProps(res);
                }
            })
            .fail(function (err) {
                var message = 'Error Retrieving Quality Module Questions';
                swalAlert(message);
            });
    };

    var fnGetQualityModuleQuestions_SearchSection = function () {
        var qualityModuleId = fnGetQualityModuleId();
        var projectNumber = fnGetProjectNumber();

        var url = '/QualityModuleWorkflow/GetProjectQualityModuleQuestionsForSearch?projectNumber=' + projectNumber + '&qualityModuleId=' + qualityModuleId;
        getRequest(url)
            .then(function (res) {
                if (res.success) {
                    // fnUpdateVueProps(res);                 

                    vm.searchQuestionArr = res.data.ProjectSheetQualityModuleDetailDTOs.map(function (item) {
                        return item;
                    }).sort(function (a, b) {
                        return a.SequenceNumber - b.SequenceNumber;
                    });

                    vm.searchQuestionDisplayArr = res.data.ProjectSheetQualityModuleDetailDTOs.map(function (item) {
                        return item;
                    }).sort(function (a, b) {
                        return a.SequenceNumber - b.SequenceNumber;
                    });

                }
            })
            .fail(function (err) {
                var message = 'Error Retrieving Quality Module Questions For Search';
                swalAlert(message);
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
            console.log("onLogin", onLogin);
            console.log("UserInfo", userInfo);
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

    var fnSlimScroll = function () {
        var touchScrollStep = 1;

        var windowHeight = $(window).height();

        var currentQuestionScroll$ = $('#quality-module-app').find('.current-question-scroll');

        var currentQuestionScrollOffsetTop = currentQuestionScroll$.offset().top;
        var currentQuestionHeight = windowHeight - currentQuestionScrollOffsetTop;

        currentQuestionScroll$.slimScroll({
            size: '14px',
            width: '100%',
            height: currentQuestionHeight + 'px',
            alwaysVisible: true,
            railVisible: false,
            touchScrollStep: touchScrollStep
        });

        var tabContent$ = $('#quality-module-app').find('.tab-content');

        tabContent$.slimScroll({
            size: '14px',
            width: '100%',
            height: currentQuestionHeight + 25 + 'px',
            alwaysVisible: true,
            railVisible: false,
            touchScrollStep: touchScrollStep
        });
    };

    var initUI = function () {
        var qualityModuleId = fnGetQualityModuleId();

        createVueComponents();
        createVueInstance();
        fnGetQualityModuleQuestions();
        fnGetQualityCheckResultOptions();
        fnGetPicklistOptions();
        fnGetAdjustmentRootCauseOptions();

        fnGetQualityModuleQuestions_SearchSection();
        fnGetReturnToAdjustStatus();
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
            props: ['questionscount', 'correctanswerscount', 'issuescount', 'resolvedissuescount'],
            template: `
                <div class="grid-well quality-summary">
                    <div class="quality-success">
                        <label>Total Questions</label>
                        <div class="badge" v-cloak>{{ questionscount }}</div>
                    </div>
                    <div class="quality-success">
                        <label>Answered</label>
                        <div class="badge" v-cloak>{{ correctanswerscount }}</div>
                    </div>
                    <div class="quality-primary">
                        <label>Issues Found</label>
                        <div class="badge" v-cloak>{{ issuescount }}</div>
                    </div>
                    <div class="quality-primary">
                        <label>Issues Resolved</label>
                        <div class="badge" v-cloak>{{ resolvedissuescount }}</div>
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
            props: [
                'isuserloggedin', 'isuserqaadmin', 'isuservalidqualityinspector', 'question', "index", "maxindex",
                'projectnumber', 'qualitymodulename', 'areallanswersvalid', 'isqualityinspectionapproved',
                'qualitycheckresultoptions', 'picklistoptions', 'hasanyissue'
            ],
            template: `
                <div class="grid-body quality-module-question-section">
                    <div class="form-btn-wrap prev-next-btn-wrap">
                        <button class="btn btn-grey btn-prev"
                                :class="{'quality-approved-prev-btn': isqualityapprovedprevbtnclassspresent }"
                                :disabled="index === 0"
                                v-on:click="previousQuestion">
                            <img src="/Content/img/dashboard-icons/ico-left-arrow.png" />
                        </button>
                        <button type="submit" class="btn btn-blue"
                                v-if="issubmitbuttonvisible"
                                :disabled="areinputsandbuttondisabled"
                                v-on:click.prevent="submit">
                            Submit
                        </button>

                        <button type="submit" class="btn btn-red"
                                v-if="isresetbuttonvisible"
                                :disabled="isresetbuttondisabled"
                                v-on:click.prevent="resetquestion">
                            Reset
                        </button>

                        <button v-if="question.QuestionFiles.length>0" v-on:click="showQuestionFilesBox(question.QuestionFiles)"
                                type="button" class="btnKeyboardCancel pull-left">
                            <i class="fa fa-file"></i> Files
                        </button>

                        <button class="btn btn-grey"
                                :disabled="isnextbuttondisabled"
                                v-on:click="nextQuestion">
                            <img src="/Content/img/dashboard-icons/ico-left-arrow.png" />
                        </button>
                    </div>
                    <div v-if="index < maxindex">
                        <label>{{question.Question}}</label>
                        <label class="questionInspectionProcessView">{{question.InspectionProcess}}</label>
                        </br>

                        <quality-module-question-type :areinputsandbuttondisabled="areinputsandbuttondisabled"
                                                      :isanswered="isanswered"
                                                      :question="question"
                                                      :qualitycheckresultoptions="qualitycheckresultoptions"
                                                      :picklistoptions="picklistoptions"
                                                      v-on:onInputChange="onInputChange"
                                                      v-on:onPassFailChange="onPassFailChange"
                                                      v-on:onPicklistSelect="onPicklistSelect">
                        </quality-module-question-type>

                        <textarea class="form-control" placeholder="Comment"
                                readonly
                                id="quality-module-comment"
                                  :disabled="areinputsandbuttondisabled"
                                  :isrequired="iscommentrequired"
                                  v-model="comment"
                                  v-on:focus="onFocus">
                        </textarea>


                    </div>

                    <div v-if="areallanswersvalid && !isqualityinspectionapproved && index === maxindex">
                        <div class="message-wrap">
                            <p>
                                <strong>All the questions have been answered and issues have been resolved for Project Number {{ projectnumber }}.</strong>
                            </p>
                            <p>Please click Approve button below to proceed with <span v-if="qualitymodulename === 'Final Quality'">final</span> approval of {{ qualitymodulename }}.</p>
                              <!-- <p v-if="qualitymodulename ==='QA Final'">
                                <strong>Approve and Complete must be done within the same day/shift. Do NOT split across shifts.</strong>
                            </p> -->
<!--                            
<p :class="['final-approval-warning']">NOTE: Questions Cannot be reset after Final Approval</p>
-->
                        </div>
                        <div v-if ="qualitymodulename ==='QA Final'">
                        <div style="margin-top: 30px;background-color: rgb(244, 195, 198);padding: 20px;line-height: 24px;">
                             <p  style="font-weight: bold;">
                                 <strong>Approve and Complete must be done within the same day/shift. Do NOT split across shifts.</strong>
                            </p>
                        </div>
                    </div>
                        
                    </div>

                    <div v-if="areallanswersvalid && isqualityinspectionapproved && index === maxindex">
                        <div class="message-wrap">
                            <p>
                                <strong>Quality Inspection of {{ qualitymodulename }} for Project Number {{ projectnumber }} has been approved.</strong>
                            </p>
                            <!-- <p v-if="qualitymodulename ==='QA Final'">
                                <strong>Approve and Complete must be done within the same day/shift. Do NOT split across shifts.</strong>
                            </p> -->
                        </div>
                    </div>
                    <div v-if="areallanswersvalid && isqualityinspectionapproved && index === maxindex" >
                       <div v-if = "qualitymodulename ==='QA Final'">
                       <div style="margin-top: 30px;background-color: rgb(244, 195, 198);padding: 20px;line-height: 24px;">
                            <p style="font-weight: bold;">
                                <strong>Approve and Complete must be done within the same day/shift. Do NOT split across shifts.</strong>
                            </p>
                        </div>
                        </div>
                    </div>

                    <div class="form-btn-wrap">
<!--
                        <button class="btn btn-grey btn-prev"
                                :class="{'quality-approved-prev-btn': isqualityapprovedprevbtnclassspresent }"
                                :disabled="index === 0"
                                v-on:click="previousQuestion">
                            <img src="/Content/img/dashboard-icons/ico-left-arrow.png" />
                        </button>
-->                       
                        <button type="submit" class="btn btn-blue"
                                v-if="isapprovebuttonvisible"
                                :disabled="isapprovebuttondisabled"
                                v-on:click.prevent="approve">
                            {{ getApproveButtonText }}
                        </button>

                        <button type="submit" class="btn btn-red"
                                v-if="isunapprovebuttonvisible"
                                :disabled="isunapprovebuttondisabled"
                                v-on:click.prevent="unapprove">
                            Undo Approve
                        </button>
                         <button type="submit" class="btn btn-blue"
                                v-if="iscompletebuttonvisible"
                                v-on:click.prevent="complete">
                            Complete
                        </button>
<!--
                        <button class="btn btn-grey"
                                :disabled="isnextbuttondisabled"
                                v-on:click="nextQuestion">
                            <img src="/Content/img/dashboard-icons/ico-left-arrow.png" />                            
                        </button>
-->
                    </div>
                </div>
            `,
            data: function () {
                // var recheckStationId =  this.getRecheckStationId(projectSheetId);
                var ProjectSheetQualityModuleId = this.question.ProjectSheetQualityModuleId;
                var projectSheetId = vm.projectinfo.projectsheetid;
                console.log("projectSheetId====>", projectSheetId);
                var userId = vm.user.userId;
                console.log("userId====>", userId);
                return {
                    projectsheetqualitymoduledetailid: this.question.Id,
                    qualitycheckresultid: this.question.QualityCheckResultId,
                    enteredvalue: this.question.EnteredValue,
                    comment: this.question.Comment,
                    picklistids: this.getselectedpicklists(),
                    iscommentrequired: false,
                    ispicklistrequired: false,
                    UserId: userId,
                    ProjectSheetId: projectSheetId,
                    projectSheetQualityModuleId: ProjectSheetQualityModuleId,
                    //stationId: recheckStationId,
                };
            },
            watch: {
                question: function (newValue, oldValue) {
                    this.comment = newValue.Comment;
                }
            },
            computed: {
                isanswered: function () {
                    return this.question.QualityInspectorId !== null;
                },
                hadissue: function () {
                    return this.question.HadIssue;
                },
                localmaxindex: function () {
                    if (!this.areallanswersvalid) {
                        return this.maxindex;
                    } else {
                        return this.maxindex + 1;
                    }
                },
                isnextbuttondisabled: function () {
                    if (!this.areallanswersvalid) {
                        return this.index + 1 === this.maxindex;
                    } else {
                        return this.index + 1 === this.maxindex + 1;

                    }
                    //if (this.areallanswersvalid && !this.isqualityinspectionapproved) {
                    //    return this.index + 1 === this.maxindex + 1;
                    //}
                    //if (this.areallanswersvalid && this.isqualityinspectionapproved) {
                    //    return this.index + 1 === this.maxindex + 2;
                    //}
                },
                issubmitbuttonvisible: function () {
                    if (this.isanswered) {
                        return this.index < this.maxindex && !this.isuserqaadmin && !this.isqualityinspectionapproved;
                    } else {
                        return this.index < this.maxindex;
                    }
                },
                isresetbuttonvisible: function () {
                    return this.index < this.maxindex && this.isuserqaadmin && this.isanswered && !this.isqualityinspectionapproved;
                },
                isapprovebuttonvisible: function () {
                 
                    if (this.index == this.maxindex) {
                        return this.index >= this.maxindex && !this.isqualityinspectionapproved;
                    }
                   // return this.index >= this.maxindex && !this.isqualityinspectionapproved;
                },
                iscompletebuttonvisible: function () {
                    if (this.qualitymodulename == 'QA Final') {
                        if (this.index == this.maxindex) {
                            return this.index >= this.maxindex && this.isqualityinspectionapproved;
                        }
                      
                       
                        
                    }
                },
                iscompletebuttondisable: function () {
                    if (this.qualitymodulename == 'QA Final' && !this.isqualityinspectionapproved) {
                        return this.index >= this.maxindex && this.isqualityinspectionapproved;
                    }
                },
                areinputsandbuttondisabled: function () {
                    return !this.isuserloggedin || !this.isuservalidqualityinspector || this.isanswered;
                },
                isresetbuttondisabled: function () {
                    return !this.isuserloggedin || !this.isuserqaadmin || !this.isanswered || this.isqualityinspectionapproved;
                },
                isapprovebuttondisabled: function () {
                    return !this.isuserloggedin || !this.isuservalidqualityinspector || this.isqualityinspectionapproved;
                },
                getApproveButtonText: function () {
                    return (this.index === this.maxindex && !this.isqualityinspectionapproved) ? 'Approve' : 'Approved';
                },
                isunapprovebuttonvisible: function () {
                    if (this.index == this.maxindex) {
                        return this.index >= this.maxindex && this.isqualityinspectionapproved;
                    }
                   // return this.index >= this.maxindex && this.isqualityinspectionapproved;
                },
                isunapprovebuttondisabled: function () {
                    return !this.isuserloggedin || !this.isuserqaadmin || !this.isqualityinspectionapproved;
                },
                passedqualitycheckresultid: function () {
                    return this.qualitycheckresultoptions.filter(function (item) {
                        return item.Name === 'Passed';
                    })[0].Id;
                },
                isqualityapprovedprevbtnclassspresent: function () {
                    return this.index < this.maxindex && this.isqualityinspectionapproved;
                },

            },
            methods: {
                getselectedpicklists: function () {
                    if (this.question.ProjectSheetQualityModuleQuestionPickListDTOs.length) {
                        return this.question.ProjectSheetQualityModuleQuestionPickListDTOs.map(function (item) {
                            return item.PickListId;
                        });
                    } else {
                        return [];
                    }
                },
                onFocus: function (event) {

                    var this$ = this;
                    $(event.target).keyboard({
                        beforeClose: function (e, keyboard, el) {
                            this$.comment = e.target.value;
                            $(event.target).css("font-size", "");
                            //event.target.readOnly = true;
                        },
                    });

                    $(event.target).getkeyboard().reveal();
                    keyboardScreeLayout_Comment(event.target);
                    //setTimeout(function () {
                    //    event.target.readOnly = false;
                    //}, 1000)

                },
                onInputChange: function (inputValue) {
                    this.enteredvalue = inputValue;
                },
                onPassFailChange: function (qualitycheckresultid) {
                    this.qualitycheckresultid = qualitycheckresultid;
                },
                onPicklistSelect: function (ids) {
                    this.picklistids = ids.map(function (item) {
                        return item;
                    });
                },
                validateAnswer: function () {
                    this.iscommentrequired = false;
                    this.ispicklistrequired = false;
                    switch (this.question.QuestionType) {
                        case questionType.inputValueWithRange:
                            //if (this.enteredvalue > this.question.LowerLimit && this.enteredvalue < this.question.UpperLimit) {
                            //    this.iscommentrequired = false;
                            //    isvalid = true;
                            //} else {
                            //    this.iscommentrequired = true;
                            //}
                            break;
                        case questionType.passFail:
                            if (this.qualitycheckresultid === this.passedqualitycheckresultid) {
                                this.iscommentrequired = false;
                                isvalid = true;
                            } else {
                                this.iscommentrequired = true;
                            }
                            break;
                        case questionType.passFailWithInput:
                            if (this.qualitycheckresultid === this.passedqualitycheckresultid) {
                                this.iscommentrequired = false;
                                isvalid = true;
                            } else {
                                this.iscommentrequired = true;
                            }
                            break;

                        case questionType.passFailPickMultiple:
                            if (this.qualitycheckresultid === this.passedqualitycheckresultid) {
                                this.iscommentrequired = false;
                                this.ispicklistrequired = false;
                                isvalid = true;
                            } else {
                                //this.iscommentrequired = true;
                                this.ispicklistrequired = true;
                            }
                            break;

                    }
                },
                submit: function (event) {
                    var ProjectSheetId = vm.projectinfo.projectsheetid;
                    var userId = vm.user.userId;
                    var ProjectSheetQualityModuleId = this.question.ProjectSheetQualityModuleId;
                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        QualityCheckResultId: this.qualitycheckresultid,
                        PicklistIds: this.picklistids,
                        EnteredValue: this.enteredvalue,
                        Comment: this.comment,
                        ProjectSheetId: ProjectSheetId,
                        UserId: userId,
                        ProjectSheetQualityModuleId: ProjectSheetQualityModuleId
                    };


                    if (this.question.QuestionType.toLowerCase().includes('Pass / Fail'.toLowerCase())) {
                        if (!this.qualitycheckresultid) {
                            swalAlert('Select at least one of the results, Pass or Fail.');
                            return;
                        }
                    }

                    this.validateAnswer();

                    if (this.iscommentrequired && !entity.Comment) {
                        swalAlert('Comment is required');
                    } else if (this.ispicklistrequired && !entity.PicklistIds.length) {
                        swalAlert('Select at least one Picklist');
                    } else {
                        this.$emit('onsave', entity);
                    }
                },
                //getRecheckStationId(projectSheetId) {
                //    var stationUrl = '/TriggerScan/GetRecheckStationId?ProjectSheetId=' + projectSheetId;
                //    var entity = {
                //        projectSheetId: projectSheetId,
                //    };
                //    return new Promise((resolve, reject) => {
                //        getRequest(stationUrl)
                //            .then(function (res) {

                //                console.log("stationId", res);
                //                resolve(res);
                //                //if (res.success) {

                //                //} else {
                //                //    this.isverified = false;
                //                //    swalAlert(res.message);
                //                //    fnUpdateVueProps(res);
                //                //}
                //            })
                //            .fail(function (err) {
                //                var message = 'stationId not Found';
                //                reject(message);
                //                this.isverified = false;
                //                swalAlert(message);
                //            });
                //    });

                //},

                async approve(event) {

                    var projectSheetId = vm.projectinfo.projectsheetid;
                    //var recheckStationId = this.getRecheckStationId(projectSheetId);
                    // console.log("Recheck station on approve", recheckStationId);

                    var entity = {
                        ProjectSheetQualityModuleId: this.question.ProjectSheetQualityModuleId,
                        //StationId: recheckStationId,
                        ProjectSheetId: projectSheetId,
                        UserId: vm.user.userId

                    };
                    console.log("Hasanyissue", this.hasanyissue)
                    if (!this.hasanyissue) {
                        this.$emit('onapprove', entity);
                    }

                },
                unapprove: function (event) {
                    //var entity = {
                    //    ProjectSheetQualityModuleId: this.question.ProjectSheetQualityModuleId
                    //};
                    //this.$emit('onunapprove', entity);

                    this.$emit('onunapprove');
                },
                complete: function (event) {
                    var projectSheetId = vm.projectinfo.projectsheetid;
                  
                    var entity = {
                        ProjectSheetQualityModuleId: this.question.ProjectSheetQualityModuleId,
                        //StationId: recheckStationId,
                        ProjectSheetId: projectSheetId,
                        UserId: vm.user.userId

                    };
                    this.$emit('oncomplete',entity);
                },
                resetquestion: function (event) {
                    this.$emit('onresetclick', this.question.Id);
                },
                nextQuestion: function (event) {
                    vm.navigatetoapprovecase = false;
                    this.index = this.index + 1;
                    if (this.index >= this.localmaxindex) {
                        this.index = this.localmaxindex - 1;
                    }
                    if (this.index < this.maxindex) {
                        this.$emit('onchangequestion', this.index + 1);
                    }
                },
                previousQuestion: function (event) {
                    vm.navigatetoapprovecase = false;
                    this.index = this.index - 1;
                    if (this.index < this.maxindex) {
                        this.$emit('onchangequestion', this.index + 1);
                    }
                },
                showQuestionFilesBox: function (filesArr) {

                    $('#questionFiles-overlay').addClass('open');
                    $('#btnCloseQuestionFile').off('click').on('click', function () {

                        $('div#questionFiles-overlay .content-box').html("");
                        $('#questionFiles-overlay').removeClass('open');

                    });


                    //var pdfHTML = `<div class="row"> <label>PDF</label><div class="row"><span>No PDF Found.</span></div></div>`;
                    //var videoHTML = `<div class="row"> <label>Video</label><div class="row"><span>No Video Found.</span></div></div>`;

                    var pdfHTML = `<div class="row"> </div>`;
                    var videoHTML = `<div class="row"></div>`;

                    var isBothFileExists = filesArr.length > 1;

                    if (Array.isArray(filesArr)) {
                        for (var i = 0; i < filesArr.length; i++) {
                            // render pdf accordingly 
                            if (filesArr[i].FileSelectionName == 'pdf') {
                                pdfHTML = '';

                                pdfHTML += '<div class="row"> <label style="margin-bottom:15px;display:block;" >PDF</label><div class="row">';
                                // pdfHTML += '<label>FileName: </label> <a href="#" onclick="alert(\'hi\');" >';
                                pdfHTML += '<label>File Name: </label> <a id="questionFileNameLink" href="#" data-url="' + filesArr[i].FileURL + '" class="viewQuestionPDFFile" >';
                                pdfHTML += '<i class="fa fa-file-pdf-o" aria-hidden="true">     </i>' + filesArr[i].DisplayFileName + '</a>';
                                pdfHTML += '</div></div>';
                            }


                            if (filesArr[i].FileSelectionName == 'video') {
                                videoHTML = '';
                                videoHTML += '<div class="row"> <label style="margin-bottom:15px;display:block;">Video</label> <div class="row">';
                                videoHTML += '<video id="questionVideo" controls="">';
                                videoHTML += '<source src="' + filesArr[i].FileURL + '" type = "video/mp4" > '
                                    + '<source src="' + filesArr[i].FileURL + '" type="video/ogg">Your browser does not support the video tag.</video>';
                                videoHTML += '</div></div>';
                            }
                        }
                    }

                    if (isBothFileExists) {
                        pdfHTML += '<hr/>';
                    }

                    $('div#questionFiles-overlay .content-box').html(pdfHTML + videoHTML);

                    $(".viewQuestionPDFFile").off('click').on('click', function (e) {
                        var fileURL = $(this).attr('data-url');
                        window.open(fileURL, "_blank", 'scrollbars=1,height=600,width:800');
                    })

                },

            },
            beforeUpdate() {
                console.log('Component updated', this.index, this.maxindex, vm.navigatetoapprovecase)
                if (this.index === this.maxindex - 1 && vm.navigatetoapprovecase == true) {
                    this.index = this.maxindex;                    
                }
            }         
        });

        Vue.component('quality-module-question-type', {
            props: ["areinputsandbuttondisabled", "isanswered", "question", "qualitycheckresultoptions", "picklistoptions"],
            template: `
                <div>
                    <div v-if="question.QuestionType === 'Input Value with Range'" :key="question.QuestionType">
                        <input type="text" readonly class="form-control" id="enteredvalue" 
                            :disabled="areinputsandbuttondisabled" 
                            v-model="inputvalue"
                            v-on:focus="onFocus" />

                        <p :class="['quality-input-range']">[ {{ lowerlimit }} - {{ upperlimit }} ]</p>
                    </div>

                    <div v-if="question.QuestionType === 'Pass / Fail'" :key="question.QuestionType" v-cloak>
                        <pass-fail-question-type 
                            class="pass-fail-question"
                            :areinputsandbuttondisabled="areinputsandbuttondisabled"
                            :qualitycheckresultid="qualitycheckresultid"
                            :qualitycheckresultoptions="qualitycheckresultoptions"
                            v-on:onPassFailChange="onPassFailChange">
                        </pass-fail-question-type>
                    </div>

                    <div v-if="question.QuestionType === 'Pass / Fail with Input Box'" :key="question.QuestionType"> 
                        <pass-fail-question-type-with-input 
                            :areinputsandbuttondisabled="areinputsandbuttondisabled"
                            :qualitycheckresultid="qualitycheckresultid"
                            :qualitycheckresultoptions="qualitycheckresultoptions"
                            :question ="question"
                            v-on:onPassFailChange="onPassFailChange"
                            v-on:onInputChange="onInputChange">
                        </pass-fail-question-type-with-input> 
                    </div>

                    <div v-if="question.QuestionType === 'Pass / Fail - Pick Multiple'" :key="question.QuestionType">
                        <pass-fail-pick-multiple 
                            class="pass-fail-pick-multiple"
                            :areinputsandbuttondisabled="areinputsandbuttondisabled"
                            :isanswered="isanswered"
                            :qualitycheckresultid="qualitycheckresultid"
                            :picklisttypeid="question.PickListTypeId"
                            :selectedpicklists="question.ProjectSheetQualityModuleQuestionPickListDTOs"
                            :qualitycheckresultoptions="qualitycheckresultoptions"
                            :picklistoptions="picklistoptions"
                            v-on:onPassFailChange="onPassFailChange"
                            v-on:onPicklistSelect="onPicklistSelect">
                        </pass-fail-pick-multiple>
                    </div>
                    
                </div>
            `,
            data: function () {
                return {
                    inputvalue: this.getInputValue()
                };
            },
            watch: {
                question: function (newValue, oldValue) {
                    if (this.question.HadIssue) {
                        if (!newValue.IsVerified) {
                            this.inputvalue = newValue.FailedValue;
                        } else {
                            this.inputvalue = newValue.InputValue;
                        }
                    } else if (!newValue.HadIssue) {
                        this.inputvalue = newValue.InputValue;
                    } else {
                        this.inputvalue = '';
                    }
                }
            },
            computed: {
                qualitycheckresultid: function () {
                    return this.question.QualityCheckResultId || '';
                },
                lowerlimit: function () {
                    return this.question.LowerLimit;
                },
                upperlimit: function () {
                    return this.question.UpperLimit;
                }
            },
            methods: {
                getInputValue: function () {
                    if (this.question.HadIssue) {
                        if (!this.question.IsVerified) {
                            return this.question.FailedValue;
                        } else {
                            return this.question.InputValue;
                        }
                    } else if (!this.question.HadIssue) {
                        return this.question.InputValue;
                    } else {
                        return '';
                    }
                },
                onPassFailChange: function (qualitycheckresultid) {
                    this.$emit('onPassFailChange', qualitycheckresultid);
                },
                onInputChange: function (inputValue) {
                    this.$emit('onInputChange', inputValue);
                },
                onPicklistSelect: function (picklistids) {
                    this.$emit('onPicklistSelect', picklistids);
                },
                onFocus: function (event) {
                    var this$ = this;
                    var maxInteger = 8,
                        maxFractional = 4,

                        regex = new RegExp(`([+-] ?\\d{ ${maxInteger}}(?: \\.\\d{ 0, ${maxFractional}}) ?)`);
                    $(event.target).keyboard({
                        layout: 'custom',
                        customLayout: {
                            'normal': [
                                '7 8 9 {b}',
                                '4 5 6 {clear}',
                                '1 2 3 {c}',
                                '0 {dec} {empty} {a}'
                            ]
                        },
                        restrictInput: true,
                        change: function (e, keyboard, el) {
                            var change,
                                val = keyboard.$preview.val().replace(/[^\d-.]/g, ''),
                                c = $.keyboard.caret(keyboard.$preview),
                                start = c.start,
                                end = c.end,
                                restrict = val.match(regex);
                            if (restrict) {
                                restrict = restrict.slice(1).join('');
                            } else {
                                restrict = val;
                            }
                            keyboard.$preview.val(restrict);
                            change = restrict.length - val.length;
                            start += change;
                            end += change;
                            $.keyboard.caret(keyboard.$preview, start, end);
                            // enable/disable decimal key as needed
                            keyboard.checkDecimal();
                        },
                        beforeClose: function (e, keyboard, el) {
                            this$.inputvalue = e.target.value;
                            this$.$emit('onInputChange', this$.inputvalue);
                            //event.target.readOnly = true;
                        }
                    });
                    $(event.target).getkeyboard().reveal();
                    //event.target.readOnly = false;
                }
            }
        });

        Vue.component('pass-fail-pick-multiple', {
            props: ['areinputsandbuttondisabled', 'isanswered', 'qualitycheckresultid', 'picklisttypeid', 'selectedpicklists', 'qualitycheckresultoptions', 'picklistoptions'],
            template: `
                <div>
                   <div class="pass-fail-question">
                    <div v-for="item in qualitycheckresultoptions" :key="item.Id">
                        <button 
                            :value="item.Id"
                            :class="{
                                'btn': true,
                                'btn-green': (item.Name === 'Passed'),
                                'btn-red': (item.Name === 'Failed'),
                                'selected': (qualitycheckresultid === item.Id)
                            }"
                            :disabled="areinputsandbuttondisabled" 
                            v-on:click.prevent="onPassFailChange">
                                <span v-if="item.Name === 'Passed'"> <img src="/Content/img/dashboard-icons/ico-tick.png" /> </span>
                                <span v-else> <img src="/Content/img/dashboard-icons/ico-cancel.png" /> </span>
                                {{ (item.Name === "Passed") ? 'Pass' : 'Fail' }}
                        </button>
                    </div>
                   </div>

                    <div v-if="showpicklist || isfailedanswer" class="pick-wrap">
                        <h3>Picklists</h3>
                        <button v-for="item in picklists" class="btn" 
                            :key="item.Id" 
                            :value="item.Id"
                            :class="selected(item.Id)"
                            :disabled="areinputsandbuttondisabled"
                            v-on:click="onPicklistSelect">
                            {{ item.Name }}
                        </button>
                    </div>
                </div>
            `,
            data: function () {
                return {
                    showpicklist: false,
                    qualitycheckresultid: '',
                    picklistids: this.getselectedpicklistids()
                };
            },
            computed: {
                isfailedanswer: function () {
                    return this.qualitycheckresultid === this.failedqualitycheckresultid;
                },
                failedqualitycheckresultid: function () {
                    return this.qualitycheckresultoptions.filter(function (item) {
                        return item.Name === 'Failed';
                    })[0].Id;
                },
                picklists: function () {
                    var this$ = this;
                    return this.picklistoptions.filter(function (item) {
                        return item.PicklistTypeId === this$.picklisttypeid;
                    });
                }
            },
            methods: {
                getselectedpicklistids: function () {
                    return this.selectedpicklists.map(function (item) {
                        return item.PickListId;
                    });
                },
                onPassFailChange: function () {
                    // Toggle the visibility of Picklists --point to watch 
                    this.qualitycheckresultid = event.currentTarget.value;
                    this.showpicklist = (this.qualitycheckresultid === this.failedqualitycheckresultid);
                    this.$emit('onPassFailChange', this.qualitycheckresultid);
                },
                onPicklistSelect: function (event) {
                    var picklistid = event.currentTarget.value;
                    var index = this.picklistids.indexOf(picklistid);
                    if (index === -1) {
                        this.picklistids.push(picklistid);
                    } else {
                        this.picklistids.splice(index, 1);
                    }
                    this.$emit('onPicklistSelect', this.picklistids);
                },
                selected: function (picklistid) {
                    return {
                        selected: this.picklistids.includes(picklistid)
                    };
                }
            }
        });

        Vue.component('pass-fail-question-type', {
            props: ['areinputsandbuttondisabled', 'qualitycheckresultid', 'qualitycheckresultoptions'],
            template: `
                <div>
                    <div v-for="item in qualitycheckresultoptions" :key="item.Id">
                        <button 
                            :value="item.Id"
                            :class="{
                                'btn': true,
                                'btn-green': (item.Name === 'Passed'),
                                'btn-red': (item.Name === 'Failed'),
                                'selected': (qualitycheckresultid === item.Id)
                            }"
                            :disabled="areinputsandbuttondisabled" 
                            v-on:click.prevent="onPassFailChange">
                                <span v-if="item.Name === 'Passed'"> <img src="/Content/img/dashboard-icons/ico-tick.png" /> </span>
                                <span v-else> <img src="/Content/img/dashboard-icons/ico-cancel.png" /> </span>
                                {{ (item.Name === "Passed") ? 'Pass' : 'Fail' }}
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

        Vue.component('pass-fail-question-type-with-input', {
            props: ['areinputsandbuttondisabled', 'qualitycheckresultid', 'qualitycheckresultoptions', 'question'],
            template: `
                <div>
                    <div class="pass-fail-question">
                        <div v-for="item in qualitycheckresultoptions" :key="item.Id">
                            <button 
                                :value="item.Id"
                                :class="{
                                    'btn': true,
                                    'btn-green': (item.Name === 'Passed'),
                                    'btn-red': (item.Name === 'Failed'),
                                    'selected': (qualitycheckresultid === item.Id)
                                }"
                                :disabled="areinputsandbuttondisabled" 
                                v-on:click.prevent="onPassFailChange">
                                    <span v-if="item.Name === 'Passed'"> <img src="/Content/img/dashboard-icons/ico-tick.png" /> </span>
                                    <span v-else> <img src="/Content/img/dashboard-icons/ico-cancel.png" /> </span>
                                    {{ (item.Name === "Passed") ? 'Pass' : 'Fail' }}
                            </button>
                        </div>
                    </div>
                    <input type="number" class="form-control" readonly
                            id="enteredvalue"
                            :disabled="areinputsandbuttondisabled" 
                            v-model="inputvalue"
                            v-on:focus.prevent="onFocus" /> 
                </div>
            `,
            data: function () {
                return {
                    inputvalue: this.getInputValue()
                };
            },
            methods: {
                getInputValue: function () {
                    if (this.question.HadIssue) {
                        if (!this.question.IsVerified) {
                            return this.question.FailedValue;
                        } else {
                            return this.question.InputValue;
                        }
                    } else if (!this.question.HadIssue) {
                        return this.question.InputValue;
                    } else {
                        return '';
                    }
                },
                onPassFailChange: function (event) {
                    this.qualitycheckresultid = event.currentTarget.value;
                    this.$emit('onPassFailChange', this.qualitycheckresultid);
                },
                onFocus: function (event) {
                    var this$ = this;
                    var maxInteger = 8,
                        maxFractional = 4,

                        regex = new RegExp(`([+-] ?\\d{ ${maxInteger}}(?: \\.\\d{ 0, ${maxFractional}}) ?)`);
                    $(event.target).keyboard({
                        layout: 'custom',
                        customLayout: {
                            'normal': [
                                '7 8 9 {b}',
                                '4 5 6 {clear}',
                                '1 2 3 {c}',
                                '0 {dec} {empty} {a}'
                            ]
                        },
                        restrictInput: true,
                        change: function (e, keyboard, el) {
                            var change,
                                val = keyboard.$preview.val().replace(/[^\d-.]/g, ''),
                                c = $.keyboard.caret(keyboard.$preview),
                                start = c.start,
                                end = c.end,
                                restrict = val.match(regex);
                            if (restrict) {
                                restrict = restrict.slice(1).join('');
                            } else {
                                restrict = val;
                            }
                            keyboard.$preview.val(restrict);
                            change = restrict.length - val.length;
                            start += change;
                            end += change;
                            $.keyboard.caret(keyboard.$preview, start, end);
                            // enable/disable decimal key as needed
                            keyboard.checkDecimal();
                        },
                        beforeClose: function (e, keyboard, el) {
                            this$.inputvalue = e.target.value;
                            this$.$emit('onInputChange', this$.inputvalue);
                            //event.target.readOnly = true;
                        }
                    });
                    $(event.target).getkeyboard().reveal();
                    //event.target.readOnly = false;

                    ////$(event.target).keyboard({
                    ////    layout: 'num',
                    ////    beforeClose: function (e, keyboard, el) {
                    ////        this$.inputvalue = e.target.value;
                    ////        this$.$emit('onInputChange', this$.inputvalue);
                    ////    }
                    ////});
                }
            }
        });

        // Issues Components

        // Displays Issues Print Button
        Vue.component('print-issues-display', {
            props: ['isuserloggedin', 'isuserqaadmin', 'user'],
            template: `
               <div v-if="isPrintIssuesValidTest" class="print-issues-button-container">
                        <span>
                            <button v-on:click="OnPrintIssuePDF" type="button" class="btnPrintIssue pull-left " >Print Issues </button>
                        </span>
                    </div>
            `,
            computed: {

                isPrintIssuesValidTest: function () {
                    var isValid = vm.checkatfinalcount > 0 || vm.unresolvedissuescount > 0;
                    return isValid;
                }
            },
            methods: {
                OnPrintIssuePDF: function () {
                    var projectNumber = fnGetProjectNumber();
                    var qualityModuleId = vm.qualitymoduleinfo.projectsheetqualitymoduleid;

                    $.get('/QualityModuleWorkflow/GetIssueRemainingPDF',
                        { projectNumber: projectNumber, qualityModuleId: qualityModuleId })
                        .done(function (base64response) {

                            if (base64response == null || base64response.length == 0) {
                                var message = 'Request Not Valid';
                                swalAlert(message);

                            }
                            else {
                                const blob = base64ToBlob(base64response, 'application/pdf');
                                const url = URL.createObjectURL(blob);
                                window.open(url, "_blank", 'scrollbars=1,height=600,width:800');
                            }

                        })
                        .fail(function (error) {
                            var message = 'Error on Requesting Issues Print';
                            swalAlert(message);

                        });

                },
            }
        });

        Vue.component('return-adjust-button', {
            props: ['isuserloggedin', 'user', 'qualitymodulename', 'isreturnedtoadjust', 'issentbacktorecheck', 'isqualityinspectionapproved'],
            template:
                `<div class="return-to-adjust-container" v-if="isReturnToAdjustEnabled">
                    <span>
                        <button
                            v-on:click="returnToAdjust" 
                            type="button"  class="btnReturnToAdjust">Return to Adjust
                        </button>
                    </span>
                </div>
            `,
            data() {
                return {
                }
            },
            computed: {
                isReturnToAdjustEnabled: function () {
                    var allowReturnToAdjustModule = false;
                    if (this.user) {
                        if (this.qualitymodulename === 'QA Offline') {
                            allowReturnToAdjustModule = this.user.modules.includes('QAReturnToAdjust');
                        }
                    }

                    var showReturnToAdjustButton = !this.isreturnedtoadjust || this.issentbacktorecheck;

                    var result = (this.isuserloggedin
                        && allowReturnToAdjustModule && showReturnToAdjustButton && !this.isqualityinspectionapproved
                    );
                    return result;
                }
            },
            methods: {
                returnToAdjust: function () {
                    var projectSheetQualityModuleId = vm.qualitymoduleinfo.projectsheetqualitymoduleid;
                    postRequest("/QualityModuleWorkFlow/ReturnToAdjust", JSON.stringify({ projectSheetQualityModuleId: projectSheetQualityModuleId }))
                        .then(function (res) {
                            if (res.success) {
                                showToast(res.message, 'success');
                                fnUpdateVueProps(res);
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'There was an error Returning to Adjust';
                            swalAlert(message);
                        });
                },
            },

            mounted() {
            }
        });

        Vue.component('send-back-to-recheck-button', {
            props: ['isuserloggedin', 'user', 'qualitymodulename', 'isreturnedtoadjust', 'issentbacktorecheck', 'isqualityinspectionapproved'],
            template:
                `<div class="send-back-to-recheck-container" v-if="isSendBackToRecheckEnabled">
                    <span>
                        <button  
                            v-on:click="sendBackToRecheck" 
                            type="button"  class="btnSendBackToRecheck">Send Back To Recheck
                        </button>
                    </span>
                </div>
            `,
            data() {
                return {
                }
            },
            computed: {
                isSendBackToRecheckEnabled: function () {
                    var allowSendBackToRecheckModule = false;
                    if (this.user) {
                        if (this.qualitymodulename === 'QA Offline') {
                            allowSendBackToRecheckModule = this.user.modules.includes('QASendBackToRecheck');
                        }
                    }

                    var showSendBackToRecheckButton = this.isreturnedtoadjust && !this.issentbacktorecheck;

                    var result = (this.isuserloggedin
                        && allowSendBackToRecheckModule && showSendBackToRecheckButton && !this.isqualityinspectionapproved
                    );
                    return result;
                }
            },
            methods: {
                sendBackToRecheck: function () {
                    var projectSheetQualityModuleId = vm.qualitymoduleinfo.projectsheetqualitymoduleid;
                    postRequest("/QualityModuleWorkFlow/SendBackToRecheck", JSON.stringify({ projectSheetQualityModuleId: projectSheetQualityModuleId }))
                        .then(function (res) {
                            if (res.success) {
                                showToast(res.message, 'success');
                                fnUpdateVueProps(res);
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'There was an error Sending back to Recheck';
                            swalAlert(message);
                        });
                },
            },

            mounted() {
            }
        });


        Vue.component('print-checkatfinal-display', {
            props: ['isuserloggedin', 'isuserqaadmin', 'user'],
            template: `
               <div v-if="isPrintCheckIssuesValidTest" class="question-title-wrap">
                        <span>
                            <button v-on:click="OnPrintCheckIssuePDF" type="button" class="btnPrintCheckIssue pull-left " >Print Issues </button>
                        </span>
                    </div>
            `,
            computed: {

                isPrintCheckIssuesValidTest: function () {
                    console.log('isPrintCheckIssuesValidTest', vm.checkatfinalcount, vm.unresolvedissuescount)
                    var isValid = vm.checkatfinalcount > 0 || vm.unresolvedissuescount > 0;
                    return isValid;
                }
            },
            methods: {
                OnPrintCheckIssuePDF: function () {
                    var projectNumber = fnGetProjectNumber();
                    var qualityModuleId = vm.qualitymoduleinfo.projectsheetqualitymoduleid;

                    $.get('/QualityModuleWorkflow/GetCheckIssueRemainingPDF',
                        { projectNumber: projectNumber, qualityModuleId: qualityModuleId })
                        .done(function (base64response) {

                            if (base64response == null || base64response.length == 0) {
                                var message = 'Request Not Valid';
                                swalAlert(message);

                            }
                            else {
                                const blob = base64ToBlob(base64response, 'application/pdf');
                                const url = URL.createObjectURL(blob);
                                window.open(url, "_blank", 'scrollbars=1,height=600,width:800');
                            }

                        })
                        .fail(function (error) {
                            var message = 'Error on Requesting Issues Print';
                            swalAlert(message);

                        });

                },
            }
        });

        // Displays Issues List
        Vue.component('issues', {
            props: ['isuserloggedin', 'isuserqaadmin', 'qualitymodulename', 'question', 'user', 'adjustmentrootcauses'],
            template: `
<!--
<transition name="issueitem">
-->
                <div>                   
                    <div class="question-title-wrap">
                        <h4 class="question-title">{{ question.Question }}</h4>

                        <span v-if="isuserqaadmin" v-on:click="onresetclick">
                            <button :class="['issue-reset-btn']">Reset</button>
                        </span>

                    </div>
                    <div class="flex-grid">
                        <div class="content-left">
                            <textarea class="form-control" placeholder="Comment" 
                                readonly
                                :disabled="iscommentdisabled" 
                                id="issue-comment"
                                :value="comment"
                                v-on:focus="onFocus">
                            </textarea>

                            <input type="file" ref="file" style="display: none" v-on:change="onfilechange">

                            <div :class="['add-comment-action-wrapper']">
                                <button :class="['btn-cancel']"
                                    :disabled="iscommentdisabled"
                                    v-on:click="updateissuecomment">
                                    Save Comment
                                </button>

                                <button :class="['btn-camera']"
                                    :disabled='!isuservalidqualityinspector'
                                    v-on:click="startimageupload">
                                       <i :class="['fa', 'fa-camera']"></i>
                                </button>
                            </div>

                            <issue-images 
                                :question="question">
                            </issue-images>

                            <issue-type v-if="question.QuestionType !== 'Pass / Fail'" 
                                :ininputdisabled='ininputdisabled' 
                                :question="question"
                                v-on:onInputChange="onInputChange">
                            </issue-type>

                            <div class="flex-grid">
                                <div class="user-detail-left">
                                    <label>QA Inspector</label>
                                    <span> <img src="/Content/img/dashboard-icons/ico-user.svg" alt="icon" /> </span> 
                                    {{ question.QualityInspectorName }}
                                </div>
                                <div class="user-detail-right">
                                    <label>Repair Person</label> 
                                    <span> <img src="/Content/img/dashboard-icons/ico-user.svg" alt="icon" /> </span>
                                    {{ question.QualityRepairPersonName }}
                                </div>
                            </div>
                        </div>

                        <div class="content-right">
                            <div class="status flex-grid">
                                <span class="label label-red">{{ question.QualityCheckResultName }}</span>
                                <span class="label label-blue">{{ getInspectionDate(question.InspectedDateTime) }}</span>
                            </div>

                            <h2 :class="['repair-inspector-label']">Repair Status</h2>
                            <div class="flex-label-wrap">
                                <label class="switch" >
                                    <input type="checkbox"  
                                        :disabled="ischeckindisabled"
                                        :value="ischeckedinrepair"
                                        :checked="ischeckedinrepair"
                                        v-on:change="checkinrepair">
                                    <span class="slider round"></span>
                                </label> <small>{{ ischeckedinrepair ? 'Checked in Repair' : 'Not Checked In' }}</small>
                            </div>
                            <div class="flex-label-wrap">
                                <label class="switch" >
                                    <input type="checkbox" 
                                        :disabled="isreparicheckboxdisabled"
                                        :value="isrepaired"
                                        :checked="isrepaired"
                                        v-on:change="repair">
                                    <span class="slider round"></span>
                                </label> <small>{{ isrepaired ? 'Repaired' : 'Not Repaired' }}</small>   
                                  
                            </div>
                                  
                                  

                            <h2 :class="['repair-inspector-label']">QA Inspector Verify</h2>
                            <div class="flex-label-wrap">
                                <label class="switch">
                                    <input type="checkbox" 
                                        :disabled="isverfiedcheckboxdisabled" 
                                        :value="isverified"
                                        :checked="isverified"
                                        v-on:change="verify">
                                    <span class="slider round red"></span>
                                </label> <small>{{ isverified ? 'Verified' : 'Verification Pending' }}</small>
                                
                            </div>
                            <div class="flex-label-wrap" v-if="question.AllowCheckInAtFinal">
                                <label  class="switch"  >
                                    <input type="checkbox"   
                                        :disabled="ischeckinatfinaldisabled"
                                        :value="true"
                                        :checked="question.MovedToCheckInAtFinal"
                                        v-on:change="checkFinal">
                                    <span class="slider round red"></span>
                                </label> <small>Check At Final</small>
                            </div>
                           
                       
                    </div>

                    <adjustment-root-cause-modal
                        :show="showadjustmentrootcausemodal"
                        :isuserloggedin="isuserloggedin"
                        :projectsheetqualitymoduledetailid="projectsheetqualitymoduledetailid"
                        :comment="comment"
                        :adjustmentrootcauses="adjustmentrootcauses"
                        v-on:close="onmodalclose">
                    </adjustment-root-cause-modal>

                    <mark-issue-as-not-fixed-modal
                        :show="showissuenotfixedmodal"
                        :isuserloggedin="isuserloggedin"
                        :projectsheetqualitymoduledetailid="projectsheetqualitymoduledetailid"
                        v-on:close="onmodalclose">
                    </mark-issue-as-not-fixed-modal>

                    <upload-options-modal
                        :show="showuploadoptions"
                        :isuserloggedin="isuserloggedin"
                        :projectsheetqualitymoduledetailid="projectsheetqualitymoduledetailid"
                        v-on:change="onfilechange"
                        v-on:close="onmodalclose">
                    </upload-options-modal>
                </div>
<!--
</transition>
-->
            `,
            data: function () {
                return {
                    projectsheetqualitymoduledetailid: this.question.Id,
                    qualitycheckresultid: this.question.QualityCheckResultId,
                    enteredvalue: this.question.EnteredValue,
                    comment: this.question.Comment,
                    showadjustmentrootcausemodal: false,
                    showissuenotfixedmodal: false,
                    showuploadoptions: false,
                    loadcameramodal: false,
                    showImage: false,
                    iscommentrequired: false,
                    ispicklistrequired: false,
                    showPrintIssue: false,
                    IsRenderedPrintIssueBtn: false
                };
            },
            computed: {
                picklistids: function () {
                    return this.question.ProjectSheetQualityModuleQuestionPickListDTOs.map(function (item) {
                        return item.PickListId;
                    }) || [];
                },
                hasinputquestion: function () {
                    if (this.question) {
                        return this.question.QuestionType === 'Input Value with Range' || this.question.QuestionType === 'Pass / Fail with Input Box';
                    } else {
                        return false;
                    }
                },
                ispickmultiplequestion: function () {
                    if (this.question) {
                        return this.question.QuestionType === 'Pass / Fail - Pick Multiple';
                    } else {
                        return false;
                    }
                },
                ispassfailquestion: function () {
                    if (this.question) {
                        return this.question.QuestionType === 'Pass / Fail';
                    } else {
                        return false;
                    }

                },
                isqarepairuser: function () {
                    if (this.user) {
                        return this.user.modules.includes('QARepair');
                    } else {
                        return false;
                    }
                },
                isuservalidqualityinspector: function () {
                    if (this.user) {
                        if (this.qualitymodulename === 'QA Offline') {
                            return this.user.modules.includes('QualityInspection1');
                        } else if (this.qualitymodulename === 'QA Final') {
                            return this.user.modules.includes('QualityInspection2');
                        }
                    } else {
                        return false;
                    }
                },
                ischeckedinrepair: function () {
                    return this.question.QualityRepairPersonId !== null;
                },

                isrepaired: function () {
                    return this.question.IsFixed;
                },
                RepairCount: function () {
                    return this.question.RepairCount;
                },

                isverified: function () {
                    return this.question.IsVerified;
                },
                ischeckindisabled: function () {
                    return this.isuservalidqualityinspector
                        ? this.ischeckedinrepair || false
                        : !this.isuserloggedin || !this.isqarepairuser || this.ischeckedinrepair;
                    //return (!this.isuserloggedin || !this.isqarepairuser || this.ischeckedinrepair) && !this.isuservalidqualityinspector;
                },
                isreparicheckboxdisabled: function () {
                    return this.isuservalidqualityinspector
                        ? false
                        : !this.isuserloggedin || !this.isqarepairuser || !this.ischeckedinrepair || this.isverified;
                    //return (!this.isuserloggedin || !this.isqarepairuser || !this.ischeckedinrepair || this.isverified) && !this.isuservalidqualityinspector;
                },


                isverfiedcheckboxdisabled: function () {

                    var result = (!this.isuserloggedin
                        || !this.isuservalidqualityinspector
                        || !this.isrepaired
                        || this.isverified
                    );
                    return result;
                },

                isallowcheckedindisabled: function () {
                    return this.isuservalidqualityinspector
                        ? false
                        : !this.isuserloggedin || !this.isqarepairuser || !this.ischeckedinrepair || this.isverified;
                },



                ininputdisabled: function () {
                    return !this.isuservalidqualityinspector;
                },
                iscommentdisabled: function () {
                    return !this.isuservalidqualityinspector && !this.isqarepairuser && !this.isuserqaadmin;
                },
                isPrintIssuesValid: function () {

                    var isValid = vm.unresolvedissuescount > 0;
                    return isValid;
                },
                ischeckinatfinaldisabled: function () {
                    var allowCheckInAtFinalModule = false;
                    if (this.user) {
                        allowCheckInAtFinalModule = this.user.modules.includes('AllowCheckInAtFinal');
                    }

                    var result = (!this.isuserloggedin
                        || !allowCheckInAtFinalModule
                    );
                    return result;
                }
            },
            methods: {
                getInspectionDate: function (str) {
                    if (str) {
                        var len = str.length;
                        var dateStr = str.substring(6, len - 2);
                        var date = new Date(+dateStr);

                        var year = date.getFullYear();
                        var month = date.getMonth() + 1;
                        var day = date.getDate();
                        return month + '/' + day + '/' + year;
                    }
                },
                onFocus: function (event) {
                    var this$ = this;
                    $(event.target).keyboard({
                        beforeClose: function (e, keyboard, el) {
                            this$.comment = e.target.value;
                            $(event.target).css("font-size", "");
                            //event.target.readOnly = true;
                        }
                    });

                    $(event.target).getkeyboard().reveal();
                    keyboardScreeLayout_Comment(event.target);
                    //setTimeout(function () {
                    //    event.target.readOnly = false;
                    //}, 1000)

                },
                onInputChange: function (enteredvalue) {
                    this.enteredvalue = enteredvalue;
                },
                updateissuecomment: function () {
                    if (!this.comment) {
                        swalAlert('Comment field is empty.');
                        return;
                    }
                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        Comment: this.comment
                    };
                    var url = '/QualityModuleWorkflow/UpdateIssueComment';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                showToast(res.message, 'success');
                                fnUpdateVueProps(res);
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Marking Issue as Not Fixed';
                            swalAlert(message);
                        });
                },
                onresetclick: function (event) {
                    this.$emit('onresetclick', this.projectsheetqualitymoduledetailid);
                },

                checkinrepair: function () {
                    this.ischeckedinrepair = !this.ischeckedinrepair;
                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        Comment: this.comment
                    };
                    var url = '/QualityModuleWorkflow/MarkQuestionAsInRepair';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                showSuccessToast(res.message, 'success');
                                fnUpdateVueProps(res);
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Fixing Issue';
                            swalAlert(message);
                        });
                },
                repair: function (event) {
                    if (event.target.checked) {
                        this.isrepaired = true;
                        this.showadjustmentrootcausemodal = true;
                    } else {
                        this.showissuenotfixedmodal = true;
                        //this.markquestionasnotfixed();
                    }
                },
                //markquestionasnotfixed: function () {
                //    var entity = {
                //        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                //        Comment: this.comment
                //    };
                //    var url = '/QualityModuleWorkflow/MarkQuestionAsNotFixed';
                //    postRequest(url, JSON.stringify(entity))
                //        .then(function (res) {
                //            if (res.success) {
                //                showToast(res.message, 'success');
                //                fnUpdateVueProps(res);
                //            } else {
                //                swalAlert(res.message);
                //            }
                //        })
                //        .fail(function (err) {
                //            var message = 'Error Marking Issue as Not Fixed';
                //            swalAlert(message);
                //        });
                //},
                onmodalclose: function (isprimaryaction) {
                    if (!isprimaryaction) {
                        this.isrepaired = false;
                    }
                    this.showadjustmentrootcausemodal = false;
                    this.showissuenotfixedmodal = false;
                    this.showuploadoptions = false;
                    this.loadcameramodal = false;
                },
                validateAnswer: function () {
                    this.iscommentrequired = false;
                    this.ispicklistrequired = false;
                    switch (this.question.QuestionType) {
                        case 'Input Value with Range':
                            //if (this.enteredvalue > this.question.LowerLimit && this.enteredvalue < this.question.UpperLimit) {
                            //    this.iscommentrequired = false;
                            //    isvalid = true;
                            //} else {
                            //    this.iscommentrequired = true;
                            //}
                            break;
                        case 'Pass / Fail':
                            if (this.qualitycheckresultid === this.passedqualitycheckresultid) {
                                this.iscommentrequired = false;
                                isvalid = true;
                            } else {
                                this.iscommentrequired = true;
                            }
                            break;
                        case 'Pass / Fail with Input Box':
                            if (this.qualitycheckresultid === this.passedqualitycheckresultid) {
                                this.iscommentrequired = false;
                                isvalid = true;
                            } else {
                                this.iscommentrequired = true;
                            }
                            break;
                        case 'Pass / Fail - Pick Multiple':
                            if (this.qualitycheckresultid === this.passedqualitycheckresultid) {
                                this.iscommentrequired = false;
                                this.ispicklistrequired = false;
                                isvalid = true;
                            } else {
                                //this.iscommentrequired = true;
                                this.ispicklistrequired = true;
                            }
                            break;

                    }
                },

                verify: function (event) {

                    // var recheckStationId =  this.getRecheckStationId(projectSheetId);
                    var ProjectSheetQualityModuleId = this.question.ProjectSheetQualityModuleId;
                    var projectSheetId = vm.projectinfo.projectsheetid;
                    var userId = vm.user.userId;


                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        Comment: this.comment,
                        EnteredValue: this.enteredvalue,
                        QualityCheckResultId: this.qualitycheckresultid,
                        PicklistIds: this.picklistids,
                        UserId: userId,
                        ProjectSheetId: projectSheetId,
                        ProjectSheetQualityModuleId: ProjectSheetQualityModuleId,
                        //StationId: recheckStationId,
                    };
                    console.log("Verify====>", entity);
                    var url = '/QualityModuleWorkFlow/MarkQuestionAsVerified';
                    if (event.target.checked) {
                        this.validateAnswer();
                        if (this.iscommentrequired && !entity.Comment) {
                            this.isverified = false;
                            swalAlert('Comment is required');
                        } else if (this.ispicklistrequired && !entity.PicklistIds.length) {
                            this.isverified = false;
                            swalAlert('Select at least one Picklist');
                        } else {
                            postRequest(url, JSON.stringify(entity))
                                .then(function (res) {
                                    if (res.success) {
                                        //showSuccessToast(res.message, 'success');
                                        swal({
                                            type: 'success',
                                            text: res.message,
                                            timer: 3000,
                                            showConfirmButton: false
                                        });
                                        fnUpdateVueProps(res);
                                    } else {
                                        this.isverified = false;
                                        swalAlert(res.message);
                                        fnUpdateVueProps(res);
                                    }
                                })
                                .fail(function (err) {
                                    var message = 'Error Marking the Issue as Verified';
                                    this.isverified = false;
                                    swalAlert(message);
                                });
                        }

                    }


                },

                checkFinal: function (event) {
                    // console.log(event.target.checked);

                    //var recheckStationId =  this.getRecheckStationId(projectSheetId);
                    var ProjectSheetQualityModuleId = this.question.ProjectSheetQualityModuleId;
                    var projectSheetId = vm.projectinfo.projectsheetid;
                    var userId = vm.user.userId;

                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        Comment: this.comment,
                        EnteredValue: this.enteredvalue,
                        QualityCheckResultId: this.qualitycheckresultid,
                        PicklistIds: this.picklistids,
                        userId: userId,
                        projectSheetId: projectSheetId,
                        projectSheetQualityModuleId: ProjectSheetQualityModuleId,
                        // stationId: recheckStationId,
                    };

                    var url = '/QualityModuleWorkFlow/MarkCheckAtFinalQuestionAsMoved';
                    if (event.target.checked) {
                        this.validateAnswer();

                        postRequest(url, JSON.stringify(entity))
                            .then(function (res) {
                                if (res.success) {
                                    //showSuccessToast(res.message, 'success');
                                    swal({
                                        type: 'success',
                                        text: "Issue has been moved to Check at Final Tab",
                                        timer: 3000,
                                        showConfirmButton: false
                                    });
                                    fnUpdateVueProps(res);
                                } else {
                                    this.isverified = false;
                                    swalAlert(res.message);
                                    fnUpdateVueProps(res);
                                }
                            })
                            .fail(function (err) {
                                var message = 'Error Marking the question as check at final';
                                this.isverified = false;
                                swalAlert(message);
                            });

                    }
                },
                startimageupload: function (event) {
                    //this.showImage = !this.showImage;
                    //if (this.showImage) {
                    if (location.protocol === 'https:') {
                        // show an option to open camera or upload image
                        this.showuploadoptions = true;
                    }

                    if (location.protocol === 'http:') {
                        // allow user to upload image
                        this.$refs.file.click();

                        //// Test Camera
                        //this.showuploadoptions = true;
                    }
                    //}
                },
                onfilechange: function (event) {
                    this.showuploadoptions = false;
                    var file = event.target.files[0];
                    if (file) {
                        var filename = file.name;
                        var fileExtension = filename.substr(filename.lastIndexOf('.') + 1).toLowerCase();
                        if (!validImageExtensions.includes(fileExtension)) {
                            swalAlert("Image File is not valid");
                            return;
                        }
                        var formData = new FormData();
                        formData.append('file', file);
                        formData.append('id', this.projectsheetqualitymoduledetailid);

                        $.ajaxSetup({
                            beforeSend: function (xhr) {
                                xhr.setRequestHeader('userid', vm.user.userId);
                                xhr.setRequestHeader('username', vm.user.username);
                            }
                        });

                        var url = '/QualityModuleWorkflow/UploadIssueImage';
                        $.ajax({
                            url: url,
                            type: 'Post',
                            contentType: false,
                            processData: false,
                            data: formData
                        }).done(function (response) {
                            if (response.success) {
                                showToast(response.message, 'success');
                                fnUpdateVueProps(response);
                            } else {
                                swalAlert(response.message);
                            }
                        }).fail(function (err) {
                            var message = 'Error Uploading Image';
                            swalAlert(message);
                        }).always(function () {
                            console.log('Always method called');
                        });
                    }
                },

                OnPrintIssuePDF: function () {
                    var projectNumber = fnGetProjectNumber();
                    var qualityModuleId = fnGetQualityModuleId();

                    $.get('/QualityModuleWorkflow/GetIssueRemainingPDF', { projectNumber: projectNumber, qualityModuleId: qualityModuleId })
                        .done(function (response) {
                            //window.open('@Url.Content(val.FileUrl)', '_blank', 'scrollbars=1,height=600,width:800')
                            //window.open("data:application/pdf;base64, " + response, '_blank', 'scrollbars=1,height=600,width:800');

                            var base64 = response
                            const blob = base64ToBlob(base64, 'application/pdf');
                            const url = URL.createObjectURL(blob);

                            window.open(url, "_blank", 'scrollbars=1,height=600,width:800');

                            //pdfWindow.document.write("<iframe width='100%' height='100%' src='" + url + "'></iframe>");


                        })
                        .fail(function (error) {
                            alert('err');
                            console.log(error);
                        });

                },

            },
            watch: {
                question: function (newValue, oldValue) {
                    this.projectsheetqualitymoduledetailid = newValue.Id;
                    this.qualitycheckresultid = newValue.QualityCheckResultId;
                    this.enteredvalue = newValue.EnteredValue;
                    this.comment = newValue.Comment;
                }
            },
            mounted() {
                console.log(this.question, "issue at question");
                console.log("isuservalidqualityinspector", !this.isuservalidqualityinspector);
                console.log("isuserloggedin", !this.isuserloggedin);
                console.log("isrepaired", !this.isrepaired);
                console.log("isverified", this.isverified);
                console.log("user", this.user);
            }
        });

        Vue.component('app-checkat', {
            props: ['isuserloggedin', 'isuserqaadmin', 'isvaliduserloggedin', 'qualitymodulename', 'question', 'user', 'adjustmentrootcauses'],
            template: `
<!--
<transition name="issueitem">
-->
                <div>                   
                    <div class="question-title-wrap">
                        <h4 class="question-title">{{ question.Question }}</h4>

                        <span v-if="isuserqaadmin" v-on:click="onresetclick">
                            <button :class="['issue-reset-btn']">Reset</button>
                        </span>

                    </div>
                    <div class="flex-grid">
                        <div class="content-left">
                            <textarea class="form-control" placeholder="Comment" 
                                readonly
                                :disabled="iscommentdisabled" 
                                id="issue-comment"
                                :value="comment"
                                v-on:focus="onFocus">
                            </textarea>

                            <input type="file" ref="file" style="display: none" v-on:change="onfilechange">

                            <div :class="['add-comment-action-wrapper']">
                                <button :class="['btn-cancel']"
                                    :disabled="iscommentdisabled"
                                    v-on:click="updateissuecomment">
                                    Save Comment
                                </button>

                                <button :class="['btn-camera']"
                                    :disabled='!isuservalidqualityinspector'
                                    v-on:click="startimageupload">
                                       <i :class="['fa', 'fa-camera']"></i>
                                </button>
                            </div>

                            <issue-images 
                                :question="question">
                            </issue-images>

                            <issue-type v-if="question.QuestionType !== 'Pass / Fail'" 
                                :ininputdisabled='ininputdisabled' 
                                :question="question"
                                v-on:onInputChange="onInputChange">
                            </issue-type>

                            <div class="flex-grid">
                                <div class="user-detail-left">
                                    <label>QA Inspector</label>
                                    <span> <img src="/Content/img/dashboard-icons/ico-user.svg" alt="icon" /> </span> 
                                    {{ question.QualityInspectorName }}
                                </div>
                                <div class="user-detail-right">
                                    <label>Repair Person</label> 
                                    <span> <img src="/Content/img/dashboard-icons/ico-user.svg" alt="icon" /> </span>
                                    {{ question.QualityRepairPersonName }}
                                </div>
                            </div>
                        </div>

                        <div class="content-right">
                            <div class="status flex-grid">
                                <span class="label label-red">{{ question.QualityCheckResultName }}</span>
                                <span class="label label-blue">{{ getInspectionDate(question.InspectedDateTime) }}</span>
                            </div>

                            <h2 :class="['repair-inspector-label']">Repair Status</h2>
                            <div class="flex-label-wrap">
                                <label class="switch" >
                                    <input type="checkbox"  
                                        :disabled="ischeckindisabled"  
                                        :isvaliduserloggedin="isvaliduserloggedin"
                                        :value="ischeckedinrepair"
                                        :checked="ischeckedinrepair"
                                        v-on:change="checkinrepair">
                                    <span class="slider round"></span>
                                </label> <small>{{ ischeckedinrepair ? 'Checked in Repair' : 'Not Checked In' }}</small>
                            </div>
                            <div class="flex-label-wrap">
                                <label class="switch" >
                                    <input type="checkbox" 
                                        :disabled="isreparicheckboxdisabled"
                                        :isvaliduserloggedin="isvaliduserloggedin"
                                        :value="isrepaired"
                                        :checked="isrepaired"
                                        v-on:change="repair">
                                    <span class="slider round"></span>
                                </label> <small>{{ isrepaired ? 'Repaired' : 'Not Repaired' }}</small>
                            </div>

                           

                            <h2 :class="['repair-inspector-label']">QA Inspector Verify</h2>
                            <div class="flex-label-wrap">
                                <label class="switch">
                                    <input type="checkbox" 
                                        :disabled="isverfiedcheckboxdisabled" 
                                        :isvaliduserloggedin="isvaliduserloggedin"
                                        :value="isverified"
                                        :checked="isverified"
                                        v-on:change="verify">
                                    <span class="slider round red"></span>
                                </label> <small>{{ isverified ? 'Verified' : 'Verification Pending' }}</small>
                            </div>
                                <div class="flex-label-wrap" v-if="question.AllowCheckInAtFinal">
                                <label  class="switch"  >
                                    <input type="checkbox"  
                                        :disabled="ischeckinatfinaldisabled"
                                        :isvaliduserloggedin="isvaliduserloggedin"
                                        :value="true"
                                        :checked="question.MovedToCheckInAtFinal"
                                        v-on:change="movetoissueremaining">
                                    <span class="slider round red"></span>
                                </label> <small>Check At Final</small>
                            </div>
                           
                       
                    </div>

                    <adjustment-root-cause-modal
                        :show="showadjustmentrootcausemodal"
                        :isuserloggedin="isuserloggedin"
                        :projectsheetqualitymoduledetailid="projectsheetqualitymoduledetailid"
                        :comment="comment"
                        :adjustmentrootcauses="adjustmentrootcauses"
                        v-on:close="onmodalclose">
                    </adjustment-root-cause-modal>

                    <mark-issue-as-not-fixed-modal
                        :show="showissuenotfixedmodal"
                        :isuserloggedin="isuserloggedin"
                        :projectsheetqualitymoduledetailid="projectsheetqualitymoduledetailid"
                        v-on:close="onmodalclose">
                    </mark-issue-as-not-fixed-modal>

                    <upload-options-modal
                        :show="showuploadoptions"
                        :isuserloggedin="isuserloggedin"
                        :projectsheetqualitymoduledetailid="projectsheetqualitymoduledetailid"
                        v-on:change="onfilechange"
                        v-on:close="onmodalclose">
                    </upload-options-modal>
                </div>
<!--
</transition>
-->
            `,

            data: function () {
                return {
                    projectsheetqualitymoduledetailid: this.question.Id,
                    qualitycheckresultid: this.question.QualityCheckResultId,
                    enteredvalue: this.question.EnteredValue,
                    comment: this.question.Comment,
                    showadjustmentrootcausemodal: false,
                    showissuenotfixedmodal: false,
                    showuploadoptions: false,
                    loadcameramodal: false,
                    showImage: false,
                    iscommentrequired: false,
                    ispicklistrequired: false,
                    showPrintIssue: false,
                    IsRenderedPrintIssueBtn: false
                };
            },
            computed: {
                picklistids: function () {
                    return this.question.ProjectSheetQualityModuleQuestionPickListDTOs.map(function (item) {
                        return item.PickListId;
                    }) || [];
                },
                hasinputquestion: function () {
                    if (this.question) {
                        return this.question.QuestionType === 'Input Value with Range' || this.question.QuestionType === 'Pass / Fail with Input Box';
                    } else {
                        return false;
                    }
                },
                ispickmultiplequestion: function () {
                    if (this.question) {
                        return this.question.QuestionType === 'Pass / Fail - Pick Multiple';
                    } else {
                        return false;
                    }
                },
                ispassfailquestion: function () {
                    if (this.question) {
                        return this.question.QuestionType === 'Pass / Fail';
                    } else {
                        return false;
                    }

                },
                isqarepairuser: function () {
                    if (this.user) {
                        return this.user.modules.includes('QARepair');
                    } else {
                        return false;
                    }
                },
                isuservalidqualityinspector: function () {
                    if (this.user) {
                        if (this.qualitymodulename === 'QA Offline') {
                            return this.user.modules.includes('QualityInspection1');
                        } else if (this.qualitymodulename === 'QA Final') {
                            return this.user.modules.includes('QualityInspection2');
                        }
                    } else {
                        return false;
                    }
                },
                ischeckedinrepair: function () {
                    return this.question.QualityRepairPersonId !== null;
                },
                isrepaired: function () {
                    return this.question.IsFixed;
                },
                RepairCount: function () {
                    return this.question.RepairCount;
                },
                isverified: function () {
                    return this.question.IsVerified;
                },
                ischeckindisabled: function () {
                    return this.isuservalidqualityinspector
                        ? this.ischeckedinrepair || false
                        : !this.isuserloggedin || !this.isqarepairuser || this.ischeckedinrepair;
                    //return (!this.isuserloggedin || !this.isqarepairuser || this.ischeckedinrepair) && !this.isuservalidqualityinspector;
                },
                isreparicheckboxdisabled: function () {
                    return this.isuservalidqualityinspector
                        ? false
                        : !this.isuserloggedin || !this.isqarepairuser || !this.ischeckedinrepair || this.isverified;
                    //return (!this.isuserloggedin || !this.isqarepairuser || !this.ischeckedinrepair || this.isverified) && !this.isuservalidqualityinspector;
                },
                isverfiedcheckboxdisabled: function () {

                    var result = (!this.isuserloggedin
                        || !this.isuservalidqualityinspector
                        || !this.isrepaired
                        || this.isverified
                    );
                    return result;
                },

                isallowcheckedindisabled: function () {
                    return this.isuservalidqualityinspector
                        ? false
                        : !this.isuserloggedin || !this.isqarepairuser || !this.ischeckedinrepair || this.isverified;
                },
                ininputdisabled: function () {
                    return !this.isuservalidqualityinspector;
                },
                iscommentdisabled: function () {
                    return !this.isuservalidqualityinspector && !this.isqarepairuser && !this.isuserqaadmin;
                },
                isPrintIssuesValid: function () {

                    var isValid = vm.unresolvedissuescount > 0;
                    return isValid;
                },
                ischeckinatfinaldisabled: function () {
                    var allowCheckInAtFinalModule = false;
                    if (this.user) {
                        allowCheckInAtFinalModule = this.user.modules.includes('AllowCheckInAtFinal');
                    }

                    var result = (!this.isuserloggedin
                        || !allowCheckInAtFinalModule
                    );
                    return result;
                }
            },
            methods: {
                getInspectionDate: function (str) {
                    if (str) {
                        var len = str.length;
                        var dateStr = str.substring(6, len - 2);
                        var date = new Date(+dateStr);

                        var year = date.getFullYear();
                        var month = date.getMonth() + 1;
                        var day = date.getDate();
                        return month + '/' + day + '/' + year;
                    }
                },
                onFocus: function (event) {
                    var this$ = this;
                    $(event.target).keyboard({
                        beforeClose: function (e, keyboard, el) {
                            this$.comment = e.target.value;
                            $(event.target).css("font-size", "");
                            //event.target.readOnly = true;
                        }
                    });

                    $(event.target).getkeyboard().reveal();
                    keyboardScreeLayout_Comment(event.target);
                    //setTimeout(function () {
                    //    event.target.readOnly = false;
                    //}, 1000)

                },
                onInputChange: function (enteredvalue) {
                    this.enteredvalue = enteredvalue;
                },
                updateissuecomment: function () {
                    if (!this.comment) {
                        swalAlert('Comment field is empty.');
                        return;
                    }
                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        Comment: this.comment
                    };
                    var url = '/QualityModuleWorkflow/UpdateIssueComment';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                showToast(res.message, 'success');
                                fnUpdateVueProps(res);
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Marking Issue as Not Fixed';
                            swalAlert(message);
                        });
                },
                onresetclick: function (event) {
                    this.$emit('onresetclick', this.projectsheetqualitymoduledetailid);
                },
                checkinrepair: function () {
                    this.ischeckedinrepair = !this.ischeckedinrepair;
                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        Comment: this.comment
                    };
                    var url = '/QualityModuleWorkflow/MarkQuestionAsInRepair';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                showSuccessToast(res.message, 'success');
                                fnUpdateVueProps(res);
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Fixing Issue';
                            swalAlert(message);
                        });
                },
                repair: function (event) {
                    if (event.target.checked) {
                        this.isrepaired = true;
                        this.showadjustmentrootcausemodal = true;
                    } else {
                        this.showissuenotfixedmodal = true;
                        //this.markquestionasnotfixed();
                    }
                },
                //markquestionasnotfixed: function () {
                //    var entity = {
                //        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                //        Comment: this.comment
                //    };
                //    var url = '/QualityModuleWorkflow/MarkQuestionAsNotFixed';
                //    postRequest(url, JSON.stringify(entity))
                //        .then(function (res) {
                //            if (res.success) {
                //                showToast(res.message, 'success');
                //                fnUpdateVueProps(res);
                //            } else {
                //                swalAlert(res.message);
                //            }
                //        })
                //        .fail(function (err) {
                //            var message = 'Error Marking Issue as Not Fixed';
                //            swalAlert(message);
                //        });
                //},
                onmodalclose: function (isprimaryaction) {
                    if (!isprimaryaction) {
                        this.isrepaired = false;
                    }
                    this.showadjustmentrootcausemodal = false;
                    this.showissuenotfixedmodal = false;
                    this.showuploadoptions = false;
                    this.loadcameramodal = false;
                },
                validateAnswer: function () {
                    this.iscommentrequired = false;
                    this.ispicklistrequired = false;
                    switch (this.question.QuestionType) {
                        case 'Input Value with Range':
                            //if (this.enteredvalue > this.question.LowerLimit && this.enteredvalue < this.question.UpperLimit) {
                            //    this.iscommentrequired = false;
                            //    isvalid = true;
                            //} else {
                            //    this.iscommentrequired = true;
                            //}
                            break;
                        case 'Pass / Fail':
                            if (this.qualitycheckresultid === this.passedqualitycheckresultid) {
                                this.iscommentrequired = false;
                                isvalid = true;
                            } else {
                                this.iscommentrequired = true;
                            }
                            break;
                        case 'Pass / Fail with Input Box':
                            if (this.qualitycheckresultid === this.passedqualitycheckresultid) {
                                this.iscommentrequired = false;
                                isvalid = true;
                            } else {
                                this.iscommentrequired = true;
                            }
                            break;
                        case 'Pass / Fail - Pick Multiple':
                            if (this.qualitycheckresultid === this.passedqualitycheckresultid) {
                                this.iscommentrequired = false;
                                this.ispicklistrequired = false;
                                isvalid = true;
                            } else {
                                //this.iscommentrequired = true;
                                this.ispicklistrequired = true;
                            }
                            break;

                    }
                },
                verify: function (event) {
                    var ProjectSheetId = vm.projectinfo.projectsheetid;
                    var ProjectSheetQualityModuleId = this.question.ProjectSheetQualityModuleId;
                    var UserId = vm.user.userId;
                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        Comment: this.comment,
                        EnteredValue: this.enteredvalue,
                        QualityCheckResultId: this.qualitycheckresultid,
                        PicklistIds: this.picklistids,
                        ProjectSheetId: ProjectSheetId,
                        UserId: UserId,
                        ProjectSheetQualityModuleId: ProjectSheetQualityModuleId
                    };
                    var url = '/QualityModuleWorkFlow/MarkQuestionAsVerified';
                    if (event.target.checked) {
                        this.validateAnswer();
                        if (this.iscommentrequired && !entity.Comment) {
                            this.isverified = false;
                            swalAlert('Comment is required');
                        } else if (this.ispicklistrequired && !entity.PicklistIds.length) {
                            this.isverified = false;
                            swalAlert('Select at least one Picklist');
                        } else {
                            postRequest(url, JSON.stringify(entity))
                                .then(function (res) {
                                    if (res.success) {
                                        //showSuccessToast(res.message, 'success');
                                        swal({
                                            type: 'success',
                                            text: res.message,
                                            timer: 3000,
                                            showConfirmButton: false
                                        });
                                        fnUpdateVueProps(res);
                                    } else {
                                        this.isverified = false;
                                        swalAlert(res.message);
                                        fnUpdateVueProps(res);
                                    }
                                })
                                .fail(function (err) {
                                    var message = 'Error Marking the Issue as Verified';
                                    this.isverified = false;
                                    swalAlert(message);
                                });
                        }

                    }


                },

                movetoissueremaining: function (event) {

                    // var recheckStationId =  this.getRecheckStationId(projectSheetId);
                    var ProjectSheetQualityModuleId = this.question.ProjectSheetQualityModuleId;
                    var projectSheetId = vm.projectinfo.projectsheetid;
                    var userId = vm.user.userId;


                    // console.log(event.target.checked);
                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        Comment: this.comment,
                        EnteredValue: this.enteredvalue,
                        QualityCheckResultId: this.qualitycheckresultid,
                        PicklistIds: this.picklistids,
                        userId: userId,
                        projectSheetId: projectSheetId,
                        projectSheetQualityModuleId: ProjectSheetQualityModuleId,
                        //stationId: recheckStationId,
                    };

                    var url = '/QualityModuleWorkFlow/MarkCheckAtFinalQuestionAsNotMoved';
                    if (!event.target.checked) {
                        this.validateAnswer();

                        postRequest(url, JSON.stringify(entity))
                            .then(function (res) {
                                if (res.success) {
                                    //showSuccessToast(res.message, 'success');
                                    swal({
                                        type: 'success',
                                        text: "Issue has been removed from Check at Final Tab",
                                        timer: 3000,
                                        showConfirmButton: false
                                    });
                                    fnUpdateVueProps(res);
                                } else {
                                    this.isverified = false;
                                    swalAlert(res.message);
                                    fnUpdateVueProps(res);
                                }
                            })
                            .fail(function (err) {
                                var message = 'Error Marking the question as check at final';
                                this.isverified = false;
                                swalAlert(message);
                            });

                    }
                },
                startimageupload: function (event) {
                    //this.showImage = !this.showImage;
                    //if (this.showImage) {
                    if (location.protocol === 'https:') {
                        // show an option to open camera or upload image
                        this.showuploadoptions = true;
                    }

                    if (location.protocol === 'http:') {
                        // allow user to upload image
                        this.$refs.file.click();

                        //// Test Camera
                        //this.showuploadoptions = true;
                    }
                    //}
                },
                onfilechange: function (event) {
                    this.showuploadoptions = false;
                    var file = event.target.files[0];
                    if (file) {
                        var filename = file.name;
                        var fileExtension = filename.substr(filename.lastIndexOf('.') + 1).toLowerCase();
                        if (!validImageExtensions.includes(fileExtension)) {
                            swalAlert("Image File is not valid");
                            return;
                        }
                        var formData = new FormData();
                        formData.append('file', file);
                        formData.append('id', this.projectsheetqualitymoduledetailid);

                        $.ajaxSetup({
                            beforeSend: function (xhr) {
                                xhr.setRequestHeader('userid', vm.user.userId);
                                xhr.setRequestHeader('username', vm.user.username);
                            }
                        });

                        var url = '/QualityModuleWorkflow/UploadIssueImage';
                        $.ajax({
                            url: url,
                            type: 'Post',
                            contentType: false,
                            processData: false,
                            data: formData
                        }).done(function (response) {
                            if (response.success) {
                                showToast(response.message, 'success');
                                fnUpdateVueProps(response);
                            } else {
                                swalAlert(response.message);
                            }
                        }).fail(function (err) {
                            var message = 'Error Uploading Image';
                            swalAlert(message);
                        }).always(function () {
                            console.log('Always method called');
                        });
                    }
                },

                OnPrintIssuePDF: function () {
                    var projectNumber = fnGetProjectNumber();
                    var qualityModuleId = fnGetQualityModuleId();

                    $.get('/QualityModuleWorkflow/GetIssueRemainingPDF', { projectNumber: projectNumber, qualityModuleId: qualityModuleId })
                        .done(function (response) {
                            //window.open('@Url.Content(val.FileUrl)', '_blank', 'scrollbars=1,height=600,width:800')
                            //window.open("data:application/pdf;base64, " + response, '_blank', 'scrollbars=1,height=600,width:800');

                            var base64 = response
                            const blob = base64ToBlob(base64, 'application/pdf');
                            const url = URL.createObjectURL(blob);

                            window.open(url, "_blank", 'scrollbars=1,height=600,width:800');

                            //pdfWindow.document.write("<iframe width='100%' height='100%' src='" + url + "'></iframe>");


                        })
                        .fail(function (error) {
                            alert('err');
                            console.log(error);
                        });

                },

            },
            watch: {
                question: function (newValue, oldValue) {
                    this.projectsheetqualitymoduledetailid = newValue.Id;
                    this.qualitycheckresultid = newValue.QualityCheckResultId;
                    this.enteredvalue = newValue.EnteredValue;
                    this.comment = newValue.Comment;
                }
            },


            mounted() {
                console.log(this.question, "check atquestion");
                console.log("isuservalidqualityinspector", !this.isuservalidqualityinspector);
                console.log("isuserloggedin", !this.isuserloggedin);
                console.log("isrepaired", !this.isrepaired);
                console.log("isverified", this.isverified);
                console.log("user", this.user);
                console.log("isvaliduserloggedin", this.isvaliduserloggedin);
            }
        });

        Vue.component('issue-type', {
            props: ['ininputdisabled', 'question'],
            template: `
                     <div :class="['question-title-wrap']">
                        <div v-if="hasinput" :key="question.QuestionType" :class="['flex-badge']">
                            <div>
                                <p>Old Value</p><span class="badge old-value">{{ question.FailedValue }}</span>
                            </div>
                            <div>
                                <p>New Value</p>
                                <span class="new-value">
                                    <input type="text" readonly
                                        class="form-control test-class"
                                        id="issue-enteredvalue"
                                        :disabled="ininputdisabled" 
                                        v-model="enteredvalue"
                                        v-on:focus="onFocus" />
                                </span>
                            </div>
                            <p v-if="showManualVerificationText" class="manual-verification-warning">**Manual Verification Required</p>
                        </div>

                        <div v-else-if="ispickemultiple">
                            <div class="pick-wrap">
                                <h3>Selected Picklists</h3>
                                <div v-if="ispicklistselected">
                                    <button v-for="item in this.question.ProjectSheetQualityModuleQuestionPickListDTOs" class="btn" 
                                        :disabled="true"
                                        :key="item.PickListId" 
                                        :value="item.PickListId">
                                        {{ item.PicklistName }}
                                    </button>
                                </div>
                                <div v-else>
                                    <h4>No Picklist Selected</h4>
                                </p>
                            </div>
                        </div>
                    </div>
                `,
            data: function () {
                return {
                    enteredvalue: this.question.InputValue || ''
                };
            },
            computed: {
                showManualVerificationText: function () {
                    return this.question.QuestionType === questionType.passFailWithInput;
                },
                hasinput: function () {
                    if (this.question) {
                        return this.question.QuestionType === 'Input Value with Range' || this.question.QuestionType === 'Pass / Fail with Input Box';
                    } else {
                        return false;
                    }
                },
                ispickemultiple: function () {
                    if (this.question) {
                        return this.question.QuestionType === 'Pass / Fail - Pick Multiple';
                    } else {
                        return false;
                    }
                },
                ispicklistselected: function () {
                    return this.question.ProjectSheetQualityModuleQuestionPickListDTOs.length;
                }
            },
            methods: {
                onFocus: function (event) {
                    var this$ = this;
                    var maxInteger = 8,
                        maxFractional = 4,

                        regex = new RegExp(`([+-]?\\d{${maxInteger}}(?:\\.\\d{0,${maxFractional}})?)`);
                    $(event.target).keyboard({
                        layout: 'custom',
                        customLayout: {
                            'normal': [
                                '7 8 9 {b}',
                                '4 5 6 {clear}',
                                '1 2 3 {c}',
                                '0 {dec} {empty} {a}'
                            ]
                        },
                        restrictInput: true,
                        change: function (e, keyboard, el) {
                            var change,
                                val = keyboard.$preview.val().replace(/[^\d-.]/g, ''),
                                c = $.keyboard.caret(keyboard.$preview),
                                start = c.start,
                                end = c.end,
                                restrict = val.match(regex);
                            if (restrict) {
                                restrict = restrict.slice(1).join('');
                            } else {
                                restrict = val;
                            }
                            keyboard.$preview.val(restrict);
                            change = restrict.length - val.length;
                            start += change;
                            end += change;
                            $.keyboard.caret(keyboard.$preview, start, end);
                            // enable/disable decimal key as needed
                            keyboard.checkDecimal();
                        },
                        beforeClose: function (e, keyboard, el) {
                            this$.inputvalue = e.target.value;
                            this$.$emit('onInputChange', this$.inputvalue);
                            //event.target.readOnly = true;
                        }
                    });
                    $(event.target).getkeyboard().reveal();
                    //event.target.readOnly = false;

                    //$(event.target).keyboard({
                    //    layout: 'num',
                    //    beforeClose: function (e, keyboard, el) {
                    //        this$.inputvalue = e.target.value;
                    //        this$.$emit('onInputChange', this$.inputvalue);
                    //    }
                    //});
                }
            }
        });

        // Modal to Select Adjustment Root Cause on Marking Question as Repair
        Vue.component('adjustment-root-cause-modal', {
            props: ['show', 'isuserloggedin', 'projectsheetqualitymoduledetailid', 'comment', 'adjustmentrootcauses'],
            template: `
                <transition name="modal">
                    <div class="modal-mask" v-show="show">
                        <div class="modal-container content-modal">
                            <div class="issue-modal-header">
                                <h3 class="text-center label-border form-label"">Adjustment Root Cause</h3>
                            </div>
                            <div class="issue-modal-body">
                                <div class="pick-wrap">
                                    <button v-for="item in adjustmentrootcauses" class="btn" 
                                        :key="item.Id" 
                                        :value="item.Id"
                                        :class="{'selected': (item.Id === selectedcauseid)}"
                                        v-on:click="onAdjustmentRootCauseSelect">
        
                                        {{ item.Name }}
                                    </button>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button class="modal-default-button adjustment-btn-confirm" v-on:click="fixIssue()">
                                    OK
                                </button>
                                <button class="modal-default-button adjustment-btn-cancel" v-on:click="close">
                                    Cancel
                                </button>
                            </div>
                        </div>
                    </div>
                </transition>
            `,
            data: function () {
                return {
                    selectedcauseid: ''
                };
            },
            methods: {
                fixIssue: function () {
                    var this$ = this;
                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        AdjustmentRootCauseId: this.selectedcauseid,
                        Comment: this.comment
                    };
                    var url = '/QualityModuleWorkflow/MarkQuestionAsFixed';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                showToast(res.message, 'success');
                                this$.$emit('close', true);
                                fnUpdateVueProps(res);
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Fixing Issue';
                            swalAlert(message);
                        });

                },
                onAdjustmentRootCauseSelect: function (event) {
                    this.selectedcauseid = event.target.value;
                },
                close: function (event) {
                    this.selectedcauseid = '';
                    this.$emit('close', false);
                }
            }
        });

        // Modal to add comment on Marking Question as Not Fixed
        Vue.component('mark-issue-as-not-fixed-modal', {
            props: ['show', 'isuserloggedin', 'projectsheetqualitymoduledetailid'],
            template: `
                <transition name="modal">
                    <div class="modal-mask" v-show="show">
                        <div class="modal-container content-modal">
                            <div class="issue-modal-header">
                                <h3 class="text-center label-border form-label"">Comment</h3>
                            </div>
                            <div class="issue-modal-body">
                               
                             <textarea class="form-control" placeholder="Comment"
                                readonly
                                id="issue-comment"
                                :value="comment"
                                v-on:focus="onFocus">
                            </textarea>

                            </div>
                            <div class="modal-footer">
                                <button class="modal-default-button adjustment-btn-confirm" v-on:click="savecomment()">
                                    OK
                                </button>
                                <button class="modal-default-button adjustment-btn-cancel" v-on:click="close">
                                    Cancel
                                </button>
                            </div>
                        </div>
                    </div>
                </transition>
            `,
            data: function () {
                return {
                    comment: ''
                };
            },
            methods: {
                onFocus: function (event) {
                    var this$ = this;
                    $(event.target).keyboard({
                        beforeClose: function (e, keyboard, el) {
                            this$.comment = e.target.value;
                            $(event.target).css("font-size", "");
                            //event.target.readOnly = true;
                        }
                    });

                    $(event.target).getkeyboard().reveal();
                    keyboardScreeLayout_Comment(event.target);
                    //setTimeout(function () {
                    //    event.target.readOnly = false;
                    //}, 1000)

                },
                savecomment: function () {
                    // Need to call MarkIssuseAsNotFixed Endpoint
                    var this$ = this;
                    if (!this.comment) {
                        swalAlert('Comment field is empty.');
                        return;
                    }
                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        Comment: this.comment
                    };
                    var url = '/QualityModuleWorkflow/MarkQuestionAsNotFixed';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                showToast(res.message, 'success');
                                this$.$emit('close', true);
                                fnUpdateVueProps(res);
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Marking Issue as Not Fixed';
                            swalAlert(message);
                        });
                },
                close: function (event) {
                    this.comment = '';
                    this.$emit('close', false);
                }
            }
        });

        // Modal to Select Options [Take Picture or Upload Image]
        Vue.component('upload-options-modal', {
            props: ['show', 'isuserloggedin', 'projectsheetqualitymoduledetailid'],
            template: `
                <transition name="modal">
                    <div class="modal-mask" v-show="show">
                        <div class="modal-container content-modal" :class="cameramode">
                            <div class="issue-modal-header">
                                <h3 class="text-center label-border form-label"">Photo Upload Options</h3>
                            </div>
                            <div class="issue-modal-body">

                                <input type="file" ref="file" style="display: none" v-on:change="onfilechange">
                                <div v-if="mediadeviceslist.length"  class="camera-radio-wrap">
                                    <label class="radio-wrap" v-for="item in mediadeviceslist">  {{ item.label }}                                  
                                        <input 
                                            :id="item.deviceId"
                                            :value="item.deviceId"
                                            v-model="selectedMediaDevice"
                                            v-on:change="loadcamera"
                                            type="radio"
                                        />
                                        <span class="checkmark"></span>
                                    </label>
                                </div>
                                <button :class="['btn-select-image']"  v-on:click="loadcamera">Capture Image</button> 
                                <button :class="['btn-select-image']"  v-on:click="$refs.file.click()">Upload Image</button>

                                

                                <div v-show="showcamerawindow">
                                    <video ref="video" id="video" v-show="!isimagecaptured" width="640" height="420" autoplay></video>
                                    <canvas ref="canvas" id="canvas" v-show="isimagecaptured" width="640" height="420"></canvas>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button id="snap" :class="['btn-cancel']" v-if="showcamerawindow && !isimagecaptured" v-on:click="capture()">Capture</button>
                                <button id="snap" :class="['btn-cancel']" v-if="showcamerawindow && isimagecaptured" v-on:click="isimagecaptured = !isimagecaptured">Try Another</button>
                                <button id="snap" :class="['btn-cancel']" v-if="showcamerawindow && isimagecaptured" v-on:click="save()">Save</button>
                                <button class="modal-default-button adjustment-btn-cancel" v-on:click="close">
                                    Cancel
                                </button>
                            </div>
                        </div>
                    </div>
                </transition>
            `,
            data: function () {
                return {
                    showcamerawindow: false,
                    isimagecaptured: false,
                    mediaTracks: [],
                    mediadeviceslist: [],
                    selectedMediaDevice: ''
                };
            },
            computed: {
                cameramode: function () {
                    return {
                        'camera-mode': this.showcamerawindow || this.isimagecaptured
                    };
                }
            },
            methods: {
                loadcamera: function () {
                    //if (!this.selectedMediaDevice) {
                    //    this.selectedMediaDevice = this.mediadeviceslist[0].deviceId;
                    //}
                    //var videoConstraints = {
                    //    //facingMode: "environment"
                    //    deviceId: this.selectedMediaDevice
                    //};

                    var videoConstraints = {};
                    if (this.selectedMediaDevice === "") {
                        videoConstraints.facingMode = "environment";
                    } else {
                        videoConstraints.deviceId = { exact: this.selectedMediaDevice };
                    }
                    const constraints = {
                        video: videoConstraints,
                        audio: false
                    };

                    var this$ = this;
                    this.showcamerawindow = true;
                    this.isimagecaptured = false;
                    this.video = this.$refs.video;
                    if (navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
                        navigator.mediaDevices.getUserMedia(constraints)
                            .then(function (stream) {
                                this$.mediaTracks = stream.getTracks();
                                this$.video.srcObject = stream;
                            }).catch(function (e) {
                                console.log(e.name + ": " + e.message);
                            });
                    }
                },
                capture() {
                    this.isimagecaptured = true;
                    this.canvas = this.$refs.canvas;
                    this.canvas.getContext("2d").drawImage(this.video, 0, 0, 640, 420);
                },
                save: function () {
                    var this$ = this;
                    this.isimagecaptured = false;
                    var entity = {
                        ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid,
                        Base64String: this.canvas.toDataURL("image/png")
                    };
                    var url = '/QualityModuleWorkflow/SaveIssueImage';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                this$.close();
                                showToast(res.message, 'success');
                                fnUpdateVueProps(res);
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Uploading Image';
                            swalAlert(message);
                        });
                },
                onfilechange: function (event) {
                    var this$ = this;
                    var file = event.target.files[0];
                    if (file) {
                        var filename = file.name;
                        var fileExtension = filename.substr(filename.lastIndexOf('.') + 1).toLowerCase();
                        if (!validImageExtensions.includes(fileExtension)) {
                            swalAlert("Image File is not valid");
                            return;
                        }
                        var formData = new FormData();
                        formData.append('file', file);
                        formData.append('id', this.projectsheetqualitymoduledetailid);

                        $.ajaxSetup({
                            beforeSend: function (xhr) {
                                xhr.setRequestHeader('userid', vm.user.userId);
                                xhr.setRequestHeader('username', vm.user.username);
                            }
                        });

                        var url = '/QualityModuleWorkflow/UploadIssueImage';
                        $.ajax({
                            url: url,
                            type: 'Post',
                            contentType: false,
                            processData: false,
                            data: formData
                        }).done(function (response) {
                            if (response.success) {
                                this$.close();
                                showToast(response.message, 'success');
                                fnUpdateVueProps(response);
                            } else {
                                swalAlert(response.message);
                            }
                        }).fail(function (err) {
                            var message = 'Error Uploading Image';
                            swalAlert(message);
                        }).always(function () {
                            console.log('Always method called');
                        });
                    }
                },
                stopMediaTracks: function (tracks) {
                    tracks.forEach(track => {
                        track.stop();
                    });
                },
                close: function () {
                    if (this.mediaTracks.length) {
                        this.stopMediaTracks(this.mediaTracks);
                    }
                    this.showcamerawindow = false;
                    this.isimagecaptured = false;
                    this.$emit('close', false);
                }
            },
            mounted: function () {
                var this$ = this;
                if (navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
                    navigator.mediaDevices.enumerateDevices()
                        .then(function (devices) {
                            devices.forEach(mediaDevice => {
                                if (mediaDevice.kind === "videoinput") {
                                    var obj = {
                                        deviceId: mediaDevice.deviceId,
                                        groupId: mediaDevice.groupId,
                                        label: mediaDevice.label
                                    };
                                    this$.mediadeviceslist.push(obj);
                                }
                            });
                        });
                }
            }
        });

        // Component to display list of issue images in Issues list
        Vue.component('issue-images', {
            template: `
                <div>
                    <div :class="['issue-images-list']" v-if="question.ProjectSheetQualityModuleQuestionIssueImagesDTOs.length">
<!--
                        <div 
                            v-for="(item, i) in question.ProjectSheetQualityModuleQuestionIssueImagesDTOs"
                            v-on:click="onimageclick(i)"
                            :key="item.ImageUrl"
                            :style="{ backgroundImage: 'url(' + item.ImageUrl + ')' }"
                        >
-->
                        <div 
                            v-for="(item, i) in question.ProjectSheetQualityModuleQuestionIssueImagesDTOs"
                            v-on:click="onimageclick(i)"
                            :key="item.ImageUrl"
                        >
                            <img :src="item.ImageUrl"/>
                        </div>
                    </div>

                    <issue-images-slideshow :images="question.ProjectSheetQualityModuleQuestionIssueImagesDTOs" :index="index" v-on:close="index = null"></issue-images-slideshow>
                
                </div>
            `,
            props: ['question'],
            data: function () {
                return {
                    index: null
                };
            },
            methods: {
                onimageclick: function (i) {
                    this.index = i;
                }
            }
        });

        // Component to Display issue images in slide show
        Vue.component('issue-images-slideshow', {
            props: ['index', 'images'],
            template: `
                <transition name="modal">
                    <div class="modal-mask" v-if="imgIndex !== null">
                        <div class="modal-container content-modal issue-img-modal">
                            <button class="issue-modal-close" @click="close">&times;</button>

                            <button class="issue_image_prev" v-if="isMultiple" @click.stop="onPrev">&lsaquo;</button>

                            <div class="issue-image-gallery-container">
                                <div 
                                    v-if="images.length"
                                    v-for="(item, i) in images"
                                    :key="item.ImageUrl"
                                    v-if="imgIndex === i">
                                    <img :src="item.ImageUrl" />
                                </div>
                            </div>

                            <button class="issue_image_next" v-if="isMultiple" @click.stop="onNext">&rsaquo;</button>
                        </div>

                    </div>
                </transition>
            `,
            data: function () {
                return {
                    imgIndex: this.index
                };
            },
            computed: {
                isMultiple: function () {
                    return this.images.length;
                }
            },
            watch: {
                index: function (val) {
                    this.imgIndex = val;
                }
            },
            methods: {
                close: function () {
                    this.imgIndex = null;
                    this.$emit("close");
                },
                onPrev() {
                    if (this.imgIndex === null) return;
                    if (this.imgIndex > 0) {
                        this.imgIndex--;
                    } else {
                        this.imgIndex = this.images.length - 1;
                    }
                    //this.updateThumbails();
                },
                onNext() {
                    if (this.imgIndex === null) return;
                    if (this.imgIndex < this.images.length - 1) {
                        this.imgIndex++;
                    } else {
                        this.imgIndex = 0;
                    }
                    //this.updateThumbails();
                }
            }
        });

        // Skipped Questions Components
        Vue.component('skipped-questions', {
            props: ['isuserloggedin', 'question', 'user'],
            template: `
                <div class="question-title-wrap" 
                        v-on:click.prevent="answer">
                    <h4 class="question-title">
                        {{ question.Question }}
                    </h4>
                </div>
            `,
            methods: {
                answer: function (event) {
                    this.$emit('onskippedquestionselect', this.question);
                }
            },
            mounted() {
                console.log(this.question, "skip question");
                console.log("isuservalidqualityinspector", !this.isuservalidqualityinspector);
                console.log("isuserloggedin", !this.isuserloggedin);
                console.log("isrepaired", !this.isrepaired);
                console.log("isverified", this.isverified);
                console.log("user", this.user);
            },
        });

        // Resolved Questions Components
        Vue.component('resolved-questions', {
            props: ['qualitymodulename', 'question', 'isuserloggedin', 'isuserqaadmin', 'qualitymodulename', 'user'],
            template: `
                <div>
                    <div class="question-title-wrap">
                        <h4 class="question-title">{{ question.Question }}</h4>
                    </div>
                    <div class="flex-grid">
                        <div class="content-left">
                            <textarea class="form-control" placeholder="Comment" 
                                readonly
                                :disabled="true"
                                :value="comment">
                            </textarea>

                            <issue-images
                                :question="question">
                            </issue-images>

                            <issue-type v-if="question.QuestionType !== 'Pass / Fail'" 
                                :ininputdisabled='true'
                                :question="question">
                            </issue-type>

                            <div class="flex-grid">
                                <div class="user-detail-left">
                                    <label>QA Inspector</label>
                                    <span> <img src="/Content/img/dashboard-icons/ico-user.svg" alt="icon" /> </span> 
                                    {{ question.QualityInspectorName }}
                                </div>
                                <div class="user-detail-right">
                                    <label>Repair Person</label> 
                                    <span> <img src="/Content/img/dashboard-icons/ico-user.svg" alt="icon" /> </span>
                                    {{ question.QualityRepairPersonName }}
                                </div>
                            </div>

                            
                        </div>

                        <div class="content-right">
                            <div class="status flex-grid">
                                <span class="label label-red">{{ question.QualityCheckResultName }}</span>
                                <span class="label label-blue">{{ getInspectionDate(question.InspectedDateTime) }}</span>
                            </div>

                            <h2 :class="['repair-inspector-label']">Repair Status</h2>
                            <div class="flex-label-wrap">
                                <label class="switch" >
                                    <input type="checkbox" 
                                        :disabled="true"
                                        :value="ischeckedinrepair"
                                        :checked="ischeckedinrepair">
                                    <span class="slider round"></span>
                                </label> <small>{{ ischeckedinrepair ? 'Checked in Repair' : 'Not Checked In' }}</small>
                            </div>
                            <div class="flex-label-wrap">
                                <label class="switch" >
                                    <input type="checkbox" 
                                        :disabled="true"
                                        :value="isrepaired"
                                        :checked="isrepaired">
                                    <span class="slider round"></span>

                                </label> <small>{{ isrepaired ? 'Repaired' : 'Not Repaired' }}</small>
                                         
                            </div>
                               
                           
                            <h2 :class="['repair-inspector-label']">QA Inspector Verify</h2>
                            <div class="flex-label-wrap">
                                <label class="switch">
                                    <input type="checkbox" 
                                        :disabled="isUserValidToMakeNotVerify"
                                        :value="isverified"
                                        :checked="isverified"
                                        v-on:change="makeNotVerify">
                                    <span class="slider round red"></span>
                                </label> <small>{{ isverified ? 'Verified' : 'Verification Pending' }}</small>
                            </div>
                        </div>
                    </div>
                </div>
            `,
            data: function () {
                return {
                    projectsheetqualitymoduledetailid: this.question.Id,
                    qualitycheckresultid: this.question.QualityCheckResultId,
                    enteredvalue: this.question.EnteredValue,
                    comment: this.question.Comment
                };
            },
            computed: {
                picklistids: function () {
                    return this.question.ProjectSheetQualityModuleQuestionPickListDTOs.map(function (item) {
                        return item.PickListId;
                    }) || [];
                },
                ischeckedinrepair: function () {
                    return this.question.QualityRepairPersonId !== null;
                },
                isrepaired: function () {
                    return this.question.IsFixed;
                },
                RepairCount: function () {
                    return this.question.RepairCount;
                },
                isverified: function () {
                    return this.question.IsVerified;
                },
                isuserQAUndoVerified: function () {
                    if (vm.user) {
                        let result = (vm.user.modules.includes('QAUndoVerification') || vm.user.modules.includes('QAAdmin'));
                        return result;
                    } else {
                        return false;
                    }
                },

                isUserValidToMakeNotVerify: function () {
                    var result = (!vm.isuserloggedin
                        || !this.isuserQAUndoVerified
                    );
                    return result;
                },
            },
            methods: {
                getInspectionDate: function (str) {
                    if (str) {
                        var len = str.length;
                        var dateStr = str.substring(6, len - 2);
                        var date = new Date(+dateStr);

                        var year = date.getFullYear();
                        var month = date.getMonth() + 1;
                        var day = date.getDate();
                        return day + '/' + month + '/' + year;
                    }
                },
                makeNotVerify: function (event) {
                    var projectSheetId = vm.projectinfo.projectsheetid;
                    var projectSheetQualityModuleId = this.question.ProjectSheetQualityModuleId;
                    var userId = vm.user.userId;
                    if (event.target.checked == false) {

                        // make unverified
                        postRequest("/QualityModuleWorkFlow/MarkQuestionAsNotVerified", JSON.stringify({ ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid, projectSheetId: projectSheetId, userId: userId, projectSheetQualityModuleId: projectSheetQualityModuleId }))
                            .then(function (res) {
                                if (res.success) {
                                    //showSuccessToast(res.message, 'success');
                                    swal({
                                        type: 'success',
                                        text: res.message,
                                        timer: 3000,
                                        showConfirmButton: false
                                    });
                                    event.target.checked = true;
                                    fnUpdateVueProps(res);
                                } else {

                                    event.target.checked = true;
                                    swalAlert(res.message);
                                    fnUpdateVueProps(res);
                                }
                            })
                            .fail(function (err, x, y) {

                                var message = '';
                                if (err.status == 530) {
                                    message = 'Error Marking the Issue as Not Verified, User Not LoggedIn.';
                                }
                                else {
                                    message = 'Error Marking the Issue as Not Verified';
                                }

                                swalAlert(message);
                                event.target.checked = true;
                            });


                    }

                },

            },

            makeCheckAtFinalNotMoved: function (event) {

                if (event.target.checked == false) {

                    // make unverified
                    postRequest("/QualityModuleWorkFlow/MarkCheckAtFinalQuestionAsNotMoved", JSON.stringify({ ProjectSheetQualityModuleDetailId: this.projectsheetqualitymoduledetailid }))
                        .then(function (res) {
                            if (res.success) {
                                //showSuccessToast(res.message, 'success');
                                swal({
                                    type: 'success',
                                    text: res.message,
                                    timer: 3000,
                                    showConfirmButton: false
                                });
                                fnUpdateVueProps(res);
                            } else {

                                event.target.checked = true;
                                swalAlert(res.message);
                                fnUpdateVueProps(res);
                            }
                        })
                        .fail(function (err, x, y) {

                            var message = '';
                            if (err.status == 530) {
                                message = 'Error Marking the question as Not Check At Final, User Not LoggedIn.';
                            }
                            else {
                                message = 'Error Marking the Issue as Not Check At Final';
                            }

                            swalAlert(message);
                            event.target.checked = true;
                        });
                }

            },

            watch: {
                question: function (newValue, oldValue) {
                    this.projectsheetqualitymoduledetailid = newValue.Id;
                    this.qualitycheckresultid = newValue.QualityCheckResultId;
                    this.enteredvalue = newValue.EnteredValue;
                    this.comment = newValue.Comment;
                }
            },

            mounted() {
                console.log(this.question, "Resolve question");
                console.log("isuservalidqualityinspector", !this.isuservalidqualityinspector);
                console.log("isuserloggedin", !this.isuserloggedin);
                console.log("isrepaired", !this.isrepaired);
                console.log("isverified", this.isverified);
                console.log("user", this.user);
            }
        });

        // Search Questions Components
        Vue.component('search-questions', {
            props: ['isuserloggedin', 'question', 'user'],
            template: `
                <div class="question-title-wrap" 
                        v-on:click.prevent="answer">
                    <h4 class="question-title">
                        {{ question.Question }}
                    </h4>
                </div>
            `,
            methods: {
                answer: function (event) {
                    this.$emit('onskippedquestionselect', this.question);
                }
            },


        });


    };

    var keyboardScreeLayout_Comment = function (targetedElement) {

        $('div.ui-keyboard-preview-wrapper').wrap("<div id='new-keybord-commentLayout' class='row' style='display:flex;'></div>");
        $('div.ui-keyboard-preview-wrapper').addClass("col-md-8").css("width", "90%");
        //$('div.ui-keyboard-preview-wrapper input[type="text"]').css("background-color", "black");

        $('div.ui-keyboard-preview-wrapper input.ui-keyboard-preview').css("font-size", "x-large");


        var checked = "checked";
        var dd = '<label class="labelKeyboard">KEYBOARD</label> <hr/> ';

        //dd += '<span style="color: white;font-family: Helvetica;font-weight: 700;">On</span> ';
        //dd += '<label class="switchk">';
        //dd += '<input id="checkbox-switch-keyboard"  type="checkbox" style="opacity:0; min-height:0; display: none;" ' + checked + ' >';
        //dd += '<span></span> </label> <span style="color: white;font-family: Helvetica;font-weight: 700;">Off</span>';

        dd += '<div class="flex-label-wrap" style="padding: 1px 50px 1px 50px;"> <small style="color:white;">On</small>';
        dd += '<label class="switch" style="margin-left: 10px;"> <input id="checkbox-switch-keyboard" type="checkbox" value=""> <span class="slider round red"></span></label>';
        dd += '<small style="color:white;">Off</small></div>';

        dd += ' <div id="divKeyboardAcceptCancel">';
        //dd += '<button type="button" id="btn_offkeyboard_accept" style="display:none; padding: 4px 15px; border: none;background-color: #5cc554;color: #ffffff;border-radius: 5px;margin-top: 0px;" class="pull-left">Accept</button>';
        //dd += '<button type="button" id="btn_offkeyboard_cancel" style="display:none; padding: 4px 15px; border: none;background-color: #e53030;color: #ffffff;border-radius: 5px;margin-top: 0px;"class="pull-right">Cancel</button>';
        dd += '<button style="display:none;" id="btn_offkeyboard_accept" class="btnKeyboardAccept pull-left">Accept</button>';
        dd += '<button style="display:none;" id="btn_offkeyboard_cancel" class="btnKeyboardCancel pull-right">Cancel</button>';
        dd += '</div>'

        let switchHtml = `<div class="col-md-4" style = "width: 15%; margin-left:1px;" > ` + dd + '</div>';


        $('#new-keybord-commentLayout').append(switchHtml);

        $("#checkbox-switch-keyboard").on("change", function () {

            if (!this.checked) {
                //screen keyboard

                // default behavior , make ui-keyboard-keyset-normal shown
                $("div.ui-keyboard-keyset.ui-keyboard-keyset-normal").show();
                // default behavior , make ui-keyboard-keyset-shift not showing
                $("div.ui-keyboard-keyset.ui-keyboard-keyset-shift").hide();

                $('div.ui-keyboard-preview-wrapper textarea,input.ui-keyboard-preview').attr('readonly', true);
                $('div.ui-keyboard-preview-wrapper textarea,input.ui-keyboard-preview').off('keypress keyup');

                $("#btn_offkeyboard_accept,#btn_offkeyboard_cancel").hide();
                $("#btn_offkeyboard_accept").off('click');
                $("#btn_offkeyboard_cancel").off('click');
            }
            else {
                // physical keyboard

                // hide both normal and shift keyboard layout
                $("div.ui-keyboard-keyset").hide();

                $('div.ui-keyboard-preview-wrapper textarea,input.ui-keyboard-preview').attr('readonly', false);
                // $('div.ui-keyboard-preview-wrapper textarea').off('keyup').on('keyup', offScreenKeybord_KeyupEvent(targetedElement));
                $('div.ui-keyboard-preview-wrapper textarea,input.ui-keyboard-preview').on('keypress', function (e) {

                    if (e.keyCode == 13) {
                        // when enter is pressed , stop auto submit ajax call
                        e.preventDefault();
                        let previousValue = $(this).val();
                        $(this).val(previousValue + '\n');

                        return false;
                    }
                });
                $('div.ui-keyboard-preview-wrapper textarea').on('keyup', function (e) {

                    if (e.keyCode == 20) {
                        //If caps lock is pressed, auto screenkeyboard will appear 
                        // e.preventDefault();
                        $("div.ui-keyboard-keyset").hide();
                        return false;
                    }

                });

                $("#btn_offkeyboard_accept,#btn_offkeyboard_cancel").show();

                $("#btn_offkeyboard_accept").off('click').on('click', function (e) {

                    $(targetedElement).getkeyboard().accept();

                });
                $("#btn_offkeyboard_cancel").off('click').on('click', function (e) {


                    $('div.ui-keyboard-preview-wrapper textarea,input.ui-keyboard-preview').val('');

                    $('#checkbox-switch-keyboard').click();

                    $(targetedElement).getkeyboard().close();
                    // $(targetedElement).getkeyboard().toggle();


                });

                /*$(targetedElement)*/
            }
        })

        $('div.ui-keyboard-preview-wrapper textarea,input.ui-keyboard-preview').attr('readonly', true);
    }

    var createVueInstance = function () {
        vm = new Vue({
            el: '#quality-module-app',
            data: {
                isuserloggedin: false,
                hasanyissues: false,
                navigatetoapprovecase : false,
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
                    projectsheetqualitymoduleid: '',
                    projectsheetqualitymoduledetailid: '',
                    qualitymoduleid: '',
                    qualitymodulename: qualityModuleTitle,
                    finalapproveddate: null,
                    finalapprovedby: null
                },
                qualitycheckresultoptions: [],
                picklistoptions: [],
                adjustmentrootcauses: [],
                questions: [],
                currentquestionindex: 1,
                isIssuesSection: true,
                isCheckAtFinalSection: false,
                isSkippedSection: false,
                isResolvedSection: false,
                isSearchSection: false,
                searchQuestionArr: [],
                searchQuestionDisplayArr: [],
                returnToAdjustStatus: {
                    IsReturnedToAdjust: false,
                    IsSentBackToRecheck: false
                }
            },
            computed: {
                isuservalidqualityinspector: function () {
                    if (this.user) {
                        if (this.qualitymoduleinfo.qualitymodulename === 'QA Offline') {
                            return this.user.modules.includes('QualityInspection1');
                        } else if (this.qualitymoduleinfo.qualitymodulename === 'QA Final') {
                            return this.user.modules.includes('QualityInspection2');
                        }
                    } else {
                        return false;
                    }
                },
                isstartinspectionbuttondisabled: function () {
                    return !this.isuserloggedin || !this.isuservalidqualityinspector;
                },
                isuserqaadmin: function () {
                    if (this.user) {
                        return this.user.modules.includes('QAAdmin');
                    } else {
                        return false;
                    }
                },
                isvaliduserloggedin: function () {
                    if (this.user) {
                        console.log("QualityInspection1", this.user.modules.includes('QualityInspection1'))
                        console.log("QARepair", this.user.modules.includes('QARepair'))
                        return this.user.modules.includes('QualityInspection1') || this.user.modules.includes('QARepair')
                    }
                    else {
                        return false;
                    }
                },

                questionscount: function () {
                    return this.questions.length || 0;
                },
                correctanswerscount: function () {
                    return this.questions.filter(x => x.QualityInspectorId).length || 0;
                },
                issuescount: function () {
                    return this.questions.filter(x => x.HadIssue).length || 0;
                },
                unresolvedissuescount: function () {
                    //vm.CurrentQuestionIssueRemainingIdArr = [];                    
                    // var IssueQuestions = this.questions.filter(x => x.HadIssue && !x.IsVerified);
                    var IssueQuestions = this.questions.filter(x => x.HadIssue && !x.IsVerified && !x.MovedToCheckInAtFinal);
                    console.log("IssueQuestionsCount", IssueQuestions);
                    //if (IssueQuestions.length) {
                    //    var CurrentQuestionIssueRemainingIds = IssueQuestions.map(x => x.Id);                        
                    //    vm.CurrentQuestionIssueRemainingIdArr = CurrentQuestionIssueRemainingIds;
                    //}

                    return IssueQuestions.length || 0;
                },
                resolvedissuescount: function () {
                    return this.questions.filter(x => x.HadIssue && x.IsVerified).length || 0;
                },
                qualityinspectionstatus: function () {
                    // Use to Determine the quality menu color 
                    var status = '';
                    for (var item in this.questions) {
                        if (this.isqualityinspectionapproved) {
                            // Quality Inspection has been approved
                            status = 'Quality Inspection Approved';
                            break;
                        }
                        if (item.QualityInspectorId === null) {
                            // Quality Inspection has not stsarted yet
                            status = 'Quality Inspection Not Started';
                        } else if (item.HadIssue) {
                            if (item.QualityRepairPersonId) {
                                // Issue raised and issue fixing has started
                                status = 'Quality Inspection Started Without Issue / With Issue And Checked In';
                            } else {
                                // Issue raised and no person has been assigned for fixing
                                status = 'Quality Inspection Started With Issue';
                            }
                        } else {
                            // No Issues in quality inspection
                            status = 'Quality Inspection Started Without Issue / With Issue And Checked In';
                        }
                    }
                    return status;
                },
                isanswered: function () {
                    var obj = this.questions[this.currentquestionindex - 1];
                    if (obj) {
                        return this.questions[this.currentquestionindex - 1].QualityInspectorId !== null;
                    } else {
                        return false;
                    }

                },
                hadissue: function () {
                    var obj = this.questions[this.currentquestionindex - 1];
                    if (obj) {
                        return this.questions[this.currentquestionindex - 1].HadIssue;
                    } else {
                        return false;
                    }
                },
                isverified: function () {
                    var obj = this.questions[this.currentquestionindex - 1];
                    if (obj) {
                        var result = obj.HadIssue && obj.IsVerified == true;
                        return result;
                    } else {
                        return false;
                    }
                },


                success: function () {
                    return (this.isanswered && !this.hadissue) || (this.isanswered && this.hadissue && this.isverified);
                },
                fail: function () {
                    return this.isanswered && this.hadissue && !this.isverified;
                },
                failedquestions: function () {
                    return this.questions.filter(function (item) {
                        return item.HadIssue && !item.IsVerified && !item.MovedToCheckInAtFinal;
                        // return item.HadIssue && !item.IsVerified && !item.AllowCheckInAtFinal;
                    });
                },
                unansweredquestions: function () {
                    return this.questions.filter(function (item) {
                        return item.QualityInspectorId === null;
                    });
                },
                unansweredquestionscount: function () {
                    return this.unansweredquestions.length;
                },
                resolvedquestions: function () {

                    return this.questions.filter(function (item) {
                        return item.QualityInspectorId !== null && item.HadIssue && item.IsVerified;
                    });
                },

                checkatfinal: function () {

                    return this.questions.filter(function (item) {
                        return item.QualityInspectorId !== null && item.MovedToCheckInAtFinal && item.HadIssue && !item.IsVerified;
                    });
                },

                hasanyissue: function () {
                    return this.checkatfinalcount > 0 || this.unansweredquestionscount > 0 || this.unresolvedissuescount > 0;
                },

                resolvedquestionscount: function () {

                    return this.resolvedquestions.length;
                },
                checkatfinalcount: function () {

                    return this.checkatfinal.length;
                },
                getcurrenttab: function () {

                    console.log("Currenttab", fnGetQualityModuleId());
                    return fnGetQualityModuleId();
                },

                areallanswersvalid: function () {
                    var correctAnswersCount = 0;
                    var result = this.questions.map(function (item) {
                        if (item.QualityInspectorId !== null && (!item.HadIssue || (item.HadIssue && item.IsVerified))) {
                            correctAnswersCount++;
                        }
                    }).length === correctAnswersCount;

                    return result;
                },
                isqualityinspectionapproved: function () {
                    return this.qualitymoduleinfo.finalapproveddate !== null;
                },

                searchDatalistquestionlist: function () {
                    return this.searchQuestionArr.filter(function (item) {
                        return item.QualityInspectorId === null;
                    });
                },
                searchquestioncount: function () {
                    return this.searchDatalistquestionlist.length;
                },
                searchquestionlist: function () {
                    return this.searchQuestionDisplayArr.filter(function (item) {
                        return item.QualityInspectorId === null;
                    });
                },


            },
            methods: {
                sethasanyissues(event) {
                    this.hasanyissues = event
                },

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
                                showToast(res.message, 'success');
                                fnUpdateVueProps(res);

                            } else {
                                swal({
                                    type: 'error',
                                    text: res.message,
                                    showConfirmButton: false
                                });
                                // swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Starting Quality Inspection';
                            swalAlert(message);
                        });
                },
                onQuestionTypeChange: function (event) {
                    this.currentquestionindex = +event.target.value;
                },
                changequestion: function (index) {
                    this.currentquestionindex = index;
                },
                onskippedquestionselect: function (entity) {
                    this.currentquestionindex = this.questions.findIndex(function (item) {
                        return item.Id === entity.Id;
                    }) + 1;
                },
                toggleIssueSection: function (sectionType) {
                    if (sectionType === 'issue') {
                        this.isIssuesSection = true;
                        this.isSkippedSection = false;
                        this.isResolvedSection = false;
                        this.isSearchSection = false;
                        this.isCheckAtFinalSection = false;
                    } else if (sectionType === 'skipped') {
                        this.isIssuesSection = false;
                        this.isSkippedSection = true;
                        this.isResolvedSection = false;
                        this.isSearchSection = false;
                        this.isCheckAtFinalSection = false;
                    } else if (sectionType === 'resolved') {
                        this.isIssuesSection = false;
                        this.isSkippedSection = false;
                        this.isResolvedSection = true;
                        this.isSearchSection = false;
                        this.isCheckAtFinalSection = false;
                    }
                    else if (sectionType === 'AllowCheckInAtFinal') {
                        this.isIssuesSection = false;
                        this.isSkippedSection = false;
                        this.isResolvedSection = false;
                        this.isSearchSection = false;
                        this.isCheckAtFinalSection = true;
                    }
                    else {
                        this.isIssuesSection = false;
                        this.isSkippedSection = false;
                        this.isResolvedSection = false;
                        this.isSearchSection = true;
                        this.isCheckAtFinalSection = false;
                    }
                },
                save: function (entity) {
                    console.log("SaveRecord====>", entity);
                    // Used to change the current question index on answering question successfully
                    var this$ = this;
                    var url = '/QualityModuleWorkflow/RecordAnswer';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                showToast(res.message, 'success');
                                fnUpdateVueProps(res);

                                // Increase the CurrentQuestionIndex by 1 only if the current question is not the last one
                                if (this$.currentquestionindex !== this$.questionscount) {
                                    this$.currentquestionindex += 1;
                                }
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Saving Answer';
                            swalAlert(message);
                        });
                },
                approve: function (entity) {

                    var url = '/QualityModuleWorkflow/ApproveProjectSheetQualityProcess';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {                           
                                this.currentquestionindex = this.questionscount + 2;
                                showToast(res.message, 'success');
                                fnUpdateVueProps(res);
                                vm.navigatetoapprovecase = true;
                            } else {
                                this.currentquestionindex = this.questionscount + 1;
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Approving Quality Inspection Process';
                            swalAlert(message);
                        });
                },
                resetquestion: function (projectsheetqualitymoduledetailid) {
                    var ProjectSheetId = vm.projectinfo.projectsheetid;
                    var UserId = vm.user.userId;
                    var entity = {
                        ProjectSheetQualityModuleDetailId: projectsheetqualitymoduledetailid,
                        ProjectSheetId: ProjectSheetId,
                        UserId: UserId

                    };
                    var url = '/QualityModuleWorkflow/ResetQuestion';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                showToast(res.message, 'success');
                                fnUpdateVueProps(res);
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Reseting Question';
                            swalAlert(message);
                        });
                },
                onunapprove: function () {
                    var userId = vm.user.userId
                    var ProjectSheetId = vm.projectinfo.projectsheetid;
                    var entity = {
                        ProjectSheetQualityModuleId: this.qualitymoduleinfo.projectsheetqualitymoduleid,
                        ProjectSheetId: ProjectSheetId,
                        UserId: userId
                    };
                    var url = '/QualityModuleWorkflow/MarkQualityModuleAsUnApproved';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                showToast(res.message, 'success');
                                fnUpdateVueProps(res);
                            } else {
                                swalAlert(res.message);
                            }
                        })
                        .fail(function (err) {
                            var message = 'Error Unapproving Question';
                            swalAlert(message);
                        });
                },
                oncomplete: function (entity) {
                    //var userId = vm.user.userId;
                    //var ProjectSheetId = vm.projectInfo.projectSheetId;
                    //var entity = {
                    //    ProjectSheetQualityModuleId: this.qualitymoduleinfo.projectsheetqualitymoduleid,
                    //    ProjectSheetId: ProjectSheetId,
                    //    UserId: userId
                    //};
                    var url = '/QualityModuleWorkflow/CompleteProjectSheetQualityProcess';
                    postRequest(url, JSON.stringify(entity))
                        .then(function (res) {
                            if (res.success) {
                                showToast(res.message, 'success');
                                // fnUpdateVueProps(res);

                                vm.navigatetoapprovecase = false;
                            }
                            else {
                                swalAlert(res.message);
                            }
                        }).fail(function (err) {
                            var message = 'Error while performing complete';
                            swalAlert(message);
                        });
                },

                changedSearchQuestionKeyword: function (e) {

                    e.preventDefault();

                    //var searchkeyword = $('#search-question-textbox').val().trim().toLowerCase();
                    var searchkeyword = e.target.value.trim().toLowerCase();

                    if (searchkeyword) {

                        // if keyword has value
                        var filteredList = vm.searchQuestionArr.filter(function (item) {
                            return item.Question.toLowerCase().indexOf(searchkeyword) >= 0;
                        });
                        vm.searchQuestionDisplayArr = filteredList;
                    }
                    else {
                        //// if empty keyword
                        var filteredList = vm.searchQuestionArr.filter(function (item) {
                            return item.QualityInspectorId === null;
                        });

                        vm.searchQuestionDisplayArr = filteredList;
                    }
                },
                onFocusSearchQuestionKeyword: function (event) {

                    $(event.target).keyboard({
                        beforeClose: function (e, keyboard, el) {
                            $('#search-question-textbox').val(e.target.value);
                            $(event.target).css("font-size", "");
                            //event.target.readOnly = true;
                        },
                    });

                    $(event.target).getkeyboard().reveal();
                    keyboardScreeLayout_Comment(event.target);
                    //setTimeout(function () {
                    //    event.target.readOnly = false;
                    //}, 1000)

                    $('#search-question-textbox').off('change').on('change', function (e) {
                        e.preventDefault();

                        var searchkeyword = $('#search-question-textbox').val().trim().toLowerCase();

                        if (searchkeyword.length > 2) {

                            // if keyword has value
                            var filteredList = vm.searchQuestionArr.filter(function (item) {
                                return item.Question.toLowerCase().indexOf(searchkeyword) >= 0;
                            });
                            vm.searchQuestionDisplayArr = filteredList;
                        }
                        else {
                            //// if empty keyword
                            var filteredList = vm.searchQuestionArr.filter(function (item) {
                                return item.QualityInspectorId === null;
                            });

                            vm.searchQuestionDisplayArr = filteredList;
                        }

                    });

                    $('#btnResetSearch').off('click').on("click", function (e) {
                        e.preventDefault();
                        $('#search-question-textbox').val('').trigger('change');
                    });

                },            
            },
            created: function () {
                var user = app.engineerProjectSheet.getLoggedInUser();
                console.log("CreatedUser", user);
                if (Object.keys(user).length) {
                    this.isuserloggedin = true;
                    this.user = Object.assign({}, this.user, user);
                } else {
                    this.isuserloggedin = false;
                }
            },
            mounted: function () {
                fnSlimScroll();
                /*console.log(isstartinspectionbuttondisabled, "isstartinspectionbuttondisabled")*/
                //this.$refs.issuesection.slimScroll({
                //    size: '14px',
                //    width: '100%',
                //    height: '530px',
                //    alwaysVisible: true,
                //    touchScrollStep: touchScrollStep,
                //    position: 'right',
                //    railVisible: true
                //});
            }
        });
    };

    var base64ToBlob = function (base64, type = "application/octet-stream") {
        const binStr = atob(base64);
        const len = binStr.length;
        const arr = new Uint8Array(len);
        for (let i = 0; i < len; i++) {
            arr[i] = binStr.charCodeAt(i);
        }
        return new Blob([arr], { type: type });
    }


    var onDocumentReady = function () {
        initEvent();
        initUI();

        //var list = [{ Question: 'H1' }, { Question:'H2' }]
        //renderSearchQuestions(list);
    };


    return {
        onDocumentReady: onDocumentReady
    };

}(jQuery));

jQuery(app.qualityModule.onDocumentReady);



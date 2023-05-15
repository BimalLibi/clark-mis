/// <reference path="../../jquery-2.1.1.min.js" />

//import { debug } from "util";


if (!window.app) {
    window.app = {};
}
window.app.QuestionCreate = (function ($) {
    var PASS_FAIL_QUESTION_TYPE_ID = '697EAE3C-EFDE-4B9E-8CEA-311F173A1E9B'.toLowerCase();
    var PASS_FAIL_WITH_PICKLIST_QUESTION_TYPE_ID = '697eae3c-efde-4b9e-8cea-391f177a1e9b';
    var INPUT_VALUE_WITH_RANGE = '697eae3c-efde-4b9e-8cea-311f173a1e7b';
    var PASS_FAIL_WITH_INPUTBOX = '697eae3c-efde-4b9e-8cea-391f177a1e9a';
    var projectInProductionModal = $('#ProjectInProductionModal');

    var lastQuestionId = '';
    var tableDataArr = [];
    var tableDataArrOrg = [];
    var view = $('#table-list');
    var views = null;
    var frmDialogQuestionFile = $('#set-QuestionFile');

    var onDocumentReady = function () {
        initEvent();
        initUI();
        $('#pickListRow').hide();
        $('#rangePerModelRow').hide();
        fnReorder();
        //refreshGrid();

        autoCompleteFn();
        refreshGrid_Client();

    },

        autoCompleteFn = function () {


            $.ajax({
                url: "/TruckFamilyQuestionManagement/GetAllQuestionlist",
                type: "get", //send it through get method
                async: false,
                data: {
                    truckFamilyQualityModuleQuestionSetId: $("#TruckFamilyQualityModuleQuestionSetId").val(),
                },
                success: function (response) {

                    tableDataArr = response.DataList;

                    var autoCompleteArrSort = response.DataList.map(x => x.Question).sort();
                    var htm = "";
                    for (var i = 0; i < autoCompleteArrSort.length; i++) {
                        htm += '<option value="' + autoCompleteArrSort[i] + '" />'
                    }

                    $('#searchQuestionsDataList').html(htm);


                },
                error: function (xhr) {
                    //Do Something to handle error
                    tableDataArr = [];
                }
            });


        };

    refreshGrid_Client = function () {

        var table = view.DataTable({
            data: tableDataArr,
            "orderSequence": ["desc"],
            "searching": true,
            "dom": 'Plfrtip',

            "bAutoWidth": false,
            "paging": false,
            "aoColumnDefs": [
                {
                    "mData": 'Sequence',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [0]
                },
                {
                    "mData": 'Question',
                    "bSearchable": true,
                    "bSortable": false,
                    "aTargets": [1]
                },
                {
                    "mData": 'IsActive',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [2],
                    "mRender": function (data, type, full) {
                        var isActiveCell = data ? '<i class="fa fa-check"></i>' : '<i class="fa fa-close"></i>';
                        return isActiveCell;
                    }
                },
                {
                    "mData": 'Id',
                    "aTargets": [3],
                    "bSortable": false,
                    "bSearchable": false,
                    "mRender": function (data, type, full) {
                        var actionButton = '<button class="btn btn-primary no-border btnEdit" data-Id="' + data
                            + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp; Edit</button> ';

                        actionButton += '<button class="btn btn-success no-border btnGetQuestionFileView" data-Id="' + data
                            + '" title="Files"><i class="fa fa-upload"></i></button> ';

                        if (!full.HasBeenReferenced) {
                            actionButton += '<button class="btn btn-danger no-border btnDelete" data-Id="' + data
                                + '" title="Delete"><i class="fa fa-times"></i>&nbsp; Delete</button> ';
                        }




                        return actionButton;
                    }
                }


            ],

            "fnDrawCallback": function (oSettings) {
                $(oSettings.aoColumns[0].nTh).attr("class", "");

            },
            "fnInfoCallback": function (oSettings, iStart, iEnd, iMax, iTotal, sPre) {
                $('.page-content').css('height', $('.page-container').height());
            },
            "oLanguage": {
                "sLengthMenu": "_MENU_ ",
                "sInfo": "Showing <b>_START_ to _END_</b> of _TOTAL_ entries"
            },
            //"createdRow": function (row, data, index) {
            //    var pageInfo = table.page.info();
            //    $('td', row).eq(0).html(index + 1 + pageInfo.page * pageInfo.length);
            //}


        });




        $('.dataTables_filter input[type="search"]').attr('placeholder', 'Search').html("<i class='fa fa-search'></i>");
        table.on('search.dt', function () {

            var regex = /\<(.*?)/;
            var searchValue = table.search();
            if (regex.test(searchValue)) {
                $('.dataTables_filter input[type="search"]').val("");
                notification("Search parameter invalid, cannot search data enclosed by < >", 'error');
                table.search("");
            }

        });
        // tableStyles();

        $("#table-list_filter,#table-list_length").hide();
        $('#search-table-textbox').on('keyup', function (e) {

            let value = $(this).val() || '';

            if (value.length == 0 || value.length > 2) {
                var table = view.DataTable();
                table.search(value).draw();
            }
            else {
                return;
            }

        });

        $('#btn-reset-search').on('click', function (e) {

            var textValue = $('#search-table-textbox').val();
            if (textValue.length > 0) {
                $('#search-table-textbox').val('').trigger('keyup');
            }

        });


    },


        //refreshGrid = function () {
        //    var table = view.DataTable({
        //        "orderSequence": ["desc"],
        //        "bProcessing": false,
        //        "bPaginate": false,
        //        "bAutoWidth": false,
        //        "searching": true,
        //        "dom": 'Plfrtip',
        //        "destroy": true,
        //        "bServerSide": true,
        //        "scrollX": true,
        //        "sAjaxSource": "/TruckFamilyQuestionManagement/GetAllQuestion?truckFamilyQualityModuleQuestionSetId=" + $("#TruckFamilyQualityModuleQuestionSetId").val(),
        //        "sPagination": false,
        //        //"pagingType": "simple_numbers",
        //        //"responsive": true,
        //        "aoColumnDefs": [
        //            {
        //                "mData": 'Sequence',
        //                "bSearchable": false,
        //                "bSortable": false,
        //                "aTargets": [0]
        //            },
        //            {
        //                "mData": 'Question',
        //                "bSearchable": false,
        //                "bSortable": false,
        //                "aTargets": [1]
        //            },
        //            {
        //                "mData": 'IsActive',
        //                "bSearchable": false,
        //                "bSortable": false,
        //                "aTargets": [2],
        //                "mRender": function (data, type, full) {
        //                    var isActiveCell = data ? '<i class="fa fa-check"></i>' : '<i class="fa fa-close"></i>';
        //                    return isActiveCell;
        //                }
        //            },
        //            {
        //                "mData": 'Id',
        //                "aTargets": [3],
        //                "bSortable": false,
        //                "bSearchable": false,
        //                "mRender": function (data, type, full) {
        //                    var actionButton = '<button class="btn btn-primary no-border btnEdit" data-Id="' + data
        //                        + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ';

        //                    if (!full.HasBeenReferenced) {
        //                        actionButton += '<button class="btn btn-danger no-border btnDelete" data-Id="' + data
        //                            + '" title="Delete"><i class="fa fa-times"></i>&nbsp Delete</button> ';
        //                    }

        //                    return actionButton;
        //                }
        //            }


        //        ],

        //        "fnDrawCallback": function (oSettings) {
        //            $(oSettings.aoColumns[0].nTh).attr("class", "");

        //        },
        //        "fnInfoCallback": function (oSettings, iStart, iEnd, iMax, iTotal, sPre) {
        //            $('.page-content').css('height', $('.page-container').height());
        //        },
        //        "oLanguage": {
        //            "sLengthMenu": "_MENU_ ",
        //            "sInfo": "Showing <b>_START_ to _END_</b> of _TOTAL_ entries"
        //        }
        //        //"createdRow": function (row, data, index) {
        //        //    var pageInfo = table.page.info();
        //        //    $('td', row).eq(0).html(index + 1 + pageInfo.page * pageInfo.length);
        //        //}

        //    });
        //    $('.dataTables_filter input[type="search"]').attr('placeholder', 'Search').html("<i class='fa fa-search'></i>");
        //    table.on('search.dt', function () {
        //        var regex = /\<(.*?)/;
        //        var searchValue = table.search();
        //        if (regex.test(searchValue)) {
        //            $('.dataTables_filter input[type="search"]').val("");
        //            notification("Search parameter invalid, cannot search data enclosed by < >", 'error');
        //            table.search("");
        //        }
        //    });
        //    // tableStyles();
        //},






        initEvent = function () {
            if ($('#Category').hasClass("select2-hidden-accessible")) {
                $('#Category').select2('destroy');
            }
            $('#Category').select2({
                placeholder: "Select a Category",
                width: "100%"
            });

            if ($('#QuestionType').hasClass("select2-hidden-accessible")) {
                $('#QuestionType').select2('destroy');
            }
            $('#QuestionType').select2({
                placeholder: "Select a Question Type",
                width: "100%"
            });

            if ($('#Severity').hasClass("select2-hidden-accessible")) {
                $('#Severity').select2('destroy');
            }

            $('#Severity').select2({
                placeholder: "Select a Severity",
                width: "100%"
            });

            if ($('#TruckModel').hasClass("select2-hidden-accessible")) {
                $('#TruckModel').select2('destroy');
            }

            $('#TruckModel').select2({
                placeholder: "Select a TruckModel",
                width: "100%"
            });


            if ($('#PicklistType').hasClass("select2-hidden-accessible")) {
                $('#PicklistType').select2('destroy');
            }

            $('#PicklistType').select2({
                placeholder: "Select a Picklist Type",
                width: "100%"
            });

            //$("#QuestionType").off('change');
            $("#QuestionType").change(function (e) {
                e.preventDefault();
                var questionType = $(this).val();
                if (questionType === PASS_FAIL_WITH_PICKLIST_QUESTION_TYPE_ID) {
                    $('#pickListRow').show();
                    $('#rangePerModelRow').hide();
                    $('#questionRange').html('');
                } else if (questionType === INPUT_VALUE_WITH_RANGE) {
                    $('#rangePerModelRow').show();
                    $('#pickListRow').hide();
                    $('#RangeCheck :checkbox').trigger('change');
                } else if (questionType === PASS_FAIL_QUESTION_TYPE_ID || questionType === PASS_FAIL_WITH_INPUTBOX) {
                    $('#pickListRow').hide();
                    $('#rangePerModelRow').hide();
                    $('#questionRange').html('');
                } else {
                    $('#pickListRow').hide();
                    $('#rangePerModelRow').hide();
                    $('#questionRange').html('');
                }
            });

            $('#RangeCheck :checkbox').off('change');

            $('#RangeCheck :checkbox').on('change', function () {
                if (this.checked) {
                    var url = "/TruckFamilyQuestionManagement/IsRangePerModel?questionSetId=" + $("#TruckFamilyQualityModuleQuestionSetId").val() + "&Mode=new";
                    $.ajax({
                        url: url
                    }).done(function (response) {
                        $('#questionRange').html(response);
                        $.validator.unobtrusive.parse("#IsRangePerModel");
                        initEvent();
                    }).fail(function (err) {
                        var message = "Error occurred. Query cannot be processed.";
                        //notification(message, error);
                        errorBox(message);
                        return false;
                    });;
                } else {
                    var newUrl = "/TruckFamilyQuestionManagement/AllModelRange?questionSetId=" + $("#TruckFamilyQualityModuleQuestionSetId").val() + "&Mode=new";
                    $.ajax({
                        url: newUrl
                    }).done(function (response) {
                        $('#questionRange').html(response);
                        $.validator.unobtrusive.parse("#notIsRangePerModel");
                        initEvent();

                    }).fail(function (err) {
                        var message = "Error occurred. Query cannot be processed.";
                        //notification(message, error);
                        errorBox(message);
                        return false;
                    });

                }
            });

            $('#RangeCheckEdit :checkbox').off('change');

            $('#RangeCheckEdit :checkbox').on('change', function () {
                if (this.checked) {
                    var url = "/TruckFamilyQuestionManagement/IsRangePerModel?questionSetId=" + $("#TruckFamilyQualityModuleQuestionSetId").val() + "&Mode=edit";
                    $.ajax({
                        url: url
                    }).done(function (response) {
                        $('#questionRange').html(response);
                        $.validator.unobtrusive.parse("#IsRangePerModel");
                        initEvent();
                    }).fail(function (err) {
                        var message = "Error occurred. Query cannot be processed.";
                        //notification(message, error);
                        errorBox(message);
                        return false;
                    });;
                } else {
                    var newUrl = "/TruckFamilyQuestionManagement/AllModelRange?questionSetId=" + $("#TruckFamilyQualityModuleQuestionSetId").val() + "&Mode=edit";
                    $.ajax({
                        url: newUrl
                    }).done(function (response) {
                        $('#questionRange').html(response);
                        $.validator.unobtrusive.parse("#notIsRangePerModel");
                        initEvent();

                    }).fail(function (err) {
                        var message = "Error occurred. Query cannot be processed.";
                        //notification(message, error);
                        errorBox(message);
                        return false;
                    });;

                }
            });

            $(document).on('click', '#btn-export', function () {
                var url = "/TruckFamilyQuestionManagement/ExportQuestions?truckFamilyQualityModuleQuestionSetId=" + $("#TruckFamilyQualityModuleQuestionSetId").val();
                window.location = url;
            });
        },

        initUI = function () {
            $(document).on('click', '.btn-submit', fnSave);

            $(document).on('click', '.btn_RangeForAllModel', saveForAllModel);

            $(document).on('click', '.btn_RangePerModel', savePerModel);

            $(document).on('click', '.btnCancel', function (e) {
                resetElements();
            });

            $(document).on('click', '.btnCancelEdit', function (e) {
                e.preventDefault();
                var questionId = $("#editQuestionId").val();
                var questionSetId = $("#TruckFamilyQualityModuleQuestionSetId").val();
                loadEditQuestionSection(questionId, questionSetId);
            });

            $(document).on('click', '.btnDelete', function (e) {
                e.preventDefault();
                var id = $(this).attr("data-Id");
                var param = { id: id };
                var message = '<p>Are you sure you want to delete this question?</p>';
                warningBox(message, param, 'DELETE-QUESTION');
            });

            $(document).on('click', '#warning-box .btn-Ok', function (e) {
                e.preventDefault();
                $('#warning-box').removeClass('open');
                var obj = $(this).data('param');
                var params = JSON.parse(obj)
                var operation = $(this).data("operation");
                if (operation == "DELETE-QUESTION") {
                    fnDelete(params.id);
                } else if (operation == "CHANGE-QUESTION-STATUS") {
                    fnChangeQuestionStatus(params);
                }
                else if (operation == "DELETE-QUESTION-FILE") {
                    fnDeleteQuestionFile(params);
                } else if (operation == "CHANGE-QUESTION-VALIDATION-STATUS") {
                    fnChangeQuestionValidationStatus(params);
                }
                $(this).data('param', "");
                $(this).data('operation', '');
            });

            $(document).on('click', '.btnEdit', fnEdit);

            $(document).on('click', '.btnBack', function () {
                window.location.href = "/TruckFamilyQuestionSetManagement";
            });

            $(document).on('click', '.btn-reorder', startReorder);


            $(document).off('click', '.btnAdd');

            $(document).on('click', '.btnAdd', function (e) {
                e.preventDefault();
                renderAddMode();
            });

        $(document).off('click', '.btnChangeQuestionStatus');

        $(document).off('click', '.btnChangeValidationQuestionStatus');

            $(document).on('click', '.btnChangeQuestionStatus', function (e) {
                e.preventDefault();
                var promise$;
                var id = $("#editQuestionId").val();
                var questionIds = [];
                questionIds.push({
                    QuestionId: id
                });

                var isStatusChecked = $('.form-check').attr('checked') ? true : false;

                var truckFamilyName = $('.truck-family-name').text();
                promise$ = fnGetProjectsInProduction(questionIds, truckFamilyName);

                //if (isStatusChecked) {
                //    promise$ = fnGetProjectsInProduction(questionIds, null);
                //} else {
                //    var truckFamilyName = $('.truck-family-name').text();
                //    promise$ = fnGetProjectsInProduction([], truckFamilyName);
                //}

                $.when(promise$)
                    .done(function (response) {
                        message = response.message;
                        if (response) {
                            if (response.success) {
                                if (response.data.length === 0) {
                                    var param = {
                                        Id: id,
                                        ProjectSheetIds: []
                                    };
                                    var message = '<p>Are you sure you want to change status of this question?</p>';
                                    warningBox(message, param, 'CHANGE-QUESTION-STATUS');
                                } else {
                                    fnShowProjectsInProduction(response.data, "CHANGE-QUESTION-STATUS");
                                }
                            } else {
                                if (message.toLowerCase().indexOf("error") != -1) {
                                    errorBox(message);
                                } else {
                                    $('#loadingDiv').hide();
                                    warningBox(message);
                                }
                            }
                        }
                    }).fail(function (err) {
                        var message = "Error occurred. Query cannot be processed.";
                        errorBox(message);
                        return false;
                    });
            });

        $(document).on('click', '.btnChangeValidationQuestionStatus', function (e) {
            e.preventDefault();
            var promise$;
            var id = $("#editQuestionId").val();
            var questionIds = [];
            questionIds.push({
                QuestionId: id
            });

            var isStatusChecked = $('.form-check').attr('checked') ? true : false;

            var truckFamilyName = $('.truck-family-name').text();
            promise$ = fnGetProjectsInProductionforValidationType(questionIds, truckFamilyName);

            //if (isStatusChecked) {
            //    promise$ = fnGetProjectsInProduction(questionIds, null);
            //} else {
            //    var truckFamilyName = $('.truck-family-name').text();
            //    promise$ = fnGetProjectsInProduction([], truckFamilyName);
            //}

            $.when(promise$)
                .done(function (response) {
                    message = response.message;
                    if (response) {
                        if (response.success) {
                            if (response.data.length === 0) {
                                var param = {
                                    Id: id,
                                    ProjectSheetIds: []
                                };
                                var message = '<p>Are you sure you want to change validation type status of this question?</p>';
                                warningBox(message, param, 'CHANGE-QUESTION-VALIDATION-STATUS');
                            } else {
                                fnShowProjectsInProduction(response.data, "CHANGE-QUESTION-VALIDATION-STATUS");
                            }
                        } else {
                            if (message.toLowerCase().indexOf("error") != -1) {
                                errorBox(message);
                            } else {
                                $('#loadingDiv').hide();
                                warningBox(message);
                            }
                        }
                    }
                }).fail(function (err) {
                    var message = "Error occurred. Query cannot be processed.";
                    errorBox(message);
                    return false;
                });
        });


            $(document).off('click', '.btnSubmitProjectInProductionModal');

            $(document).on('click', '.btnSubmitProjectInProductionModal', function (e) {
                e.preventDefault();
                var id = $("#editQuestionId").val();
                var projectSheetIds = [];
                $("#projects-in-production li").each(function (index, value) {
                    if ($(value).find("input").prop('checked')) {
                        projectSheetIds.push($(value).data("project-id"));
                    }
                });

                var operation = projectInProductionModal.data("operation");
                var form = $("#ManageRangeForm");

                switch (operation) {
                    case "CHANGE-QUESTION-STATUS":
                        fnChangeQuestionStatus({
                            Id: id,
                            ProjectSheetIds: projectSheetIds
                        });
                        break;

                    case "CHANGE-QUESTION-VALIDATION-STATUS":
                        fnChangeQuestionValidationStatus({
                            Id: id,
                            ProjectSheetIds: projectSheetIds
                        });
                        break;

                    case "REORDER":
                        var table = $("#table-list tbody");
                        var dataArray = {};
                        var arrayItem = [];
                        table.find('tr').each(function (i) {
                            var $ids = $(this).find('.btnEdit'),
                                question = $ids.data("id");
                            arrayItem.push({
                                QuestionId: question
                            });
                        });
                        dataArray.Items = arrayItem;
                        dataArray.ProjectSheetIds = projectSheetIds;
                        saveReorder(dataArray);
                        break;

                    case "CHANGE_RANGE_FOR_ALL_MODEL":
                        saveRangeForAllModel({
                            model: fnGetFormModel(form),
                            ProjectSheetIds: projectSheetIds
                        });
                        break;

                    case "CHANGE_RANGE_PER_MODEL":
                        saveRangePerModel({
                            model: fnGetFormModel(form),
                            ProjectSheetIds: projectSheetIds
                        });
                        break;

                    case "ADD_NEW_QUESTION":
                        var createForm = $("#CreateQuestionForm");
                        var questionId = $("#projects-in-production").attr('new-question-id')
                        if (projectSheetIds.length) {
                            fnApplyNewQuestionToProjectsToProduction({
                                Id: questionId,
                                ProjectSheetIds: projectSheetIds
                            });
                        }

                        //fnSaveNewQuestion({
                        //    model: fnGetFormModel(createForm),
                        //    ProjectSheetIds: projectSheetIds
                        //});
                        break;
                }
            });

            $("#success-box").find(".mb-control-close").on('click', function (e) {
                e.preventDefault();
                autoCompleteFn();

                // $("#table-list").load();
                // refreshGrid();
                // autoCompleteFn();

                var table = $("#table-list").DataTable();
                table.clear().rows.add(tableDataArr).draw()


                if (lastQuestionId) {
                    var questionId = lastQuestionId;
                    var questionSetId = $("#TruckFamilyQualityModuleQuestionSetId").val();
                    loadEditQuestionSection(questionId, questionSetId);
                } else {
                    renderAddMode();
                }
            });

            $(document).on('click', '.btnGetQuestionFileView', fnSetQuestionFile);

            $(document).on('click', '.btn-deletefile', function (e) {
                e.preventDefault();

                var fileId = $(this).attr("data-fileid")
                var param = { questionFileId: fileId }

                var message = '<p>Are you sure you want to delete this file?</p>';
                warningBox(message, param, 'DELETE-QUESTION-FILE');
            });

            $(document).on('change', '.btn-changefile', fnChangeQuestionFile);
            $(document).on('hidden.bs.modal', '#set-QuestionFile', fnOnFileModalClose);



        },

        fnDelete = function (id) {

            $.ajax({
                type: 'POST',
                url: '/TruckFamilyQuestionManagement/Delete?Id=' + id,
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
                message = response.message;

                if (response.success) {
                    lastQuestionId = '';
                    successBox(message);
                    //refreshGrid();
                    //autoCompleteFn();
                } else {
                    errorBox(message);
                }
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                //notification(message, error);
                errorBox(message);
                return false;
            });

        },

        fnChangeQuestionStatus = function (param) {
            $.ajax({
                type: 'POST',
                url: '/TruckFamilyQuestionManagement/ChangeStatus',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: JSON.stringify(param)
            }).done(function (response) {
                message = response.message;

                if (response.success) {
                    projectInProductionModal.modal('hide');
                    successBox(message);
                    //refreshGrid();
                    //autoCompleteFn();
                } else {
                    errorBox(message);
                }
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                //notification(message, error);
                errorBox(message);
                return false;
            });

        },

        fnChangeQuestionValidationStatus = function (param) {
            $.ajax({
                type: 'POST',
                url: '/TruckFamilyQuestionManagement/ChangeValidationTypeStatus',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: JSON.stringify(param)
            }).done(function (response) {
                message = response.message;

                if (response.success) {
                    projectInProductionModal.modal('hide');
                    successBox(message);
                    //refreshGrid();
                    //autoCompleteFn();
                } else {
                    errorBox(message);
                }
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                //notification(message, error);
                errorBox(message);
                return false;
            });

        },

        renderAddMode = function () {
            lastQuestionId = '';
            var questionSetId = $("#TruckFamilyQualityModuleQuestionSetId").val();
            var url = "/TruckFamilyQuestionManagement/RenderAddMode?id=" + questionSetId;
            $.ajax({
                url: url
            }).done(function (response) {
                $('#editNewPanel').html(response);
                $.validator.unobtrusive.parse("#CreateQuestionForm");
                initEvent();
                resetElements();
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                //notification(message, error);
                errorBox(message);
                return false;
            });
        },

        fnEdit = function (e) {
            e.preventDefault();
            var questionId = $(this).attr('data-Id');
            var questionSetId = $("#TruckFamilyQualityModuleQuestionSetId").val();
            loadEditQuestionSection(questionId, questionSetId);
            //refreshGrid();
            // autoCompleteFn();

        },

        loadEditQuestionSection = function (questionId, questionSetId) {
            var url = "/TruckFamilyQuestionManagement/Edit?questionId=" + questionId + "&questionSetId=" + questionSetId;
            $.ajax({
                url: url
            }).done(function (response) {
                lastQuestionId = questionId;
                $('#editNewPanel').html(response);
                $.validator.unobtrusive.parse("#CreateQuestionForm");
                views = $('#tableForAllModel');
                if ($('#tableForAllModel').length != 0) {
                    refreshRangeGrid(questionId, $('#tableForAllModel').attr('data-rangetype'));
                }

                initEvent();
                $('#QuestionType').trigger('change');
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                //notification(message, error);
                errorBox(message);
                return false;
            });;
        },

        resetElements = function () {
            $('#CreateQuestionForm')[0].reset();
            $('#Category').select2("val", "");
            $('#QuestionType').select2("val", "");
            $('#Severity').select2("val", "");
            $('#PicklistType').select2("val", "");
        },

        fnReorder = function () {
            $('#questionTable').sortable({
                placeholder: 'placeholder',
                axis: 'y',
                opacity: '0.5'
            });
        },

        refreshRangeGrid = function (questionId, rangeType) {
            var aoColumnDefs = [];
            if (rangeType == 'allmodel') {
                aoColumnDefs = [{
                    "mData": 'LowerLimit',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [0]
                },
                {
                    "mData": 'UpperLimit',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [1]
                },
                {
                    "mData": 'IsActive',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [2],
                    "mRender": function (data, type, full) {
                        var isActiveCell = data ? '<i class="fa fa-check"></i>' : '<i class="fa fa-close"></i>';
                        return isActiveCell;
                    }
                }];
            } else if (rangeType == 'permodel') {
                aoColumnDefs = [{
                    "mData": 'TruckModel',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [0]
                },
                {
                    "mData": 'LowerLimit',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [1]
                },
                {
                    "mData": 'UpperLimit',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [2]
                },
                {
                    "mData": 'IsActive',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [3],
                    "mRender": function (data, type, full) {
                        var isActiveCell = data ? '<i class="fa fa-check"></i>' : '<i class="fa fa-close"></i>';
                        return isActiveCell;
                    }
                }];
            }
            var table = views.DataTable({
                "orderSequence": ["desc"],
                "bProcessing": false,
                "bPaginate": false,
                "bAutoWidth": false,
                "searching": false,
                "destroy": true,
                "bServerSide": true,
                "scrollX": true,
                "sAjaxSource": "/TruckFamilyQuestionManagement/GetAllRange?questionId=" + questionId,
                "sPagination": false,
                //"pagingType": "simple_numbers",
                //"responsive": true,
                "aoColumnDefs": aoColumnDefs,

                "fnDrawCallback": function (oSettings) {
                    $(oSettings.aoColumns[0].nTh).attr("class", "");

                },
                "fnInfoCallback": function (oSettings, iStart, iEnd, iMax, iTotal, sPre) {
                    $('.page-content').css('height', $('.page-container').height());
                },
                "oLanguage": {
                    "sLengthMenu": "_MENU_ ",
                    "sInfo": "Showing <b>_START_ to _END_</b> of _TOTAL_ entries"
                }
                //"createdRow": function (row, data, index) {
                //    var pageInfo = table.page.info();
                //    $('td', row).eq(0).html(index + 1 + pageInfo.page * pageInfo.length);
                //}

            });
            $('.dataTables_filter input[type="search"]').attr('placeholder', 'Search').html("<i class='fa fa-search'></i>");
            table.on('search.dt', function () {
                var regex = /\<(.*?)/;
                var searchValue = table.search();
                if (regex.test(searchValue)) {
                    $('.dataTables_filter input[type="search"]').val("");
                    notification("Search parameter invalid, cannot search data enclosed by < >", 'error');
                    table.search("");
                }
            });
            // tableStyles();
        },

        fnGetProjectsInProduction = function (questionIds, truckFamilyName) {
            var defer = $.Deferred();

            if (questionIds.length && truckFamilyName) {
                $.ajax({
                    /*url: '/TruckFamilyQuestionManagement/GetProjectSheetsInProductionByTruckFamily',*/
                    url: '/TruckFamilyQuestionManagement/GetProjectsInProductionsByTruckFamily',
                    type: 'POST',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    data: JSON.stringify({
                        questionIds: questionIds.map(function (item) {
                            return item.QuestionId;
                        }),
                        truckFamilyName: truckFamilyName
                    })
                }).done(function (response) {
                    defer.resolve(response);
                }).fail(function (err) {
                    defer.reject(err);
                });
            } else if (questionIds.length) {
                $.ajax({
                    url: '/TruckFamilyQuestionManagement/GetProjectsInProductions',
                    type: 'POST',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    data: JSON.stringify({
                        QuestionIds: questionIds.map(function (item) {
                            return item.QuestionId;
                        })
                    })
                }).done(function (response) {
                    defer.resolve(response);
                }).fail(function (err) {
                    defer.reject(err);
                });
            }

            return defer.promise();
        },

        fnGetProjectsInProductionforValidationType = function (questionIds, truckFamilyName) {
            var defer = $.Deferred();
            if (questionIds.length && truckFamilyName) {
                $.ajax({
                    /*url: '/TruckFamilyQuestionManagement/GetProjectSheetsInProductionByTruckFamily',*/
                    url: '/TruckFamilyQuestionManagement/GetProjectsInProductionsByTruckFamilyValidationType',
                    type: 'POST',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    data: JSON.stringify({
                        questionIds: questionIds.map(function (item) {
                            return item.QuestionId;
                        }),
                        truckFamilyName: truckFamilyName
                    })
                }).done(function (response) {
                    defer.resolve(response);
                }).fail(function (err) {
                    defer.reject(err);
                });
            } else if (questionIds.length) {
                $.ajax({
                    url: '/TruckFamilyQuestionManagement/GetProjectsInProductions',
                    type: 'POST',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    data: JSON.stringify({
                        QuestionIds: questionIds.map(function (item) {
                            return item.QuestionId;
                        })
                    })
                }).done(function (response) {
                    defer.resolve(response);
                }).fail(function (err) {
                    defer.reject(err);
                });
            }

            return defer.promise();
        },

      

        fnShowProjectsInProduction = function (data, operation, questionId) {
            var projectListItem = "<label>Select Projects below currently in assembly line to apply the changes.</label>";

            projectListItem += "<label class='checkbox-wrap'>Select All<input type='checkbox' id='select-all-projects-upper' /><span class='checkmark'></span></label>";

            for (var item in data) {
                projectListItem += "<li data-project-id='" + data[item].Id + "'>" + "<label class='checkbox-wrap'>" + data[item].ProjectNumber + "<input type='checkbox' class='checkbox-project-item' /> <span class='checkmark'></span></label></li>";
            }
            projectListItem += "<label class='checkbox-wrap select-all-projects'>Select All<input type='checkbox' /><span class='checkmark'></span></label>";

            $("#projects-in-production").html('');
            $("#projects-in-production").append(projectListItem);

            $('.select-all-projects input').on('change', function () {
                let isChecked = $(this).is(':checked');
                if (isChecked) {
                    $("#projects-in-production li").each(function (index, element) {
                        var input$ = $(element).find('input');
                        input$.prop('checked', true);
                    });
                } else {
                    $("#projects-in-production li").each(function (index, element) {
                        $(element).find('input').prop('checked', false);
                    });

                }

                $('#select-all-projects-upper').prop('checked', isChecked);

            });

            $('#select-all-projects-upper').on('change', function () {
                let isChecked = $(this).is(':checked');
                if (isChecked) {
                    $("#projects-in-production li").each(function (index, element) {
                        var input$ = $(element).find('input');
                        input$.prop('checked', true);
                    });
                } else {
                    $("#projects-in-production li").each(function (index, element) {
                        $(element).find('input').prop('checked', false);
                    });

                }

                $('.select-all-projects input').prop('checked', isChecked);
            })

            $("#projects-in-production li").each(function (index, value) {
                if ($(value).find("input").prop('checked')) {
                    projectSheetIds.push($(value).data("project-id"));
                }
            });

            if (questionId) {
                $("#projects-in-production").attr('new-question-id', questionId);
            }

            $(".checkbox-project-item").on('change', function () {
                // let isChecked = $(this).is(':checked');
                let AllSelectedArr = [];
                $(".checkbox-project-item").each(function (i, e) { AllSelectedArr.push($(this).is(':checked')) })
                let isAllSelected = AllSelectedArr.every(function (x) { return x == true });
                if (isAllSelected) {
                    $('.select-all-projects input').prop('checked', true);
                    $('#select-all-projects-upper').prop('checked', true);
                }
                else {
                    $('.select-all-projects input').prop('checked', false);
                    $('#select-all-projects-upper').prop('checked', false);
                }
            });

            projectInProductionModal.data("operation", operation);
            projectInProductionModal.modal({ backdrop: 'static' });
        },

        fnGetFormModel = function (formSelector$) {
            var paramObj = {};
            $.each(formSelector$.serializeArray(), function (_, kv) {
                if (paramObj.hasOwnProperty(kv.name)) {
                    paramObj[kv.name] = $.makeArray(paramObj[kv.name]);
                    paramObj[kv.name].push(kv.value);
                }
                else {
                    paramObj[kv.name] = kv.value;
                }
            });
            return paramObj;
        },

        //fnSaveNewQuestion = function (params) {
        //    var entity = {
        //        model: params.model,
        //        ProjectSheetIds: params.ProjectSheetIds
        //    };
        //    $.ajax({
        //        type: 'POST',
        //        url: '/TruckFamilyQuestionManagement/Save',
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "json",
        //        data: JSON.stringify(entity)
        //    }).done(function (response) {
        //        message = response.message;

        //        if (response.success) {
        //            projectInProductionModal.modal('hide');
        //            lastQuestionId = response.id;
        //            notification(message, "success");
        //        } else {
        //            if (message.toLowerCase().indexOf("error") !== -1) {
        //                notification(message, "error");
        //            } else {
        //                $('#loadingDiv').hide();
        //                notification(message, "warning");
        //            }
        //        }
        //    }).fail(function (err) {
        //        var message = "Error occurred. Query cannot be processed.";
        //        errorBox(message);
        //        return false;
        //    });
        //},

        fnApplyNewQuestionToProjectsToProduction = function (params) {
            jQuery.ajaxSettings.traditional = false;
            $.ajax({
                type: 'POST',
                url: '/TruckFamilyQuestionManagement/ApplyNewQuestionInProjects',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify({
                    Id: params.Id,
                    ProjectSheetIds: params.ProjectSheetIds
                }),
                dataType: "json"
            }).done(function (response) {
                message = response.message;
                if (response.success) {
                    projectInProductionModal.modal('hide');
                    notification(message, "success");
                } else {
                    if (message.toLowerCase().indexOf("error") !== -1) {
                        notification(message, "error");
                    } else {
                        $('#loadingDiv').hide();
                        notification(message, "warning");
                    }
                }
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                errorBox(message);
                return false;
            });
        },

        fnSaveQuestion = function (formValue) {
            var defer = $.Deferred();

            $.ajax({
                url: '/TruckFamilyQuestionManagement/Save',
                type: 'POST',
                data: formValue
            }).done(function (response) {
                defer.resolve(response);
            }).fail(function (err) {
                defer.reject(err);
            });

            return defer.promise();
        },

        fnSave = function (e) {
            e.preventDefault();
            jQuery.ajaxSettings.traditional = false;

            var questionIds = [];


            var form = $("#CreateQuestionForm");
            if (!form.valid()) {
                var msg = "Please fill all the required fields.";
                errorBox(msg);
                return;
            }
            var isActive = $('#active').prop('checked');
            $('#QuestionIsActive').val(isActive);
            var allowcheckinatfinal = $('#CheckAtFinal').prop('checked');
            $('#AllowCheckInAtFinal').val(allowcheckinatfinal);
            var questionType = $("#QuestionType").val();

            if (questionType === INPUT_VALUE_WITH_RANGE) {
                var isRangePerModelActive = $('#isRangePerModelactive').prop('checked');
                $('#IsRangePerModel').val(isRangePerModelActive);
            } else {
                $('#IsRangePerModel').val('');
            }

            var truckFamilyName = $('.truck-family-name').text();

            $.when(fnSaveQuestion(form.serialize()))
                .done(function (response) {

                    if (response.success) {
                        if (response.mode === "Create Mode" && response.questionIsActive) {
                            questionIds.push({
                                QuestionId: response.id
                            });
                            $.when(fnGetProjectsInProduction(questionIds, truckFamilyName))
                                .done(function (response) {
                                    message = response.message;
                                    if (response.success) {
                                        if (response.data.length) {
                                            fnShowProjectsInProduction(response.data, "ADD_NEW_QUESTION", questionIds[0].QuestionId);
                                        }
                                    } else {
                                        if (message.toLowerCase().indexOf("error") !== -1) {
                                            errorBox(message);
                                        } else {
                                            $('#loadingDiv').hide();
                                            warningBox(message);
                                        }
                                    }
                                }).fail(function (err) {
                                    var message = "Error occurred. Query cannot be processed.";
                                    errorBox(message);
                                    return false;
                                });
                        }

                        successBox(response.message);
                    } else {
                        message = response.message;
                        if (message.toLowerCase().indexOf("error") !== -1) {
                            errorBox(message);
                        } else {
                            $('#loadingDiv').hide();
                            warningBox(message);
                        }
                    }
                }).fail(function (err) {
                    var message = "Error occurred. Query cannot be processed.";
                    errorBox(message);
                    return false;
                });
            //$.when(fnGetProjectsInProduction([], truckFamilyName))
            //    .done(function (response) {
            //        message = response.message;
            //        if (response) {
            //            if (response.success) {
            //                if (response.data.length === 0) {
            //                    fnSaveNewQuestion({
            //                        model: fnGetFormModel(form),
            //                        ProjectSheetIds: []
            //                    });
            //                } else {
            //                    fnShowProjectsInProduction(response.data, "ADD_NEW_QUESTION");
            //                }
            //            } else {
            //                if (message.toLowerCase().indexOf("error") !== -1) {
            //                    errorBox(message);
            //                } else {
            //                    $('#loadingDiv').hide();
            //                    warningBox(message);
            //                }
            //            }
            //        }
            //    }).fail(function (err) {
            //        var message = "Error occurred. Query cannot be processed.";
            //        errorBox(message);
            //        return false;
            //    });
        },

        saveRangeForAllModel = function (params) {
            jQuery.ajaxSettings.traditional = false;
            $.ajax({
                type: 'POST',
                url: '/TruckFamilyQuestionManagement/AddRangeForAllModel',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify({
                    model: params.model,
                    ProjectSheetIds: params.ProjectSheetIds
                }),
                dataType: "json"
            }).done(function (response) {
                message = response.message;
                if (response.success) {
                    projectInProductionModal.modal('hide');
                    notification(message, "success");
                } else {
                    if (message.toLowerCase().indexOf("error") !== -1) {
                        notification(message, "error");
                    } else {
                        $('#loadingDiv').hide();
                        notification(message, "warning");
                    }
                }
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                errorBox(message);
                return false;
            });
        },

        saveForAllModel = function (e) {
            e.preventDefault();
            var form = $("#ManageRangeForm");

            var id = $("#editQuestionId").val();
            var questionIds = [];
            questionIds.push({
                QuestionId: id
            });

            $.when(fnGetProjectsInProduction(questionIds, null))
                .done(function (response) {
                    message = response.message;
                    if (response) {
                        if (response.success) {
                            if (response.data.length === 0) {
                                saveRangeForAllModel({
                                    model: fnGetFormModel(form),
                                    ProjectSheetIds: []
                                });
                            } else {
                                fnShowProjectsInProduction(response.data, "CHANGE_RANGE_FOR_ALL_MODEL");
                            }
                        } else {
                            if (message.toLowerCase().indexOf("error") !== -1) {
                                errorBox(message);
                            } else {
                                $('#loadingDiv').hide();
                                warningBox(message);
                            }
                        }
                    }
                }).fail(function (err) {
                    var message = "Error occurred. Query cannot be processed.";
                    errorBox(message);
                    return false;
                });
        },

        saveRangePerModel = function (params) {
            jQuery.ajaxSettings.traditional = false;
            $.ajax({
                type: 'POST',
                url: '/TruckFamilyQuestionManagement/AddRangePerModel',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify({
                    model: params.model,
                    ProjectSheetIds: params.ProjectSheetIds
                }),
                dataType: "json"
            }).done(function (response) {
                message = response.message;
                if (response.success) {
                    projectInProductionModal.modal('hide');
                    notification(message, "success");
                } else {
                    if (message.toLowerCase().indexOf("error") !== -1) {
                        notification(message, "error");
                    } else {
                        $('#loadingDiv').hide();
                        notification(message, "warning");
                    }
                }
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                errorBox(message);
                return false;
            });
        },

        savePerModel = function (e) {
            e.preventDefault();
            var form = $("#ManageRangeForm");

            var id = $("#editQuestionId").val();
            var questionIds = [];
            questionIds.push({
                QuestionId: id
            });

            $.when(fnGetProjectsInProduction(questionIds, null))
                .done(function (response) {
                    message = response.message;
                    if (response) {
                        if (response.success) {
                            if (response.data.length === 0) {
                                saveRangePerModel({
                                    model: fnGetFormModel(form),
                                    ProjectSheetIds: []
                                });
                            } else {
                                fnShowProjectsInProduction(response.data, "CHANGE_RANGE_PER_MODEL");
                            }
                        } else {
                            if (message.toLowerCase().indexOf("error") !== -1) {
                                errorBox(message);
                            } else {
                                $('#loadingDiv').hide();
                                warningBox(message);
                            }
                        }
                    }
                }).fail(function (err) {
                    var message = "Error occurred. Query cannot be processed.";
                    errorBox(message);
                    return false;
                });
        },

        startReorder = function (e) {
            e.preventDefault();
            jQuery.ajaxSettings.traditional = false;
            var table = $("#table-list tbody");
            var dataArray = {};
            var arrayItem = [];
            table.find('tr').each(function (i) {
                var $ids = $(this).find('.btnEdit'),
                    question = $ids.data("id");
                arrayItem.push({
                    QuestionId: question
                });
            });
            dataArray.Items = arrayItem;

            $.when(fnGetProjectsInProduction(arrayItem))
                .done(function (response) {
                    if (response.success) {
                        if (response.data.length === 0) {
                            saveReorder(dataArray);
                        } else {
                            fnShowProjectsInProduction(response.data, "REORDER");
                        }
                    } else {
                        message = response.message;
                        if (message.toLowerCase().indexOf("error") !== -1) {
                            errorBox(message);
                        } else {
                            $('#loadingDiv').hide();
                            warningBox(message);
                        }
                    }
                })
                .fail(function (err) {
                    var message = "Error occurred. Query cannot be processed.";
                    errorBox(message);
                    return false;
                });
        },

        saveReorder = function (dataArray) {
            $.ajax({
                type: 'POST',
                url: '/TruckFamilyQuestionManagement/UpdateOrder?questionSetId=' + $('#TruckFamilyQualityModuleQuestionSetId').val(),
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify({ model: dataArray, ProjectSheetIds: dataArray.ProjectSheetIds }),
                dataType: "json"

            }).done(function (response) {

                message = response.message;
                console.log(response);
                if (response.success) {
                    projectInProductionModal.modal('hide');
                    notification(message, "success");

                } else {
                    if (message.toLowerCase().indexOf("error") != -1) {
                        errorBox(message);
                    } else {
                        $('#loadingDiv').hide();
                        warningBox(message);
                    }

                }

            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                notification(message, "error");
                return false;
            });
        },

        errorBox = function (message) {
            $('#error-box .mb-content').empty();
            $('#error-box .mb-content').html(message);
            $('#error-box').addClass('open');
        },

        successBox = function (message) {
            $('#success-box .mb-content').empty();
            $('#success-box .mb-content').html(message);
            $('#success-box').addClass('open');
        },

        warningBox = function (message, param, operation) {
            $('#warning-box .mb-content').empty();
            $('#warning-box .mb-content').html(message);
            $('#warning-box').addClass('open');

            $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
            $('#warning-box .btn-Ok').data("operation", operation);

        },

        notification = function (message, type) {
            if (type.toLowerCase() == "error") {
                $('#error-box .mb-content').empty();
                $('#error-box .mb-content').html(message);
                $('#error-box').addClass('open');
            } else if (type.toLowerCase() == "success") {
                $('#success-box .mb-content').empty();
                $('#success-box .mb-content').html(message);
                $('#success-box').addClass('open');
            } else if (type.toLowerCase() == "warning") {
                $('#warning-box-2 .mb-content').empty();
                $('#warning-box-2 .mb-content').html(message);
                $('#warning-box-2').addClass('open');
            } else if (type.toLowerCase() == "addsuccess") {
                $('#addsuccess-box .mb-content').empty();
                $('#addsuccess-box .mb-content').html(message);
                $('#addsuccess-box').addClass('open');

                $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
            }
        };
    fnSetQuestionFile = function (e) {

        e.preventDefault();
        var id = $(this).attr("data-Id");

        var question = ($(this).parent().parent().find("td:eq(1)").text()) || "";

        $.get('/TruckFamilyQuestionManagement/GetQuestionFileView', { questionId: id }, function (response) {
            frmDialogQuestionFile.find('div.modal-body').html(response);
            frmDialogQuestionFile.modal({ backdrop: 'static' });
            frmDialogQuestionFile.find('.modal-title').html(question);
        });

    };

    fnDeleteQuestionFile = function (param) {

        //e.preventDefault();
        //var fileId = $(this).attr("data-fileid");       


        // var param = { questionFileId: fileId }; //
        $('#loadingDiv').show();

        $.ajax({
            url: "/TruckFamilyQuestionManagement/DeleteQuestionFile",
            type: "POST",
            data: param,
            async: false,
            cache: false,
            success: function (data, textStatus, jqXHR) {

            },
            error: function (jqXHR, textStatus, errorThrown) {
                errorBox(errorThrown);
            },
            complete: function () {
                /* $('#loadingDiv').hide();*/
                $.get('/TruckFamilyQuestionManagement/GetQuestionFileView', { questionId: $('#questionId').val() }, function (response) {
                    frmDialogQuestionFile.find('div.modal-body').html(response);
                    //frmDialogQuestionFile.modal({ backdrop: 'static' });
                    //frmDialogQuestionFile.find('.modal-title').html(question);
                });
            }
        });

    };

    fnChangeQuestionFile = function (e) {

        // e.preventDefault();
        var fileSelectionName = $(this).attr("data-fileselectionname");
        var questionId = $('#questionId').val();

        var file_data = this.files[0];
        var form_data = new FormData();
        form_data.append("file", file_data);
        form_data.append('questionId', questionId);
        form_data.append('fileSectionName', fileSelectionName);


        $.ajax({
            url: "/TruckFamilyQuestionManagement/UpdateQuestionFile",
            type: "POST",
            data: form_data,
            cache: false,
            async: true,
            contentType: false,
            processData: false,
            beforeSend: function (jqXHR) {
                //debugger;
                // $('#loadingDiv').show();
            },
            success: function (data, textStatus, jqXHR) {
                // $('#loadingDiv').hide();
                if (data.success) {
                    successBox(data.message);
                }
                else {
                    errorBox(data.message);
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                errorBox(errorThrown);
            },
            complete: function () {
                $('#loadingDiv').hide();
                $.get('/TruckFamilyQuestionManagement/GetQuestionFileView', { questionId: questionId }, function (response) {
                    frmDialogQuestionFile.find('div.modal-body').html(response);
                    //frmDialogQuestionFile.modal({ backdrop: 'static' });
                    //frmDialogQuestionFile.find('.modal-title').html(question);
                });
            }
        });


    };


    fnOnFileModalClose = function () {
        $("#set-QuestionFile div.modal-body").html('');
    }



    return {
        onDocumentReady: onDocumentReady
    };

}(jQuery));

jQuery(app.QuestionCreate.onDocumentReady);

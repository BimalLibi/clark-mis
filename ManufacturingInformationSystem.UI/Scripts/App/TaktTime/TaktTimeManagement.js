/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.TaktTimeManagement = (function ($) {
    var view = $('#table-list');
    var addtaktTimeModal = $('#addtaktTimeModal');
    var edittaktTimeModal = $('#edittaktTimeModal');

    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
        initEvent = function () {
            $(document).on('click', '.createTaktTime', fnShowAddTaktTime);
            $(document).on('click', '.editTaktTime', fnShowEditTaktTime);
            //$(document).on('click', '.btnTaktTimeEdit', fnEdit);
            $(document).on('click', '.btnDelete', fnConfirmDelete);
            $(document).on('click', '#warning-box .btn-Ok', function (e) {
                e.preventDefault();
                $('#warning-box').removeClass('open');
                var obj = $(this).data('param');
                var params = JSON.parse(obj)

                fnDelete(params.id);
                $(this).data('param', "");
            });
            $("#success-box").find(".mb-control-close").on('click', function (e) {
                e.preventDefault();
                refreshGrid();
            });
        },
        initUI = function () {
            refreshGrid();
            $(document).on('click', '.btn-submit', fnSave);
            $(document).on('click', '.btnCancel', function (e) {
                resetElements();
            });
            $(document).on('click', '.btnCancelEdit', function (e) {
                e.preventDefault();
                //var questionId = $("#editQuestionId").val();
                //var questionSetId = $("#TruckFamilyQualityModuleQuestionSetId").val();
                //loadEditQuestionSection(questionId, questionSetId);
            });

            $(document).on('click', '.btnDelete', function (e) {
                e.preventDefault();
                var id = $(this).attr("data-Id");
                var param = { id: id };
                var message = '<p>Are you sure you want to delete this Takt Time?</p>';
                warningBox(message, param, 'DELETE-TAKT-TIME');
            });

            $(document).on('click', '#warning-box .btn-Ok', function (e) {
                e.preventDefault();
                $('#warning-box').removeClass('open');
                var obj = $(this).data('param');
                var params = JSON.parse(obj)
                var operation = $(this).data("operation");
                if (operation == "DELETE-TAKT-TIME") {
                    fnDelete(params.id);
                } else if (operation == "ADD-TAKT-TIME") {
                    fnCreateTaktTime(params);
                }
                $(this).data('param', "");
                $(this).data('operation', '');
            });
            //$(document).on('click', '.btnEdit', fnEdit);

            $(document).on('click', '.btnBack', function () {
                window.location.href = "/TaktTime";
            });

            $(document).on('click', '.btn-reorder', startReorder);

            $(document).off('click', '.btnAdd');

            $(document).on('click', '.btnAdd', function (e) {
                e.preventDefault();
                renderAddMode();
            });

            $(document).off('click', '.createTaktTime');

            $(document).on('click', '.createTaktTime', function (e) {
                e.preventDefault();
                fnShowAddTaktTime("ADD-TAKT-TIME");
            });
            $(document).on('click', '.editTaktTime', function (e) {
                e.preventDefault();
                fnShowEditTaktTime("EDIT-TAKT-TIME");
            });
        },
        initValidation = function (frmDialog) {
            var form = frmDialog.find('div.modal-body').find("form");
            form.removeData('validator');
            form.removeData('unobtrusiveValidation');
        },
        tableStyles = function () {
            $('.dataTables_filter input').addClass("input-small");
            $('.dataTables_filter input').parent().parent().parent().addClass("text-right");
            $('.dataTables_length select').addClass("select2-wrapper span12");
            $('.dataTables_paginate').parent().removeClass('span12 col-md-7').addClass('col-md-6 col-xs-12 col-sm-7');
            $('.dataTables_length').parent().removeClass('col-sm-6');
            $('.dataTables_paginate').parent().parent().removeClass('row-fluid').addClass('row');
            $('.dataTables_info').parent().removeClass('col-md-5').addClass('col-md-6 col-xs-12 col-sm-5');
        },
        refreshGrid = function () {
            var table = view.DataTable({
                "bProcessing": false,
                "sPagination": true,
                "bAutoWidth": false,
                "destroy": true,
                //"responsive": true,
                "scrollX": true,
                "bServerSide": true,
                "sAjaxSource": "/TaktTime/GetAllTaktTime",
                "pagingType": "simple_numbers",
                "aoColumnDefs": [
                    {
                        "mData": null,
                        "aTargets": [0],
                        "bSortable": false,
                        "bSearchable": false
                    },
                    {
                        "mData": 'MonthYear',
                        "bSearchable": false,
                        "bSortable": false,
                        "aTargets": [1]
                    },
                    {
                        "mData": 'HVTarget',
                        "bSearchable": false,
                        "bSortable": false,
                        "aTargets": [2]
                    },
                    {
                        "mData": 'LVTarget',
                        "bSearchable": false,
                        "bSortable": false,
                        "aTargets": [3]
                    },
                    {
                        "mData": 'Id',
                        "aTargets": [4],
                        "bSortable": false,
                        "bSearchable": false,
                        "mRender": function (data, type, full) {
                            var button = '';
                            button += '<button class="btn btn-primary no-border editTaktTime" data-Id="' + data
                                + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ';
                            button += '<button class="btn btn-danger no-border btnDelete" data-Id="' + data
                                + '" title="Delete"><i class="fa fa-times"></i>&nbsp Delete</button> ';

                            //button += '<button class="btn btn-primary no-border btnBarcode" data-Id="' + full.Barcode
                            //            + '" title="Barcode"><i class="fa fa-barcode"></i>&nbsp Barcode</button> ';

                            return button;
                        }
                    }
                ],
                "fnInfoCallback": function (oSettings, iStart, iEnd, iMax, iTotal, sPre) {
                    $('.page-content').css('height', $('.page-container').height());
                },
                "fnDrawCallback": function (oSettings) {
                    $(oSettings.aoColumns[0].nTh).attr("class", "");

                },
                "oLanguage": {
                    "sLengthMenu": "_MENU_ ",
                    "sInfo": "Showing <b>_START_ to _END_</b> of _TOTAL_ entries"
                },
                "createdRow": function (row, data, index) {
                    var pageInfo = table.page.info();
                    $('td', row).eq(0).html(index + 1 + pageInfo.page * pageInfo.length);
                }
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
            tableStyles();

        },
        fnCreate = function (e) {
            e.preventDefault();
            //var url = "/TaktTime/Create";
            //window.location.href = url;
        },
        fnShowAddTaktTime = function (operation) {
            //var html = "<label>Select Projects below currently in assembly line to apply the changes.</label>";
            $("#add-takt-time").html('');
            //$("#add-takt-time").append(html);

            addtaktTimeModal.modal({ backdrop: 'static' });
        },
        fnShowEditTaktTime = function (operation) {
            //var html = "<label>Select Projects below currently in assembly line to apply the changes.</label>";
            $("#add-takt-time").html('');
            //$("#add-takt-time").append(html);

            edittaktTimeModal.modal({ backdrop: 'static' });
        },
        //fnEdit = function (e) {
        //    e.preventDefault();
        //    var id = $(this).attr('data-Id');
        //    var url = "/TaktTime/Edit/" + id;
        //    window.location.href = url;
        //},
        fnConfirmDelete = function (e) {
            e.preventDefault();
            var id = $(this).attr("data-Id");
            var param = { id: id };
            var message = '<p>Are you sure you want to delete this Takt Time?</p>';
            warningBox(message, param);
        },
        fnDelete = function (id) {
            var url = '/TaktTime/Delete';
            $.ajax({
                type: 'POST',
                url: '/TaktTime/Delete?Id=' + id,
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
                message = response.message;

                if (response.success) {
                    successBox(message);
                    //refreshGrid();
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

        notification = function (message, type) {
            var notify = noty({
                text: message,
                layout: 'topCenter',
                type: type
            })

            notify.setTimeout(2000);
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
        warningBox = function (message, param) {
            $('#warning-box .mb-content').empty();
            $('#warning-box .mb-content').html(message);
            $('#warning-box').addClass('open');

            $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
        };
    return {
        onDocumentReady: onDocumentReady,
    };
}(jQuery));

jQuery(app.TaktTimeManagement.onDocumentReady);
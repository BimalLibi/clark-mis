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
            //$(document).on('click', '.editTaktTime', fnShowEditTaktTime);
            //$(document).on('click', '.btnTaktTimeEdit', fnEdit);
            $(document).on('click', '.btnDelete', fnConfirmDelete);
            $(document).on('click', '#warning-box .btn-Ok', function (e) {
                e.preventDefault();
                $('#warning-box').removeClass('open');
                var obj = $(this).data('param');
                var params = JSON.parse(obj)

                fnDelete(params);
                $(this).data('param', "");
            });
            $("#success-box").find(".mb-control-close").on('click', function (e) {
                e.preventDefault();
                refreshGrid();
            });
        },
        initUI = function () {
            refreshGrid();
            $(document).on('click', '.btn-addSubmit', fnAddSave);
            $(document).on('click', '.btn-editSubmit', fnEditSave);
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
                var hv_id = $(this).attr("data-Id");
                var lv_id = $(this).attr("data-lvId");
                var param = { hvTaktTimeid: hv_id, lvTaktTimeid: lv_id };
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
                    fnDelete(params);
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
                var hvId = $(this).attr('data-Id');
                var lvId = $(this).attr('data-lvId');
                //var lvId = $(this).attr('data-lvId');
                fnShowEditTaktTime("EDIT-TAKT-TIME", hvId, lvId);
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
                "bFilter": false,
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
                        "mData": 'HVTaktTimeId',
                        "aTargets": [4],
                        "bSortable": false,
                        "bSearchable": false,
                        "mRender": function (data, type, full) {
                            var button = '';
                            button += '<button class="btn btn-primary no-border editTaktTime" data-Id="' + data
                                + '" data-lvId="' + full.LVTaktTimeId +'" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ';
                            button += '<button class="btn btn-danger no-border btnDelete" data-Id="' + data
                                + '" data-lvId="' + full.LVTaktTimeId +'" title="Delete"><i class="fa fa-times"></i>&nbsp Delete</button> ';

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
        fnShowEditTaktTime = function (operation,hvId,lvId) {
            //var html = '<input type="hidden" id="HV-id" value="' + hvId + '">' + '<input type="hidden" id="HV-id" value="' + lvId + '">';
            //$("#edit-takt-time").html('');
            //$("#edit-takt-time").append(html);

            //edittaktTimeModal.modal({ backdrop: 'static' });
            loadEditTaktTime(hvId, lvId);
        },
        loadEditTaktTime = function (hvId, lvId) {
            var url = "/TaktTime/Edit?hvLineAndonLocationId=" + hvId + "&lvLineAndonLocationId=" + lvId;
            $.ajax({
                url: url
            }).done(function (response) {
                $('#edittaktTimeModal').html(response);
                $.validator.unobtrusive.parse("#EditTaktTime");
                edittaktTimeModal.modal({ backdrop: 'static' });
                //views = $('#tableForAllModel');
                //if ($('#tableForAllModel').length != 0) {
                //    refreshRangeGrid(questionId, $('#tableForAllModel').attr('data-rangetype'));
                //}

                //initEvent();
                //$('#QuestionType').trigger('change');
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                //notification(message, error);
                errorBox(message);
                return false;
            });
        },
        fnConfirmDelete = function (e) {
            e.preventDefault();
            var hv_id = $(this).attr("data-Id");
            var lv_id = $(this).attr("data-lvId");
            var param = { hvTaktTimeid: hv_id, lvTaktTimeid: lv_id };
            var message = '<p>Are you sure you want to delete this Takt Time?</p>';
            warningBox(message, param);
        },
        fnDelete = function (param) {
            var url = '/TaktTime/Delete';
            $.ajax({
                type: 'POST',
                url: '/TaktTime/Delete?hvTaktTimeid=' + param.hvTaktTimeid + '&lvTaktTimeid=' + param.lvTaktTimeid,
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
        fnSaveAddTaktTime = function (formValue) {
            var defer = $.Deferred();

            $.ajax({
                url: '/TaktTime/CreateTaktTime',
                type: 'POST',
                data: formValue
            }).done(function (response) {
                defer.resolve(response);
            }).fail(function (err) {
                defer.reject(err);
            });

            return defer.promise();
        },
        fnAddSave = function (e) {
            e.preventDefault();
            jQuery.ajaxSettings.traditional = false;
            var form = $("#AddTaktTime");
            if (!form.valid()) {
                var msg = "Please fill all the required fields.";
                errorBox(msg);
                return;
            }
            $.when(fnSaveAddTaktTime(form.serialize()))
                .done(function (response) {
                    if (response.success) {
                        successBox(response.message);
                    } else {
                        if (response.message.toLowerCase().indexOf("error") !== -1) {
                            $('#loadingDiv').hide();
                            errorBox(response.message);
                        } else {
                            $('#loadingDiv').hide();
                            warningBox(response.message);
                        }
                    }
                 }).fail(function (err) {
                    var message = "Error occurred. Query cannot be processed.";
                    errorBox(message);
                    return false;
                });
            
        },
        fnSaveEditTaktTime = function (formValue) {
            var defer = $.Deferred();

            $.ajax({
                url: '/TaktTime/UpdateTaktTime',
                type: 'POST',
                data: formValue
            }).done(function (response) {
                defer.resolve(response);
            }).fail(function (err) {
                defer.reject(err);
            });

            return defer.promise();
        },
        fnEditSave = function (e) {
            e.preventDefault();
            jQuery.ajaxSettings.traditional = false;

            var form = $("#EditTaktTime");
            if (!form.valid()) {
                var msg = "Please fill all the required fields.";
                errorBox(msg);
                return;
            }
            $.when(fnSaveEditTaktTime(form.serialize()))
                .done(function (response) {
                    if (response.success) {
                        successBox(response.message);
                    } else {
                        if (response.message.toLowerCase().indexOf("error") !== -1) {
                            $('#loadingDiv').hide();
                            errorBox(response.message);
                        } else {
                            $('#loadingDiv').hide();
                            warningBox(response.message);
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
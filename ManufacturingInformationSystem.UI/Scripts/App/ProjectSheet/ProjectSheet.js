/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.projectSheet = (function ($) {
    var view = $('#table-list');
    var viewStationScanLog = $('#stationScanLog');
    var viewStationLogTable = $('#table-scanlog-list');
    var modalSetSequence = $('#SetSequenceModal');
    var detailModal = $('#detailModal');

    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $(document).on('click', '.search', fnSearch);
        $(document).on('click', '#reset', fnReset);
        $(document).on('click', '.createTruckModel', fnCreate);
        $(document).on('click', '.btnTruckModelEdit', fnEdit);
        $(document).on('click', '.btnDelete', fnConfirmDelete);
        $(document).on('click', '#warning-box .btn-Ok', function (e) {
            e.preventDefault();
            $('#warning-box').removeClass('open');
            var obj = $(this).data('param');
            var params = JSON.parse(obj)
            fnDelete(params.id);
            $(this).data('param', "");
        });
        $(document).on('click', '.btnViewDetails', fnViewDetails);
        $(document).on('click', '.btnSetSequence', function (e) {
            e.preventDefault();
            var id = $(this).attr("data-Id");
            var sequenceNumber = $(this).attr("sequence-number");
            $(document).find('#sequenceNumber').val(sequenceNumber);
            $(document).find('#sequenceNumber').attr("data-Id", id);

            modalSetSequence.modal({ backdrop: 'static' });
        });
        $(document).on('click', '#btnModelSave', fnSetSequence);
        $(document).on('click', '#submitComment', fnSubmitComment);

        $(document).on('click', '.export-to-xls', fnExportToXLS);
    },

    initUI = function () {
        $(document).find(".datepicker").datepicker({
            format: applicationConfig.datePickerFormat,
            //beforeShowDay: $.datepicker.noWeekends,
            autoclose: true
        });

        $('#truckModel').select2({
            placeholder: "Select Models",
            width: "100%"
        });
        $('#station').select2({
            placeholder: "Select Models",
            width: "100%"
        });
        var params = { dateType: null, from: null, to: null, currentStationIds: null, projectNo: null, truckModelIds: null }
        refreshGrid(params);
    },
    fnExportToXLS = function (e) {
        e.preventDefault();
        var params = {};

        params.dateType = $('#dateType').val();
        params.from = $('#fromDate').val();
        params.to = $('#toDate').val();
        params.projectNo = $('#ProjectNo').val();
        params.currentStationIds = $("#station").val() != null ? $("#station").val().join(',') : null;
        params.truckModelIds = $("#truckModel").val() != null ? $("#truckModel").val().join(',') : null;

        $.ajax({
            type: "GET",
            url: "/ProjectSheet/ExportProcessSheet",
            data:params
        }).done(function (response) {
            var actualFileName = response.actualFileName;
            var url = "/ProjectSheet/DownLoadExcel?actualFileName=" + actualFileName;
           // window.open("/ProjectSheet/DownLoadExcel?actualFileName=" + actualFileName, "_blank");
            window.location.href = url;
        });

    },
    fnSearch = function (e) {
            e.preventDefault();

            var params = {};

            params.dateType = $('#dateType').val();
            params.from = $('#fromDate').val();
            params.to = $('#toDate').val();
            params.projectNo = $('#ProjectNo').val();
            params.currentStationIds = $("#station").val() != null ? $("#station").val().join(',') : null;
            params.truckModelIds = $("#truckModel").val() != null ? $("#truckModel").val().join(',') : null;
            refreshGrid(params);
            view.DataTable().draw();
        },
    fnReset = function (e) {
         e.preventDefault();
         $('#dateType').val('');
         $('#fromDate').val('')
         $('#toDate').val('')
         $('#ProjectNo').val('');
         $("#station").select2("val", "");
         $("#truckModel").select2("val", "");

    },
    fnSetSequence = function (e) {
        e.preventDefault();
        var url = '/ProjectSheet/SetSequence';
        var sequenceNumber = $('#sequenceNumber').val();
        var id = $('#sequenceNumber').attr("data-Id");
        var isSuccess;

        $.post(url, { id: id, sequence: sequenceNumber }, function (response) {
            isSuccess = response.success;
            message = response.message;
            if (response.success) {
                modalSetSequence.modal('hide');
                successBox(message);
                refreshGrid();
            } else {
                errorBox(message);
            }

            //buttonClass = response.success == true ? "btn-success" : "btn-danger";
            //swal({
            //    text: message,
            //    showCancelButton: false,
            //    confirmButtonClass: buttonClass,
            //    confirmButtonText: 'Ok',
            //    closeOnConfirm: response.success
            //}).then(function (isConfirm) {
            //    if (isConfirm) {
            //        if (isSuccess) {
            //            refreshGrid();
            //        }
            //    }
            //});
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
            //swal({
            //    text: message,
            //    showCancelButton: true,
            //    cancelButtonClass: 'btn-secondary waves-effect',
            //    confirmButtonClass: 'btn-danger waves-effect waves-light'
            //});
            return false;
        });
    },
    fnViewDetails = function (e) {
        e.preventDefault();
        var id = $(this).attr('data-Id');
        $.get('/ProjectSheet/Detail', { id: id }, function (response) {
            detailModal.find('div.modal-body').html(response);
            detailModal.modal({ backdrop: 'static' });
            detailModal.find('.modal-title').html('Project Sheet Detail');
            setTimeout(function () {
                var commentWrapHeight = $('.form-details').height() - 75;
                $('.comment-lists-wrapper').slimScroll({
                    height: commentWrapHeight + 'px',
                    alwaysVisible: true
                });
            }, 500);


            //$.each('div #commentReason', function (index, value) {
            //    $(this).select2({
            //        placeholder: "Select Reasons",
            //        width: "100%"
            //    });
            //});

            $(document).find('div #commentReason').each(function (index, value) {
                $(this).select2({
                    placeholder: "Select Reasons",
                    width: "100%"
                });
            });

            //$('#commentReason').select2({
            //    placeholder: "Select Reasons",
            //    width: "100%"
            //});
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            swal({
                text: message,

                showCancelButton: true,
                cancelButtonClass: 'btn-secondary waves-effect',
                confirmButtonClass: 'btn-danger waves-effect waves-light'
            });
            return false;
        });
    }
    tableStyles = function () {
        $('.dataTables_filter input').addClass("input-small");
        $('.dataTables_filter input').parent().parent().parent().addClass("text-right");
        $('.dataTables_length select').addClass("select2-wrapper span12");
        $('.dataTables_paginate').parent().removeClass('span12 col-md-7').addClass('col-md-6 col-xs-12 col-sm-7');
        $('.dataTables_length').parent().removeClass('col-sm-6');
        $('.dataTables_paginate').parent().parent().removeClass('row-fluid').addClass('row');
        $('.dataTables_info').parent().removeClass('col-md-5').addClass('col-md-6 col-xs-12 col-sm-5');
    },
    refreshGrid = function (obj) {
        var table = view.DataTable({
            "bProcessing": false,
            "sPagination": true,
            "bAutoWidth": false,
            "destroy": true,
            //"responsive": false,
            "bServerSide": true,
            "scrollX": true,
            "bFilter": false,
            'ajax': {
                "url": "/ProjectSheet/GetAllProjectSheets",
                "type": "POST",
                "data": obj
            },
            "pagingType": "simple_numbers",
            "aoColumnDefs": [
                {
                    "mData": 'SequenceNumber',
                    "aTargets": [0],
                    "bSortable": false,
                    "bSearchable": false
                },
                {
                    "mData": 'ProjectNumber',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [1]
                },
                {
                    "mData": 'SerialNumber',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [2]
                },
                 {
                     "mData": 'PlannedSetDate',
                     "bSearchable": false,
                     "bSortable": false,
                     "aTargets": [3]
                 },
                {
                    "mData": 'ActualSetDate',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [4]
                },
                 {
                     "mData": 'PlannedOfflineDate',
                     "aTargets": [5],
                     "bSortable": false,
                     "bSearchable": false
                 },
                {
                    "mData": 'ActualOfflineDate',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [6]
                },
                {
                    "mData": 'ProductionCompleteDate',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [7]
                },
                 {
                     "mData": 'ProjectCloseDate',
                     "bSearchable": false,
                     "bSortable": false,
                     "aTargets": [8]
                 },
                {
                    "mData": 'PromiseDate',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [9]
                },
                 {
                     "mData": 'TruckModel',
                     "bSearchable": false,
                     "bSortable": false,
                     "aTargets": [10]
                 },
                {
                    "mData": 'SOLDFS',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [11]
                },
                 {
                     "mData": 'EstimatedCost',
                     "bSearchable": false,
                     "bSortable": false,
                     "aTargets": [12]
                 },
                {
                    "mData": 'ProductionOrdersStatus',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [13]
                },
                {
                    "mData": 'JobCard',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [14]
                },
                {
                    "mData": 'BarcodeNumber',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [15]
                },
                {
                    "mData": 'CurrentStation',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [16]
                },
                {
                    "mData": 'CurrentStationDate',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [17]
                },
                {
                    "mData": 'Notes',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [18]
                },
                {
                    "mData": 'MFGNotes',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [19]
                },
                {
                    "mData": 'Id',
                    "aTargets": [20],
                    "bSortable": false,
                    "bSearchable": false,
                    "mRender": function (data, type, full) {
                        var button = '<button class="btn btn-primary no-border btnTruckModelEdit" data-Id="' + data
                                    + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ' +
                        '<button class="btn btn-primary no-border btnViewDetails" data-Id="' + data
                                + '" title="View Details"><i class="fa fa-eye"></i>&nbsp View Details</button> ';

                        if (full.PlannedSetDate != "" && full.PlannedOfflineDate != "" && full.ProcessingStageName != "Completion Station") {
                            button += '<button class="btn btn-success no-border btnSetSequence" data-Id="' + data
                                    + '" sequence-number = "' + full.SequenceNumber + '" title="Set Sequence"><i class="fa fa-pencil"></i>&nbsp Set Sequence</button> ';
                        }

                        return button;
                    }
                }
            ],
            "fnDrawCallback": function (oSettings) {
                $(oSettings.aoColumns[0].nTh).attr("class", "");

            },
            "oLanguage": {
                "sLengthMenu": "_MENU_ ",
                "sInfo": "Showing <b>_START_ to _END_</b> of _TOTAL_ entries"
            }//,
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
        tableStyles();
    },
    fnCreate = function (e) {
        e.preventDefault();
        var url = "/TruckModel/Create";
        window.location.href = url;
    },
    fnEdit = function (e) {
        e.preventDefault();
        var id = $(this).attr('data-Id');
        var url = "/ProjectSheet/Edit/" + id;
        window.location.href = url;
    },
    fnConfirmDelete = function (e) {
        e.preventDefault();
        var id = $(this).attr("data-Id");
        var param = { id: id };
        var message = '<p>Are you sure you want to delete this item?</p>';
        warningBox(message, param);
    },
    fnDelete = function (id) {
        var url = '/TruckModel/Delete';
        $.ajax({
            type: 'POST',
            url: '/TruckModel/Delete?Id=' + id,
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).done(function (response) {
            message = response.message;

            buttonClass = response.success == true ? "btn-success" : "btn-danger";
            swal({
                text: message,
                showCancelButton: false,
                confirmButtonClass: buttonClass,
                confirmButtonText: 'Ok',
                closeOnConfirm: response
            }).then(function (isConfirm) {
                if (response.success) {
                    //window.location.href = "/TruckModel/Index";
                    refreshGrid();
                }
            });
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            swal({
                text: message,
                showCancelButton: true,
                cancelButtonClass: 'btn-secondary waves-effect',
                confirmButtonClass: 'btn-danger waves-effect waves-light'
            });
            return false;
        });
    },
    fnSubmitComment = function (e) {
        e.preventDefault();
        var projectSheetStationScanLogId = $(this).attr("data-logid");
        var comments = $(this).parent().find('#comment').val();
        var commentReason = $(this).parent().find("#commentReason").val() != null ? $(this).parent().find("#commentReason").val().join(',') : null;
        //console.log(projectSheetStationScanLogId);
        //console.log(comments);
        //console.log(commentReason);
        //return;

        $.post('/ProjectSheet/AddComment', { projectScanLogId: projectSheetStationScanLogId, comment: comments, reason: commentReason }, function (response) {
            isSuccess = response.success;
            if (response.success) {
                detailModal.modal('hide');
                successBox(response.message);
                refreshGrid();
            } else {
                errorBox(message);
            }

            //message = response.message;

            //buttonClass = response.success == true ? "btn-success" : "btn-danger";
            //swal({
            //    text: message,
            //    showCancelButton: false,
            //    confirmButtonClass: buttonClass,
            //    confirmButtonText: 'Ok',
            //    closeOnConfirm: response.success
            //}).then(function (isConfirm) {
            //    if (isConfirm) {
            //        if (isSuccess) {
            //            refreshGrid();
            //        }
            //    }
            //});
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
            //swal({
            //    text: message,
            //    showCancelButton: true,
            //    cancelButtonClass: 'btn-secondary waves-effect',
            //    confirmButtonClass: 'btn-danger waves-effect waves-light'
            //});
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

jQuery(app.projectSheet.onDocumentReady);

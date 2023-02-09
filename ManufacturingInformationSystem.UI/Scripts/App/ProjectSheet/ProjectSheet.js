// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.projectSheet = (function ($) {
    var view = $('#table-list');
    var viewStationScanLog = $('#stationScanLog');
    var viewStationLogTable = $('#table-scanlog-list');
    var modalSetSequence = $('#SetSequenceModal');
    var detailModal = $('#detailModal');
    var defaultPage = 0;
    var table;
    var productionOrderStatuses = [];
    var jobCardStatuses = [];
    var isDropdownEditorShown = false;
    var arrHolidayDate = [];

    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
        initEvent = function () {
            $.get('/ProjectSheet/GetHolidayList', function (response) {
                $.each(response, function (index, val) {
                    arrHolidayDate.push(val);
                });
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                errorBox(message);
                return false;
            });

            $('#table-list tbody').on('click', 'td.details-control', function () {
                var tr = $(this).closest('tr');
                var row = table.row(tr);

                if (row.child.isShown()) {
                    // This row is already open - close it
                    row.child.hide();
                    tr.removeClass('shown');
                }
                else {
                    // Open this row
                    row.child(format(row.data())).show();
                    tr.addClass('shown');
                }
            });

            $(document).on('click', '.search', fnSearch);
            $(document).on('click', '#reset', fnReset);
            $(document).on('click', '.createTruckModel', fnCreate);
            $(document).on('click', '.btnTruckModelEdit', fnEdit);
            $(document).on('click', '#table-list .btnDel', fnConfirmDelete);
            $(document).on('click', '#back', fnBack);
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
                $.get('/ProjectSheet/SetSequence?id=' + id)
                    .done(function (response) {
                        if (response) {
                            if (response.data.Proposed) {
                                $(document).find('.proposed').removeClass("hidden");
                            } else {
                                $(document).find('.proposed').addClass("hidden");
                            }
                            $(document).find('#sequenceNumber').val(response.data.SequenceNumber);
                            $(document).find('#sequenceNumber').attr("data-Id", id);
                            modalSetSequence.modal({ backdrop: 'static' });
                        }
                    });
                //var sequenceNumber = $(this).attr("sequence-number");
                //$(document).find('#sequenceNumber').val(sequenceNumber);
                //$(document).find('#sequenceNumber').attr("data-Id", id);
                //modalSetSequence.modal({ backdrop: 'static' });
                ////modalSetSequence.find('#sequenceNumber').focus();
            });

            $(document).on('click', '#btnModelSave', fnSetSequence);
            $(document).on('click', '#submitComment', fnSubmitComment);
            $(document).on('click', '.export-to-xls', fnExportToXLS);
            $("#success-box").find(".mb-control-close").on('click', function (e) {
                e.preventDefault();
                if (!$('#success-box').hasClass('scanLogAndComment-success')) {
                    table.ajax.reload(null, false);
                    //fnSearch();
                } else {
                    $(this).removeClass('scanLogAndComment-success');
                    fnGetScanLogsAndComment();
                }

            });
            $(document).keypress(function (e) {
                if (e.which == 13) {
                    //if ($("#fromDate").val() != "" || $("#toDate").val() != "" || $("#txtSearch").val() != "")
                    fnSearch();
                }
            });

            $("#warning-box").find('.btn-Ok').on('click', function (e) {
                e.preventDefault();
                var entity = $('#warning-box').data('entity');
                var previousValue = $('#warning-box').data('checked');
                if (entity) {
                    fnSaveSchedule(entity, previousValue);
                }
            });

            $(document).on('click', '#warning-box-del .btn-Ok', function (e) {
                e.preventDefault();
                var projectId = $(this).attr('data-id');
                fnDelete(projectId);
            });

            $("#warning-box").find(".mb-control-close").on('click', function (e) {
                e.preventDefault();
                var previousValue = $('#warning-box').data('checked');
                var entity = $('#warning-box').data('entity');
                $('#table-list tbody .switch').find('input').each(function (index, elem) {
                    if ($(elem).attr('data-id') == entity.ProjectSheetId) {
                        $(elem).prop('checked', previousValue);
                        return false;
                    }
                });
            });
            $(document).on('click', '#table-list .dropdown-toggle', function () {
                var tdWidthBefore = $('#table-list tbody tr td:eq(0)').width();
                var tableH = $('#table-list').offset().top + $('#table-list').height();
                var lengthOftable = $('#table-list tbody tr').length;
                var popupHeight = $(this).next('.dropdown-menu').offset().top + $(this).next('.dropdown-menu').height();
                if (popupHeight > tableH) {
                    $(this).next('.dropdown-menu').css({
                        bottom: '100%',
                        top: 'auto'
                    });
                    /*if(lengthOftable == 1) {
                        $(this).next('.dropdown-menu').css({
                            bottom: 'auto',
                            top: '100%',
                            position: 'relative'
                        });
                    }else{
                        $(this).next('.dropdown-menu').css({
                            bottom: '100%',
                            top: 'auto'
                        });
                    }*/
                }
            });
            $(document).on('change', '#table-list .scheduleProject', scheduleProject);
            $(document).on('change', '#table-list .ecoProject', fnECOProject);
            $(document).on('change', '#datatable_wrapper .truckCat', fnSearch);
            $(document).on('click', '#table-list .btnSync', fnSync);


        },

        format = function (d) {
            // `d` is the original data object for the row
            return '<table cellpadding="5" cellspacing="0" border="0" class="table-notes-holder">' +
                '<tr>' +
                '<td><span class="title-notes">Notes</span><span class="content-notes">' + d.Notes + '</span></td>' +
                '</tr>' +
                '<tr>' +
                '<td><span class="title-notes">MFG Notes</span><span class="content-notes">' + d.MFGNotes + '</span></td>' +
                '</tr>' +
                '<tr>' +
                '<td><span class="title-notes">ESQ/ECO Comments</span><span class="content-notes">' + d.ECOComment + '</span></td>' +
                '</tr>' +
                '</table>';
        },

        initUI = function () {
            $(document).find(".date").datepicker({
                format: applicationConfig.datePickerFormat,
                autoclose: true
            });

            $('#dateType').select2({
                placeholder: "Select Date Type",
                width: "100%"
            });

            $('#truckModel').select2({
                placeholder: "Select Truck Model",
                width: "100%"
            });
            $('#station').select2({
                placeholder: "Select Station",
                width: "100%"
            });
            //var params = { dateType: null, from: null, to: null, currentStationIds: null, projectNo: null, truckModelIds: null,truckCatIds:null,keyword:null }
            //refreshGrid(params);
            $.when(fnGetProductionOrderStatus(),
                fnGetJobCard()).done(function () {
                    fnSearch();
                })
        },
        fnGetProductionOrderStatus = function () {
            return $.ajax({
                url: '/ProjectSheet/GetProductionOrderStatus'
            }).done(function (response) {
                productionOrderStatuses = response.data;
            })
        },
        fnGetJobCard = function () {
            return $.ajax({
                url: '/ProjectSheet/GetJobCard'
            }).done(function (response) {
                jobCardStatuses = response.data;
            })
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
            params.keyword = $("#keyword").val();

            var truckCategoriesId = [];
            $(document).find('.truckCat').each(function (index, elem) {
                var $this = $(elem);
                if ($this.prop('checked')) {
                    truckCategoriesId.push($this.attr('data-catId'));
                }
            });

            params.truckCatIds = truckCategoriesId.join();

            $.ajax({
                type: "GET",
                url: "/ProjectSheet/ExportProcessSheet",
                data: params
            }).done(function (response) {
                var actualFileName = response.actualFileName;
                var url = "/ProjectSheet/DownLoadExcel?actualFileName=" + actualFileName;
                // window.open("/ProjectSheet/DownLoadExcel?actualFileName=" + actualFileName, "_blank");
                window.location.href = url;
            });

        },
        fnGetScanLogsAndComment = function () {
            var projectSheetId = $('#Id').val();
            $.get('/ProjectSheet/ScanLogsAndComment', { projectSheetId: projectSheetId }, function (data) {
                $('.comment-section').html('');
                $('.comment-section').html(data);

                setTimeout(function () {
                    var commentWrapHeight = $('.form-details').height() - 75;
                    $('.comment-lists-wrapper').slimScroll({
                        color: '#ffffff',
                        size: '14px',
                        height: '500px',
                        alwaysVisible: true
                    });
                }, 500);

                $(document).find('div #commentReason').each(function (index, value) {
                    //$(this).select2({
                    //    placeholder: "Select Reasons",
                    //    width: "100%",
                    //    DropdownAdapter: "AttachContainer"
                    //});
                    $(this).attr("data-placeholder", "Select Reasons");
                    $(this).data("placeholder", "Select Reasons").chosen({ width: "100%" });
                });
            }).fail(function (err) {
                var message = "Please refresh the page to reload the data.";
                errorBox(message);
                return false;
            });
        },
        fnBack = function (e) {
            e.preventDefault();
            $('.page-sidebar').show();
            toggleOverlay();
        },
        fnSearch = function () {
            var params = {};

            params.dateType = $('#dateType').val();
            params.from = $('#fromDate').val();
            params.to = $('#toDate').val();
            params.projectNo = $('#ProjectNo').val();
            params.currentStationIds = $("#station").val() != null ? $("#station").val().join(',') : null;
            params.truckModelIds = $("#truckModel").val() != null ? $("#truckModel").val().join(',') : null;
            params.keyword = $("#keyword").val();

            var truckCategoriesId = [];
            $(document).find('.truckCat').each(function (index, elem) {
                var $this = $(elem);
                if ($this.prop('checked')) {
                    truckCategoriesId.push($this.attr('data-catId'));
                }
            });

            params.truckCatIds = truckCategoriesId.join();

            refreshGrid(params);
            //view.DataTable().draw();
        },
        fnReset = function (e) {
            e.preventDefault();
            //$('#dateType').val('');
            $('#fromDate').val('')
            $('#toDate').val('')
            $('#ProjectNo').val('');
            $("#station").select2("val", "");
            $("#truckModel").select2("val", "");
            $("#dateType").select2("val", "");
            $("#keyword").val('');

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
                    //refreshGrid();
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
                errorBox(message);
                return false;
            });
        },
        fnViewDetails = function (e) {
            e.preventDefault();
            var id = $(this).attr('data-Id');
            $.get('/ProjectSheet/Detail', { id: id }, function (response) {
                $('#detail-projectSheet').find('.detail-data').html('');
                $('#detail-projectSheet').find('.detail-data').html(response);
                //detailModal.modal({ backdrop: 'static' });
                //detailModal.find('.modal-title').html('Project Sheet Detail');
                setTimeout(function () {
                    var commentWrapHeight = $('.form-details').height() - 75;
                    $('.comment-lists-wrapper').slimScroll({
                        color: '#ffffff',
                        size: '14px',
                        height: '500px',
                        alwaysVisible: true
                    });
                }, 500);

                $(document).find('div #commentReason').each(function (index, value) {
                    //$(this).select2({
                    //    placeholder: "Select Reasons",
                    //    width: "100%",
                    //    DropdownAdapter: "AttachContainer"
                    //});
                    $(this).attr("data-placeholder", "Select Reasons");
                    $(this).data("placeholder", "Select Reasons").chosen({ width: "100%" });
                });

                $('.page-sidebar').hide();
                toggleOverlay();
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
        refreshGrid = function (obj) {
            if (/[?&]pageNumber=/.test(location.search)) {
                if (parseInt(getParameterByName("pageNumber")) == 1) {
                    defaultPage = 0;
                } else {
                    defaultPage = parseInt(getParameterByName("pageNumber") - 1) * 10;
                }
            }
            table = view.DataTable({
                "bProcessing": false,
                "sPagination": true,
                "bAutoWidth": false,
                "destroy": true,
                //"responsive": false,
                "bServerSide": true,
                //"scrollX": true,
                "bFilter": false,
                "displayStart": defaultPage,
                'ajax': {
                    "url": "/ProjectSheet/GetAllProjectSheets",
                    "type": "POST",
                    "data": obj
                },
                "pagingType": "simple_numbers",
                "aoColumnDefs": [

                    {
                        "mData": 'Id',
                        //"width":'250px',
                        "aTargets": [0],
                        "bSortable": false,
                        "bSearchable": false,
                        "mRender": function (data, type, full) {
                            var button = '<a class="dropdown-item btnTruckModelEdit" href="/ProjectSheet/Edit/' + data + '" data-Id="' + data + '" title="Edit">Edit</a>';
                            button += '<a class=" dropdown-item btnViewDetails" data-Id="' + data + '" title="View Details">View Details</a>';
                            button += '<a class=" dropdown-item btnSync" data-Id="' + data + '" title="sync project">Sync</a>';
                            button += '<a class=" dropdown-item btnDel" data-Id="' + data + '" title="delete project">Delete</a>';

                            if (full.PlannedSetDate != "" && full.PlannedOfflineDate != "" && full.ProcessingStageName != "Completion Station") {
                                button += '<a class=" dropdown-item btnSetSequence" data-Id="' + data + '" sequence-number = "' + full.SequenceNumber + '" title="Set Sequence">Set Sequence</a> ';
                            }
                            var dd = "";

                            dd += '<div class="btn btn-group">';
                            dd += '<button type="button" class="btn btn-info dropdown-toggle" data-toggle="dropdown" aria-expanded="false">Action <i class="fa fa-caret-down" aria-hidden="true"></i></button>';
                            dd += '<div class="dropdown-menu">'
                            dd += button;
                            dd += '</div></div>';

                            return dd;
                        }
                    },
                    {
                        "mData": 'Id',
                        //"width":'250px',
                        "aTargets": [1],
                        "className": 'details-control',
                        "bSortable": false,
                        "bSearchable": false,
                        "mRender": function (data, type, full) {
                            var button = '<span><i class="fa fa-plus"></i></span> <span class="icon-minus"><i class="fa fa-minus"></i></span>'
                            // var button = '<span></span>'
                            return button;
                        }
                    },
                    {
                        "mData": null,
                        "aTargets": [2],
                        "bSortable": false,
                        "bSearchable": false,
                        "mRender": function (data, type, full) {

                            var disabled = "disabled";
                            if (full.SequenceNumber > 0) {
                                disabled = "";// full.IsScannedAlready == true ? "disabled" : "";
                            }

                            var checked = full.IsDisplayed == true ? "checked" : "";
                            var dd = '<label class="switch">';
                            dd += '<input class="scheduleProject" type="checkbox" data-id="' + full.Id + '"' + disabled + " " + checked + '>';
                            dd += '<span></span>';
                            dd += '</label>'
                            return dd;
                        }
                    },
                    {
                        "mData": 'SequenceNumber',
                        "className": 'editable-td',
                        "aTargets": [3],
                        "bSortable": true,
                        "bSearchable": false,
                        render: function (data, type, row) {
                            return data + '<i class="fa fa-pencil" style="margin-right: -8px;"></i>'
                        }
                    },
                    {
                        "mData": 'ProjectNumber',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [4]
                    },
                    {
                        "mData": 'SerialNumber',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [5]
                    },
                    {
                        "mData": null,
                        "aTargets": [6],
                        "bSortable": false,
                        "bSearchable": false,
                        "mRender": function (data, type, full) {

                            var checked = full.IsECO == true ? "checked" : "";
                            var dd = '<label class="switch">';
                            dd += '<input class="ecoProject" type="checkbox" data-id="' + full.Id + '"' + checked + '>';
                            dd += '<span></span>';
                            dd += '</label>'
                            return dd;
                        }
                    },
                    {
                        "mData": 'PlannedSetDate',
                        "className": 'editable-td',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [7],
                        render: function (data, type, row) {
                            return data + '<i class="fa fa-pencil"></i>'
                        }
                    },
                    {
                        "mData": 'ActualSetDate',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [8]
                    },
                    {
                        "mData": 'PlannedOfflineDate',
                        "aTargets": [9],
                        "bSortable": true,
                        "bSearchable": false
                    },
                    {
                        "mData": 'InspectionLastScanDate',
                        "aTargets": [10],
                        "bSortable": false,
                        "bSearchable": false
                    },
                    {
                        "mData": 'AdjustmentLastScanDate',
                        "aTargets": [11],
                        "bSortable": false,
                        "bSearchable": false
                    },
                    {
                        "mData": 'RecheckLastScanDate',
                        "aTargets": [12],
                        "bSortable": false,
                        "bSearchable": false
                    },
                    {
                        "mData": 'BULastScanDate',
                        "aTargets": [13],
                        "bSortable": false,
                        "bSearchable": false
                    },
                    {
                        "mData": 'ActualOfflineDate',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [14]
                    },
                    {
                        "mData": 'ProductionCompleteDate',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [15]
                    },
                    {
                        "mData": 'ProjectCloseDate',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [16]
                    },
                    {
                        "mData": 'PromiseDate',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [17]
                    },
                    {
                        "mData": 'TruckModel',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [18]
                    },
                    {
                        "mData": 'SOLDFS',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [19]
                    },
                    {
                        "mData": 'EstimatedCost',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [20],
                        "mRender": function (data, type, full) {
                            var dd = "";
                            if (data != null || data != undefined) {
                                if (data.toString().indexOf('.') !== -1) {
                                    var cost = data.toFixed(4).split('.');
                                    dd = cost[0].toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") + "." + cost[1];//;.toFixed(2);
                                } else {
                                    dd = data.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
                                }
                            } else {
                                dd = "";
                            }
                            return '$' + dd;
                        }
                    },
                    {
                        "mData": 'ProductionOrdersStatus',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [21],
                        "name": 'ProductionOrdersStatus'
                    },
                    {
                        "mData": 'JobCard',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [22],
                        "name": 'JobCard'
                    },
                    {
                        "mData": 'BarcodeNumber',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [23]
                    },
                    {
                        "mData": 'CurrentStation',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [24]
                    },
                    {
                        "mData": 'CurrentStationDate',
                        "bSearchable": false,
                        "bSortable": true,
                        "aTargets": [25]
                    },
                    //{
                    //    "mData": 'Notes',
                    //    "bSearchable": false,
                    //    "bSortable": true,
                    //    "aTargets": [22]
                    //},
                    //{
                    //    "mData": 'MFGNotes',
                    //    "bSearchable": false,
                    //    "bSortable": true,
                    //    "aTargets": [23]
                    //},
                    //{
                    //    "mData": 'ECOComment',
                    //    "bSearchable": false,
                    //    "bSortable": true,
                    //    "aTargets": [24]
                    //}
                ],
                //"lengthMenu": [1,2,3,4,10, 25, 50],
                "fnDrawCallback": function (oSettings) {
                    $(oSettings.aoColumns[0].nTh).attr("class", "");
                    $('#table-list > thead > tr > th.sorting_desc').removeClass('sorting_desc');

                },
                "fnInfoCallback": function (oSettings, iStart, iEnd, iMax, iTotal, sPre) {
                    $('.page-content').css('height', $('.page-container').height());
                },
                "initComplete": function () {
                    $('#table-list > thead > tr > th.sorting_desc').removeClass('sorting_desc');
                    $('.dataTable').wrap('<div class="dataTables_scroll" />');


                },
                "oLanguage": {
                    "sLengthMenu": "_MENU_ ",
                    "sInfo": "Showing <b>_START_ to _END_</b> of _TOTAL_ entries"
                },
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    if (aData.IsProblematic) {
                        $(nRow).addClass('highlight');
                    } else {
                        $(nRow).removeClass('highlight');
                    }
                    renderProductionStatusDropDown(table, iDisplayIndex, aData);
                    renderJobCardDropDown(table, iDisplayIndex, aData);
                },
                "order": [[5, 'asc']],
                select: {
                    style: 'os',
                    items: 'cell'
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

            table
                .on('select', function (e, dt, type, indexes) {
                    if (type == 'cell') {
                        var allowedEditedColumns = ["SequenceNumber", "PlannedSetDate"];
                        var column = table.column(indexes[0].column);
                        var columnDataSource = column.dataSrc();
                        if (allowedEditedColumns.indexOf(columnDataSource) > -1) {
                            var rowIndexes = indexes.map(function (item) {
                                return item.row;
                            });
                            var rowData = table.rows(rowIndexes).data().toArray();
                            var editor = 'textBox';
                            switch (columnDataSource) {
                                case 'SequenceNumber':
                                    editor = 'numericTextBox';
                                    showEditor(table.cell(indexes[0]).nodes().to$(), editor, rowData[0], columnDataSource, function (newValue, oldValue) {
                                        table.cell(indexes[0]).deselect();
                                        if (newValue == oldValue) {
                                            return;
                                        }
                                        showSavingLoader();
                                        $.when(fnSetSequenceInline(rowData[0].Id, newValue)).done(function (response) {
                                            hideSavingLoader();
                                            var isSuccess = response.success;
                                            var message = response.message;
                                            if (isSuccess == true) {
                                                refreshGrid();
                                            } else {
                                                //table.cell(indexes[0]).nodes().to$().html(oldValue);
                                                if (message.toLowerCase().indexOf("error") != -1) {
                                                    errorBox(message);
                                                    refreshGrid();
                                                } else {
                                                    $('#loadingDiv').hide();
                                                    warningBox(message);
                                                    refreshGrid();
                                                }
                                            }
                                        }).fail(function (err) {
                                            hideSavingLoader();
                                            //table.cell(indexes[0]).nodes().to$().html(oldValue);
                                            var message = "Error occurred. Query cannot be processed.";
                                            errorBox(message);
                                            //return false;
                                        })
                                    });
                                    break;
                                case 'PlannedSetDate':
                                    editor = 'datePicker';
                                    showEditor(table.cell(indexes[0]).nodes().to$(), editor, rowData[0], columnDataSource, function (newValue, oldValue) {
                                        table.cell(indexes[0]).deselect();
                                        if (newValue == oldValue) {
                                            return;
                                        }
                                        showSavingLoader();
                                        $.when(fnSetPlannedSetDateInline(rowData[0].Id, newValue)).done(function (response) {
                                            hideSavingLoader();
                                            var isSuccess = response.success;
                                            var message = response.message;
                                            if (isSuccess == true) {
                                                refreshGrid();
                                            } else {
                                                table.cell(indexes[0]).nodes().to$().html(oldValue);
                                                if (message.toLowerCase().indexOf("error") != -1) {
                                                    errorBox(message);
                                                    refreshGrid();
                                                } else {
                                                    warningBox(message);
                                                    refreshGrid();
                                                }
                                            }
                                        }).fail(function (err) {
                                            hideSavingLoader();
                                            table.cell(indexes[0]).nodes().to$().html(oldValue);
                                            var message = "Error occurred. Query cannot be processed.";
                                            errorBox(message);
                                            return false;
                                        });
                                    });
                                    break;
                                default:
                                    editor = 'textBox';
                                    break;
                            }

                        }
                    } else {
                        var rowData = table.rows(indexes).data().toArray();
                    }
                    // events.prepend('<div><b>' + type + ' selection</b> - ' + JSON.stringify(rowData) + '</div>');
                })
                .on('deselect', function (e, dt, type, indexes) {
                    //var rowData = table.rows(indexes).data().toArray();
                    console.log('<div><b>' + type + ' <i>de</i>selection</b> - ' + JSON.stringify(indexes) + '</div>');
                });
            tableStyles();
        },
        renderProductionStatusDropDown = function (table, iDisplayIndex, aData) {
            var selectInput = $('<select class="form-control" style=" appearance: menulist; -moz-appearance: menulist; -webkit-appearance: menulist;">');
            var dropdownDataSource = [{ Id: null, Name: '' }].concat(productionOrderStatuses.map(function (item) {
                return {
                    Id: item.Id,
                    Name: item.Caption
                }
            }));
            $.each(dropdownDataSource, function (index, value) {
                var $option = $('<option>').attr('value', value.Id).text(value.Name);
                if (aData['ProductionOrdersStatusId'] == value.Id) {
                    $option.attr("selected", "selected");
                }
                selectInput.append($option);
            })
            var targetElement = table.cell(iDisplayIndex, "ProductionOrdersStatus:name").nodes().to$();
            targetElement.html(selectInput);
            selectInput.on('change', function (e) {
                var selectControl = $(this);
                showSavingLoader();
                $.when(fnSetProductionOrdersStatusInline(aData.Id, selectControl.val())).done(function (response) {
                    hideSavingLoader();
                    var isSuccess = response.success;
                    var message = response.message;
                    if (isSuccess == true) {
                        refreshGrid();
                    } else {
                        selectInput.val(aData.ProductionOrdersStatusId);
                        if (message.toLowerCase().indexOf("error") != -1) {
                            errorBox(message);
                            refreshGrid();
                        } else {
                            $('#loadingDiv').hide();
                            warningBox(message);
                            refreshGrid();
                        }
                    }
                }).fail(function (err) {
                    hideSavingLoader();
                    selectInput.val(aData.ProductionOrdersStatusId);
                    var message = "Error occurred. Query cannot be processed.";
                    errorBox(message);
                    refreshGrid();
                    return false;
                })
            });

            //selectInput.select2({
            //    placeholder: "Select",
            //    width: "100%"
            //});
        },
        renderJobCardDropDown = function (table, iDisplayIndex, aData) {
            var selectInput = $('<select class="form-control" style=" appearance: menulist; -moz-appearance: menulist; -webkit-appearance: menulist;">');
            //selectInput.addClass("form-control");
            var dropdownDataSource = [{ Id: null, Name: '' }].concat(jobCardStatuses.map(function (item) {
                return {
                    Id: item.Id,
                    Name: item.Caption
                }
            }));
            $.each(dropdownDataSource, function (index, value) {
                var $option = $('<option>').attr('value', value.Id).text(value.Name);
                if (aData['JobCardId'] == value.Id) {
                    $option.attr("selected", "selected");
                }
                selectInput.append($option);
            })
            var targetElement = table.cell(iDisplayIndex, "JobCard:name").nodes().to$();
            targetElement.html(selectInput);
            selectInput.on('change', function (e) {
                var selectControl = $(this);
                showSavingLoader();
                $.when(fnSetJobCardInline(aData.Id, selectControl.val())).done(function (response) {
                    hideSavingLoader();
                    var isSuccess = response.success;
                    var message = response.message;
                    if (isSuccess == true) {
                        refreshGrid();
                    } else {
                        selectInput.val(aData.JobCardId);
                        if (message.toLowerCase().indexOf("error") != -1) {
                            errorBox(message);
                            refreshGrid();
                        } else {
                            $('#loadingDiv').hide();
                            warningBox(message);
                            refreshGrid();
                        }
                    }
                }).fail(function (err) {
                    hideSavingLoader();
                    selectInput.val(aData.ProductionOrdersStatusId);
                    var message = "Error occurred. Query cannot be processed.";
                    errorBox(message);
                    refreshGrid();
                    return false;
                })
            });

            //selectInput.select2({
            //    placeholder: "Select",
            //    width: "100%"
            //});
        },
        showEditor = function (targetElement, editorType, rowData, prop, callback, dropdownDataSource) {
            if (editorType == "textBox" || editorType == "numericTextBox") {
                var input = $('<input>');
                if (editorType == "numericTextBox") {
                    input.attr("type", "number");
                }
                input.val(rowData[prop]);
                targetElement.html(input);
                input.focus();
                input.on('blur', function () {
                    targetElement.html(input.val() + '<i class="fa fa-pencil"></i>');
                    callback(input.val(), rowData[prop]);
                })
            }
            else if (editorType == "datePicker") {
                var inputGroupDiv = $('<div>');
                inputGroupDiv.addClass('input-group');
                inputGroupDiv.addClass('date');

                var input = $('<input>');
                input.addClass('form-control inline-datepicker');
                input.attr('readonly', '');

                var span = $('<span>');
                span.addClass('input-group-addon');
                span.html('<i class="glyphicon glyphicon-th"></i>');

                input.append(span);
                input.val(rowData[prop]);

                inputGroupDiv.append(input);
                targetElement.html(inputGroupDiv);

                inputGroupDiv.datepicker({
                    format: applicationConfig.datePickerFormat,
                    autoclose: true
                }).on('changeDate', function (e) {
                    targetElement.html(input.val() + '<i class="fa fa-pencil"></i>');
                    callback(input.val(), rowData[prop]);
                }).on('hide', function (e) {
                    targetElement.html(input.val() + '<i class="fa fa-pencil"></i>');
                    callback(input.val(), input.val());
                })
                input.focus();
            } else if (editorType == 'dropdown') {
                if (isDropdownEditorShown) {
                    return;
                }
                isDropdownEditorShown = true;

                var selectInput = $('<select>');
                $.each(dropdownDataSource, function (index, value) {
                    var $option = $('<option>').attr('value', value.Id).text(value.Name);
                    if (rowData[prop] == value.Id) {
                        $option.attr("selected", "selected");
                    }
                    selectInput.append($option);
                })
                targetElement.html(selectInput);
                selectInput.focus();
                selectInput.on('change', function (e) {
                    var selectControl = $(this);
                    targetElement.html(dropdownDataSource.filter(function (item) {
                        return item.Id == selectControl.val();
                    })[0].Name);
                    callback(selectControl.val(), rowData[prop]);
                }).on('focusout', function (e) {
                    var selectControl = $(this);
                    targetElement.html(dropdownDataSource.filter(function (item) {
                        return item.Id == selectControl.val();
                    })[0].Name);
                    callback(rowData[prop], rowData[prop]);
                })

                selectInput.select2({
                    placeholder: "Select",
                    width: "100%"
                });
            }
        },
        fnSetSequenceInline = function (id, sequenceNumber) {
            var url = '/ProjectSheet/SetSequence';
            var defer = $.Deferred();
            $.ajax({
                url: url,
                type: 'post',
                data: {
                    id: id,
                    sequence: sequenceNumber
                },
                global: false
            }).done(function (response) {
                defer.resolve(response);
            }).fail(function (err) {
                defer.reject(err);
            });

            return defer.promise();
        },
        fnSetPlannedSetDateInline = function (id, plannedSetDate) {
            var url = '/ProjectSheet/SetPlannedSetDate';
            var defer = $.Deferred();
            $.ajax({
                url: url,
                type: 'post',
                data: {
                    id: id,
                    plannedSetDate: plannedSetDate
                }
            }).done(function (response) {
                defer.resolve(response);
            }).fail(function (err) {
                defer.reject(err);
            });

            return defer.promise();
        },
        fnSetProductionOrdersStatusInline = function (id, productionOrdersStatusId) {
            var url = '/ProjectSheet/SetProductionOrdersStatus';
            var defer = $.Deferred();
            $.ajax({
                url: url,
                type: 'post',
                data: {
                    id: id,
                    productionOrdersStatusId: productionOrdersStatusId
                }
            }).done(function (response) {
                defer.resolve(response);
            }).fail(function (err) {
                defer.reject(err);
            });

            return defer.promise();
        },
        fnSetJobCardInline = function (id, jobCardId) {
            var url = '/ProjectSheet/SetJobCard';
            var defer = $.Deferred();
            $.ajax({
                url: url,
                type: 'post',
                data: {
                    id: id,
                    jobCardId: jobCardId
                }
            }).done(function (response) {
                defer.resolve(response);
            }).fail(function (err) {
                defer.reject(err);
            });

            return defer.promise();
        },
        fnCreate = function (e) {
            e.preventDefault();
            var url = "/TruckModel/Create";
            window.location.href = url;
        },
        fnEdit = function (e) {
            e.preventDefault();

            var params = {};

            params.dateType = $('#dateType').val();
            params.from = $('#fromDate').val();
            params.to = $('#toDate').val();
            params.projectNo = $('#ProjectNo').val();
            params.currentStationIds = $("#station").val() != null ? $("#station").val().join(',') : null;
            params.truckModelIds = $("#truckModel").val() != null ? $("#truckModel").val().join(',') : null;
            params.keyword = $("#keyword").val();

            var pageInfo = parseInt($('#table-list_paginate li.active a').text()); //view.DataTable().page.info().page;

            var id = $(this).attr('data-Id');
            var url = "/ProjectSheet/Edit/" + id;
            if (pageInfo > 1 && params.dateType == "" && params.from == "" && params.to == "" && params.projectNo == "" && params.currentStationIds == null && params.keyword == "" && params.truckModelIds == null) {
                url = url + "?pageNumber=" + parseInt(pageInfo);
            }
            window.location.href = url;
        },
        fnConfirmDelete = function (e) {
            e.preventDefault();
            var id = $(this).attr("data-Id");
            var param = { id: id };
            var message = '<p>Are you sure you want to delete this project?</p>';
            warningBoxForDelete(message, id);
        },
        fnDelete = function (projectId) {
            var url = "/ProjectSheet/DeleteProject?projectId=" + projectId;
            $.ajax({
                type: 'POST',
                url: url,
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
                $('#warning-box-del').removeClass('open');
                if (response.success) {
                    successBox(response.message);
                } else {
                    errorBox(response.message);
                }

            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                $('#warning-box-del').removeClass('open');
                errorBox(err.message);
                return false;
            });
        },
        fnSubmitComment = function (e) {
            e.preventDefault();
            var projectSheetStationScanLogId = $(this).attr("data-logid");
            var projectSheetId = $('#Id').val();
            var comments = $(this).parent().find('#comment').val();
            var commentReason = $(this).parent().find("#commentReason").val() != null ? $(this).parent().find("#commentReason").val().join(',') : null;
            //console.log(projectSheetStationScanLogId);
            //console.log(comments);
            //console.log(commentReason);
            //return;

            if (!comments) {
                errorBox("The Comment section is required.");
                return;
            }


            $.post('/ProjectSheet/AddComment', { projectScanLogId: projectSheetStationScanLogId, comment: comments, reason: commentReason }, function (response) {
                isSuccess = response.success;
                if (response.success) {
                    $('#success-box .mb-content').empty();
                    $('#success-box .mb-content').html(response.message);
                    $('#success-box').addClass('scanLogAndComment-success');
                    $('#success-box').addClass('open');


                    //refreshGrid();
                } else {
                    errorBox(response.message);
                }
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                errorBox(message);
                return false;
            });

        },
        scheduleProject = function (e) {
            var $this = $(this);
            var projectId = $this.attr('data-id');
            var currentValue = $this.prop('checked');
            var previousValue = currentValue ? false : true;//if current value is true then previous is false
            //var model = [];
            var entity = {
                ProjectSheetId: projectId,
                IsDisplayed: currentValue
            }
            // model.push(obj);
            fnCheckIfProjectClosed(projectId).done(function (response) {
                if (response.success) {
                    warningBoxForSchedule("This project is already closed.Do you want to schedule it again ?");
                    $('#warning-box').data('entity', '');
                    $('#warning-box').data('entity', entity);
                    $('#warning-box').data('checked', previousValue);
                } else {
                    fnSaveSchedule(entity, previousValue);
                }
            }).fail(function (response) {
                errorBox(response.message);
                return
            });

        },
        fnSaveSchedule = function (entity, previousValue) {
            showSavingLoader();
            $.ajax({
                url: '/ProjectSheetSchedule/SaveSchedule',
                type: 'POST',
                data: JSON.stringify(entity),
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
                hideSavingLoader();
                var message = "<p>" + response.message + "</p>";
                if (response.success) {
                    //refreshGrid();
                } else {
                    $('#table-list tbody .switch').find('input').each(function (index, elem) {
                        if ($(elem).attr('data-id') == entity.ProjectSheetId) {
                            $(elem).prop('checked', previousValue);
                            return false;
                        }
                    });

                    if (message.toLowerCase().indexOf("error") != -1) {
                        errorBox(message);
                    } else {
                        $('#loadingDiv').hide();
                        warningBox(message);
                    }
                }
            }).fail(function (response) {
                hideSavingLoader();
                errorBox("<p>" + response.message + "</p>");
            });
        },
        fnSync = function (e) {
            e.preventDefault();
            var projectId = $(this).attr('data-Id');
            $.ajax({
                type: "GET",
                url: "/ProjectSheet/SyncProjectSheet?projectId=" + projectId
            }).done(function (response) {
                if (response.success) {
                    successBox(response.message);
                } else {
                    errorBox(response.message);
                }
            }).fail(function (error) {
                errorBox(error.message);
            })

        },
        fnCheckIfProjectClosed = function (projectId) {

            return $.ajax({
                type: "GET",
                url: "/ProjectSheet/CheckIfProjectClosed?projectId=" + projectId
            });

        },
        getParameterByName = function (name, url) {
            if (!url) url = window.location.href;
            name = name.toLowerCase().replace(/[\[\]]/g, "\\$&");
            var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
                results = regex.exec(url.toLowerCase());
            if (!results) return null;
            if (!results[2]) return '';
            return decodeURIComponent(results[2].replace(/\+/g, " "));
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
        warningBox = function (message) {
            $('#warning-box-2 .mb-content').empty();
            $('#warning-box-2 .mb-content').html(message);
            $('#warning-box-2').addClass('open');

            //$('#warning-box .btn-Ok').attr("data-id", projectId);
        };
    warningBoxForSchedule = function (message) {
        $('#warning-box .mb-content').empty();
        $('#warning-box .mb-content').html(message);
        $('#warning-box').addClass('open');

        // $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
    };
    warningBoxForDelete = function (message, projectId) {
        $('#warning-box-del .mb-content').empty();
        $('#warning-box-del .mb-content').html(message);
        $('#warning-box-del').addClass('open');

        $('#warning-box-del .btn-Ok').attr("data-id", projectId);
    };
    transEndEventNames = {
        'WebkitTransition': 'webkitTransitionEnd',
        'MozTransition': 'transitionend',
        'OTransition': 'oTransitionEnd',
        'msTransition': 'MSTransitionEnd',
        'transition': 'transitionend'
    },
        overlay = document.querySelector('#detail-projectSheet'),
        transEndEventName = transEndEventNames[Modernizr.prefixed('transition')],
        support = { transitions: Modernizr.csstransitions };

    fnEnableESQECO = function (entity, previousValue) {
        showSavingLoader();
        $.ajax({
            url: '/ProjectSheet/EnableESQECO',
            type: 'POST',
            data: JSON.stringify(entity),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).done(function (response) {
            hideSavingLoader();
            var message = "<p>" + response.message + "</p>";
            if (response.success) {

            } else {
                $('#table-list tbody .switch').find('input').each(function (index, elem) {
                    if ($(elem).attr('data-id') == entity.ProjectSheetId) {
                        $(elem).prop('checked', previousValue);
                        return false;
                    }
                });

                if (message.toLowerCase().indexOf("error") != -1) {
                    errorBox(message);
                } else {
                    $('#loadingDiv').hide();
                    warningBox(message);
                }
            }
        }).fail(function (response) {
            hideSavingLoader();
            errorBox("<p>" + response.message + "</p>");
        });
    };

    fnECOProject = function (e) {
        var $this = $(this);
        var projectSheetId = $this.attr('data-id');
        var currentValue = $this.prop('checked');
        var previousValue = currentValue ? false : true;//if current value is true then previous is false
        var entity = {
            Id: projectSheetId,
            IsECO: currentValue
        }
        // model.push(obj);
        fnCheckIfProjectClosed(projectSheetId).done(function (response) {
            if (response.success) {
                warningBoxForSchedule("This project is already closed.Do you want to enable ESQ/ECO ?");
                $('#warning-box').data('entity', '');
                $('#warning-box').data('entity', entity);
                $('#warning-box').data('checked', previousValue);
            } else {
                fnEnableESQECO(entity, previousValue);
            }
        }).fail(function (response) {
            errorBox(response.message);
            return;
        });
    };

    var showSavingLoader = function () {
        //$('#updatingDiv').html('');
        if ($('#updatingDiv').length == 0) {
            $('body').append($('<div id = "updatingDiv"><i class="fa fa-spinner fa-spin fa-3x fa-fw"></i><span class="loading-text">Updating...</span>'));
        }
        $('#updatingDiv').css("width", $('body').width());
        $('#updatingDiv').css("height", $('body').height());
        $('#updatingDiv').show();
    };

    var hideSavingLoader = function () {
        $('#updatingDiv').hide();
    };

    function toggleOverlay() {
        if (classie.has(overlay, 'open')) {
            classie.remove(overlay, 'open');
            classie.add(overlay, 'close');
            var onEndTransitionFn = function (ev) {
                if (support.transitions) {
                    if (ev.propertyName !== 'visibility') return;
                    this.removeEventListener(transEndEventName, onEndTransitionFn);
                }
                classie.remove(overlay, 'close');
            };
            if (support.transitions) {
                overlay.addEventListener(transEndEventName, onEndTransitionFn);
            }
            else {
                onEndTransitionFn();
            }
        }
        else if (!classie.has(overlay, 'close')) {
            classie.add(overlay, 'open');
        }
    }




    return {
        onDocumentReady: onDocumentReady,
    };
}(jQuery));

jQuery(app.projectSheet.onDocumentReady);

/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.ProjectSheetSchedule = (function ($) {
    var view = $('#table-list');
    var selectedRowIndex = [];
    var currentPage = 0;

    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {

        $(document).on('click', '.select-all', function (e) {
            var isChecked = $(this).prop('checked');
            fnSelectDeselectAllRow(isChecked)
        });
        $(document).on('click', '.btn-refresh', function (e) { e.preventDefault(); refreshGrid(); })
        $(document).on('click', '#table-list .choose-project', function () {
            var $this = $(this);
            if ($this.prop('checked')) {
                selectedRowIndex.push($this.closest('tr').index());
            } else {
                selectedRowIndex.pop($this.closest('tr').index());
            }
        });
        $(document).on('click', '.btn-save', fnSaveSchedule);
        $(document).on('click', '#table-list .undo-project', fnConfirmUndo);
        $(document).on('change', '#selected_station', function (e) {
            e.preventDefault();
            $('.select-all').prop('checked', false);
            fnSelectDeselectAllRow(false);
            refreshGrid();
        });
        $(document).on('click', '#warning-box .btn-Ok', function (e) {
            e.preventDefault();
            $('#warning-box').removeClass('open');
            var obj = $(this).data('param');
            var params = JSON.parse(obj)

            fnUndoProject(params.projectId, params.processStationId);
            $(this).data('param', "");
        });
        $("#success-box").find(".mb-control-close").on('click', function (e) {
            e.preventDefault();
            refreshGrid();
        });
    },

    initUI = function () {
        $('#selected_station').select2({
            width: "100%"
        });
        refreshGrid();
    },
    fnSelectDeselectAllRow = function (isSelectAll) {
        selectedRowIndex = [];
        //$('#table-list .choose-project').prop('checked', isSelectAll);
        $('#table-list tbody .choose-project').each(function (index, elem) {
            var $this = $(elem);
            var doCheck = $this.is(':disabled') ? false : isSelectAll;//check if project is scheduled checkbox is disabled so that should not checked when using check all
            if (doCheck) {
                $this.prop('checked', doCheck)
                selectedRowIndex.push($this.closest('tr').index());
            } else {
                $this.prop('checked', doCheck)
                selectedRowIndex.pop($this.closest('tr').index());
            }
        });
    },
    fnGetProjectToSchedule = function (e) {
        e.preventDefault();
        var model = [];
        if ($('#table-list tbody .choose-project:checked').length == 0) {
            errorBox("Please select atleast one project to import");
            return;
        }
        $('#table-list tbody .choose-project:checked').each(function (index, elem) {
            var project = JSON.parse($(elem).attr('data-project'));
            model.push(project);
        });

        $.ajax({
            url: '/ProjectSheet/SaveProject',
            type: 'POST',
            data: JSON.stringify(model),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).done(function (response) {
            if (response.success) {
                selectedRowIndex = [];
                refreshGrid();
                successBox(response.message);
            } else {
                errorBox(response.message);
            }
        }).fail(function (response) {
            errorBox(response.message);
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
    refreshGrid = function () {
        $('#table-list .select-all').prop('checked', false);
        var table = view.DataTable({
            "bProcessing": false,
            "sPagination": true,
            "bAutoWidth": false,
            "destroy": true,
            //"responsive": true,
            "scrollX": true,
            "bFilter": false,
            "bServerSide": true,
            "sAjaxSource": "/ProjectSheetSchedule/GetAllProjectsForSchedule?processingStageId=" + $('#selected_station option:selected').val(),
            "pagingType": "simple_numbers",
            "aoColumnDefs": [
                {
                    "mData": null,
                    "aTargets": [0],
                    "bSortable": false,
                    "bSearchable": false,
                    "mRender": function (data, type, full) {
                        var dd = "";
                        var disabled = full.IsScheduled ? "disabled" : "";
                        dd += "<input type='checkbox' data-project='" + JSON.stringify(full) + "' class='choose-project'" + disabled + "/>";
                        return dd;
                    }
                },
                {
                    "mData": 'SequenceNumber',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [1]
                },
                {
                    "mData": 'ProjectNumber',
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
                    "mData": 'PlannedOfflineDate',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [4]
                },
                {
                    "mData": 'Id',
                    "aTargets": [5],
                    "bSortable": false,
                    "bSearchable": false,
                    "mRender": function (data, type, full) {
                        var dd = "";
                        if (full.IsScheduled) {
                            dd += "<button data-projectId='" + data + "' class='btn btn-primary no-border undo-project '><i class='fa fa-undo'></i>&nbsp Undo</button>";
                        }
                        return dd;
                    }
                }
            ],
            "fnDrawCallback": function (oSettings) {
                $(oSettings.aoColumns[0].nTh).attr("class", "");

            },
            "fnInfoCallback": function (oSettings, iStart, iEnd, iMax, iTotal, sPre) {
                $('.page-content').css('height', $('.page-container').height());
                var pageInfo = table.page.info().page;
                if (currentPage != pageInfo) {
                    $('.select-all').prop('checked', false);
                    currentPage = pageInfo
                    selectedRowIndex = [];
                }

                //maintain checked row when page 
                if (selectedRowIndex.length == 0) {
                    fnSelectDeselectAllRow(false);
                } else {
                    for (var item in selectedRowIndex) {
                        $('#table-list tbody .choose-project').each(function (index, elem) {
                            var $this = $(elem);
                            if ($this.closest('tr').index() == selectedRowIndex[item]) {
                                $this.prop('checked', true)
                            }
                        });
                    }
                }
                return "Showing <b> " + iStart + " to " + iEnd + " </b> of " + iTotal + " entries";
            },
            "oLanguage": {
                "sLengthMenu": "_MENU_ ",
                "sInfo": "Showing <b>_START_ to _END_</b> of _TOTAL_ entries"
            }
            //,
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
    fnSaveSchedule = function (e) {
        var model = [];
        e.preventDefault();
        var model = [];
        if ($('#table-list tbody .choose-project:checked').length == 0) {
            // notification("Please choose atleast one project to schedule", "error");
            var message = "<p>Please choose atleast one project to schedule</p>"
            errorBox(message);
            return;
        }
        $('#table-list tbody .choose-project:checked').each(function (index, elem) {
            var project = JSON.parse($(elem).attr('data-project'));
            var obj = {
                ProcessingStageId: $('#selected_station option:selected').val(),
                ProjectSheetId: project.Id
            }
            model.push(obj);
        });
        $.ajax({
            url: '/ProjectSheetSchedule/SaveSchedule',
            type: 'POST',
            data: JSON.stringify(model),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).done(function (response) {
            var message = "<p>" + response.message + "</p>";
            if (response.success) {
                successBox(message);
                selectedRowIndex = [];
                //refreshGrid();
            } else {
                errorBox(message);
            }
            //var type = response.success ? "success" : "error";
            //notification(response.message, type);

        }).fail(function (response) {
            errorBox("<p>" + response.message + "</p>");
            // notification(response.message, "error");
        });
    },
    fnUndoProject = function (projectId, processStationId) {

        $.ajax({
            url: '/ProjectSheetSchedule/UndoSchedule',
            type: 'GET',
            data: { projectId: projectId, processStageId: processStationId },
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).done(function (response) {

            var message = "<p>" + response.message + "</p>";
            if (response.success) {
                selectedRowIndex = [];
                //refreshGrid();
                successBox(message);
            } else {
                errorBox(message);
            }

        }).fail(function (response) {
            var message = "<p>" + response.message + "</p>";
            errorBox(message);
        });
    },
    fnConfirmUndo = function (e) {
        e.preventDefault();
        var message = "<p>Are you sure you want unschedule this project?</p>";
        var projectId = $(this).attr('data-projectid');
        var processStationId = $('#selected_station option:selected').val();
        var param = {
            projectId: projectId,
            processStationId: processStationId
        };
        warningBox(message, param);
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

jQuery(app.ProjectSheetSchedule.onDocumentReady);

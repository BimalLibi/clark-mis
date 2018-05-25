/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.ImportProject = (function ($) {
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
        $(document).on('click', '.btn-refresh', function (e) {
            e.preventDefault();
            reset();
            refreshGrid(null,null);
        })
        $(document).on('click', '.btn-import', fnImportProject);
        $(document).off('click', '.btn-delete');
        $(document).on('click', '.btn-delete', fnDeleteProject);
        $(document).on('click', '#table-list .choose-project', function () {
            var $this = $(this);
            if ($this.prop('checked')) {
                selectedRowIndex.push($this.closest('tr').index());
            } else {
                selectedRowIndex.pop($this.closest('tr').index());
            }
        });
        $("#success-box").find(".mb-control-close").on('click', function (e) {
            e.preventDefault();
            reset();
            refreshGrid(null,null);
        });
        $(document).on('click', '.search', function (e) {
            e.preventDefault();
            var from = $('#fromDate').val();
            var to = $('#toDate').val();

            if (fromDate && toDate) {
                if (new Date(from) > new Date(to)) {
                    errorBox('<p>The from date cannot be greater than to date.</p>');
                    return;
                }
            }
            refreshGrid(from, to);
        });


    },
    reset = function () {
        $('#fromDate').val('');
        $('#toDate').val('');
    },
    initUI = function () {
        $(document).find(".date").datepicker({
            format: applicationConfig.datePickerFormat,
            autoclose: true
        });
        refreshGrid(null, null);
    },
    fnSelectDeselectAllRow = function (isSelectAll) {
        selectedRowIndex = [];
        $('#table-list .choose-project').prop('checked', isSelectAll);
        $('#table-list .choose-project').each(function (index, elem) {
            var $this = $(elem);
            if (isSelectAll) {
                selectedRowIndex.push($this.closest('tr').index());
            } else {
                selectedRowIndex.pop($this.closest('tr').index());
            }
        });
    },
    fnImportProject = function (e) {
        e.preventDefault();
        $('.btn-import').attr('disabled', '');
        var model = [];
        if ($('#table-list tbody .choose-project:checked').length == 0) {
            $('.btn-import').removeAttr('disabled');
            warningBox("<p>Please select at least one project to import.</p>")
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
            $('.btn-import').removeAttr('disabled');
            if (response.success) {
                $('.select-all').prop('checked', false);
                selectedRowIndex = [];
                successBox(response.message);
                //refreshGrid();
            } else {
                errorBox(response.message);
            }
        }).fail(function (response) {
            $('.btn-import').removeAttr('disabled');
            errorBox(response.message);
        });
        },
    fnDeleteProject = function (e) {
        e.preventDefault();
        $('.btn-delete').attr('disabled', '');
        var model = [];
        if ($('#table-list tbody .choose-project:checked').length == 0) {
            $('.btn-delete').removeAttr('disabled');
            warningBox("<p>Please select at least one project to delete.</p>")
            return;
        }
        $('#table-list tbody .choose-project:checked').each(function (index, elem) {
            var project = JSON.parse($(elem).attr('data-project'));
            model.push(project);
        });

        $.ajax({
            url: '/ProjectSheet/DeleteMISImportProjects',
            type: 'POST',
            data: JSON.stringify(model),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).done(function (response) {
            $('.btn-delete').removeAttr('disabled');
            if (response.success) {
                $('.select-all').prop('checked', false);
                selectedRowIndex = [];
                successBox(response.message);
                //refreshGrid();
            } else {
                errorBox(response.message);
            }
        }).fail(function (response) {
            $('.btn-delete').removeAttr('disabled');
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
    refreshGrid = function (from,to) {
        var table = view.DataTable({
            "bProcessing": false,
            "sPagination": true,
            "bAutoWidth": false,
            "destroy": true,
            //"responsive": true,
            "bServerSide": true,
            "scrollX": true,
            "bFilter": false,
            "sAjaxSource": "/ProjectSheet/GetAllProjectsFromMISImport?fromDate=" + from + "&toDate=" + to,
            "pagingType": "simple_numbers",
            "aoColumnDefs": [
                {
                    "mData": null,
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
                    "mData": 'SRNumber',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [2]
                },
                 {
                     "mData": 'TruckModel',
                     "bSearchable": false,
                     "bSortable": false,
                     "aTargets": [3]
                 },
                {
                    "mData": 'PlannedStartDate',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [4]
                },
                 {
                     "mData": 'PlannedFinishedDate',
                     "aTargets": [5],
                     "bSortable": false,
                     "bSearchable": false
                 },
                {
                    "mData": 'SalesOrder',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [6]
                },
                  {
                      "mData": 'PromiseDate',
                      "bSearchable": false,
                      "bSortable": false,
                      "aTargets": [7]
                  },
                {
                    "mData": 'CostPrice',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [8],
                    "mRender": function (data, type, full) {
                        var dd = "";
                        if (data != null || data != undefined) {
                            if (data.toString().indexOf('.') !== -1) {
                                var cost = data.toFixed(4).split('.');
                                dd = cost[0].toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") + "." + cost[1];//.toFixed(2);  
                            } else {
                                dd = data.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
                            }
                            
                        } else {
                            dd = "";
                        }
                        return '$'+dd;
                        // return data.toFixed(2);
                    }
                },
                {
                    "mData": 'Id',
                    "aTargets": [9],
                    "bSortable": false,
                    "bSearchable": false,
                    "mRender": function (data, type, full) {
                        var dd = "";
                        //dd += "<div data-project='" + JSON.stringify(full) + "'>";
                        dd += "<input type='checkbox' data-project='" + JSON.stringify(full) + "' class='choose-project'/>";
                        //dd + "</div>";
                        return dd;
                    }
                }
            ],
            "fnDrawCallback": function (oSettings) {
                $(oSettings.aoColumns[0].nTh).attr("class", "");

            },
            "fnInfoCallback": function (oSettings, iStart, iEnd, iMax, iTotal, sPre) {
                $('.page-content').css('height', $('.page-container').height());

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
        //tableStyles();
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
        $('#warning-box .mb-content').empty();
        $('#warning-box .mb-content').html(message);
        $('#warning-box').addClass('open');

        $('#warning-box .btn-Ok').data("param", JSON.stringify(param));

    };

    return {
        onDocumentReady: onDocumentReady,
    };
}(jQuery));

jQuery(app.ImportProject.onDocumentReady);

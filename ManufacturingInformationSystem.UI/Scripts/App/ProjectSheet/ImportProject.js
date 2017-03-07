/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.ImportProject = (function ($) {
    var view = $('#table-list');


    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {

    },

    initUI = function () {
        $(document).find(".datepicker").datepicker({
            format: applicationConfig.datePickerFormat,
            //beforeShowDay: $.datepicker.noWeekends,
            autoclose: true
        });
        $(document).on('click', '#table-list .select-all', function (e) {
            var isChecked = $(this).prop('checked');
            fnSelectDeselectAllRow(isChecked)
        });

        $(document).on('click', '.btn-import',fnImportProject);
        refreshGrid();
    },
    fnSelectDeselectAllRow = function (isSelectAll) {
        $('#table-list tbody tr td').each(function (index, elem) {
            $('#table-list .choose-project').prop('checked', isSelectAll);
        });
    },
    fnImportProject = function (e) {
        e.preventDefault();
        var model = [];
        if ($('#table-list tbody .choose-project:checked').length == 0) {
            swal({
                text: "Please select atleast one project to import"
            });
            return;
        }
        $('#table-list tbody .choose-project:checked').each(function (index, elem) {
            var project = JSON.parse($(elem).attr('data-project'));
            model.push(project);
        });

        $.ajax({
            url: '/ProjectSheet/SaveProject',
            type:'POST',
            data: JSON.stringify(model),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).done(function (response) {
            if (response.success) {
                refreshGrid();
            }
            swal({
                text: response.message
            });
        }).fail(function (response) {
            swal({
                text: response.message
            });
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
        var table = view.DataTable({
            "bProcessing": false,
            "sPagination": true,
            "bAutoWidth": false,
            "destroy": true,
            "responsive": true,
            "bFilter": false,
            "bServerSide": true,
            "sAjaxSource": "/ProjectSheet/GetAllProjectsFromBAAN",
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
                // {
                //     "mData": 'PlannedSetDate',
                //     "bSearchable": false,
                //     "bSortable": false,
                //     "aTargets": [3]
                // },
                //{
                //    "mData": 'ActualSetDate',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [4]
                //},
                // {
                //     "mData": 'PlannedOfflineDate',
                //     "aTargets": [5],
                //     "bSortable": false,
                //     "bSearchable": false
                // },
                //{
                //    "mData": 'ActualOfflineDate',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [6]
                //},
                //{
                //    "mData": 'ProductionCompleteDate',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [7]
                //},
                // {
                //     "mData": 'ProjectCloseDate',
                //     "bSearchable": false,
                //     "bSortable": false,
                //     "aTargets": [8]
                // },
                //{
                //    "mData": 'PromiseDate',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [9]
                //},
                // {
                //     "mData": 'TruckModel',
                //     "bSearchable": false,
                //     "bSortable": false,
                //     "aTargets": [10]
                // },
                //{
                //    "mData": 'SOLDFS',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [11]
                //},
                // {
                //     "mData": 'EstimatedCost',
                //     "bSearchable": false,
                //     "bSortable": false,
                //     "aTargets": [12]
                // },
                //{
                //    "mData": 'ProductionOrdersStatus',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [13]
                //},
                //{
                //    "mData": 'JobCard',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [14]
                //},
                //{
                //    "mData": 'BarcodeNumber',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [15]
                //},
                //{
                //    "mData": 'CurrentStation',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [16]
                //},
                //{
                //    "mData": 'CurrentStationDate',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [17]
                //},
                //{
                //    "mData": 'Notes',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [18]
                //},
                //{
                //    "mData": 'MFGNotes',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [19]
                //},
                {
                    "mData": 'Id',
                    "aTargets": [3],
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
        tableStyles();
    },
    fnCreate = function (e) {
        e.preventDefault();
        var url = "/TruckModel/Create";
        window.location.href = url;
    };

    return {
        onDocumentReady: onDocumentReady,
    };
}(jQuery));

jQuery(app.ImportProject.onDocumentReady);

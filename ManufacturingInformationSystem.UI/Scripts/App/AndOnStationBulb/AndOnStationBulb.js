/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.Station = (function ($) {
    var view = $('#table-list');

    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $(document).on('click', '.createStationBulb', fnCreate);
        $(document).on('click', '.btnStationBulbEdit', fnEdit);
        $(document).on('click', '.btnDelete', fnConfirmDelete);
        $(document).on('click', '#btn-sync-bulb', fnSyncBulb);
        $(document).on('click', '.btn-on-off-bulb', fnOffBulb);
        $(document).on('click', ".btn-refresh-data", fnRefreshData);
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
            "sAjaxSource": "/AndOnStationBulb/GetAll",
            "pagingType": "simple_numbers",
            "aoColumnDefs": [
                {
                    "mData": null,
                    "aTargets": [0],
                    "bSortable": false,
                    "bSearchable": false
                },
                {
                    "mData": 'AndOnStationName',
                    "bSearchable": true,
                    "bSortable": false,
                    "aTargets": [1]
                },
                {
                    "mData": 'IP',
                    "bSearchable": true,
                    "bSortable": false,
                    "aTargets": [2]
                },
                {
                    "mData": 'UserName',
                    "bSearchable": true,
                    "bSortable": false,
                    "aTargets": [3]
                },
                   {
                       "mData": 'BulbId',
                       "bSearchable": true,
                       "bSortable": false,
                       "aTargets": [4]
                   },
                //{
                //    "mData": 'Action',
                //    "bSearchable": false,
                //    "bSortable": false,
                //    "aTargets": [4]
                //},
                {
                    "mData": 'Id',
                    "aTargets": [5],
                    "bSortable": false,
                    "bSearchable": false,
                    "mRender": function (data, type, full) {
                        var button = '';
                        button += '<button class="btn btn-primary no-border btnStationBulbEdit" data-Id="' + data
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
    fnSyncBulb = function (e)
    {
        swal({
            text: "Are you sure you want to synchronize the andon status",
            showCancelButton: true,
            confirmButtonClass: "btn-danger",
            confirmButtonText: 'Yes',
            cancelButtonText: 'No'
        }).then(function (isConfirm) {
            if (isConfirm) {
                $.ajax({
                    type: 'GET',
                    url: '/Master/SynchronizeBulb',
                    contentType: "application/json;charset=utf-8"
                }).done(function (response1) {
                    var response = response1.success;
                    if (response) {
                        swal({
                            text: "Successful",
                            showCancelButton: false,
                            confirmButtonClass: 'btn-danger waves-effect waves-light'
                        });
                    }
                    else {
                        swal({
                            text: "Unsuccessful",
                            showCancelButton: false,
                            cancelButtonClass: 'btn-secondary waves-effect',
                            confirmButtonClass: 'btn-danger waves-effect waves-light'
                        });
                    }
                });
            }
        });
    },
    fnOffBulb = function (e) {
            e.preventDefault();
            var isBulbOn = false;
            var textMessage = "Are you sure you want to turn on all bulbs?";
            if (!isBulbOn) {
                textMessage = "Are you sure you want to turn off all bulbs?";
            }
            swal({
                text: textMessage,
                showCancelButton: true,
                confirmButtonClass: "btn-danger",
                confirmButtonText: 'Yes',
                cancelButtonText: 'No'
            }).then(function (isConfirm) {
                if (isConfirm) {
                    $.ajax({
                        type: 'POST',
                        url: '/Master/OnOffBulb',
                        data: JSON.stringify({ isBulbOn: isBulbOn }),
                        contentType: "application/json;charset=utf-8"
                    }).done(function (response) {
                        if (response.success) {
                            $(this).addClass("active");
                            if (isBulbOn) {
                                swal({
                                    text: "All bulbs are turned on successfully",
                                    showCancelButton: false,
                                    confirmButtonClass: 'btn-danger waves-effect waves-light'
                                });
                            }
                            else {
                                swal({
                                    text: "All bulbs are turned off successfully",
                                    showCancelButton: false,
                                    confirmButtonClass: 'btn-danger waves-effect waves-light'
                                });
                            }
                        }
                    });
                }
            });
    },
    fnRefreshData = function (e) {
        var textMessage = "Are you sure you want to refresh data UI data?";
        swal({
            text: textMessage,
            showCancelButton: true,
            confirmButtonClass: "btn-danger",
            confirmButtonText: 'Yes',
            cancelButtonText: 'No'
        }).then(function (isConfirm) {
            if (isConfirm) {
                $.ajax({
                    type: 'POST',
                    url: '/Master/RefreshUIData',
                    contentType: "application/json;charset=utf-8"
                }).done(function (response) {
                    if (response.success) {
                        swal({
                            text: "All datas are synchronized successfully",
                            showCancelButton: false,
                            confirmButtonClass: 'btn-danger waves-effect waves-light'
                        });
                    }
                });
            }
        });
    },
    fnCreate = function (e) {
        e.preventDefault();
        var url = "/AndOnStationBulb/Create";
        window.location.href = url;
    },
    fnEdit = function (e) {
        e.preventDefault();
        var id = $(this).attr('data-Id');
        var url = "/AndOnStationBulb/Edit/" + id;
        window.location.href = url;
    },
    fnConfirmDelete = function (e) {
        e.preventDefault();
        var id = $(this).attr("data-Id");
        var param = { id: id };
        var message = '<p>Are you sure you want to delete this station bulb record?</p>';
        warningBox(message, param);
    },
    fnDelete = function (id) {
        var url = '/AndOnStationBulb/Delete';
        $.ajax({
            type: 'POST',
            url: '/AndOnStationBulb/Delete?Id=' + id,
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

jQuery(app.Station.onDocumentReady);

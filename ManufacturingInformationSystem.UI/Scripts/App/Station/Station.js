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
        $(document).on('click', '.createStation', fnCreate);
        $(document).on('click', '.btnStationEdit', fnEdit);
        $(document).on('click', '.btnDelete', fnDelete);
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
            "sAjaxSource": "/Station/GetAllStation",
            "pagingType": "simple_numbers",
            "aoColumnDefs": [
                {
                    "mData": null,
                    "aTargets": [0],
                    "bSortable": false,
                    "bSearchable": false
                },
                {
                    "mData": 'Name',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [1]
                },
                {
                    "mData": 'Caption',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [2]
                },
                   {
                       "mData": 'MainStation',
                       "bSearchable": false,
                       "bSortable": false,
                       "aTargets": [3]
                   },
                {
                    "mData": 'IsActive',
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
                        var button = '';
                        button += '<button class="btn btn-primary no-border btnStationEdit" data-Id="' + data
                                    + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ';
                        button += '<button class="btn btn-danger no-border btnDelete" data-Id="' + data
                                    + '" title="Delete"><i class="fa fa-times"></i>&nbsp Delete</button> ';

                        button += '<button class="btn btn-primary no-border btnBarcode" data-Id="' + full.Barcode
                                    + '" title="Barcode"><i class="fa fa-barcode"></i>&nbsp Barcode</button> ';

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
        var url = "/Station/Create";
        window.location.href = url;
    },
    fnEdit = function (e) {
        e.preventDefault();
        var id = $(this).attr('data-Id');
        var url = "/Station/Edit/" + id;
        window.location.href = url;
    },
    fnDelete = function (e) {
        e.preventDefault();
        var url = '/Station/Delete';
        var id = $(this).attr("data-Id");
        noty({
            text: 'Are you sure you want to delete this item?',
            layout: 'topCenter',
            buttons: [
                    {
                        addClass: 'btn btn-success btn-clean', text: 'Ok', onClick: function ($noty) {
                            $noty.close();

                            $.ajax({
                                type: 'POST',
                                url: '/Station/Delete/' + id,
                                contentType: "application/json; charset=utf-8",
                                dataType: "json"
                            }).done(function (response) {
                                message = response.message;

                                if (response.success) {
                                    noty({
                                        text: message,
                                        layout: 'topCenter',
                                        buttons: [
                                                {
                                                    addClass: 'btn btn-success btn-clean', text: 'Ok', onClick: function ($noty) {
                                                        $noty.close();
                                                        refreshGrid();
                                                    }
                                                }
                                        ]
                                    });
                                } else {
                                    notification(message, "error");
                                }
                            }).fail(function (err) {
                                var message = "Error occurred. Query cannot be processed.";
                                notification(message, error);
                                return false;
                            });

                        }
                    },
                    {
                        addClass: 'btn btn-danger btn-clean', text: 'Cancel', onClick: function ($noty) {
                            $noty.close();
                        }
                    }
            ]
        });
    },
    notification = function (message, type) {
        var notify = noty({
            text: message,
            layout: 'topCenter',
            type: type
        })

        notify.setTimeout(2000);
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.Station.onDocumentReady);
